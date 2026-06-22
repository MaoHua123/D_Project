using System.Collections.Generic;
using System.IO;
using System.Linq;
using AssetBundleBrowser.AssetBundleModel;
using UnityEditor;
using UnityEditor.IMGUI.Controls;
using UnityEngine;

namespace AssetBundleBrowser
{
    internal class AssetBundleTree : TreeView
    {
        private readonly AssetBundleManageTab m_Controller;
        private readonly List<Object> m_EmptyObjectList = new();

        private string[] dragToNewSpacePaths;
        private BundleFolderInfo dragToNewSpaceRoot;
        private bool m_ContextOnItem;

        internal AssetBundleTree(TreeViewState state, AssetBundleManageTab ctrl) : base(state)
        {
            Model.Rebuild();
            m_Controller = ctrl;
            showBorder = true;
        }

        protected override bool CanMultiSelect(TreeViewItem item)
        {
            return true;
        }

        protected override bool CanRename(TreeViewItem item)
        {
            return item != null && item.displayName.Length > 0;
        }

        protected override bool DoesItemMatchSearch(TreeViewItem item, string search)
        {
            var bundleItem = item as BundleTreeItem;
            return bundleItem.bundle.DoesItemMatchSearch(search);
        }

        protected override void RowGUI(RowGUIArgs args)
        {
            var bundleItem = args.item as BundleTreeItem;
            if (args.item.icon == null)
                extraSpaceBeforeIconAndLabel = 16f;
            else
                extraSpaceBeforeIconAndLabel = 0f;

            var old = GUI.color;
            if (bundleItem.bundle as BundleVariantFolderInfo != null)
                GUI.color = Model.k_LightGrey; //new Color(0.3f, 0.5f, 0.85f);
            base.RowGUI(args);
            GUI.color = old;

            var message = bundleItem.BundleMessage();
            if (message.severity != MessageType.None)
            {
                var size = args.rowRect.height;
                var right = args.rowRect.xMax;
                var messageRect = new Rect(right - size, args.rowRect.yMin, size, size);
                GUI.Label(messageRect, new GUIContent(message.icon, message.message));
            }
        }

        protected override void RenameEnded(RenameEndedArgs args)
        {
            base.RenameEnded(args);
            if (args.newName.Length > 0 && args.newName != args.originalName)
            {
                args.newName = args.newName.ToLower();
                args.acceptedRename = true;

                var renamedItem = FindItem(args.itemID, rootItem) as BundleTreeItem;
                args.acceptedRename = Model.HandleBundleRename(renamedItem, args.newName);
                ReloadAndSelect(renamedItem.bundle.nameHashCode, false);
            }
            else
            {
                args.acceptedRename = false;
            }
        }

        protected override TreeViewItem BuildRoot()
        {
            Model.Refresh();
            var root = Model.CreateBundleTreeView();
            return root;
        }

        protected override void SelectionChanged(IList<int> selectedIds)
        {
            var selectedBundles = new List<BundleInfo>();
            if (selectedIds != null)
                foreach (var id in selectedIds)
                {
                    var item = FindItem(id, rootItem) as BundleTreeItem;
                    if (item != null && item.bundle != null)
                    {
                        item.bundle.RefreshAssetList();
                        selectedBundles.Add(item.bundle);
                    }
                }

            m_Controller.UpdateSelectedBundles(selectedBundles);
        }

        public override void OnGUI(Rect rect)
        {
            base.OnGUI(rect);
            if (Event.current.type == EventType.MouseDown && Event.current.button == 0 &&
                rect.Contains(Event.current.mousePosition))
                SetSelection(new int[0], TreeViewSelectionOptions.FireSelectionChanged);
        }


        protected override void ContextClicked()
        {
            if (m_ContextOnItem)
            {
                m_ContextOnItem = false;
                return;
            }

            var selectedNodes = new List<BundleTreeItem>();
            var menu = new GenericMenu();

            if (!Model.DataSource.IsReadOnly())
            {
                menu.AddItem(new GUIContent("Add new bundle"), false, CreateNewBundle, selectedNodes);
                menu.AddItem(new GUIContent("Add new folder"), false, CreateFolder, selectedNodes);
            }

            menu.AddItem(new GUIContent("Reload all data"), false, ForceReloadData, selectedNodes);
            menu.ShowAsContext();
        }

