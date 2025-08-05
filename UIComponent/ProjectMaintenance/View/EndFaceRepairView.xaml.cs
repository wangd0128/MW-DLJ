using MwFramework.Device;
using MwFramework.Device.Motion;
using MXSDC2023.BLL;
using MXSDC2023.BLL.DeviceOperator;
using MXSDC2023.Common;
using MXSDC2023.Models.Parameter;
using MXSDC2023.Models.Parameter.System;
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

namespace MXSDC2023.UIComponent.ProjectMaintenance.View
{
    /// <summary>
    /// EndFaceRepairView.xaml 的交互逻辑
    /// </summary>
    public partial class EndFaceRepairView : UserControl
    {
        private SDCParameter _sdcParameter;

        private EndFaceDressingParameterItem _endFaceDressingParam;

        /// <summary>
        /// 业务逻辑集合
        /// </summary>
        private SDCManager _sdcManager;

        private double _z1z2Speed = 0.1;

        public IAxis XAxis = null;

        public IAxis Y1Axis = null;

        public IAxis Y2Axis = null;

        public IAxis Z1Axis = null;

        public IAxis Z2Axis = null;

        public EndFaceRepairView()
        {
            InitializeComponent();

            _sdcManager = SDCManager.Instance;
            _sdcParameter = SDCManager.Instance.ParamterManager.Parameter;
            XAxis = _sdcManager.DeviceManager.GetAxisByName(AxisName.Axis_X);
            Y1Axis = _sdcManager.DeviceManager.GetAxisByName(AxisName.Axis_Y_1);
            Y2Axis = _sdcManager.DeviceManager.GetAxisByName(AxisName.Axis_Y_2);
            Z1Axis = _sdcManager.DeviceManager.GetAxisByName(AxisName.Axis_Z_1);
            Z2Axis = _sdcManager.DeviceManager.GetAxisByName(AxisName.Axis_Z_2);

            this.Loaded += EndFaceRepairView_Loaded;
        }

        private void EndFaceRepairView_Loaded(object sender, RoutedEventArgs e)
        {
            EndFaceDressingParameterItemList endFaceDressingParamList = _sdcParameter.EndFaceDressingParameter.Item;
            EndFaceDressingParameterItem selectedParam = endFaceDressingParamList.Items.FirstOrDefault(s => s.ID == endFaceDressingParamList.BladeModeSelectedID);
            _endFaceDressingParam = _sdcParameter.EndFaceDressingParameter.Item.Items.FirstOrDefault(s => s.ID == selectedParam.ID);

        }

        private void SafeJogMove(IAxis axis, double vel, Dir dir, bool onOff)
        {
            if (onOff)
            {
                axis.Param.JogVelocity = vel;
                axis.Param.JogAccDec = vel * 10.0;
            }
            axis.SafeJog(dir, onOff);
        }

        #region X轴
        private void X_JogPT(object sender, TouchEventArgs e)
        {
            this.X_JogP(sender, null);
        }

        private void X_JogP(object sender, RoutedEventArgs e)
        {
            if (XAxis is null)
                return;
            try
            {
                this.SafeJogMove(this.XAxis, _endFaceDressingParam.XAxisSlowSpeed, Dir.Positive, true);
            }
            catch (Exception ex)
            {
                LogService.LogInfoException(ex, true);
            }
        }

        private void X_JogPOffT(object sender, TouchEventArgs e)
        {
            this.X_JogPOff(sender, null);
        }

        private void X_JogPOff(object sender, MouseEventArgs e)// MouseButtonEventArgs e)
        {
            if (XAxis is null)
                return;
            try
            {
                this.SafeJogMove(this.XAxis, _endFaceDressingParam.XAxisSlowSpeed, Dir.Positive, false);
            }
            catch (Exception ex)
            {
                if (e != null && e.RoutedEvent.Name != "PreviewMouseUp")
                {
                    LogService.LogInfoException(ex, true);
                }
            }
        }

      
       
        private void X_JogNT(object sender, TouchEventArgs e)
        {
            this.X_JogN(sender, null);
        }

        private void X_JogN(object sender, RoutedEventArgs e)
        {

            if (XAxis is null)
                return;
            try
            {
                this.SafeJogMove(this.XAxis, _endFaceDressingParam.XAxisSlowSpeed, Dir.Negative, true);
            }
            catch (Exception ex)
            {
                LogService.LogInfoException(ex, true);
            }
        }

        private void X_JogNOffT(object sender, TouchEventArgs e)
        {
            this.X_JogNOff(sender, null);
        }

