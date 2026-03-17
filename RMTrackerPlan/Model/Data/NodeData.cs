using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RMTrackerPlan.Model.Data
{
    public class NodeData
    {
        public string Name { get; set; } = string.Empty;
        public uint Uuid { get; set; }
        public bool IsVisible { get; set; }
        public float[] Color { get; set; } // [R, G, B, A]
        public double[] TransformMatrix { get; set; } // 16个元素的矩阵数组

        // 几何文件路径：例如 "Geom/uuid.brep"
        public string GeometryPath { get; set; }

        // 子节点
        public List<NodeData> Children { get; set; } = new List<NodeData>();
    }
}
