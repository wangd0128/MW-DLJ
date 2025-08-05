using Maxwell.SemiFramework.Models.FullAutoMotion.Interfaces;
using MaxwellFramework.Core.Interfaces;
using MwFramework.Device;
using MwFramework.ManagerService;
using MXSDC2023.BLL.DeviceOperator;
using MXSDC2023.BLL.ParameterOperator;
using MXSDC2023.BLL.Process.Cutting;
using MXSDC2023.Common;
using MXSDC2023.Models.EnumType;
using MXSDC2023.Models.Parameter;
using MXSDC2023.Models.ProcessData;
using System;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;

namespace MXSDC2023.BLL.BladeOperator
{
    /// <summary>
    /// 基准线校准
    /// </summary>
    public class BladeCalibMotion : DelegateBase
    {
        #region fields

        /// <summary>
        /// 相机在切痕中心的坐标
        /// </summary>
        private Point _cameraPoint;

        /// <summary>
        /// 流程是否正常切割
        /// </summary>
        private bool _isCutFinished;

        /// <summary>
        /// 硬件
        /// </summary>
        private DeviceManager _deviceManager = null;

        /// <summary>
        /// 刀片管理
        /// </summary>
        private BladeManager _bladeManager = null;

        /// <summary>
        /// 状态
        /// </summary>
        private AlignMaintanceState _stateData = null;

        /// <summary>
        /// 切割辅助类型
        /// </summary>
        private CutHelper _cutHelper = null;

        /// <summary>
        /// 参数
        /// </summary>
        private SDCParameter _parameter = null;

        /// <summary>
        /// 获取参数
        /// </summary>
        private IGetProcessPara _processPara = null;

        /// <summary>
        /// Z1基准线校准任务
        /// </summary>
        private Task _z1BladeCalibTask;

        /// <summary>
        /// Z2基准线校准任务
        /// </summary>
        private Task _z2BladeCalibTask;
        #endregion

        #region propertys

        #endregion

        #region initialize function

        /// <summary>
        /// 构造函数
        /// </summary>
        public BladeCalibMotion()
        {
            _deviceManager = DeviceManager.Instance;
            _bladeManager = BladeManager.Instance;
            _cutHelper = IoC.Get<CutHelper>();
            _parameter = ParameterManager.Instance.Parameter;
        }
        #endregion

        #region public function

