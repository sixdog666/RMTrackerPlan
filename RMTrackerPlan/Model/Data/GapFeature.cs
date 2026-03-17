using AnyCAD.Foundation;
using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RMTrackerPlan.Model.Data
{
    public partial class GapFeature : Feature
    {
        [ObservableProperty]
        private double _gapWidth;  // 间隙宽度

        public GapFeature(GPnt position, GDir normal, double gapWidth, double tolerance, string id)
            : base(position, normal, tolerance, id)
        {
            Type = FeatureType.Gap;
            GapWidth = gapWidth;
        }
    }
}
