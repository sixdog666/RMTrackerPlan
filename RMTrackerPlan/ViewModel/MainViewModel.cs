
using AnyCAD.Foundation;
using AnyCAD.WPF;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

using Newtonsoft.Json;
using RMTrackerPlan.Helper;
using RMTrackerPlan.Manager;
using RMTrackerPlan.Model.Data;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

using System.Windows.Forms;

namespace RMTrackerPlan.ViewModel
{
    public partial class MainViewModel : ObservableObject
    {
        private readonly AnyCADHelper _anyCADHelper;
        public IAsyncRelayCommand OpenModelCommand { get; }

        //public ObservableCollection<TreeViewModel> RootNodes { get; } = new();
        public ObservableCollection<TreeNode> ModelTreeRoots { get;} = new ObservableCollection<TreeNode>();
        private Document _document = new Document();
        private TreeNode entityGroup;


        public MainViewModel(AnyCADHelper helper, RenderControl renderControl)
        {

            SyncService.RenderControl = renderControl;
           
            _anyCADHelper = helper;
            // 在构造函数或 Window_Loaded 中订阅

            BuildTreeView();

            // 命令初始化
            OpenModelCommand = new AsyncRelayCommand(OpenModelAsync);

            renderControl.SetSelectCallback((PickedResult result) =>
            {
                var pickedItem = result.GetItem();

                if (pickedItem != null)
                {
                    var node = pickedItem.GetNode();
                    if (node is not null) {
                        var uuid = node.GetUuid();

                        // 2. 调用 ViewModel 中的方法同步 UI
                        SyncSelectionFrom3D(uuid);

                    }

                }
                else
                {
                    // 如果点到了空白处，清空选中

                    ClearSelection();
                }

            });

          
        }

        // 加载 CAD 模型后自动构建完整树结构
        public void BuildTreeView()
        {
            var root = new TreeNode("PGAlignAndMeasure55 - 工件 1", TreeNodeType.Root);

            // 1. 实体对象大类
             entityGroup = new TreeNode("实体对象", TreeNodeType.EntityGroup,root);
            //var cadNode = new ModuleNode(fileName, TreeNodeType.CadModel) { SceneNode = sceneNodes.FirstOrDefault() };
            //entityGroup.Children.Add(cadNode);
            root.Children.Add(entityGroup);

            // 2. 特征数据大类（后续导入测点时填充）
            var featureGroup = new TreeNode("特征数据", TreeNodeType.FeatureGroup, root);
            // 示例：动态添加
            featureGroup.Children.Add(new TreeNode("平面 1特征", TreeNodeType.FaceFeature,featureGroup));
            featureGroup.Children.Add(new TreeNode("圆柱 8特征", TreeNodeType.CircleFeature,featureGroup));
            root.Children.Add(featureGroup);

            // 3. 坐标系数据大类
            var coordGroup = new TreeNode("坐标系数据", TreeNodeType.CoordinateGroup, root);
            coordGroup.Children.Add(new TreeNode("世界坐标系", TreeNodeType.CoordinateSystem, coordGroup));
            root.Children.Add(coordGroup);

            // 4. 设备数据大类
            var deviceGroup = new TreeNode("设备数据", TreeNodeType.DeviceGroup, root);
            deviceGroup.Children.Add(new TreeNode("ATS800", TreeNodeType.Ats800Device,deviceGroup));
            root.Children.Add(deviceGroup);

            // 5. 站位数据大类
            var stationGroup = new TreeNode("站位数据", TreeNodeType.StationGroup, root);
            stationGroup.Children.Add(new TreeNode("站位点 1", TreeNodeType.StationPoint, stationGroup));
            root.Children.Add(stationGroup);

            ModelTreeRoots.Clear();
            ModelTreeRoots.Add(root);
        }
        public void Initialize()
        {
            // 将 Document 关联到渲染控件
          //  SyncService.RenderControl.Context.SetDocument(_document);
        }
        public void RegisterMouseMove3D(RenderControl renderControl)
        {
            renderControl.MouseMove += (s, e) =>
            {
                //var pos = e.GetPosition(renderControl);

                //// 使用 AnyCAD 的射线拾取
                //var ray = renderControl.ScreenPointToRay(pos.X, pos.Y);
                //if (ray == null)
                //{
                //    MouseWorldPosition = "世界坐标: 未拾取";
                //    return;
                //}

                //// 求交（与整个场景）
                //var picker = new ScenePicker(renderControl.Scene);
                //picker.Pick(ray, out var result);

                //if (result != null && result.HasHit())
                //{
                //    var hitPoint = result.GetHitPoint();
                //    MouseWorldPosition = $"世界坐标: X:{hitPoint.X:F3} Y:{hitPoint.Y:F3} Z:{hitPoint.Z:F3}";
                //}
                //else
                //{
                //    MouseWorldPosition = "世界坐标: 未拾取";
                //}
            };
        }


