using Maxwell.SemiFramework.Data.DirectView;
using MaxwellControl.Controls;
using MaxwellControl.Language;
using MaxwellControl.Tools;
using MaxwellFramework.Core.Common;
using MaxwellFramework.Core.Interfaces;
using MXSDC2023.BLL;
using MXSDC2023.BLL.BladeOperator;
using MXSDC2023.BLL.DeviceOperator;
using MXSDC2023.Common;
using MXSDC2023.Models.Alarm;
using MXSDC2023.Models.EnumType;
using MXSDC2023.Models.Parameter;
using MXSDC2023.Models.Parameter.Recipe;
using MXSDC2023.Models.Parameter.System;
using MXSDC2023.UIComponent.HomePage.ViewModel;
using Stylet;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using MessageBox = MaxwellControl.Controls.MessageBox;

namespace MXSDC2023.UIComponent.BladeMaintenance.ViewModel
{
    /// <summary>
    /// 刀片更换VM
    /// </summary>
    public class BladeReplacementMaintanceViewModel : Screen, IPage
    {
        #region Fields

        private DeviceManager _deviceManager;
        private BladeManager _bladeManager;
        private SafeAxisMotion _safeAxisMotion;

        /// <summary>
        /// 切入源界面Name
        /// </summary>
        private string _enterPage;
        private BladeInfoItem _z1BladeInfoParam;
        private BladeInfoItem _z2BladeInfoParam;
        private BladeSharpenMainAxisNew _bladeSharpenMainAxisNew = BladeSharpenMainAxisNew.Z1;
        private bool _isZ1Enabled;
        private bool _isZ2Enabled;
        private bool _pageEnable = true;
        private AlarmVMContent _alarmVMContent;

        /// <summary>
        /// 刀片参数设定前数值
        /// </summary>
        private BladeInfoItem _z1BladeInfoParamOld = new BladeInfoItem();
        private BladeInfoItem _z2BladeInfoParamOld = new BladeInfoItem();
        private object _jumpContext = null;

        private string _z1SpindleLockContent = "Z1主轴锁定ON";
        private string _z2SpindleLockContent = "Z2主轴锁定ON";

        private bool _isLoadFinished = false;

        private bool _isZ1BladeIdFocused = false;

        private bool _isZ2BladeIdFocused = false;

        #endregion

        #region Porpertys

        /// <summary>
        /// 刀片更换
        /// </summary>
        public string Name { get; set; } = "BladeReplacementMaintance";

        /// <summary>
        /// 参数管理
        /// </summary>
        public SDCParameter SDCParameter { get => SDCManager.Instance.ParamterManager.Parameter; }

        public ParameterHelper ParameterHelper { get; set; } = new ParameterHelper();

        /// <summary>
        /// Z1刀片信息缓存
        /// </summary>
        public BladeInfoItem Z1BladeInfoParam
        {
            get => _z1BladeInfoParam;
            set
            {
                _z1BladeInfoParam = value;
                OnPropertyChanged(nameof(Z1BladeInfoParam));
            }
        }

        /// <summary>
        /// Z2刀片信息缓存
        /// </summary>
        public BladeInfoItem Z2BladeInfoParam
        {
            get => _z2BladeInfoParam;
            set
            {
                _z2BladeInfoParam = value;
                OnPropertyChanged(nameof(Z2BladeInfoParam));
            }
        }

        /// <summary>
        /// 选择更换的刀片
        /// </summary>
        public BladeSharpenMainAxisNew BladeSharpenMainAxisNew
        {
            get => _bladeSharpenMainAxisNew;
            set
            {
                _bladeSharpenMainAxisNew = value;
                OnPropertyChanged(nameof(BladeSharpenMainAxisNew));
            }
        }

        /// <summary>
        /// Z1是否可见
        /// </summary>
        public bool IsZ1Enabled
        {
            get => _isZ1Enabled;
            set
            {
                _isZ1Enabled = value;
                OnPropertyChanged(nameof(IsZ1Enabled));
            }
        }

        /// <summary>
        /// Z2是否可见
        /// </summary>
        public bool IsZ2Enabled
        {
            get => _isZ2Enabled;
            set
            {
                _isZ2Enabled = value;
                OnPropertyChanged(nameof(IsZ2Enabled));
            }
        }

        /// <summary>
        /// 页面启用
        /// </summary>
        public bool PageEnable
        {
            get => _pageEnable;
            set
            {
                _pageEnable = value;
                OnPropertyChanged(nameof(PageEnable));
            }
        }

