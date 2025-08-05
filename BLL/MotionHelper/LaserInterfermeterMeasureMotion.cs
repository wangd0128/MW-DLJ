using MaxwellFramework.Core.Interfaces;
using MwFramework.Device.Motion;
using MwFramework.Device;
using MwFramework.ManagerService;
using MXSDC2023.BLL.DeviceOperator;
using MXSDC2023.Models.Parameter.ManufacturerMaintenance;
using Stylet;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using MXSDC2023.Common;
using System.Runtime.InteropServices;
using MXSDC2023.BLL.Process.Events;

namespace MXSDC2023.BLL.MotionHelper
{
    /// <summary>
    /// 激光干涉仪测量动作
    /// </summary>
    public class LaserInterfermeterMeasureMotion : DelegateBase
    {
        #region Fields

        /// <summary>
        /// 输入参数
        /// </summary>
        private AxisTestItem _inputData = null;

        private IEventAggregator _eventAggregator = null;
        private DeviceManager _deviceManager = null;
        #endregion

        #region Porpertys

        #endregion

        #region Initialize Function

        /// <summary>
        /// 构造函数
        /// </summary>
        public LaserInterfermeterMeasureMotion()
        {
            _eventAggregator = IoC.Get<IEventAggregator>();
            _deviceManager = SDCManager.Instance.DeviceManager;
        }
        #endregion

        #region Public Function

        /// <summary>
        /// 执行前检查
        /// </summary>
        /// <param name="state">状态参数</param>
        /// <returns>
        /// true : 通过
        /// <br/>
        /// false: 不通过
        /// </returns>
        public override bool Check(object state)
        {
            _eventAggregator.Publish(new MotionStatusEvent(true, false));
            _inputData = (state as LaserInterferometerMeasureMotionState).SelectedAxisTestItem;

            if (_inputData == null)
            {
                return false;
            }

            if (_inputData.StartPosition > _inputData.EndPosition || (_inputData.StartPosition + _inputData.StartOffset) > (_inputData.EndPosition + _inputData.EndOffset))
            {
                LogService.LogShowString("开始位置大于结束位置。");
                return false;
            }

            var axis = _deviceManager.GetAxisByName(_inputData.EAxisNames);
            if (!axis.State.Servo)
            {
                LogService.LogShowString(_inputData.EAxisNames + "轴未上使能");
                return false;
            }

            if (!axis.State.AlreadyHome)
            {
                LogService.LogShowString(_inputData.EAxisNames + "轴未回零");
                return false;
            }

            return true;
        }

        /// <summary>
        /// 执行动作
        /// </summary>
        /// <param name="state">参数</param>
        public override void Do(object state)
        {
            int times = _inputData.Times;
            int count = (int)(Math.Abs(_inputData.EndPosition - _inputData.StartPosition) / _inputData.Interval);
            IAxis axis = _deviceManager.GetAxisByName(_inputData.EAxisNames);
            while (times > 0)
            {
                //移动到起始偏移位置
                _deviceManager.AxisMotion.SafeAbsoluteMove(axis, _inputData.StartPosition + _inputData.StartOffset, true);

                //延时
                Thread.Sleep((int)_inputData.Delay);

                CheckCancel();

                //移动到起始位
                _deviceManager.AxisMotion.SafeAbsoluteMove(axis, _inputData.StartPosition, true);

                CheckCancel();

                //延时
                Thread.Sleep((int)_inputData.Delay);

                for (int i = 0; i < count; i++)
                {
                    CheckCancel();

                    //移动到测量位
                    _deviceManager.AxisMotion.SafeAbsoluteMove(axis, _inputData.StartPosition + _inputData.Interval * (i + 1), true);

                    //延时
                    Thread.Sleep((int)_inputData.Delay);
                }

                //移动到结束偏移位置
                _deviceManager.AxisMotion.SafeAbsoluteMove(axis, _inputData.EndPosition + _inputData.EndOffset, true);

                //延时
                Thread.Sleep((int)_inputData.Delay);

                //移动到结束位
                _deviceManager.AxisMotion.SafeAbsoluteMove(axis, _inputData.EndPosition, true);

                //延时
                Thread.Sleep((int)_inputData.Delay);

                for (int i = 0; i < count; i++)
                {
                    CheckCancel();

                    //移动到测量位
                    _deviceManager.AxisMotion.SafeAbsoluteMove(axis, _inputData.EndPosition + (-1) * _inputData.Interval * (i + 1), true);

                    //延时
                    Thread.Sleep((int)_inputData.Delay);
                }

                times--;
            }

            LogService.LogShowString("测量完成");
        }

        /// <summary>
        /// 执行完成
        /// </summary>
        public override void Finish()
        {
            _eventAggregator.Publish(new MotionStatusEvent(false, true));
        }
        #endregion

        #region Private Function

        #endregion

        #region Destruct Function

        #endregion
    }

    /// <summary>
    /// 干涉仪流程参数
    /// </summary>
    public class LaserInterferometerMeasureMotionState
    {
        /// <summary>
        /// 选中轴参数
        /// </summary>
        public AxisTestItem SelectedAxisTestItem { get; set; }
    }
}
