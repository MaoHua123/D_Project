using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace D_Project.Framework
{
    /// <summary>
    /// 编辑器资源管理器
    /// 只有在开发时能使用该管理器加载资源
    /// 发布后无法使用
    /// </summary>
    public class EditorResManager : BaseManager<EditorResManager>
    {
        // 用于放置需要打包进AB包中的资源路径 
        private readonly string rootPath = "Assets/ArtRes/";
        
        /// <summary>
        /// 缓存：避免重复加载，提升编辑器性能
        /// </summary>
        private readonly Dictionary<string, object> resCache = new();

        /// <summary>
        /// 专门存图集的缓存字典
        /// </summary>
        private readonly Dictionary<string, Dictionary<string, Sprite>> atlasCache = new();
        
        private EditorResManager()
        {
            
        }

        private readonly Dictionary<Type, List<string>> typeToExt = new()
        {
            { typeof(GameObject), new List<string> { ".prefab" } },
            { typeof(Material), new List<string> { ".mat" } },
            { typeof(Texture), new List<string> { ".png", ".jpg", ".jpeg", ".tga" } },
            { typeof(Texture2D), new List<string> { ".png", ".jpg", ".jpeg", ".tga" } },
            { typeof(Sprite), new List<string> { ".png", ".jpg", ".jpeg", ".tga" } },
            { typeof(AudioClip), new List<string> { ".mp3", ".wav", ".ogg" } }
        };

        /// <summary>
        /// 加载单个完整资源
        /// </summary>
        /// <param name="path">Assets/ArtRes/后的路径（资源无需加后缀）</param>
        /// <typeparam name="T">要加载资源的类型</typeparam>
        /// <returns>加载的资源</returns>
        public T LoadEditorRes<T>(string path) where T : Object
        {
            if (string.IsNullOrEmpty(path))
            {
                Debug.LogError("[EditorResMgr] 路径为空，无法加载资源");
                return null;
            }

            string fullPath = NormalizePath(path);
            
            //生成缓存Key：类型_路径，避免不同类型资源Key冲突
            string cacheKey = $"{typeof(T).FullName}_{fullPath}";

            //命中缓存，直接返回
            if (resCache.TryGetValue(cacheKey, out var cacheObj) && cacheObj is T result)
            {
                return result;
            }
            
            //获取当前类型支持的所有拓展名
            if (!typeToExt.TryGetValue(typeof(T), out var extensions))
            {
                Debug.LogWarning($"[EditorResMgr] 未配置类型{typeof(T).Name}的拓展名，直接尝试无后缀路径加载");
                extensions = new List<string> { "" };
            }
            
            //遍历所有可能的拓展名，尝试加载
            foreach (var ext in extensions)
            {
                string finalPath = fullPath + ext;
                T asset = AssetDatabase.LoadAssetAtPath<T>(finalPath);
                if (asset != null)
                {
                    resCache[cacheKey] = asset;
                    return asset;
                }
            }
            
            //所有拓展名都尝试失败，输出错误日志
            Debug.LogError($"[EditorResMgr] 资源加载失败: 路径={fullPath}, 类型={typeof(T).Name}");
            return null;
        }

        /// <summary>
        /// 加载图集下的子图片
        /// </summary>
        /// <param name="path">Assets/ArtRes/后的路径(图集名无需加后缀)</param>
        /// <param name="spriteName">子图片的名字</param>
        /// <returns>加载的子图片相关资源</returns>
        public Sprite LoadSprite(string path, string spriteName)
        {
            if (string.IsNullOrEmpty(path) || string.IsNullOrEmpty(spriteName))
            {
                Debug.LogError("[EditorResMgr] 图集路径或子图集为空，无法加载资源");
                return null;
            }
            
            string fullPath = NormalizePath(path);
            
            //生成缓存Key：SpriteSub_图集路径_子图名
            string cacheKey = $"SpriteSub_{fullPath}_{spriteName}";
            
            //命中缓存，直接返回
            if (resCache.TryGetValue(cacheKey, out var cacheObj) && cacheObj is Sprite sprite)
            {
                return sprite;
            }
            
            //获取图集支持的拓展名
            if (!typeToExt.TryGetValue(typeof(Sprite), out var extensions))
            {
                extensions = new List<string> { ".png" };
            }
            
            //遍历所有拓展名，加载图集并查找子资源
            foreach (var ext in extensions)
            {
                string finalPath = fullPath + ext;
                Object[] subAssets = AssetDatabase.LoadAllAssetRepresentationsAtPath(finalPath);
                if (subAssets == null || subAssets.Length == 0)
                {
                    continue;
                }

                foreach (var item in subAssets)
                {
                    if (item is Sprite s && s.name == spriteName)
                    {
                        resCache[cacheKey] = s;
                        return s;
                    }
                }
            }
            
            //未找到子图，输出错误日志
            Debug.LogError($"[EditorResMgr] 图集子图加载失败: 图集={fullPath}, 子图名={spriteName}");
            return null;
        }

        /// <summary>
        /// 加载图集文件中的所有子图片并返回给外部
        /// </summary>
        /// <param name="path">Assets/ArtRes/后的路径(图集名无需加后缀)</param>
        /// <returns>图集中所有子图片</returns>
        public Dictionary<string, Sprite> LoadSprites(string path)
        {
            if (string.IsNullOrEmpty(path))
            {
                Debug.LogError("[EditorResMgr] 图集路径为空，无法加载");
                return null;
            }
            
            string fullPath = NormalizePath(path);
            
            string cacheKey = $"AtlasAll_{fullPath}";
            
            if (atlasCache.TryGetValue(cacheKey, out var cachedDict) )
            {
                return new Dictionary<string, Sprite>(cachedDict);
            }

            if (!typeToExt.TryGetValue(typeof(Sprite), out var extensions))
            {
                extensions = new List<string> { ".png" };
            }
            
            var result = new Dictionary<string, Sprite>();
            
            foreach (var ext in extensions)
            {
                string finalPath = fullPath + ext;
                Object[] subAssets = AssetDatabase.LoadAllAssetRepresentationsAtPath(finalPath);
                if (subAssets == null || subAssets.Length == 0)
                {
                    continue;
                }

                foreach (var item in subAssets)
                {
                    if (item is Sprite s && !result.ContainsKey(s.name))
                    {
                        result.Add(s.name, s);
                    }
                }

                if (result.Count > 0)
                {
                    break;
                }
            }
            
            if (result.Count > 0)
            {
                atlasCache[cacheKey] = result;
                return new Dictionary<string, Sprite>(result);
            }
            
            Debug.LogError($"[EditorResMgr] 图集全图加载失败：图集={fullPath}");
            return null;
        }

        /// <summary>
        /// 路径规范化
        /// 拼接根路径 去除多余后缀 统一分隔符
        /// </summary>
        /// <param name="path">规范前的路径</param>
        /// <returns>规范后的路径</returns>
        private string NormalizePath(string path)
        {
            path = path.Replace("\\", "/");
            path = Path.ChangeExtension(path, null);
            return rootPath + path;
        }
        
        static EditorResManager()
        {
            //当导入包完成时会自动调用此方法ClearCacheAndRefresh
            AssetDatabase.importPackageCompleted += (name) => ClearCacheAndRefresh();
        }
        
        /// <summary>
        /// 清空资源缓存并刷新资源库
        /// Assets/Editor/ArtRes里的资源文件如有更改，则需调用此方法
        /// </summary>
        [MenuItem("Tools/EditorResManager/清空资源缓存")]
        private static void ClearCacheAndRefresh()
        {
            if(Instance != null)
            {
                Instance.resCache.Clear();
                Instance.atlasCache.Clear();
                AssetDatabase.Refresh();
                Debug.Log("[EditorResMgr] 资源缓存已清空,资源库已经刷新");
            }
        }
    }
}