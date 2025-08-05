using Maxwell.SemiFramework.Data.DirectView;
using MaxwellControl.Language;
using MaxWellData;
using MaxwellFramework.Core.Common;
using MaxwellFramework.Core.Interfaces;
using MwFramework.Device;
using MwFramework.ManagerService;
using MXSDC2023.BLL;
using MXSDC2023.BLL.DeviceOperator;
using MXSDC2023.BLL.ParameterOperator;
using MXSDC2023.Common;
using MXSDC2023.Device.PLC;
using MXSDC2023.Models.EnumType;
using MXSDC2023.Models.Parameter;
using MXSDC2023.Models.Parameter.System;
using Stylet;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;

namespace MXSDC2023.UIComponent.ProjectMaintenance.ViewModel
{
    /// <summary>
    /// 端面修整参数VM
    /// </summary>
    public class EndFaceRepairViewModel : Screen, IPage
    {
        #region Fields

        private SDCParameter _sdcParameter;
        private string _selectID;
        private EndFaceDressingParameterItem _endFaceDressingParam;
        private double _currentNumber = 0;
        private SDCManager _sdcManager;
        private PLCControler _plcControler;
        private IAxis _z1Axis = null;
        private IAxis _z2Axis = null;



        #endregion

        #region Porpertys

        /// <summary>
        /// 页面名
        /// </summary>
        public string Name { get; set; } = "EndFaceRepair";

        /// <summary>
        /// 选择的ID
        /// </summary>
        public string SelectID
        {
            get => _selectID;
            set
            {
                _selectID = value;
                OnPropertyChanged(nameof(SelectID));
            }
        }

        /// <summary>
        /// 参数缓存
        /// </summary>
        public EndFaceDressingParameterItem EndFaceDressingParam
        {
            get => _endFaceDressingParam;
            set
            {
                _endFaceDressingParam = value;
                OnPropertyChanged(nameof(EndFaceDressingParam));
            }
        }

        /// <summary>
        /// 当前数
        /// </summary>
        public double CurrentNumber
        {
            get => _currentNumber;
            set
            {
                _currentNumber = value;
                OnPropertyChanged(nameof(CurrentNumber));
            }
        }

        #endregion

        #region Initialize Function

        /// <summary>
        /// 构造函数
        /// </summary>
        public EndFaceRepairViewModel()
        {
            _sdcManager = SDCManager.Instance;
            _sdcParameter = SDCManager.Instance.ParamterManager.Parameter;
            _plcControler = SDCManager.Instance.DeviceManager.PLCControler;

            _z1Axis = _sdcManager.DeviceManager.GetAxisByName(AxisName.Axis_Z_1);
            _z2Axis = _sdcManager.DeviceManager.GetAxisByName(AxisName.Axis_Z_2);
        }

        #endregion

        #region Public Function

        /// <summary>
        /// 页面导航触发事件
        /// </summary>
        /// <param name="args">参数</param>
        public void BeforePush(params object[] args)
        {
            try
            {
                SelectID = args[0].ToString();
            }
            catch (Exception ex)
            {
                LogService.LogInfoException(ex);
            }
        }

        /// <summary>
        /// 保存修改
        /// </summary>
        /// <param name="sender">UI</param>
        /// <param name="e">参数</param>
        public void SaveData(object sender, RoutedEventArgs e)
        {
            this.WriteData();

            _sdcParameter.EndFaceDressingParameter.Item.Items.FirstOrDefault(s => s.ID == SelectID).UpdatePartParameter(EndFaceDressingParam);
            _sdcParameter.EndFaceDressingParameter.Item.Items.FirstOrDefault(s => s.ID == SelectID).Copy(EndFaceDressingParam);
            _sdcParameter.EndFaceDressingParameter.Write();

            LogService.LogInfoProcess($"DMW,端面修整,OK");

            this.ReadData();
        }

        /// <summary>
        /// 写入参数到PLC
        /// </summary>
        private void WriteData()
        {

            OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.Recipe_162 = (int)_endFaceDressingParam.MainAxis;
            //主轴转速
            OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.Recipe_163 = (float)_endFaceDressingParam.SpindleRev;
            //Y步进
            OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.Recipe_165 = (float)_endFaceDressingParam.Index_Y1Y2;
            //X速度
            OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.Recipe_166 = (float)_endFaceDressingParam.FeedSpeed;
            //X轴行程
            OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.Recipe_167 = (float)_endFaceDressingParam.Xstroke;
            //执行次数
            OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.Recipe_168 = (int)_endFaceDressingParam.Dwell;
            //执行方式
            OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.Recipe_169 = (int)_endFaceDressingParam.DressingType;
            OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.OnDataChanged();
        }

