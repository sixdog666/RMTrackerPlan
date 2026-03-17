using CommunityToolkit.Mvvm.ComponentModel;
using RMTrackerPlan.Helper;
using RMTrackerPlan.Manager;
using RMTrackerPlan.Model;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;



namespace RMTrackerPlan.ViewModel
{


 

    public enum TreeNodeType
    {
        //Entity,//实体对象
        //FeatureData,//特征数据
        //CoordinateSystem,//坐标系数据
        //Device,//设备数据
        //StationData//站位规划
        // 大类（分组）
        Root,
        EntityGroup,       // 实体对象（CAD模型、物体）
        FeatureGroup,      // 特征数据
        CoordinateGroup,   // 坐标系数据
        DeviceGroup,       // 设备数据
        StationGroup,      // 站位数据

        // 小类（具体对象）
        CadModel,
        PointFeature,
        FaceFeature,
        LineFeature,
        CircleFeature,
        GapFeature,
        CoordinateSystem,
        Ats800Device,
        StationPoint

    }

    public partial class TreeNode : ObservableObject
    {
        [ObservableProperty]
        private bool _isSelected;

        [ObservableProperty]
        private bool _isExpanded;

        [ObservableProperty]
        private bool _isVisible;

        private bool _isInternalSync = false;

        [ObservableProperty]
        private string _name;

        [ObservableProperty]
        private TreeNodeType _type;

        public TreeNode? Parent { get; set; }
        public ObservableCollection<TreeNode> Children { get; } = new();

        // 业务数据（根据类型存放不同对象）
        public object? Tag { get; set; }               // 存放 Feature / StationPoint / Device 等具体实例
        public  TreeNode(string name, TreeNodeType type, TreeNode? parent =null)
        {
            IsVisible = true;
            _type = type;
            Name = name;
            Type = type;
            Icon = GetDefaultIcon(type);
            Parent = parent;
        }
        private string GetDefaultIcon(TreeNodeType type)
        {
            return type switch
            {
                TreeNodeType.EntityGroup => "📦",
                TreeNodeType.FeatureGroup => "📍",
                TreeNodeType.CoordinateGroup => "📐",
                TreeNodeType.DeviceGroup => "⚙️",
                TreeNodeType.StationGroup => "🎯",
                TreeNodeType.CadModel => "📐",
                TreeNodeType.PointFeature => "•",
                TreeNodeType.FaceFeature => "⬜",
                TreeNodeType.CircleFeature => "⚪",
                TreeNodeType.StationPoint => "📍",
                _ => "📄"
            };
        }


        public string Icon { get; set; } = "📁";

        partial void OnIsSelectedChanged(bool value)
        {

            // 调用全局同步方法（见下文）
            SyncService.NotifySelectionFromUI(this, value,_type );
            if (value != null)
            {
                // 核心：递归展开所有父节点
                ExpandToNode(this);


            }
        }

        

        /// <summary>
        /// 递归展开到指定节点的所有父节点
        /// </summary>
        private static void ExpandToNode(TreeNode node)
        {
            var current = node.Parent;
            while (current != null)
            {
                // 如果父节点未展开，则展开它
                if (!current.IsExpanded)
                {
                    current.IsExpanded = true;
                }
                current = current.Parent;
            }
        }

    }
}