        /// <summary>
        /// Z1主轴锁定按钮内容
        /// </summary>
        public string Z1SpindleLockContent
        {
            get => this._z1SpindleLockContent;
            set
            {
                this._z1SpindleLockContent = value;
                OnPropertyChanged(nameof(Z1SpindleLockContent));
            }
        }

        /// <summary>
        /// Z2主轴锁定按钮内容
        /// </summary>
        public string Z2SpindleLockContent
        {
            get => this._z2SpindleLockContent;
            set
            {
                this._z2SpindleLockContent = value;
                OnPropertyChanged(nameof(Z2SpindleLockContent));
            }
        }

        #endregion

        #region Initialize Function

        /// <summary>
        /// 构造函数
        /// </summary>
        public BladeReplacementMaintanceViewModel()
        {
            this._safeAxisMotion = IoC.Get<SafeAxisMotion>();
            _deviceManager = SDCManager.Instance.DeviceManager;
            this._bladeManager = SDCManager.Instance.BladeManager;
        }

        #endregion

        #region Public Function

        /// <summary>
        /// 界面切入时触发事件
        /// </summary>
        /// <param name="args">传入参数</param>
        public void BeforePush(params object[] args)
        {

            try
            {
                var isMove = false;
                if (args != null && args.Count() > 0)
                {
                    if (args[0] is AlarmVMContent)
                    {
                        _alarmVMContent = args[0] as AlarmVMContent;
                        _enterPage = args[1].ToString();
                        if (args.Length >= 3 && args[2] is bool && ((bool)args[2]))
                        {
                            isMove = true;
                        }
                    }
                    else
                    {
                        _enterPage = args[0].ToString();
                        if (args.Length >= 2 && args[1] is bool && ((bool)args[1]))
                        {
                            isMove = true;
                        }
                    }

                    if (args.Length > 2)
                    {
                        _jumpContext = args[2];
                    }
                }
                if (isMove)
                {
                    _isLoadFinished = false;
                    MoveToSafePos();

                    // 加载参数
                    Z1BladeInfoParam = SDCParameter.BladeInfoParameter.Item.Z1BladeInfoItem.Clone() as BladeInfoItem;
                    Z2BladeInfoParam = SDCParameter.BladeInfoParameter.Item.Z2BladeInfoItem.Clone() as BladeInfoItem;
                    _z1BladeInfoParamOld = SDCParameter.BladeInfoParameter.Item.Z1BladeInfoItem.Clone() as BladeInfoItem;
                    _z2BladeInfoParamOld = SDCParameter.BladeInfoParameter.Item.Z2BladeInfoItem.Clone() as BladeInfoItem;
                    BladeSharpenMainAxisNew = BladeSharpenMainAxisNew.Z1;

                    Z1SpindleLockContent = this._deviceManager.PLCControler.IsMainAxis1Lock() ? "Z1主轴锁定ON" : "Z1主轴锁定OFF";
                    Z2SpindleLockContent = this._deviceManager.PLCControler.IsMainAxis2Lock() ? "Z2主轴锁定ON" : "Z2主轴锁定OFF";


                    _isLoadFinished = true;
                }
            }
            catch (Exception ex)
            {
                LogService.LogInfoException(ex);
            }

        }

        /// <summary>
        /// 页面退出事件
        /// </summary>
        /// <param name="sender">UI</param>
        /// <param name="e">参数</param>
        public void UnloadView(object sender, RoutedEventArgs e)
        {
            try
            {
                SDCManager.Instance.RefreshBladeIdNotify -= RefreshBladeIdNotify;
            }
            catch (Exception ex)
            {
                LogService.LogInfoException(ex);
            }
        }

        /// <summary>
        /// Z1主轴锁定
        /// </summary>
        /// <param name="sender">UI</param>
        /// <param name="e">参数</param>
        public void Z1SpindleLock(object sender, RoutedEventArgs e)
        {
            try
            {
                if (_deviceManager.GetAxisByName(AxisName.Axis_Main_1).State.Moving)
                {
                    LogService.LogShowString("主轴1转动中");
                    return;
                }

                if (this._deviceManager.PLCControler.IsMainAxis1Lock())
                {
                    this._deviceManager.PLCControler.SetMainAxis1UnLock();
                    this._deviceManager.PLCControler.BackLeftBladeCylinder();

                    Z1SpindleLockContent = "Z1主轴锁定OFF";
                    LogService.LogShowString("Z1主轴解锁成功！");
                }
                else
                {
                    this._deviceManager.PLCControler.SetMainAxis1Lock();
                    this._deviceManager.PLCControler.PushLeftBladeCylinder();

                    Z1SpindleLockContent = "Z1主轴锁定ON";
                    LogService.LogShowString("Z1主轴锁定成功！");
                }
            }
            catch (Exception ex)
            {
                LogService.LogInfoException(ex);
            }
        }

