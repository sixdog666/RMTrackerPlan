using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RMTrackerPlan.Model.Device
{
    public partial class MeasurementDevice : ObservableObject
    {
        [ObservableProperty]
        private string _name = "ATS800";  // 设备名称

        [ObservableProperty]
        private double _precision = 0.021;  // 精度 (±21μm + 8.5μm/m)

        [ObservableProperty]
        private double _rangeMin = 0.8;     // 最小范围 (m)

        [ObservableProperty]
        private double _rangeMax = 40.0;    // 最大范围 (m)

        // 站位点列表（1:n 关系）
        public ObservableCollection<StationPoint> Stations { get; } = new();

        public MeasurementDevice()
        {
            // 默认初始化
        }
    }
}