        /// <summary>
        /// 执行内容
        /// </summary>
        /// <param name="state">参数</param>
        public override void Do(object state)
        {
            try
            {
                SDCManager.Instance.SetUserRight(ProcessState.Running);

                //判断测高状态是否正确完成
                if (_stateData.MainAxisType == MainAxis.Z1)
                {
                    if (SDCManager.Instance.ParamterManager.Parameter.ProcessOperationStatus.RuntimeSettingItem.IsZ1SetUpVoltageError)
                    {
                        LogService.LogShowString("Z1测高时电压波动过大，请重新进行测高动作！");
                        return;
                    }

                    if (SDCManager.Instance.ParamterManager.Parameter.ProcessOperationStatus.RuntimeSettingItem.IsZ1SetUpBladeDiameterError)
                    {
                        LogService.LogShowString("Z1直径允许误差值超出上限，请重新进行测高动作！");
                        return;
                    }
                }
                else
                {
                    if (SDCManager.Instance.ParamterManager.Parameter.ProcessOperationStatus.RuntimeSettingItem.IsZ2SetUpVoltageError)
                    {
                        LogService.LogShowString("Z2测高时电压波动过大，请重新进行测高动作！");
                        return;
                    }

                    if (SDCManager.Instance.ParamterManager.Parameter.ProcessOperationStatus.RuntimeSettingItem.IsZ2SetUpBladeDiameterError)
                    {
                        LogService.LogShowString("Z2直径允许误差值超出上限，请重新进行测高动作！");
                        return;
                    }
                }

                LogService.LogDebugInfo("IsBladeBaselineCalibing = true");
                //增加刀具进行基准线校准动作的标识
                _bladeManager.IsBladeBaselineCalibing = true;

                _deviceManager.PLCControler.SetSpindleSpeed(_stateData.SpindleRevZ1, _stateData.SpindleRevZ2);
                _deviceManager.SetRunSpeed();
                var cutLineCmdData = GetCutCmd();
                if (cutLineCmdData is null)
                {
                    return;
                }

                _cutHelper.ClearPLCCutData(-1, false, null);
                _deviceManager.PLCControler.ResetCutDone();
                CheckCancel();
                cutLineCmdData.IsBaseLineCalib = true;
                _cutHelper.SendCutCmd(0, cutLineCmdData, 1, (int)_stateData.CutMethod, true);

                //启动切割前若设备此时处于暂停状态且无报警则需复位Pause信号
                if (_deviceManager.PLCControler.IsOnPaused() && !_deviceManager.PLCControler.IsAlarm())
                {
                    _deviceManager.PLCControler.ContinueAuto();
                }

                //切割开始后挂接状态监控 监控切割GoingID变化后发送暂停指令响应
                if(_stateData.MainAxisType == MainAxis.Z1)
                {
                    _deviceManager.PLCControler.Z1CutGoingIdChangedNotify -= PLCControler_Z1CutGoingIdChangedNotify;
                    _deviceManager.PLCControler.Z1CutGoingIdChangedNotify += PLCControler_Z1CutGoingIdChangedNotify;
                }
                else
                {
                    _deviceManager.PLCControler.Z2CutGoingIdChangedNotify -= PLCControler_Z2CutGoingIdChangedNotify;
                    _deviceManager.PLCControler.Z2CutGoingIdChangedNotify += PLCControler_Z2CutGoingIdChangedNotify;
                }

                _deviceManager.PLCControler.SetCutStart();
                _deviceManager.PLCControler.AirFlowPass(true, false);

                //增加延时防止PLC CutDone信号未复位导致信号误判
                Thread.Sleep(500);

                //判断暂停任务是否执行完成
                if (_stateData.MainAxisType == MainAxis.Z1)
                {
                    if (_z1BladeCalibTask != null && !_z1BladeCalibTask.IsCompleted)
                    {
                        _z1BladeCalibTask.Wait();
                    }
                }
                else
                {
                    if (_z2BladeCalibTask != null && !_z2BladeCalibTask.IsCompleted)
                    {
                        _z2BladeCalibTask.Wait();
                    }
                }

                int num = 6000;
                while (true)
                {
                    //当前基准线切割判断流程仅判断CutDone或者FinishedID其中一个满足条件即可 移动切割道前需增加辅助判断当前有无报警
                    //FinishedID满足条件
                    if (_deviceManager.PLCControler.IsCutDone() || (IsCurrentLineFinished(1, _stateData.MainAxisType) && _deviceManager.PLCControler.IsAlarm()))
                    {
                        _isCutFinished = true;
                        break;
                    }

                    num--;
                    if (num <= 0)
                    {
                        LogService.LogShowString("等待池中切割完成超时!");
                        break;
                    }

                    Thread.Sleep(100);
                }

                //基准线结束后执行数据清除动作
                _cutHelper.ClearPLCCutData(-1, false, null);

                CheckCancel();
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (_stateData.MainAxisType == MainAxis.Z1)
                {
                    _deviceManager.PLCControler.Z1CutGoingIdChangedNotify -= PLCControler_Z1CutGoingIdChangedNotify;
                }
                else
                {
                    _deviceManager.PLCControler.Z2CutGoingIdChangedNotify -= PLCControler_Z2CutGoingIdChangedNotify;
                }

                _deviceManager.PLCControler.AirFlowPass(false, false);

                _bladeManager.IsBladeBaselineCalibing = false;

                SDCManager.Instance.SetUserRight(ProcessState.Stop);

                LogService.LogDebugInfo("IsBladeBaselineCalibing = false");
            }
        }

        /// <summary>
        /// 获取基准线切割的执行结果
        /// </summary>
        /// <returns>基准线切割的执行结果</returns>
        public BladeCalibMotionOutput GetOutput()
        {
            return new BladeCalibMotionOutput() { IsCutFinish = _isCutFinished, CameraPoint = _cameraPoint };
        }

        #endregion

        #region private function

        /// <summary>
        /// 当前切割位置是否完成
        /// </summary>
        /// <param name="id">切割ID</param>
        /// <param name="mainAxis">主轴类型</param>
        /// <returns>完成/未完成</returns>
        private bool IsCurrentLineFinished(int id, MainAxis mainAxis)
        {
            return id == _deviceManager.PLCControler.GetCutFinishedId(mainAxis);
        }

