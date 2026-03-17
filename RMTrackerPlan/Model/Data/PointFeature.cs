using AnyCAD.Foundation;
using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RMTrackerPlan.Model.Data
{
    public partial class PointFeature : Feature
    {
        [ObservableProperty]
        private double _measurementAngleLimit = 60.0;  // 测量角度限制（ATS800 推荐 <60°）

        [ObservableProperty]
        private double _measurementDistanceLimit = 40.0;  // 距离限制（0.8~40m）

        public PointFeature(GPnt position, GDir normal, double tolerance, string id)
            : base(position, normal, tolerance, id)
        {
            Type = FeatureType.Point;
        }
    }
}