        protected override void ContextClickedItem(int id)
        {
            if (Model.DataSource.IsReadOnly()) return;

            m_ContextOnItem = true;
            var selectedNodes = new List<BundleTreeItem>();
            foreach (var nodeID in GetSelection()) selectedNodes.Add(FindItem(nodeID, rootItem) as BundleTreeItem);

            var menu = new GenericMenu();

            if (selectedNodes.Count == 1)
            {
                if (selectedNodes[0].bundle as BundleFolderConcreteInfo != null)
                {
                    menu.AddItem(new GUIContent("Add Child/New Bundle"), false, CreateNewBundle, selectedNodes);
                    menu.AddItem(new GUIContent("Add Child/New Folder"), false, CreateFolder, selectedNodes);
                    menu.AddItem(new GUIContent("Add Sibling/New Bundle"), false, CreateNewSiblingBundle,
                        selectedNodes);
                    menu.AddItem(new GUIContent("Add Sibling/New Folder"), false, CreateNewSiblingFolder,
                        selectedNodes);
                }
                else if (selectedNodes[0].bundle as BundleVariantFolderInfo != null)
                {
                    menu.AddItem(new GUIContent("Add Child/New Variant"), false, CreateNewVariant, selectedNodes);
                    menu.AddItem(new GUIContent("Add Sibling/New Bundle"), false, CreateNewSiblingBundle,
                        selectedNodes);
                    menu.AddItem(new GUIContent("Add Sibling/New Folder"), false, CreateNewSiblingFolder,
                        selectedNodes);
                }
                else
                {
                    var variant = selectedNodes[0].bundle as BundleVariantDataInfo;
                    if (variant == null)
                    {
                        menu.AddItem(new GUIContent("Add Sibling/New Bundle"), false, CreateNewSiblingBundle,
                            selectedNodes);
                        menu.AddItem(new GUIContent("Add Sibling/New Folder"), false, CreateNewSiblingFolder,
                            selectedNodes);
                        menu.AddItem(new GUIContent("Convert to variant"), false, ConvertToVariant, selectedNodes);
                    }
                    else
                    {
                        menu.AddItem(new GUIContent("Add Sibling/New Variant"), false, CreateNewSiblingVariant,
                            selectedNodes);
                    }
                }

                if (selectedNodes[0].bundle.IsMessageSet(MessageSystem.MessageFlag.AssetsDuplicatedInMultBundles))
                    menu.AddItem(new GUIContent("Move duplicates to new bundle"), false, DedupeAllBundles,
                        selectedNodes);
                menu.AddItem(new GUIContent("Rename"), false, RenameBundle, selectedNodes);
                menu.AddItem(new GUIContent("Delete " + selectedNodes[0].displayName), false, DeleteBundles,
                    selectedNodes);
            }
            else if (selectedNodes.Count > 1)
            {
                menu.AddItem(new GUIContent("Move duplicates shared by selected"), false, DedupeOverlappedBundles,
                    selectedNodes);
                menu.AddItem(new GUIContent("Move duplicates existing in any selected"), false, DedupeAllBundles,
                    selectedNodes);
                menu.AddItem(new GUIContent("Delete " + selectedNodes.Count + " selected bundles"), false,
                    DeleteBundles, selectedNodes);
            }

            menu.ShowAsContext();
        }

        private void ForceReloadData(object context)
        {
            Model.ForceReloadData(this);
        }

        private void CreateNewSiblingFolder(object context)
        {
            var selectedNodes = context as List<BundleTreeItem>;
            if (selectedNodes != null && selectedNodes.Count > 0)
            {
                BundleFolderConcreteInfo folder = null;
                folder = selectedNodes[0].bundle.parent as BundleFolderConcreteInfo;
                CreateFolderUnderParent(folder);
            }
            else
            {
                Debug.LogError("could not add 'sibling' with no bundles selected");
            }
        }

        private void CreateFolder(object context)
        {
            BundleFolderConcreteInfo folder = null;
            var selectedNodes = context as List<BundleTreeItem>;
            if (selectedNodes != null && selectedNodes.Count > 0)
                folder = selectedNodes[0].bundle as BundleFolderConcreteInfo;
            CreateFolderUnderParent(folder);
        }

        private void CreateFolderUnderParent(BundleFolderConcreteInfo folder)
        {
            var newBundle = Model.CreateEmptyBundleFolder(folder);
            ReloadAndSelect(newBundle.nameHashCode, true);
        }

