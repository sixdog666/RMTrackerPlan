using AnyCAD.Foundation;
using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace RMTrackerPlan.Model.Data
{
    public partial class LineFeature : Feature
    {
        [ObservableProperty]
        private GPnt _endPoint;  // 线段终点

        public LineFeature(GPnt start, GPnt end, double tolerance, string id)
            : base(start, new GDir(), tolerance, id)
        {
            Type = FeatureType.Line;
            EndPoint = end;
        }
    }
}