        /// <summary>
        /// 获取参数
        /// </summary>
        /// <returns>参数</returns>
        private IGetProcessPara GetProcessPara()
        {
            if (_processPara == null)
            {
                _processPara = IoC.Get<IGetProcessPara>();
            }

            return _processPara;
        }

        /// <summary>
        /// 获取产品中心
        /// </summary>
        /// <param name="angle">theta角度</param>
        /// <returns>产品中心</returns>
        private Point GetWaferCenter_Real(double angle)
        {
            GetProcessPara().GetWaferCircleData(angle, out Point waferCenter, out double radius);
            return waferCenter;
        }

        /// <summary>
        /// 信号标志初始化
        /// </summary>
        private void InitSignal()
        {
          _isCutFinished = false;
        }

        /// <summary>
        /// 获取切割道命令
        /// </summary>
        /// <returns>当前切割指令</returns>
        private CutLineCmdItem GetCutCmd()
        {
            double z1 = 0, z2 = 0, x, y1 = 0, y1Cut = 0, y2Cut = 0, angle = 0;
            double cutStart, cutEnd;
            if (_stateData.IsAdhesiveFilm)
            {
                double z1Lenght = 2, z2Length = 2;
                if (_parameter.SDCSizeChangeParameter.CurrentFrame.WaferSize == EWaferSize.Inch_12)
                {
                    if (_stateData.MainAxisType == MainAxis.Z1)
                    {
                        //切割高度=测高位置-刀高
                        z1 = _parameter.BladeSetupParameter.Z1SetupInformation.High + _parameter.EquipmentParameter.SetupPosParameter.Z1SubCTHeightOffset - _stateData.Z1BladeHeight;
                        z1Lenght = _parameter.ExtendFunctionParameter.AdhesiveFilmItem.CutLength_12inch_Z1;
                        x = _parameter.ExtendFunctionParameter.AdhesiveFilmItem.PosX_12inch_Z1;
                        y1 = _parameter.ExtendFunctionParameter.AdhesiveFilmItem.PosY_12inch_Z1;
                        y1Cut = y1 + _parameter.OffsetParameter.BladeToCameraOffsetY1;
                    }
                    else
                    {
                        //切割高度=测高位置-刀高
                        z2 = _parameter.BladeSetupParameter.Z2SetupInformation.High + _parameter.EquipmentParameter.SetupPosParameter.Z2SubCTHeightOffset - _stateData.Z2BladeHeight;
                        z2Length = _parameter.ExtendFunctionParameter.AdhesiveFilmItem.CutLength_12inch_Z2;
                        x = _parameter.ExtendFunctionParameter.AdhesiveFilmItem.PosX_12inch_Z2;
                        y1 = _parameter.ExtendFunctionParameter.AdhesiveFilmItem.PosY_12inch_Z2;
                        var y2 = _parameter.EquipmentParameter.EquipmentInfoItem.DistanceZ1Z2 - y1;
                        y2Cut = y2 + _parameter.OffsetParameter.BladeToCameraOffsetY2;
                    }
                }
                else
                {
                    if (_stateData.MainAxisType == MainAxis.Z1)
                    {
                        z1 = _parameter.BladeSetupParameter.Z1SetupInformation.High + _parameter.EquipmentParameter.SetupPosParameter.Z1SubCTHeightOffset - _stateData.Z1BladeHeight;
                        z1Lenght = _parameter.ExtendFunctionParameter.AdhesiveFilmItem.CutLength_8inch_Z1;
                        x = _parameter.ExtendFunctionParameter.AdhesiveFilmItem.PosX_8inch_Z1;
                        y1 = _parameter.ExtendFunctionParameter.AdhesiveFilmItem.PosY_8inch_Z1;
                        y1Cut = y1 + _parameter.OffsetParameter.BladeToCameraOffsetY1;
                    }
                    else
                    {
                        z2 = _parameter.BladeSetupParameter.Z2SetupInformation.High + _parameter.EquipmentParameter.SetupPosParameter.Z2SubCTHeightOffset - _stateData.Z2BladeHeight;
                        z2Length = _parameter.ExtendFunctionParameter.AdhesiveFilmItem.CutLength_8inch_Z2;
                        x = _parameter.ExtendFunctionParameter.AdhesiveFilmItem.PosX_8inch_Z2;
                        y1 = _parameter.ExtendFunctionParameter.AdhesiveFilmItem.PosY_8inch_Z2;
                        var y2 = _parameter.EquipmentParameter.EquipmentInfoItem.DistanceZ1Z2 - y1;
                        y2Cut = y2 + _parameter.OffsetParameter.BladeToCameraOffsetY2;
                    }
                }

                if (_stateData.MainAxisType == MainAxis.Z1)
                {
                    cutStart = x - z1Lenght / 2;
                    cutEnd = x + z1Lenght / 2;
                }
                else
                {
                    cutStart = x - z2Length / 2;
                    cutEnd = x + z2Length / 2;
                }

                cutStart += _parameter.OffsetParameter.BladeToCameraOffsetX1;
                cutEnd += _parameter.OffsetParameter.BladeToCameraOffsetX1;
            }
            else
            {
                z1 = _parameter.BladeSetupParameter.Z1SetupInformation.High + _parameter.EquipmentParameter.SetupPosParameter.Z1SubCTHeightOffset - _stateData.Z1BladeHeight;
                z2 = _parameter.BladeSetupParameter.Z2SetupInformation.High + _parameter.EquipmentParameter.SetupPosParameter.Z2SubCTHeightOffset - _stateData.Z2BladeHeight;
                x = _deviceManager.AxisMotion.GetAxisCurrentPos(_deviceManager.GetAxisByName(AxisName.Axis_X));
                y1 = _deviceManager.AxisMotion.GetAxisCurrentPos(_deviceManager.GetAxisByName(AxisName.Axis_Y_1));
                y1Cut = y1 + _parameter.OffsetParameter.BladeToCameraOffsetY1;
                y2Cut = _parameter.EquipmentParameter.EquipmentInfoItem.DistanceZ1Z2 - y1 + _parameter.OffsetParameter.BladeToCameraOffsetY2;
                angle = _deviceManager.AxisMotion.GetAxisCurrentPos(_deviceManager.GetAxisByName(AxisName.Axis_Theta));

                //Y轴内缩间隙
                double clearanceStartY = _parameter.UserDefine.Item.ClearanceStartY;

                Point waferCenterReal = GetWaferCenter_Real(angle);
                if (!_cutHelper.GetCutLine(x, y1, waferCenterReal, _stateData.ODiameter / 2.0, clearanceStartY, out cutStart, out cutEnd))
                {
                    LogService.LogShowString("生成切割道失败!");
                    return null;
                }
            }

            //获取当前相机位置
            _cameraPoint = new Point((cutStart + cutEnd) / 2 - _parameter.OffsetParameter.BladeToCameraOffsetX1, y1);
            _cutHelper.CalculateAccDecDistance(_stateData.CutSpeed, _deviceManager.GetAxisByName(AxisName.Axis_X).Param.Accelerate, out double accdistance);
            double moveStart = cutStart - accdistance;
            double moveEnd = cutEnd + accdistance;
            CutLineCmdItem res = new CutLineCmdItem();
            res.Speed = _stateData.CutSpeed;
            res.DefaultSpeed = _stateData.CutSpeed;

            if (_stateData.MainAxisType == MainAxis.Z1)
            {
                res.Z1Info = new CutLineBladeData()
                {
                    Enable = true,
                    Id = 0,
                    IsNeedSend = true,
                    MoveStartX = (float)moveStart,
                    MoveStopX = (float)moveEnd,
                    CuttingStartX = (float)cutStart,
                    CuttingStopX = (float)cutEnd,
                    Y = (float)y1Cut,
                    Z = (float)z1,
                    Angle = (float)angle,
                };
            }
            else
            {
                res.Z2Info = new CutLineBladeData()
                {
                    Enable = true,
                    Id = 0,
                    IsNeedSend = true,
                    MoveStartX = (float)moveStart,
                    MoveStopX = (float)moveEnd,
                    CuttingStartX = (float)cutStart,
                    CuttingStopX = (float)cutEnd,
                    Y = (float)y2Cut,
                    Z = (float)z2,
                    Angle = (float)angle,
                };
            }

            //额外增加对Z轴正负限位判断
            var paramList = IoC.Get<IParameterManager>() as IParamList;
            MotionMoveParameter motionPositionParameter = paramList.GetParameter<MotionMoveParameter>();

            IAxis axisZ = _deviceManager.GetAxisByName(AxisName.Axis_Z_1);
            CutLineBladeData bladeData = res.Z1Info;

            if (_stateData.MainAxisType == MainAxis.Z1)
            {
                axisZ = _deviceManager.GetAxisByName(AxisName.Axis_Z_1);
                bladeData = res.Z1Info;
            }
            else
            {
                axisZ = _deviceManager.GetAxisByName(AxisName.Axis_Z_2);
                bladeData = res.Z2Info;
            }

            var item = axisZ.GetAxisMoveParamItem(motionPositionParameter);

            if (bladeData.Z < item.MinPosition)
            {
                LogService.LogShowString($"切割道Z轴位置{bladeData.Z:f5}越过负极限位置{item.MinPosition:f5}");
                return null;
            }

            if (bladeData.Z > item.MaxPosition)
            {
                LogService.LogShowString($"切割道Z轴位置{bladeData.Z:f5}越过正极限位置{item.MaxPosition:f5}");
                return null;
            }

            return res;
        }

