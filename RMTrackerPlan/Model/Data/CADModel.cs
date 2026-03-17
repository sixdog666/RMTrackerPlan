using AnyCAD.Foundation;
using CommunityToolkit.Mvvm.ComponentModel;
using RMTrackerPlan.Manager;
using RMTrackerPlan.ViewModel;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Windows.Media;
using System.Xml.Linq;
namespace RMTrackerPlan.Model.Data
{
    public partial class CADModel : TreeNode
    {
        // 对应的 AnyCAD 节点
        public SceneNode SceneNode { get; init; }

        // 指向父节点的引用（方便删除操作）
        public CADModel(SceneNode node, string name, TreeNode? parent = null):base(name,TreeNodeType.CadModel,parent)
        {
            SceneNode = node;
        }
    }
}