        private void ReadData()
        {
            EndFaceDressingParam.MainAxis = (MainAxis)OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.Recipe_162;
            //主轴转速
            EndFaceDressingParam.SpindleRev = OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.Recipe_163;
            //Y给进速度
            EndFaceDressingParam.FeedSpeed = OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.Recipe_166;
            //Y步进
            EndFaceDressingParam.Index_Y1Y2 = OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.Recipe_165;
            //X轴行程
            EndFaceDressingParam.Xstroke = OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.Recipe_167;
            //执行次数
            EndFaceDressingParam.Dwell = OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.Recipe_168;
            //执行方式
            EndFaceDressingParam.DressingType = (EndFaceDressingType)OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.Recipe_169;
        }

        /// <summary>
        /// combox区分其他界面参数,点击开始后需要直接更新到应用参数，无需保存
        /// </summary>
        private void UpdateSelectItems()
        {
            EndFaceDressingParameterItem endFaceDressingParam = _sdcParameter.EndFaceDressingParameter.Item.Items.FirstOrDefault(s => s.ID == SelectID);

            if (_endFaceDressingParam.BladeMode != endFaceDressingParam.BladeMode || _endFaceDressingParam.MainAxis != endFaceDressingParam.MainAxis 
                || _endFaceDressingParam.DressingType != endFaceDressingParam.DressingType)
            {
                endFaceDressingParam.BladeMode = _endFaceDressingParam.BladeMode;
                endFaceDressingParam.MainAxis = _endFaceDressingParam.MainAxis;
                endFaceDressingParam.DressingType = _endFaceDressingParam.DressingType;

                OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.Recipe_162 = (int)_endFaceDressingParam.MainAxis;
                OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.Recipe_169 = (int)_endFaceDressingParam.DressingType;
                OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.OnDataChanged();

                _sdcParameter.EndFaceDressingParameter.Write();              
            }

            EndFaceDressingParam = _sdcParameter.EndFaceDressingParameter.Item.Items.FirstOrDefault(s => s.ID == SelectID);
        }



        /// <summary>
        /// 开始
        /// </summary>
        /// <param name="sender">UI</param>
        /// <param name="e">参数</param>
        public async void StartCmd(object sender, RoutedEventArgs e)
        {
            // TODO:开始端面修整
            try
            {
                IoC.Get<IEventAggregator>().Publish(new ForbidDirectViewEventArgs(true));
                UpdateSelectItems();               
                await TaskHelper.TaskRunWithoutToken("StartEndFaceDressing",
                    () =>
                    {
                        StartEndFaceDressing();
                    });
            }
            catch (Exception ex)
            {
                IoC.Get<IEventAggregator>().Publish(new ForbidDirectViewEventArgs(false));
                LogService.LogShowString(ex.Message);
            }

        }

        private void StartEndFaceDressing()
        {
            try
            {             

                if (EndFaceDressingParam.FeedSpeed <= 0)
                {
                    LogService.LogShowString("给进速度应大于0");
                    return;
                }
                if (EndFaceDressingParam.Dwell <= 0)
                {
                    LogService.LogShowString("修整次数应大于0");
                    return;
                }
                if (!SDCManager.Instance.DeviceManager.PLCControler.IsStageLockOn())
                {
                    LogService.LogShowString("BASE盘未吸真空");
                    return;
                }
                if (!SDCManager.Instance.DeviceManager.PLCControler.IsCutSafeState(true))
                {
                    LogService.LogShowString("切割安全门打开，请关闭后重试!");
                    return;
                }


                if (!OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_192)
                {
                    OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("TP_193", false);
                    Thread.Sleep(100);
                    OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("TP_192", true);
                    OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.OnDataChanged();
                    Thread.Sleep(300);
                    OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("TP_192", false);
                    OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.OnDataChanged();

                }

                RouterHelper.Jump(RouterHelper.EndFaceStatus, SelectID);

            }
            catch (Exception ex)
            {
                LogService.LogInfoException(ex);
            }
        }

