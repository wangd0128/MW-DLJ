using MwFramework.Device;
using MwFramework.Device.Motion;
using MXSDC2023.BLL.DeviceOperator;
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

namespace MXSDC2023.UIComponent.ManufacturerMaintenance.View
{
    /// <summary>
    /// ZAxisRepeatedPositionView.xaml 的交互逻辑
    /// </summary>
    public partial class ZAxisRepeatedPositionView : UserControl
    {
        private IAxis _z1Axis = DeviceManager.Instance.GetAxisByName(AxisName.Axis_Z_1);
        private IAxis _z2Axis = DeviceManager.Instance.GetAxisByName(AxisName.Axis_Z_2);

        public ZAxisRepeatedPositionView()
        {
            InitializeComponent();
        }

        #region Z1 Up

        private void Z1_JogN_PreviewMouseDown(object sender, MouseButtonEventArgs e)
        {
            Z_JogN(_z1Axis);
        }

        private void Z1_JogN_PreviewMouseUp(object sender, MouseButtonEventArgs e)
        {
            Z_JogNOff(_z1Axis);
        }

        private void Z1_JogN_LostMouseCapture(object sender, MouseEventArgs e)
        {
            Z_JogNOff(_z1Axis);
        }

        private void Z1_JogN_PreviewTouchDown(object sender, TouchEventArgs e)
        {
            Z_JogN(_z1Axis);
        }

        private void Z1_JogN_PreviewTouchUp(object sender, TouchEventArgs e)
        {
            Z_JogNOff(_z1Axis);
        }

        private void Z1_JogN_LostTouchCapture(object sender, TouchEventArgs e)
        {
            Z_JogNOff(_z1Axis);
        }

        #endregion

        #region Z2 Up

        private void Z2_JogN_PreviewMouseDown(object sender, MouseButtonEventArgs e)
        {
            Z_JogN(_z2Axis);
        }

        private void Z2_JogN_PreviewMouseUp(object sender, MouseButtonEventArgs e)
        {
            Z_JogNOff(_z2Axis);
        }

        private void Z2_JogN_LostMouseCapture(object sender, MouseEventArgs e)
        {
            Z_JogNOff(_z2Axis);
        }

        private void Z2_JogN_PreviewTouchDown(object sender, TouchEventArgs e)
        {
            Z_JogN(_z2Axis);
        }

        private void Z2_JogN_PreviewTouchUp(object sender, TouchEventArgs e)
        {
            Z_JogNOff(_z2Axis);
        }

        private void Z2_JogN_LostTouchCapture(object sender, TouchEventArgs e)
        {
            Z_JogNOff(_z2Axis);
        }

        #endregion

        #region Z1 Down

        private void Z1_JogP_PreviewMouseDown(object sender, MouseButtonEventArgs e)
        {
            Z_JogP(_z1Axis);
        }

        private void Z1_JogP_PreviewMouseUp(object sender, MouseButtonEventArgs e)
        {
            Z_JogPOff(_z1Axis);
        }

        private void Z1_JogP_LostMouseCapture(object sender, MouseEventArgs e)
        {
            Z_JogPOff(_z1Axis);
        }

        private void Z1_JogP_PreviewTouchDown(object sender, TouchEventArgs e)
        {
            Z_JogP(_z1Axis);
        }

        private void Z1_JogP_PreviewTouchUp(object sender, TouchEventArgs e)
        {
            Z_JogPOff(_z1Axis);
        }

        private void Z1_JogP_LostTouchCapture(object sender, TouchEventArgs e)
        {
            Z_JogPOff(_z1Axis);
        }

        #endregion

        #region Z2 Down

        private void Z2_JogP_PreviewMouseDown(object sender, MouseButtonEventArgs e)
        {
            Z_JogP(_z2Axis);
        }

        private void Z2_JogP_PreviewMouseUp(object sender, MouseButtonEventArgs e)
        {
            Z_JogPOff(_z2Axis);
        }

        private void Z2_JogP_LostMouseCapture(object sender, MouseEventArgs e)
        {
            Z_JogPOff(_z2Axis);
        }

        private void Z2_JogP_PreviewTouchDown(object sender, TouchEventArgs e)
        {
            Z_JogP(_z2Axis);
        }

        private void Z2_JogP_PreviewTouchUp(object sender, TouchEventArgs e)
        {
            Z_JogPOff(_z2Axis);
        }

        private void Z2_JogP_LostTouchCapture(object sender, TouchEventArgs e)
        {
            Z_JogPOff(_z2Axis);
        }

        #endregion

        private void JogMove(IAxis axis, Dir direction)
        {
            axis.Param.Velocity = 0.1;
            axis.Param.JogVelocity = 0.1;
            axis.JogStart(direction, true);
        }

        /// <summary>
        /// Z轴向上Jog运动
        /// </summary>
        /// <param name="axis">轴</param>
        private void Z_JogN(IAxis axis)
        {
            if (axis == null)
            {
                return;
            }

            if (!axis.State.Servo)
            {
                LogService.LogShowString("Z轴未上使能");
                return;
            }

            //未回零
            if (!axis.State.AlreadyHome)
            {
                LogService.LogShowString("Z轴未回原点");
                return;
            }

            JogMove(axis, Dir.Negative);
        }

        /// <summary>
        /// Z轴向上停止Jog运动
        /// </summary>
        /// <param name="axis">轴</param>
        private void Z_JogNOff(IAxis axis)
        {
            axis.JogStart(Dir.Negative, false);
        }

        /// <summary>
        /// Z轴向下Jog运动
        /// </summary>
        private void Z_JogP(IAxis axis)
        {
            if (axis == null)
            {
                return;
            }

            if (!axis.State.Servo)
            {
                LogService.LogShowString("Z轴未上使能");
                return;
            }

            //未回零
            if (!axis.State.AlreadyHome)
            {
                LogService.LogShowString("Z轴未回原点");
                return;
            }

            JogMove(axis, Dir.Positive);
        }

        /// <summary>
        /// Z轴停止向下Jog运动
        /// </summary>
        private void Z_JogPOff(IAxis axis)
        {
            axis.JogStart(Dir.Positive, false);
        }

    }
}