        private void RenameBundle(object context)
        {
            var selectedNodes = context as List<BundleTreeItem>;
            if (selectedNodes != null && selectedNodes.Count > 0)
                BeginRename(FindItem(selectedNodes[0].bundle.nameHashCode, rootItem));
        }

        private void CreateNewSiblingBundle(object context)
        {
            var selectedNodes = context as List<BundleTreeItem>;
            if (selectedNodes != null && selectedNodes.Count > 0)
            {
                BundleFolderConcreteInfo folder = null;
                folder = selectedNodes[0].bundle.parent as BundleFolderConcreteInfo;
                CreateBundleUnderParent(folder);
            }
            else
            {
                Debug.LogError("could not add 'sibling' with no bundles selected");
            }
        }

        private void CreateNewBundle(object context)
        {
            BundleFolderConcreteInfo folder = null;
            var selectedNodes = context as List<BundleTreeItem>;
            if (selectedNodes != null && selectedNodes.Count > 0)
                folder = selectedNodes[0].bundle as BundleFolderConcreteInfo;
            CreateBundleUnderParent(folder);
        }

        private void CreateBundleUnderParent(BundleFolderInfo folder)
        {
            var newBundle = Model.CreateEmptyBundle(folder);
            ReloadAndSelect(newBundle.nameHashCode, true);
        }


        private void CreateNewSiblingVariant(object context)
        {
            var selectedNodes = context as List<BundleTreeItem>;
            if (selectedNodes != null && selectedNodes.Count > 0)
            {
                BundleVariantFolderInfo folder = null;
                folder = selectedNodes[0].bundle.parent as BundleVariantFolderInfo;
                CreateVariantUnderParent(folder);
            }
            else
            {
                Debug.LogError("could not add 'sibling' with no bundles selected");
            }
        }

        private void CreateNewVariant(object context)
        {
            BundleVariantFolderInfo folder = null;
            var selectedNodes = context as List<BundleTreeItem>;
            if (selectedNodes != null && selectedNodes.Count == 1)
            {
                folder = selectedNodes[0].bundle as BundleVariantFolderInfo;
                CreateVariantUnderParent(folder);
            }
        }

        private void CreateVariantUnderParent(BundleVariantFolderInfo folder)
        {
            if (folder != null)
            {
                var newBundle = Model.CreateEmptyVariant(folder);
                ReloadAndSelect(newBundle.nameHashCode, true);
            }
        }

        private void ConvertToVariant(object context)
        {
            var selectedNodes = context as List<BundleTreeItem>;
            if (selectedNodes.Count == 1)
            {
                var bundle = selectedNodes[0].bundle as BundleDataInfo;
                var newBundle = Model.HandleConvertToVariant(bundle);
                var hash = 0;
                if (newBundle != null)
                    hash = newBundle.nameHashCode;
                ReloadAndSelect(hash, true);
            }
        }

        private void DedupeOverlappedBundles(object context)
        {
            DedupeBundles(context, true);
        }

        private void DedupeAllBundles(object context)
        {
            DedupeBundles(context, false);
        }

        private void DedupeBundles(object context, bool onlyOverlappedAssets)
        {
            var selectedNodes = context as List<BundleTreeItem>;
            var newBundle = Model.HandleDedupeBundles(selectedNodes.Select(item => item.bundle), onlyOverlappedAssets);
            if (newBundle != null)
            {
                var selection = new List<int>();
                selection.Add(newBundle.nameHashCode);
                ReloadAndSelect(selection);
            }
            else
            {
                if (onlyOverlappedAssets)
                    Debug.LogWarning("There were no duplicated assets that existed across all selected bundles.");
                else
                    Debug.LogWarning("No duplicate assets found after refreshing bundle contents.");
            }
        }

        private void DeleteBundles(object b)
        {
            var selectedNodes = b as List<BundleTreeItem>;
            Model.HandleBundleDelete(selectedNodes.Select(item => item.bundle));
            ReloadAndSelect(new List<int>());
        }

        protected override void KeyEvent()
        {
            if (Event.current.keyCode == KeyCode.Delete && GetSelection().Count > 0)
            {
                var selectedNodes = new List<BundleTreeItem>();
                foreach (var nodeID in GetSelection()) selectedNodes.Add(FindItem(nodeID, rootItem) as BundleTreeItem);
                DeleteBundles(selectedNodes);
            }
        }