        /// <summary>
        /// 移动位置
        /// </summary>
        /// <param name="sender">UI</param>
        /// <param name="e">参数</param>
        public void MoveCmd(object sender, RoutedEventArgs e)
        {
            // TODO:开始端面修整
            try
            {
                UpdateSelectItems();
                TaskHelper.TaskRunWithoutToken("MoveToReadPos",
                    () =>
                    {
                        MoveToReadPos();
                    });
            }
            catch (Exception ex)
            {
                LogService.LogShowString(ex.Message);
            }

        }

        /// <summary>
        /// 移动到准备位置
        /// </summary>
        public void MoveToReadPos()
        {
            try
            {               
                if (!_plcControler.IsCutSafeState(true))
                {
                    LogService.LogShowString("切割安全门打开，请关闭后重试!");
                    return;
                }

                IAxis xAxis = _sdcManager.DeviceManager.GetAxisByName(AxisName.Axis_X);
                IAxis y1Axis = _sdcManager.DeviceManager.GetAxisByName(AxisName.Axis_Y_1);
                IAxis y2Axis = _sdcManager.DeviceManager.GetAxisByName(AxisName.Axis_Y_2);
                IAxis z1Axis = _sdcManager.DeviceManager.GetAxisByName(AxisName.Axis_Z_1);
                IAxis z2Axis = _sdcManager.DeviceManager.GetAxisByName(AxisName.Axis_Z_2);

                double dressingPosX = _sdcParameter.EquipmentParameter.EquipmentInfoItem.DressingPosX;
                double dressingPosY1 = _sdcParameter.EquipmentParameter.EquipmentInfoItem.DressingPosY1;
                double dressingPosY2 = _sdcParameter.EquipmentParameter.EquipmentInfoItem.DressingPosY2;
                double dressingPosZ1 = _sdcParameter.EquipmentParameter.EquipmentInfoItem.DressingPosZ1;
                double dressingPosZ2 = _sdcParameter.EquipmentParameter.EquipmentInfoItem.DressingPosZ2;
                double y1HomePos = OrmonDataManager.SDC_AXIS_MotionPAR.SDC_AXIS_MotionPAR_Struct_Block.ListOfAxisMotionPara[9].Pos_0;    //Y轴原点偏移
                double y2HomePos = OrmonDataManager.SDC_AXIS_MotionPAR.SDC_AXIS_MotionPAR_Struct_Block.ListOfAxisMotionPara[10].Pos_0;

                SafeAxisMotion axisMotion = SDCManager.Instance.DeviceManager.AxisMotion;

                axisMotion.SafeAbsoluteMove(z1Axis, 0, false);
                axisMotion.SafeAbsoluteMove(z2Axis, 0, false);
                z1Axis.WaitPosition(60 * 1000);
                z2Axis.WaitPosition(60 * 1000);
                axisMotion.SafeAbsoluteMove(xAxis, dressingPosX, false);

                EndFaceDressingParameterItem endFaceDressingParam = _sdcParameter.EndFaceDressingParameter.Item.Items.FirstOrDefault(s => s.ID == SelectID);

                var mainAxis = endFaceDressingParam.MainAxis;
                if (mainAxis == MainAxis.Z1)
                {
                    axisMotion.SafeAbsoluteMove(y2Axis, y2HomePos, true);
                    axisMotion.SafeAbsoluteMove(y1Axis, dressingPosY1, false);
                    axisMotion.SafeAbsoluteMove(z1Axis, dressingPosZ1, false);
                    xAxis.WaitPosition(60 * 1000);
                    y1Axis.WaitPosition(60 * 1000);
                    z1Axis.WaitPosition(60 * 1000);                   
                }
                else if (mainAxis == MainAxis.Z2)
                {
                    axisMotion.SafeAbsoluteMove(y1Axis, y1HomePos, true);
                    axisMotion.SafeAbsoluteMove(y2Axis, dressingPosY2, false);
                    axisMotion.SafeAbsoluteMove(z2Axis, dressingPosZ2, false);
                    xAxis.WaitPosition(60 * 1000);
                    y2Axis.WaitPosition(60 * 1000);
                    z2Axis.WaitPosition(60 * 1000);
                }

                LogService.LogShowString("移动到位!");
            }
            catch (Exception ex)
            {
                LogService.LogShowString(ex.Message);
            }

        }


