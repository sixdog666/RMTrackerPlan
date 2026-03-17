using AnyCAD.Foundation;
using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RMTrackerPlan.Model.Data
{
    public partial class CircleFeature : Feature
    {
        [ObservableProperty]
        private double _radius;  // 半径

        public CircleFeature(GPnt center, GDir normal, double radius, double tolerance, string id)
            : base(center, normal, tolerance, id)
        {
            Type = FeatureType.Circle;
            Radius = radius;
        }
    }
}