        protected override DragAndDropVisualMode HandleDragAndDrop(DragAndDropArgs args)
        {
            var visualMode = DragAndDropVisualMode.None;
            var data = new DragAndDropData(args);

            if (Model.DataSource.IsReadOnly()) return DragAndDropVisualMode.Rejected;

            if ((data.hasScene && data.hasNonScene) ||
                data.hasVariantChild)
                return DragAndDropVisualMode.Rejected;

            switch (args.dragAndDropPosition)
            {
                case DragAndDropPosition.UponItem:
                    visualMode = HandleDragDropUpon(data);
                    break;
                case DragAndDropPosition.BetweenItems:
                    visualMode = HandleDragDropBetween(data);
                    break;
                case DragAndDropPosition.OutsideItems:
                    if (data.draggedNodes != null)
                    {
                        visualMode = DragAndDropVisualMode.Copy;
                        if (data.args.performDrop)
                        {
                            Model.HandleBundleReparent(data.draggedNodes, null);
                            Reload();
                        }
                    }
                    else if (data.paths != null)
                    {
                        visualMode = DragAndDropVisualMode.Copy;
                        if (data.args.performDrop) DragPathsToNewSpace(data.paths, null);
                    }

                    break;
            }

            return visualMode;
        }

        private DragAndDropVisualMode HandleDragDropUpon(DragAndDropData data)
        {
            var visualMode = DragAndDropVisualMode.Copy; //Move;
            var targetDataBundle = data.targetNode.bundle as BundleDataInfo;
            if (targetDataBundle != null)
            {
                if (targetDataBundle.isSceneBundle)
                {
                    if (data.hasNonScene)
                        return DragAndDropVisualMode.Rejected;
                }
                else
                {
                    if (data.hasBundleFolder) return DragAndDropVisualMode.Rejected;

                    if (data.hasScene && !targetDataBundle.IsEmpty()) return DragAndDropVisualMode.Rejected;
                }


                if (data.args.performDrop)
                {
                    if (data.draggedNodes != null)
                    {
                        Model.HandleBundleMerge(data.draggedNodes, targetDataBundle);
                        ReloadAndSelect(targetDataBundle.nameHashCode, false);
                    }
                    else if (data.paths != null)
                    {
                        Model.MoveAssetToBundle(data.paths, targetDataBundle.m_Name.bundleName,
                            targetDataBundle.m_Name.variant);
                        Model.ExecuteAssetMove();
                        ReloadAndSelect(targetDataBundle.nameHashCode, false);
                    }
                }
            }
            else
            {
                var folder = data.targetNode.bundle as BundleFolderInfo;
                if (folder != null)
                {
                    if (data.args.performDrop)
                    {
                        if (data.draggedNodes != null)
                        {
                            Model.HandleBundleReparent(data.draggedNodes, folder);
                            Reload();
                        }
                        else if (data.paths != null)
                        {
                            DragPathsToNewSpace(data.paths, folder);
                        }
                    }
                }
                else
                {
                    visualMode = DragAndDropVisualMode.Rejected; //must be a variantfolder
                }
            }

            return visualMode;
        }

        private DragAndDropVisualMode HandleDragDropBetween(DragAndDropData data)
        {
            var visualMode = DragAndDropVisualMode.Copy; //Move;

            var parent = data.args.parentItem as BundleTreeItem;

            if (parent != null)
            {
                var variantFolder = parent.bundle as BundleVariantFolderInfo;
                if (variantFolder != null)
                    return DragAndDropVisualMode.Rejected;

                if (data.args.performDrop)
                {
                    var folder = parent.bundle as BundleFolderConcreteInfo;
                    if (folder != null)
                    {
                        if (data.draggedNodes != null)
                        {
                            Model.HandleBundleReparent(data.draggedNodes, folder);
                            Reload();
                        }
                        else if (data.paths != null)
                        {
                            DragPathsToNewSpace(data.paths, folder);
                        }
                    }
                }
            }

            return visualMode;
        }

        private void DragPathsAsOneBundle()
        {
            var newBundle = Model.CreateEmptyBundle(dragToNewSpaceRoot);
            Model.MoveAssetToBundle(dragToNewSpacePaths, newBundle.m_Name.bundleName, newBundle.m_Name.variant);
            Model.ExecuteAssetMove();
            ReloadAndSelect(newBundle.nameHashCode, true);
        }