        /// <summary>
        /// Z2主轴锁定 此按钮仅实现Z2轴锁定功能
        /// </summary>
        /// <param name="sender">UI</param>
        /// <param name="e">参数</param>
        public void Z2SpindleLock(object sender, RoutedEventArgs e)
        {
            try
            {
                if (_deviceManager.GetAxisByName(AxisName.Axis_Main_2).State.Moving)
                {
                    LogService.LogShowString("主轴2转动中");
                    return;
                }

                if (this._deviceManager.PLCControler.IsMainAxis2Lock())
                {
                    this._deviceManager.PLCControler.SetMainAxis2UnLock();
                    this._deviceManager.PLCControler.BackRightBladeCylinder();

                    Z2SpindleLockContent = "Z2主轴锁定OFF";
                    LogService.LogShowString("Z2主轴解锁成功！");
                }
                else
                {
                    this._deviceManager.PLCControler.SetMainAxis2Lock();
                    this._deviceManager.PLCControler.PushRightBladeCylinder();

                    Z2SpindleLockContent = "Z2主轴锁定ON";
                    LogService.LogShowString("Z2主轴锁定成功！");
                }
            }
            catch (Exception ex)
            {
                LogService.LogInfoException(ex);
            }
        }

        /// <summary>
        /// 保存Z1 Z2参数
        /// </summary>
        /// <param name="sender">UI</param>
        /// <param name="e">参数</param>
        public void EnterAction(object sender, RoutedEventArgs e)
        {
            SaveAsync();
        }

        /// <summary>
        /// 刀片更换选择触发事件
        /// </summary>
        /// <param name="sender">UI</param>
        /// <param name="e">参数</param>
        public void BladeChanged(object sender, RoutedEventArgs e)
        {
            switch (BladeSharpenMainAxisNew)
            {
                case BladeSharpenMainAxisNew.Z1:
                    IsZ1Enabled = true;
                    IsZ2Enabled = false;
                    break;
                case BladeSharpenMainAxisNew.Z2:
                    IsZ1Enabled = false;
                    IsZ2Enabled = true;
                    break;
                case BladeSharpenMainAxisNew.Z1AndZ2:
                default:
                    IsZ1Enabled = true;
                    IsZ2Enabled = true;
                    break;
            }
        }

        /// <summary>
        /// Z1刀片信息输入框丢失焦点事件
        /// </summary>
        public void Z1BladeId_LostFocus()
        {
            _isZ1BladeIdFocused = false;
        }

        /// <summary>
        /// Z1刀片信息输入框获取焦点事件
        /// </summary>
        public void Z1BladeId_GotFocus()
        {
            _isZ1BladeIdFocused = true;
        }

        /// <summary>
        /// Z2刀片信息输入框丢失焦点事件
        /// </summary>
        public void Z2BladeId_LostFocus()
        {
            _isZ2BladeIdFocused = false;
        }

        /// <summary>
        /// Z2刀片信息输入框获取焦点事件
        /// </summary>
        public void Z2BladeId_GotFocus()
        {
            _isZ2BladeIdFocused = true;
        }

        #region 页面跳转

        /// <summary>
        /// 返回刀片维护首页
        /// </summary>
        /// <param name="sender">UI</param>
        /// <param name="e">参数</param>
        public void GoBack(object sender, RoutedEventArgs e)
        {
            try
            {
                // 解锁主轴1
                if (this._deviceManager.PLCControler.IsMainAxis1Lock())
                {
                    this._deviceManager.PLCControler.SetMainAxis1UnLock();
                    this._deviceManager.PLCControler.BackLeftBladeCylinder();
                }

                // 解锁主轴2
                if (this._deviceManager.PLCControler.IsMainAxis2Lock())
                {
                    this._deviceManager.PLCControler.SetMainAxis2UnLock();
                    this._deviceManager.PLCControler.BackRightBladeCylinder();
                }
                if (!string.IsNullOrEmpty(_enterPage))
                {
                    if (_enterPage.Equals(RouterHelper.BladeBreakHandle))
                    {
                        RouterHelper.Jump(RouterHelper.BladeBreakHandle, _alarmVMContent);
                    }
                    else
                    {
                        RouterHelper.Jump(_enterPage);
                    }
                }
            }
            catch (Exception ex)
            {
                LogService.LogInfoException(ex);
            }
            
            //else
            //{
            //    RouterHelper.GoBack();
            //}
        }