        #region 页面跳转

        /// <summary>
        /// 返回端面修整列表页面
        /// </summary>
        /// <param name="sender">UI</param>
        /// <param name="e">参数</param>
        public void GoBack(object sender, RoutedEventArgs e)
        {
            RouterHelper.Jump(RouterHelper.EndFaceList);
        }

        #endregion
        #endregion

        #region Private Function

        /// <summary>
        /// 页面加载
        /// </summary>
        protected override void OnViewLoaded()
        {
            EndFaceDressingParam = _sdcParameter.EndFaceDressingParameter.Item.Items.FirstOrDefault(s => s.ID == SelectID).Clone() as EndFaceDressingParameterItem;
            RouterHelper.FootVM.NoShowToolBox();

            _z1Axis.StateChanged -= Z1Axis_StateChanged;
            _z2Axis.StateChanged -= Z2Axis_StateChanged;

            _z1Axis.StateChanged += Z1Axis_StateChanged;
            _z2Axis.StateChanged += Z2Axis_StateChanged;
        }

        private void Z1Axis_StateChanged(string obj)
        {
            EndFaceDressingParam.Z1CurrentPos = _z1Axis.State.ActualPos;
        }
        private void Z2Axis_StateChanged(string obj)
        {
            EndFaceDressingParam.Z2CurrentPos = _z2Axis.State.ActualPos;
        }

        /// <summary>
        /// 界面注销
        /// </summary>
        public void ViewUnload()
        {
            try
            {
                _z1Axis.StateChanged -= Z1Axis_StateChanged;
                _z2Axis.StateChanged -= Z2Axis_StateChanged;
            }
            catch (Exception ex)
            {
                LogService.LogInfoException(ex, true);
            }
        }

        /// <summary>
        /// 打开刀架
        /// </summary>
        public void OpenProtectionCoverCmd()
        {
            try
            {
                OpenProtectionCoverAsync();

            }
            catch (Exception ex)
            {
                LogService.LogShowString(ex.Message);
            }
        }

        private async void OpenProtectionCoverAsync()
        {
            try
            {
                await Task.Factory.StartNew(() =>
                {
                    _plcControler.Z1OpenProtectionCover();
                    _plcControler.Z2OpenProtectionCover();

                    int count = 40;
                    while( !_plcControler.IsZ1ProtectionCoverOpen() || !_plcControler.IsZ2ProtectionCoverOpen())
                    {
                        if (count <= 0)
                        {
                            break;
                        }
                        Thread.Sleep(50);
                        count--;
                    }
                    if (count <= 0)
                    {
                        string msg = _plcControler.IsZ1ProtectionCoverOpen() ? "" : "Z1刀架打开超时";
                        msg += _plcControler.IsZ2ProtectionCoverOpen() ? "" : "Z2刀架打开超时";
                        LogService.LogShowString("msg");
                    }
                    else
                    {
                        LogService.LogShowString("Z1Z2刀架已打开");
                    }

                });
            }
            catch (Exception e)
            {

            }
        }

        /// <summary>
        /// 关闭刀架
        /// </summary>
        public void CloseProtectionCoverCmd()
        {
            try
            {

                CloseProtectionCoverAsync();
            }
            catch (Exception ex)
            {
                LogService.LogShowString(ex.Message);
            }
        }

        private async void CloseProtectionCoverAsync()
        {
            try
            {
                await Task.Factory.StartNew(() =>
                {
                    _plcControler.Z1CloseProtectionCover();
                    _plcControler.Z2CloseProtectionCover();

                    int count = 40;
                    while (!_plcControler.IsZ1ProtectionCoverClose() || !_plcControler.IsZ2ProtectionCoverClose())
                    {
                        if (count <= 0)
                        {
                            break;
                        }
                        Thread.Sleep(50);
                        count--;
                    }
                    if (count <= 0)
                    {
                        string msg = _plcControler.IsZ1ProtectionCoverClose() ? "" : "Z1刀架关闭超时";
                        msg += _plcControler.IsZ2ProtectionCoverClose() ? "" : "Z2刀架关闭超时";
                        LogService.LogShowString("msg");
                    }
                    else
                    {
                        LogService.LogShowString("Z1Z2刀架已关闭");
                    }

                });
            }
            catch (Exception e)
            {

            }
        }



        #endregion

        #region Destruct Function

        #endregion

    }
}
