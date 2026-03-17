using AnyCAD.Foundation;
using AnyCAD.WPF;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using RMTrackerPlan.Model.Data;
using RMTrackerPlan.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RMTrackerPlan.Manager
{
    public static class SyncService
    {
        // 核心映射表：AnyCAD Node ID -> WPF ViewModel
        private static readonly Dictionary<uint, CADModel> _nodeMap = new();

        // 引用 RenderControl 用于刷新和选择
        public static  RenderControl RenderControl { get; set; } = new RenderControl();

        public static void Register(CADModel vm)
        {
            if (vm.SceneNode != null)
                _nodeMap[vm.SceneNode.GetUuid()] = vm;
        }

        public static void Unregister(uint nodeId)
        {
            _nodeMap.Remove(nodeId);
        }

        public static CADModel? GetViewModel(uint nodeId)
        {
            _nodeMap.TryGetValue(nodeId, out var vm);
            return vm;
        }
        public static void DeleteNode(uint nodeId)
        {
            if (_nodeMap.TryGetValue(nodeId, out var vm))
            {
                // 从 UI 树中移除
                if (vm.Parent != null)
                    vm.Parent.Children.Remove(vm);
                else
                    RenderControl.Scene.RemoveNode(vm.SceneNode);
                // 从映射表移除
                _nodeMap.Remove(nodeId);
            }
        }

        public static IEnumerable<CADModel> GetAllViewModels()
        {
            return _nodeMap.Values;
        }

        // --- 同步逻辑 1: 从 3D 视图到 UI ---
        public static void HandleSceneSelection(IEnumerable<SceneNode> selectedNodes)
        {
            // 先重置所有选中状态 (简单处理)
            foreach (var vm in _nodeMap.Values) vm.IsSelected = false;

            foreach (var node in selectedNodes)
            {
                if (_nodeMap.TryGetValue(node.GetUuid(), out var vm))
                {
                    vm.IsSelected = true;
                    // 可选：确保父节点展开，让用户看到选中的项
                    ExpandParents(vm);
                }
            }
        }

        // --- 同步逻辑 2: 从 UI 到 3D 视图 ---
        private static bool _isSyncing = false; // 防止死循环
        public static void NotifySelectionFromUI(TreeNode vm, bool isSelected, TreeNodeType moduleType)
        {
            if (_isSyncing || RenderControl == null) return;
            _isSyncing = true;

            if (isSelected) {
                switch (moduleType)
                {
                    case TreeNodeType.CadModel:
                        var node = vm as CADModel;
                        if (node != null && node.SceneNode != null)
                            RenderControl.SelectionManager.Select(node.SceneNode);
                        break;
                }
                
           
          
            }
              
            else
                RenderControl.SelectionManager.Clear();

  

            RenderControl.RequestDraw();
            _isSyncing = false;
        }

        private static void ExpandParents(CADModel vm)
        {
            var p = vm.Parent;
            while (p != null)
            {
                p.IsExpanded = true;
                p = p.Parent;
            }
        }
    }
}