        private void X_JogNOff(object sender, MouseEventArgs e)
        {
            if (XAxis is null)
                return;
            try
            {

                this.SafeJogMove(this.XAxis, _endFaceDressingParam.XAxisSlowSpeed, Dir.Negative, false);


            }
            catch (Exception ex)
            {
                if (e != null && e.RoutedEvent.Name != "PreviewMouseUp")
                {
                    LogService.LogInfoException(ex, true);
                }
            }
        }


        #endregion

        #region Y1轴
        private void Y1_JogPT(object sender, TouchEventArgs e)
        {
            this.Y1_JogP(sender, null);
        }

        private void Y1_JogP(object sender, RoutedEventArgs e)
        {
            if (Y1Axis is null)
                return;
            try
            {
                this.SafeJogMove(this.Y1Axis, _endFaceDressingParam.Y1Y2SlowSpeed, Dir.Positive, true);
            }
            catch (Exception ex)
            {
                LogService.LogInfoException(ex, true);
            }
        }


        private void Y1_JogPOffT(object sender, TouchEventArgs e)
        {
            this.Y1_JogPOff(sender, null);
        }

        private void Y1_JogPOff(object sender, MouseEventArgs e)// MouseButtonEventArgs e)
        {
            if (Y1Axis is null)
                return;
            try
            {
                this.SafeJogMove(this.Y1Axis, _endFaceDressingParam.Y1Y2SlowSpeed, Dir.Positive, false);
            }
            catch (Exception ex)
            {
                if (e != null && e.RoutedEvent.Name != "PreviewMouseUp")
                {
                    LogService.LogInfoException(ex, true);
                }
            }
        }

        private void Y1_JogNT(object sender, TouchEventArgs e)
        {
            this.Y1_JogN(sender, null);
        }

        private void Y1_JogN(object sender, RoutedEventArgs e)
        {

            if (Y1Axis is null)
                return;
            try
            {
                this.SafeJogMove(this.Y1Axis, _endFaceDressingParam.Y1Y2SlowSpeed, Dir.Negative, true);
            }
            catch (Exception ex)
            {
                LogService.LogInfoException(ex, true);
            }
        }

        private void Y1_JogNOffT(object sender, TouchEventArgs e)
        {
            this.Y1_JogNOff(sender, null);
        }

        private void Y1_JogNOff(object sender, MouseEventArgs e)
        {
            if (Y1Axis is null)
                return;
            try
            {

                this.SafeJogMove(this.Y1Axis, _endFaceDressingParam.Y1Y2SlowSpeed, Dir.Negative, false);


            }
            catch (Exception ex)
            {
                if (e != null && e.RoutedEvent.Name != "PreviewMouseUp")
                {
                    LogService.LogInfoException(ex, true);
                }
            }
        }


        #endregion

        #region Y2轴
        private void Y2_JogPT(object sender, TouchEventArgs e)
        {
            this.Y2_JogP(sender, null);
        }

        private void Y2_JogP(object sender, RoutedEventArgs e)
        {
            if (Y2Axis is null)
                return;
            try
            {
                this.SafeJogMove(this.Y2Axis, _endFaceDressingParam.Y1Y2SlowSpeed, Dir.Positive, true);
            }
            catch (Exception ex)
            {
                LogService.LogInfoException(ex, true);
            }
        }


        private void Y2_JogPOffT(object sender, TouchEventArgs e)
        {
            this.Y2_JogPOff(sender, null);
        }

        private void Y2_JogPOff(object sender, MouseEventArgs e)// MouseButtonEventArgs e)
        {
            if (Y2Axis is null)
                return;
            try
            {
                this.SafeJogMove(this.Y2Axis, _endFaceDressingParam.Y1Y2SlowSpeed, Dir.Positive, false);
            }
            catch (Exception ex)
            {
                if (e != null && e.RoutedEvent.Name != "PreviewMouseUp")
                {
                    LogService.LogInfoException(ex, true);
                }
            }
        }

        private void Y2_JogNT(object sender, TouchEventArgs e)
        {
            this.Y2_JogN(sender, null);
        }

        private void Y2_JogN(object sender, RoutedEventArgs e)
        {

            if (Y2Axis is null)
                return;
            try
            {
                this.SafeJogMove(this.Y2Axis, _endFaceDressingParam.Y1Y2SlowSpeed, Dir.Negative, true);
            }
            catch (Exception ex)
            {
                LogService.LogInfoException(ex, true);
            }
        }

        private void Y2_JogNOffT(object sender, TouchEventArgs e)
        {
            this.Y2_JogNOff(sender, null);
        }

