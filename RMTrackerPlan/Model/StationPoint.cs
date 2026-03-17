using AnyCAD.Foundation;
using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RMTrackerPlan.Model
{
    public partial class StationPoint : ObservableObject
    {
        [ObservableProperty]
        private GPnt _position;  // 站位坐标

        [ObservableProperty]
        private GTrsf _coordinateSystem;  // 坐标系变换（6DOF姿态）

        [ObservableProperty]
        private double _reachableRate = 0.0;  // 可达率 (%)

        [ObservableProperty]
        private List<Feature> _coveredFeatures = new();  // 覆盖的特征数据 (n:m 关联)

        public StationPoint(GPnt position, GTrsf coordSys)
        {
            Position = position;
            CoordinateSystem = coordSys;
        }
    }
}
