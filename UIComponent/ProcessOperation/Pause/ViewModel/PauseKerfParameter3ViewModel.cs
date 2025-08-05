using Maxwell.SemiFramework.Data.SemiTermDef;
using MaxwellFramework.Core.Common;
using MaxwellFramework.Core.Interfaces;
using MXSDC2023.BLL;
using MXSDC2023.BLL.Process.Cutting;
using MXSDC2023.BLL.Process.TargetKerf;
using MXSDC2023.Common;
using MXSDC2023.Models.EnumType;
using MXSDC2023.Models.Parameter.System;
using MXSDC2023.Models.ProcessData;
using Stylet;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using MessageBox = MaxwellControl.Controls.MessageBox;

namespace MXSDC2023.UIComponent.ProcessOperation.Pause.ViewModel
{
    /// <summary>
    /// 刀痕检测参数3
    /// </summary>
    public class PauseKerfParameter3ViewModel : PauseKerfParameterViewModelBase, IPage
    {
        #region Fields
        /// <summary>
        /// 运行中标识
        /// </summary>
        private bool _isRunning = false;

        private SDCManager _sdcManager;

        #endregion

        #region Porpertys

        /// <summary>
        /// 名称
        /// </summary>
        public string Name { get; set; } = "PauseKerfParameter3View";

        private ParamThresholdSettingItem _paramThresholdSettingItem = new ParamThresholdSettingItem();
        /// <summary>
        /// 传感器阈值参数下限
        /// </summary>
        public ParamThresholdSettingItem ParamThresholdSettingItem
        {
            get => this._paramThresholdSettingItem;
            set
            {
                this._paramThresholdSettingItem = value;
                OnPropertyChanged(nameof(ParamThresholdSettingItem));
            }
        }

        private double _oDiameterUI;
        /// <summary>
        /// 晶圆直径
        /// </summary>
        public double ODiameterUI
        {
            get => _oDiameterUI;
            set
            {
                _oDiameterUI = value;
                OnPropertyChanged(nameof(ODiameterUI));
            }
        }

        #endregion

        #region Initialize Function

        /// <summary>
        /// initiliaze function
        /// </summary>
        public PauseKerfParameter3ViewModel()
            : base()
        {
            _sdcManager = SDCManager.Instance;
        }

        #endregion

        #region Public Function
        protected override void OnViewLoaded()
        {
            ODiameterUI = SDCManager.Instance.ParamterManager.Parameter.RecipeInfoItem.ODiameter;
            base.OnViewLoaded();
        }
        /// <summary>
        /// 执行短切
        /// </summary>
        /// <param name="sender">ui对象</param>
        /// <param name="e">数据</param>
        public void BtnShortCutClick(object sender, RoutedEventArgs e)
        {
            try
            {
                //判断当前的指令数据
                if (_sdcManager.CutHelper.CutCmdData == null)
                {
                    LogService.LogShowString("Z2短切执行前CutHelper.CutCmdData没有有效数据！");
                    return;
                }

                if (_sdcManager.CutHelper.CutCmdData.Count <= _sdcManager.CutHelper.CmdIndex || _sdcManager.CutHelper.CmdIndex < 0)
                {
                    LogService.LogShowString($"Z2短切执行前CutHelper.CutCmdData,中Index={_sdcManager.CutHelper.CmdIndex}的切割道无效！");
                    return;
                }

                if (_sdcManager.ProcessData.CutMethod != CutMethod.Step)
                {
                    LogService.LogShowString("当前不是Step模式，无法进行Z2短切！");
                    return;
                }

                if (_sdcManager.ParamterManager.Parameter.KerfCheckItem.KerfCheckMethodZ2 == KerfCheckMethodZ2.Once
                    && _sdcManager.ProcessData.CutMethod == CutMethod.Step)
                {
                    LogService.LogShowString("Once模式，无法进行短切！");
                    return;
                }

                if (_sdcManager.CutHelper.CutCmdData[_sdcManager.CutHelper.CmdIndex] == null)
                {
                    LogService.LogShowString("当前未开始切割");
                    return;
                }

                if (_sdcManager.CutHelper.CmdIndex == -1)
                {
                    LogService.LogShowString("当前没有切割道信息");
                    return;
                }

                if (_sdcManager.CutHelper.CmdIndex >= _sdcManager.CutHelper.CutCmdData.Where(p => p.Z1Info.Enable).Count() - 1)
                {
                    LogService.LogShowString("Z1没有下一道信息，无法进行Z2短切");
                    return;
                }

                if (_sdcManager.CutHelper.CutCmdData[_sdcManager.CutHelper.CmdIndex].Z2Info.KerfCheckEnable)
                {
                    if (MessageBox.Show("当前刀不执行Z2Kerf检查，是否确认执行Z2短切？", null, "提示", MessageBoxButton.YesNo, MessageBoxImage.Question, MessageBoxResult.No) == MessageBoxResult.No)
                    {
                        return;
                    }
                }

                if (_sdcManager.CutHelper.CutCmdData[_sdcManager.CutHelper.CmdIndex].Z1Info.Id == -1)
                {
                    LogService.LogShowString($"下一刀指令，Z1不执行切割。不能执行Z2kerf检查！");
                    return;
                }

                if (_sdcManager.CutHelper.CutCmdData[_sdcManager.CutHelper.CmdIndex].IsKerfZ2Finished)
                {
                    LogService.LogShowString("当前切割道已执行过短切，请勿重复切割");
                    return;
                }

                if (!_sdcManager.CutHelper.CutCmdData[_sdcManager.CutHelper.CmdIndex].Z1Info.IsFinished)
                {
                    LogService.LogShowString("当前切割道Z1暂未切割,不允许进行Z2短切!");
                    return;
                }

                Z2KerfCut();
            }
            catch (Exception ex)
            {
                LogService.LogInfoException(ex, true);
            }
        }