        /// <summary>
        /// 是否满足执行要求
        /// </summary>
        /// <param name="state">基准线切割流程输入参数</param>
        /// <returns>是否执行流程？</returns>
        public override bool Check(object state)
        {
            InitSignal();
            this._stateData = state as AlignMaintanceState;
            if (this._stateData is null)
            {
                LogService.LogShowString("调用前未传入AlignMaintanceState类型参数！");
                return false;
            }

            return true;
        }

        /// <summary>
        /// 监控Z2轴GoingId变化以判断切割开始
        /// </summary>
        /// <param name="obj">切割GoingID</param>
        private void PLCControler_Z2CutGoingIdChangedNotify(short obj)
        {
            //当切割GoingID为1时则判定当前切割道开始切割
            if (obj == 1)
            {
                _z2BladeCalibTask = Task.Run(() =>
                {
                    //基准线切割进行中设置PLC暂停过气帘
                    LogService.LogDebugInfo("基准线切割完成后发送切割暂停进行过气帘动作");

                    _deviceManager.PLCControler.AirFlowPass(true, false);

                    _deviceManager.PLCControler.SetCutPause(true);
                });
            }
        }

        /// <summary>
        /// 监控Z1轴GoingId变化以判断切割开始
        /// </summary>
        /// <param name="obj">切割GoingID</param>
        private void PLCControler_Z1CutGoingIdChangedNotify(short obj)
        {
            //当切割GoingID为1时则判定当前切割道开始切割
            if (obj == 1)
            {
                _z1BladeCalibTask = Task.Run(() =>
                {
                    //基准线切割进行中设置PLC暂停过气帘
                    LogService.LogDebugInfo("基准线切割完成后发送切割暂停进行过气帘动作");

                    _deviceManager.PLCControler.AirFlowPass(true, false);

                    _deviceManager.PLCControler.SetCutPause(true);
                });
            }
        }
        #endregion

