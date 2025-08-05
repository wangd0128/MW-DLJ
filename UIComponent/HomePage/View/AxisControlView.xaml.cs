using MaxWellData;
using MwFramework.Device;
using MwFramework.Device.Motion;
using MXSDC2023.BLL;
using MXSDC2023.BLL.DeviceOperator;
using MXSDC2023.BLL.ManualOperation;
using MXSDC2023.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace MXSDC2023.UIComponent.HomePage.View
{
    /// <summary>
    /// AxisControlView.xaml 的交互逻辑
    /// </summary>
    public partial class AxisControlView : UserControl
    {
        private IAxis _axisCassette;
        public AxisControlView()
        {
            InitializeComponent();

            this.Loaded += AxisControlView_Loaded;
        }

        private void AxisControlView_Loaded(object sender, RoutedEventArgs e)
        {
            _axisCassette = SDCManager.Instance.DeviceManager.GetAxisByName(AxisName.Axis_Cassette);
        }

        private void JogMDown(object sender, RoutedEventArgs e)
        {
            if (this._axisCassette == null)
                return;
            if (!ManualOperationManager.Instance.Check(true))
            {
                return;
            }
            double vel = OrmonDataManager.SDC_AXIS_MotionPAR.SDC_AXIS_MotionPAR_Struct_Block.ListOfAxisMotionPara[_axisCassette.AxisIndex].Vel_0;
            if(vel == 0)
            {
                LogService.LogShowString("未设置轴速度");
                return;
            }
            _axisCassette.Param.JogVelocity = vel;
            _axisCassette.Param.JogAccDec = vel * 10.0;
            _axisCassette.JogStart(Dir.Negative);
        }

        private void JogMUp(object sender, RoutedEventArgs e)
        {
            if (this._axisCassette == null)
                return;
            if (!ManualOperationManager.Instance.Check(true))
            {
                return;
            }
            double vel = OrmonDataManager.SDC_AXIS_MotionPAR.SDC_AXIS_MotionPAR_Struct_Block.ListOfAxisMotionPara[_axisCassette.AxisIndex].Vel_0;
            if (vel == 0)
            {
                LogService.LogShowString("未设置轴速度");
                return;
            }
            _axisCassette.Param.JogVelocity = vel;
            _axisCassette.Param.JogAccDec = vel * 10.0;
            _axisCassette.JogStart(Dir.Negative,false);
        }

        private void JogPDown(object sender, RoutedEventArgs e)
        {
            if (this._axisCassette == null)
                return;

            if (!ManualOperationManager.Instance.Check(true))
            {
                return;
            }
            double vel = OrmonDataManager.SDC_AXIS_MotionPAR.SDC_AXIS_MotionPAR_Struct_Block.ListOfAxisMotionPara[_axisCassette.AxisIndex].Vel_0;
            if (vel == 0)
            {
                LogService.LogShowString("未设置轴速度");
                return;
            }
            _axisCassette.Param.JogVelocity = vel;
            _axisCassette.Param.JogAccDec = vel * 10.0;
            _axisCassette.JogStart(Dir.Positive);
        }

        private void JogPUp(object sender, RoutedEventArgs e)
        {
            if (this._axisCassette == null)
                return;
            if (!ManualOperationManager.Instance.Check(true))
            {
                return;
            }
            double vel = OrmonDataManager.SDC_AXIS_MotionPAR.SDC_AXIS_MotionPAR_Struct_Block.ListOfAxisMotionPara[_axisCassette.AxisIndex].Vel_0;
            if (vel == 0)
            {
                LogService.LogShowString("未设置轴速度");
                return;
            }
            _axisCassette.Param.JogVelocity = vel;
            _axisCassette.Param.JogAccDec = vel * 10.0;
            _axisCassette.JogStart(Dir.Positive,false);
        }

    }
}