        #endregion

        #region Private Function

        /// <summary>
        /// 异步执行Z2 Kerf切割
        /// </summary>
        private async void Z2KerfCut()
        {
            try
            {
                _isRunning = true;

                PageEnable = false;

                await TaskHelper.TaskRunWithoutToken("Z2KerfCut", () =>
                 {
                     CutLineItem res = _sdcManager.CutHelper.GetCutLineItem(_sdcManager.ProcessData.CurrentChannel, _sdcManager.CutHelper.GetNextLineSub(_sdcManager.CutHelper.CmdIndex, true).Z1Info.Id);

                     if (res is null)
                     {
                         LogService.LogShowString("暂停界面Z2短切channelCutlineData?.Cutlines.Find(w => w.Id == SDCManager.Instance.WaferData.CutLineCmdList[SDCManager.Instance.WaferData.CurrentCmdId + 1].Z1Id) 没有检索到有效数据！ ");
                         return;
                     }

                     _processTempData.SetKerfAndShortCutParam(_sdcManager.ParamterManager.Parameter.KerfCheckItem);

                     //TODO:基准线补偿Kerf,Y值考虑是否需要补偿
                     CutLineItem tempCutLine = res.Clone() as CutLineItem;
                     TargetKerfHelper targetKerfHelper = new TargetKerfHelper();

                     if (!targetKerfHelper.Z2KerfShortCut(_sdcManager.CutHelper.GetNextLineSub(_sdcManager.CutHelper.CmdIndex, true), tempCutLine, out double middleX, out Models.Alarm.HandleResult handleResult, true))
                     {
                         if (handleResult == Models.Alarm.HandleResult.Stop)
                         {
                             LogService.LogShowString("Z2手动短切发生破刀，请终止全自动于刀片维护界面处理刀片状态");

                             return;
                         }
                     }

                     LogService.LogDebugInfo($"z2KerfCut isNull：ok;");
                     _sdcManager.ProcessEnter.SetClearCutDataSignal();

                     //短切结束后移动至观测位置
                     MainAxisType = MainAxis.Z2;

                     MoveCurrentCutLinePos(MainAxis.Z2);
                 });
            }
            catch (Exception ex)
            {
                LogService.LogInfoException(ex, true);
            }
            finally
            {
                _isRunning = true;

                PageEnable = true;
            }
        }

        #endregion

        #region Destruct Function

        #endregion
    }
}