        // 统一添加节点的方法
        public void AddNode(SceneNode sceneNode, string name, TreeNode? parent = null)
        {
            var newVM = new CADModel(sceneNode, name, parent);

            // 1. 加入字典映射
            SyncService.Register(newVM);
           // var entry = ModelTreeRoots.FirstOrDefault(m => m.Type == TreeNodeType.Root ). Children.FirstOrDefault(i => i.Type == TreeNodeType.EntityGroup);
            if (entityGroup == null) return;
            // 2. 加入 UI 树
            if (parent == null)
                entityGroup.Children.Add(newVM);
            else
                parent.Children.Add(newVM);

            // 3. 加入 3D 场景
            SyncService.RenderControl.ShowSceneNode(sceneNode);
            SyncService.RenderControl.RequestDraw();
        }
        // 属性：当前文件路径（可选，用于显示在标题栏或状态栏）
        [ObservableProperty]
        private string? _currentFilePath;

        // 统一删除节点的方法
        [RelayCommand]
        public void DeleteNode(CADModel vm)
        {
            // 1. 从字典移除
            SyncService.Unregister(vm.SceneNode.GetUuid());
         
            // 2. 从 UI 树移除
            if (vm.Parent == null)
                entityGroup.Children.Remove(vm);
            else
                vm.Parent.Children.Remove(vm);

            // 3. 从 3D 场景移除
            SyncService.RenderControl.Scene.RemoveNode(vm.SceneNode);

            // 4. 递归处理子节点映射清理（如果是复杂树结构需要此操作）
            ClearChildrenFromMap(vm);

            SyncService.RenderControl.RequestDraw();
        }

        private void ClearChildrenFromMap(CADModel parent)
        {
            foreach (var child in parent.Children)
            { var cad = child as CADModel;
                if (cad != null) {
                    SyncService.Unregister(cad.SceneNode.GetUuid());
                    ClearChildrenFromMap(cad);
                }
               
            }
        }
        // 当 3D 视图点击后调用此方法
        public void SyncSelectionFrom3D(uint uuid)
        {
         var  targetVm= SyncService.GetViewModel(uuid);
            if (targetVm is not null)
            {
                // 关键：这里直接设为 true 会触发 NodeViewModel 里的 OnIsSelectedChanged
                // 我们需要确保逻辑不会陷入死循环（看方案三的防抖提示）
                targetVm.IsSelected = true;

                // 可选：让 TreeView 自动滚动到该项（需要 View 层的支持）
            }
        }

        public void ClearSelection()
        {
            foreach (var vm in SyncService.GetAllViewModels())
                vm.IsSelected = false;
        }
        /// <summary>
        /// 加载模型
        /// </summary>
        /// <returns></returns>

        private async Task OpenModelAsync()
        {
            _anyCADHelper.SetSelectionFilter(EnumShapeFilter.RootNode);
            var dialog = new OpenFileDialog
            {
                Title = "打开数模文件",
                Filter = "STEP 文件 (*.stp;*.step)|*.stp;*.step|" +
                         "IGES 文件 (*.igs;*.iges)|*.igs;*.iges|" +
                         "STL 文件 (*.stl)|*.stl|" +
                         "所有支持格式 (*.*)|*.*",
                Multiselect = false
            };

            if (dialog.ShowDialog() != DialogResult.OK)
                return;

            string filePath = dialog.FileName;
            var loaded = _anyCADHelper.LoadModel(filePath) ?? Enumerable.Empty<SceneNode>();
            foreach (var sceneNode in loaded) {
                AddNode(sceneNode, System.IO.Path.GetFileName(filePath),entityGroup);
            }
            

         
        }

        //partial void OnSelectedTreeNodeChanged(TreeNode? value)
        //{
        //    if (value?.IsSelected != null)
        //    {
        //        _anyCADHelper.HighlightNode(value.SceneNode, true);   // 高亮
        //        _anyCADHelper.FitToNode(value.SceneNode);             // 聚焦
        //    }
        //}


    }
}
