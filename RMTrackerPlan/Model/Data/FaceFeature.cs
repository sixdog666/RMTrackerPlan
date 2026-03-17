using AnyCAD.Foundation;
using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RMTrackerPlan.Model.Data
{
    public partial class FaceFeature : Feature
    {
        [ObservableProperty]
        private double _area;  // 面面积（用于可达性判断）

        public FaceFeature(GPnt position, GDir normal, double tolerance, string id, double area)
            : base(position, normal, tolerance, id)
        {
            Type = FeatureType.Face;
            Area = area;
        }
    }
}
