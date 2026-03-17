using AnyCAD.Forms;
using AnyCAD.Foundation;
using AnyCAD.WPF;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Fluent;
using RMTrackerPlan.Helper;
using RMTrackerPlan.Manager;
using RMTrackerPlan.ViewModel;


namespace RMTrackerPlan
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : RibbonWindow                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                        
    {
        private MainViewModel? _vm;

 
        public MainWindow()
        {
            AnyCAD.Foundation.GlobalInstance.Initialize();
            InitializeComponent();
            // 在 RenderControl 就绪后再创建 ViewModel（因为需要传入 RenderControl）
            mRenderCtrl.ViewerReady += () =>
            {
                var helper = new AnyCADHelper(mRenderCtrl);
                var vm = new MainViewModel(helper, mRenderCtrl);
                _vm = vm;
                DataContext = _vm;
        
            };
         

        }
     
    }
}