        #region destruct function

        #endregion
    }

    /// <summary>
    /// 轴标定参数
    /// </summary>
    public class AlignMaintanceState
    {
        /// <summary>
        /// 是否是胶膜基准线校准
        /// (胶膜/不是胶膜)
        /// </summary>
        public bool IsAdhesiveFilm { get; set; }

        /// <summary>
        /// 轴类型
        /// </summary>
        public MainAxis MainAxisType { get; set; } = MainAxis.Z1;

        /// <summary>
        /// 切割模式
        /// </summary>
        public CutMethod CutMethod { get; set; } = CutMethod.Z1;

        /// <summary>
        /// 主轴1速度
        /// </summary>
        public float SpindleRevZ1 { get; set; } = 20000;

        /// <summary>
        /// 主轴2速度
        /// </summary>
        public float SpindleRevZ2 { get; set; } = 20000;

        /// <summary>
        /// 切割速度
        /// </summary>
        public float CutSpeed { get; set; } = 30;

        /// <summary>
        /// z1刀高
        /// </summary>
        public float Z1BladeHeight { get; set; } = 5;

        /// <summary>
        /// z2刀高
        /// </summary>
        public float Z2BladeHeight { get; set; } = 5;

        /// <summary>
        /// 基准线切割的参考圆直径
        /// </summary>
        public double ODiameter { get; set; } = 200;

    }

    /// <summary>
    /// 基准线流程的输入结果
    /// </summary>
    public class BladeCalibMotionOutput
    {
        /// <summary>
        /// 相机在切痕中心的指标
        /// </summary>
        public Point CameraPoint { get; set; }

        /// <summary>
        /// 是否正常切割结束
        /// </summary>
        public bool IsCutFinish { get; set; }
    }
}