        private void Y2_JogNOff(object sender, MouseEventArgs e)
        {
            if (Y2Axis is null)
                return;
            try
            {

                this.SafeJogMove(this.Y2Axis, _endFaceDressingParam.Y1Y2SlowSpeed, Dir.Negative, false);


            }
            catch (Exception ex)
            {
                if (e != null && e.RoutedEvent.Name != "PreviewMouseUp")
                {
                    LogService.LogInfoException(ex, true);
                }
            }
        }


        #endregion

        #region Z1轴
        private void Z1_JogPT(object sender, TouchEventArgs e)
        {
            this.Z1_JogP(sender, null);
        }

        private void Z1_JogP(object sender, RoutedEventArgs e)
        {
            if (Z1Axis is null)
                return;
            try
            {
                this.SafeJogMove(this.Z1Axis, _z1z2Speed, Dir.Positive, true);
            }
            catch (Exception ex)
            {
                LogService.LogInfoException(ex, true);
            }
        }


        private void Z1_JogPOffT(object sender, TouchEventArgs e)
        {
            this.Z1_JogPOff(sender, null);
        }

        private void Z1_JogPOff(object sender, MouseEventArgs e)// MouseButtonEventArgs e)
        {
            if (Z1Axis is null)
                return;
            try
            {
                this.SafeJogMove(this.Z1Axis, _z1z2Speed, Dir.Positive, false);
            }
            catch (Exception ex)
            {
                if (e != null && e.RoutedEvent.Name != "PreviewMouseUp")
                {
                    LogService.LogInfoException(ex, true);
                }
            }
        }

        private void Z1_JogNT(object sender, TouchEventArgs e)
        {
            this.Z1_JogN(sender, null);
        }

        private void Z1_JogN(object sender, RoutedEventArgs e)
        {

            if (Z1Axis is null)
                return;
            try
            {
                this.SafeJogMove(this.Z1Axis, _z1z2Speed, Dir.Negative, true);
            }
            catch (Exception ex)
            {
                LogService.LogInfoException(ex, true);
            }
        }

        private void Z1_JogNOffT(object sender, TouchEventArgs e)
        {
            this.Z1_JogNOff(sender, null);
        }

        private void Z1_JogNOff(object sender, MouseEventArgs e)
        {
            if (Z1Axis is null)
                return;
            try
            {

                this.SafeJogMove(this.Z1Axis, _z1z2Speed, Dir.Negative, false);


            }
            catch (Exception ex)
            {
                if (e != null && e.RoutedEvent.Name != "PreviewMouseUp")
                {
                    LogService.LogInfoException(ex, true);
                }
            }
        }


        #endregion

        #region Z2轴
        private void Z2_JogPT(object sender, TouchEventArgs e)
        {
            this.Z2_JogP(sender, null);
        }

        private void Z2_JogP(object sender, RoutedEventArgs e)
        {
            if (Z2Axis is null)
                return;
            try
            {
                this.SafeJogMove(this.Z2Axis, _z1z2Speed, Dir.Positive, true);
            }
            catch (Exception ex)
            {
                LogService.LogInfoException(ex, true);
            }
        }


        private void Z2_JogPOffT(object sender, TouchEventArgs e)
        {
            this.Z2_JogPOff(sender, null);
        }

        private void Z2_JogPOff(object sender, MouseEventArgs e)// MouseButtonEventArgs e)
        {
            if (Z2Axis is null)
                return;
            try
            {
                this.SafeJogMove(this.Z2Axis, _z1z2Speed, Dir.Positive, false);
            }
            catch (Exception ex)
            {
                if (e != null && e.RoutedEvent.Name != "PreviewMouseUp")
                {
                    LogService.LogInfoException(ex, true);
                }
            }
        }

        private void Z2_JogNT(object sender, TouchEventArgs e)
        {
            this.Z2_JogN(sender, null);
        }

        private void Z2_JogN(object sender, RoutedEventArgs e)
        {

            if (Z2Axis is null)
                return;
            try
            {
                this.SafeJogMove(this.Z2Axis, _z1z2Speed, Dir.Negative, true);
            }
            catch (Exception ex)
            {
                LogService.LogInfoException(ex, true);
            }
        }

        private void Z2_JogNOffT(object sender, TouchEventArgs e)
        {
            this.Z2_JogNOff(sender, null);
        }

        private void Z2_JogNOff(object sender, MouseEventArgs e)
        {
            if (Z2Axis is null)
                return;
            try
            {

                this.SafeJogMove(this.Z2Axis, _z1z2Speed, Dir.Negative, false);


            }
            catch (Exception ex)
            {
                if (e != null && e.RoutedEvent.Name != "PreviewMouseUp")
                {
                    LogService.LogInfoException(ex, true);
                }
            }
        }


        #endregion

    }
}