        private void DragPathsAsManyBundles()
        {
            var hashCodes = new List<int>();
            foreach (var assetPath in dragToNewSpacePaths)
            {
                var newBundle = Model.CreateEmptyBundle(dragToNewSpaceRoot,
                    Path.GetFileNameWithoutExtension(assetPath).ToLower());
                Model.MoveAssetToBundle(assetPath, newBundle.m_Name.bundleName, newBundle.m_Name.variant);
                hashCodes.Add(newBundle.nameHashCode);
            }

            Model.ExecuteAssetMove();
            ReloadAndSelect(hashCodes);
        }

        private void DragPathsToNewSpace(string[] paths, BundleFolderInfo root)
        {
            dragToNewSpacePaths = paths;
            dragToNewSpaceRoot = root;
            if (paths.Length > 1)
            {
                var menu = new GenericMenu();
                menu.AddItem(new GUIContent("Create 1 Bundle"), false, DragPathsAsOneBundle);
                var message = "Create ";
                message += paths.Length;
                message += " Bundles";
                menu.AddItem(new GUIContent(message), false, DragPathsAsManyBundles);
                menu.ShowAsContext();
            }
            else
            {
                DragPathsAsManyBundles();
            }
        }

        protected override void SetupDragAndDrop(SetupDragAndDropArgs args)
        {
            if (args.draggedItemIDs == null)
                return;

            DragAndDrop.PrepareStartDrag();

            var selectedBundles = new List<BundleInfo>();
            foreach (var id in args.draggedItemIDs)
            {
                var item = FindItem(id, rootItem) as BundleTreeItem;
                selectedBundles.Add(item.bundle);
            }

            DragAndDrop.paths = null;
            DragAndDrop.objectReferences = m_EmptyObjectList.ToArray();
            DragAndDrop.SetGenericData("AssetBundleModel.BundleInfo", selectedBundles);
            DragAndDrop.visualMode = DragAndDropVisualMode.Copy; //Move;
            DragAndDrop.StartDrag("AssetBundleTree");
        }

        protected override bool CanStartDrag(CanStartDragArgs args)
        {
            return true;
        }

        internal void Refresh()
        {
            var selection = GetSelection();
            Reload();
            SelectionChanged(selection);
        }

        private void ReloadAndSelect(int hashCode, bool rename)
        {
            var selection = new List<int>();
            selection.Add(hashCode);
            ReloadAndSelect(selection);
            if (rename) BeginRename(FindItem(hashCode, rootItem), 0.25f);
        }

        private void ReloadAndSelect(IList<int> hashCodes)
        {
            Reload();
            SetSelection(hashCodes, TreeViewSelectionOptions.RevealAndFrame);
            SelectionChanged(hashCodes);
        }

        private class DragAndDropData
        {
            internal readonly DragAndDropArgs args;
            internal readonly List<BundleInfo> draggedNodes;
            internal readonly bool hasBundleFolder;
            internal readonly bool hasNonScene;
            internal readonly bool hasScene;
            internal readonly bool hasVariantChild;
            internal readonly string[] paths;
            internal readonly BundleTreeItem targetNode;

            internal DragAndDropData(DragAndDropArgs a)
            {
                args = a;
                draggedNodes = DragAndDrop.GetGenericData("AssetBundleModel.BundleInfo") as List<BundleInfo>;
                targetNode = args.parentItem as BundleTreeItem;
                paths = DragAndDrop.paths;

                if (draggedNodes != null)
                    foreach (var bundle in draggedNodes)
                        if (bundle as BundleFolderInfo != null)
                        {
                            hasBundleFolder = true;
                        }
                        else
                        {
                            var dataBundle = bundle as BundleDataInfo;
                            if (dataBundle != null)
                            {
                                if (dataBundle.isSceneBundle)
                                    hasScene = true;
                                else
                                    hasNonScene = true;

                                if (dataBundle as BundleVariantDataInfo != null)
                                    hasVariantChild = true;
                            }
                        }
                else if (DragAndDrop.paths != null)
                    foreach (var assetPath in DragAndDrop.paths)
                        if (AssetDatabase.GetMainAssetTypeAtPath(assetPath) == typeof(SceneAsset))
                            hasScene = true;
                        else
                            hasNonScene = true;
            }
        }
    }
}