        /// <summary>
        /// 跳转BBD调整页面
        /// </summary>
        /// <param name="sender">UI</param>
        /// <param name="e">参数</param>
        public void ShowBladeBBDMaintance(object sender, RoutedEventArgs e)
        {
            RouterHelper.Jump(RouterHelper.BBDMaint, RouterHelper.BladeReplace, true);
        }

        /// <summary>
        /// 跳转到刀片选择页面
        /// </summary>
        /// <param name="sender">UI</param>
        /// <param name="e">参数</param>
        public void ShowBladeSelectionMaintance(object sender, RoutedEventArgs e)
        {
            RouterHelper.Jump(RouterHelper.BladeDataBase);
        }

        /// <summary>
        /// 界面Z1刀片型号更换,UI缓存更新
        /// </summary>
        public void Z1BladeModelChanged()
        {
            //如果页面未加载完成，不处理
            if (!View.IsVisible)
            {
                return;
            }

            var bladeID = Z1BladeInfoParam.ID;

            double cutNum = Z1BladeInfoParam.CutNum;
            double cutLength = Z1BladeInfoParam.CutLength;
            double amountOfWear = Z1BladeInfoParam.AmountOfWear;
            double spinnerRev = Z1BladeInfoParam.SpinnerRev;

            // 参数刷新
            Z1BladeInfoParam = _bladeManager.GetBladeInfoItem(Z1BladeInfoParam.Model);
            Z1BladeInfoParam.ID = bladeID;

            Z1BladeInfoParam.CutNum = cutNum;
            Z1BladeInfoParam.CutLength = cutLength;
            Z1BladeInfoParam.AmountOfWear = amountOfWear;
            Z1BladeInfoParam.SpinnerRev = spinnerRev;
        }

        /// <summary>
        /// 界面Z2刀片型号更换,UI缓存更新
        /// </summary>
        public void Z2BladeModelChanged()
        {
            //如果页面未加载完成，不处理
            if (!View.IsVisible)
            {
                return;
            }

            var bladeID = Z2BladeInfoParam.ID;

            double cutNum = Z2BladeInfoParam.CutNum;
            double cutLength = Z2BladeInfoParam.CutLength;
            double amountOfWear = Z2BladeInfoParam.AmountOfWear;
            double spinnerRev = Z2BladeInfoParam.SpinnerRev;

            // 参数刷新
            Z2BladeInfoParam = _bladeManager.GetBladeInfoItem(Z2BladeInfoParam.Model);
            Z2BladeInfoParam.ID = bladeID;

            Z2BladeInfoParam.CutNum = cutNum;
            Z2BladeInfoParam.CutLength = cutLength;
            Z2BladeInfoParam.AmountOfWear = amountOfWear;
            Z2BladeInfoParam.SpinnerRev = spinnerRev;
        }

        #endregion
        #endregion

        #region Private Function

        /// <summary>
        /// 页面加载
        /// </summary>
        protected override void OnViewLoaded()
        {
            RouterHelper.FootVM.NoShowToolBox();

            SDCManager.Instance.RefreshBladeIdNotify -= RefreshBladeIdNotify;
            SDCManager.Instance.RefreshBladeIdNotify += RefreshBladeIdNotify;

            base.OnViewLoaded();
        }

        /// <summary>
        /// 更新刀片ID
        /// </summary>
        /// <param name="obj">刀片ID</param>
        private void RefreshBladeIdNotify(string obj)
        {
            if (IsZ1Enabled)
            {
                if (_isZ1BladeIdFocused)
                {
                    Z1BladeInfoParam.ID = obj;
                }
            }

            if (IsZ2Enabled)
            {
                if (_isZ2BladeIdFocused)
                {
                    Z2BladeInfoParam.ID = obj;
                }
            }
        }

