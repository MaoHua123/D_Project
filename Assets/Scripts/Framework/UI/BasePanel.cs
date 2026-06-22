using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace D_Project.Framework
{
    public abstract class BasePanel : MonoBehaviour
    {
        /// <summary>
        /// 控件默认名字
        /// 为默认名字的控件不会去使用，仅起显示作用
        /// </summary>
        private static readonly List<string> defaultNameList = new()
        {
            "Image",
            "Text (TMP)",
            "RawImage",
            "Background",
            "Checkmark",
            "Label",
            "Text (Legacy)",
            "Arrow",
            "Placeholder",
            "Fill",
            "Handle",
            "Viewport",
            "Scrollbar Horizontal",
            "Scrollbar Vertical"
        };

        /// <summary>
        /// 存储所有要用到的UI控件
        /// Key:组件名字 Value：组件
        /// </summary>
        private readonly Dictionary<string, UIBehaviour> controlDic = new();

        protected virtual void Awake()
        {
            //针对某一对象上存在两种控件的情况
            //先查找重要组件
            FindChildrenControl<Button>();
            FindChildrenControl<Toggle>();
            FindChildrenControl<Slider>();
            FindChildrenControl<InputField>();
            FindChildrenControl<ScrollRect>();
            FindChildrenControl<Dropdown>();
            
            FindChildrenControl<Text>();
            FindChildrenControl<TextMeshPro>();
            FindChildrenControl<Image>();
        }

        /// <summary>
        /// 面板显示时会调用的逻辑
        /// </summary>
        public abstract void ShowMe();
        
        /// <summary>
        /// 面板隐藏时会调用的逻辑
        /// </summary>
        public abstract void HideMe();

        /// <summary>
        /// 获取指定名字及指定类型的组件
        /// </summary>
        /// <param name="name">组件名字</param>
        /// <typeparam name="T">组件类型</typeparam>
        /// <returns>组件</returns>
        public T GetControl<T>(string name) where T : UIBehaviour
        {
            if (controlDic.TryGetValue(name, out var tempObj))
            {
                T control = tempObj as T;
                if (control == null)
                {
                    Debug.LogError($"[BasePanel] 不存在对应名字{name}类型为{typeof(T)}的组件");
                }
                return control;
            }
            
            Debug.LogError($"[BasePanel] 不存在对应名字{name}的组件");
            return null;
        }

        /// <summary>
        /// 按钮监听函数
        /// </summary>
        /// <param name="buttonName">按钮名字</param>
        protected virtual void ClickButton(string buttonName)
        {
            
        }

        /// <summary>
        /// 滑动条监听函数
        /// </summary>
        /// <param name="sliderName">滑动条名字</param>
        /// <param name="value">目标值</param>
        protected virtual void SliderValueChange(string sliderName, float value)
        {
            
        }

        /// <summary>
        /// 选项框监听函数
        /// </summary>
        /// <param name="toggleName">选项框名字</param>
        /// <param name="value">目标值</param>
        protected virtual void ToggleValueChange(string toggleName, bool value)
        {
            
        }

        private void FindChildrenControl<T>() where T : UIBehaviour
        {
            var controls = GetComponentsInChildren<T>(true);
            foreach (var control in controls)
            {
                var controlName = control.gameObject.name;
                if (!controlDic.ContainsKey(controlName))
                {
                    if (!defaultNameList.Contains(controlName))
                    {
                        controlDic.Add(controlName, control);
                        if (control is Button button)
                        {
                            button.onClick.AddListener(() => ClickButton(controlName));
                        }
                        else if (control is Slider slider)
                        {
                            slider.onValueChanged.AddListener(value => SliderValueChange(controlName, value));
                        }
                        else if (control is Toggle toggle)
                        {
                            toggle.onValueChanged.AddListener(value => ToggleValueChange(controlName, value));
                        }
                    }
                }
            }
        }
    }
}