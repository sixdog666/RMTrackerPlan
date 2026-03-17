using AnyCAD.Foundation;  // 假设使用 AnyCAD 的 GPnt / GDir 等类型
using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace RMTrackerPlan.Model
{
    public abstract partial class Feature : ObservableObject
    {
        [ObservableProperty]
        private GPnt _position;  // 位置坐标 (X, Y, Z)

        [ObservableProperty]
        private GDir _normal;    // 法向向量（用于面/点方向限制）

        [ObservableProperty]
        private double _tolerance;  // 公差值

        [ObservableProperty]
        private string _id;      // 唯一ID（从CSV/DMO导入）

        [ObservableProperty]
        private FeatureType _type;  // 枚举类型（见下面）

        protected Feature(GPnt position, GDir normal, double tolerance, string id)
        {
            Position = position;
            Normal = normal;
            Tolerance = tolerance;
            Id = id;
            Type = FeatureType.Unknown;  // 子类覆盖
        }
    }

    public enum FeatureType
    {
        Unknown,
        Point,
        Face,
        Line,
        Circle,
        Gap
    }
}