        /// <summary>
        /// 移动到安全位置
        /// </summary>
        private async void MoveToSafePos()
        {
            try
            {
                PageEnable = false;
                IoC.Get<IEventAggregator>().Publish(new ForbidDirectViewEventArgs(true));
                await TaskHelper.TaskRunWithoutToken("MoveToSafePos", () =>
                {
                    LogService.LogShowString("刀片切换界面打开，刀片更换位置移动中...");

                    // 主轴停止
                    _deviceManager.GetAxisByName(AxisName.Axis_Main_1).StopMove();
                    _deviceManager.GetAxisByName(AxisName.Axis_Main_2).StopMove();
                    _deviceManager.PLCControler.LockSafeDoor();
                    Thread.Sleep(1000);
                    if (!_deviceManager.PLCControler.IsCutDoorLock())
                    {
                        LogService.LogShowString("切割安全门打开，请关闭后重试!");
                        return;
                    }

                    var pos = _deviceManager.PLCControler.GetBladeChangePosition();
                    MoveToBladeChange(pos.Item1, pos.Item2, pos.Item3, pos.Item4, _safeAxisMotion);
                    _deviceManager.SpindleControler.MainAxisStop(_deviceManager.GetAxisByName(AxisName.Axis_Main_1));
                    _deviceManager.SpindleControler.MainAxisStop(_deviceManager.GetAxisByName(AxisName.Axis_Main_2));
                    if (!_deviceManager.GetAxisByName(AxisName.Axis_Main_1).State.Moving && !_deviceManager.GetAxisByName(AxisName.Axis_Main_2).State.Moving)
                    {
                        _deviceManager.PLCControler.UnlockCutDoor();
                        _deviceManager.PLCControler.UnlockLoadDoor();
                        LogService.LogShowString("刀片切换界面打开，刀片更换位置移动完成。");
                    }
                    else
                    {
                        LogService.LogShowString("主轴停止失败，安全门打开失败！");
                        return;
                    }

                    LogService.LogShowString("已移动至刀片更换位置");
                });
            }
            catch (Exception ex)
            {
                LogService.LogShowString(ex.Message);
            }
            finally
            {
                PageEnable = true;
                IoC.Get<IEventAggregator>().Publish(new ForbidDirectViewEventArgs(false));
            }
        }

        /// <summary>
        /// 移动到刀片更换位置
        /// </summary>
        /// <param name="x"></param>
        /// <param name="y1"></param>
        /// <param name="y2"></param>
        /// <param name="trun"></param>
        /// <param name="safeAxisMotion"></param>
        private void MoveToBladeChange(double x, double y1, double y2, double trun, SafeAxisMotion safeAxisMotion)
        {
            _deviceManager.SetRunSpeed();
            safeAxisMotion.SafeAbsoluteMove(_deviceManager.GetAxisByName(AxisName.Axis_X), x, false);
            safeAxisMotion.SafeAbsoluteMove(_deviceManager.GetAxisByName(AxisName.Axis_Y_1), y1, false);
            safeAxisMotion.SafeAbsoluteMove(_deviceManager.GetAxisByName(AxisName.Axis_Y_2), y2, false);
            safeAxisMotion.SafeAbsoluteMove(_deviceManager.GetAxisByName(AxisName.Axis_Z_1), 0, false);
            safeAxisMotion.SafeAbsoluteMove(_deviceManager.GetAxisByName(AxisName.Axis_Z_2), 0, false);
            _deviceManager.GetAxisByName(AxisName.Axis_X).WaitPosition(60 * 1000);
            _deviceManager.GetAxisByName(AxisName.Axis_Y_1).WaitPosition(60 * 1000);
            _deviceManager.GetAxisByName(AxisName.Axis_Y_2).WaitPosition(60 * 1000);
            _deviceManager.GetAxisByName(AxisName.Axis_Z_1).WaitPosition(60 * 1000);
            _deviceManager.GetAxisByName(AxisName.Axis_Z_2).WaitPosition(60 * 1000);
        }

        /// <summary>
        /// 数据保存异步
        /// </summary>
        private async void SaveAsync()
        {
            try
            {
                PageEnable = false;
                double bladedownLengthZ = 0;
                if (BladeSharpenMainAxisNew != BladeSharpenMainAxisNew.Z2)
                {
                    bladedownLengthZ = SDCParameter.RecipeInfoItem.DownLengthZ1;
                    await ChangeBlade(Z1BladeInfoParam, _z1BladeInfoParamOld, "BL1", bladedownLengthZ, MainAxis.Z1);
                }
                if (BladeSharpenMainAxisNew != BladeSharpenMainAxisNew.Z1)
                {
                    bladedownLengthZ = SDCParameter.RecipeInfoItem.DownLengthZ2;
                    await ChangeBlade(Z2BladeInfoParam, _z2BladeInfoParamOld, "BL2", bladedownLengthZ, MainAxis.Z2);
                }

                IoC.Get<IEventAggregator>().Publish(new NeedNCSEventArgs());

            }
            catch (Exception ex)
            {
                LogService.LogShowString(ex.Message);
            }
            finally
            {
                PageEnable = true;
            }
        }

        /// <summary>
        /// 切换刀片
        /// </summary>
        /// <param name="bladeInfoItem">新刀片信息</param>
        /// <param name="olcBladeInfoItem">旧刀片信息</param>
        /// <param name="logKey">日志关键词</param>
        private async Task ChangeBlade(BladeInfoItem bladeInfoItem, BladeInfoItem olcBladeInfoItem, string logKey, double bladedownLengthZ, MainAxis axisZ)
        {
            if (bladeInfoItem is null)
            {
                LogService.LogShowString("刀片信息不存在！");
                return;
            }

            if (string.IsNullOrEmpty(bladeInfoItem.Model))
            {
                LogService.LogShowString("刀片类型不能为空");
                return;
            }

            if (bladeInfoItem.BladeThickness <= 0)
            {
                LogService.LogShowString("刀片厚度必须大于0");
                return;
            }

            if (bladeInfoItem.BladeOutTotal <= 0)
            {
                LogService.LogShowString("刀刃露出量必须大于0");
                return;
            }

            string id = bladeInfoItem.ID.Trim();
            if (string.IsNullOrEmpty(id))
            {
                LogService.LogShowString("刀片ID不能为空");
                return;
            }

            try
            {
                LogService.LogInfoProcess($"{logKey},{olcBladeInfoItem.ID}," +
               $"{olcBladeInfoItem.Model}," +
               $"{olcBladeInfoItem.CumulativeCutLength:F5}," +
               $"{olcBladeInfoItem.CumulativeCutLines:f0}," +
               $"{olcBladeInfoItem.WearAmountTotal:F5}");

                bladeInfoItem.BladeChangeCount++;
                bladeInfoItem.FirstSharpen = bladeInfoItem.BladeNewOld == BladeNewOld.New;
                bladeInfoItem.IsNew = bladeInfoItem.BladeNewOld == BladeNewOld.New;
                bladeInfoItem.IsChanged = true;
                bladeInfoItem.IsSubSharpenFinished = false;
                bladeInfoItem.BladeOutNow = bladeInfoItem.BladeOutTotal;
                bladeInfoItem.Broken = SensorState.Intact;
                bladeInfoItem.NeedNCS = true;
                bladeInfoItem.NeedBaseLine = true;
                bladeInfoItem.WearAmountLastSetup = 0;
                var thickness = SDCParameter.RecipeInfoItem.WorkThickness + SDCParameter.RecipeInfoItem.TapeThickness;
                this._bladeManager.UpdateBladeNecessaryLength(axisZ, thickness, bladedownLengthZ);
                this._bladeManager.ChangeBladeInfoByMainAxisType(bladeInfoItem, axisZ);

                if(axisZ == MainAxis.Z1)
                {
                    await TaskHelper.TaskRunWithoutToken("TaskSleep", () =>
                    {
                        Thread.Sleep(500);
                        LogService.LogInfoProcess($"{logKey},{BladeManager.Instance.Z1BladeInfoItem.ID}," +
                            $"{BladeManager.Instance.Z1BladeInfoItem.Model}," +
                            $"{BladeManager.Instance.Z1BladeInfoItem.CumulativeCutLength:F5}," +
                            $"{BladeManager.Instance.Z1BladeInfoItem.CumulativeCutLines:f0}," +
                            $"{BladeManager.Instance.Z1BladeInfoItem.WearAmountTotal:F5}");
                    });
                }
                else
                {
                    await TaskHelper.TaskRunWithoutToken("TaskSleep", () =>
                    {
                        Thread.Sleep(500);
                        LogService.LogInfoProcess($"{logKey},{BladeManager.Instance.Z2BladeInfoItem.ID}," +
                            $"{BladeManager.Instance.Z2BladeInfoItem.Model}," +
                            $"{BladeManager.Instance.Z2BladeInfoItem.CumulativeCutLength:F5}," +
                            $"{BladeManager.Instance.Z2BladeInfoItem.CumulativeCutLines:f0}," +
                            $"{BladeManager.Instance.Z2BladeInfoItem.WearAmountTotal:F5}");
                    });
                }
            }
            catch (Exception ex)
            {
                LogService.LogInfoException(ex);
            }
        }

        #endregion

    }
}
