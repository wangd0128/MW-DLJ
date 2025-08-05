using Maxwell.SemiFramework.Data.DirectView;
using Maxwell.SemiFramework.Data.Recipes;
using Maxwell.SemiFramework.Data.SemiTermDef;
using Maxwell.SemiFramework.Models.Helper;
using MaxwellControl.Language;
using MaxWellData;
using MaxwellFramework.Common;
using MaxwellFramework.Core.Common;
using MaxwellFramework.Core.Interfaces;
using MwFramework.ManagerService;
using MXSDC2023.BLL;
using MXSDC2023.BLL.Alarm;
using MXSDC2023.BLL.DeviceOperator;
using MXSDC2023.BLL.ManualOperation;
using MXSDC2023.BLL.ParameterOperator;
using MXSDC2023.BLL.Process.Events;
using MXSDC2023.BLL.Process.WarmUp;
using MXSDC2023.BLL.SemiFramework;
using MXSDC2023.Common;
using MXSDC2023.Device.PLC;
using MXSDC2023.Models.Alarm;
using MXSDC2023.Models.Parameter.System;
using MXSDC2023.UIComponent.HomePage.ViewModel;
using Stylet;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Security;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using MessageBox = MaxwellControl.Controls.MessageBox;

namespace MXSDC2023.UIComponent.ManualOperation.ViewModel
{
    /// <summary>
    /// 手动操作主页ViewModel
    /// </summary>
    public class HomeViewModel : Screen, IPage, IHandle<ForbidDirectViewEventArgs>, IHandle<ManualOperateEvent>
    {
        private IParamList _paramList;

        /// <summary>
        /// 页面名称
        /// </summary>
        public string Name { get; set; } = "ManualOperationHome";

        /// <summary>
        /// 加工运行参数
        /// </summary>
        public ProcessSettingParameterItem ProcessSettingItem
        {
            get => _processSettingItem;
            set
            {
                if (_processSettingItem != value)
                {
                    _processSettingItem = value;
                    OnPropertyChanged(nameof(ProcessSettingItem));
                }
            }
        }

        private ProcessSettingParameterItem _processSettingItem;

        /// <summary>
        /// Initialize Function
        /// </summary>
        public HomeViewModel()
        {
            _paramList = IoC.Get<IParameterManager>() as IParamList;
            IoC.Get<IEventAggregator>().Unsubscribe(this);
            IoC.Get<IEventAggregator>().Subscribe(this);
            RunningOperates = RunningOperates == null ? new List<string>() : RunningOperates;
        }


        public bool IsRunning { get; set; } = false;

        public List<string> RunningOperates { get; set; } 

        /// <summary>
        /// 界面加载方法
        /// </summary>
        protected override void OnViewLoaded()
        {
         
            ProcessSettingItem = SDCManager.Instance.ParamterManager.Parameter.ProcessSettingParameter.Item.Clone() as ProcessSettingParameterItem;

            ManualOperationManager.Instance.InitialStatus();
            ManualOperationManager.Instance.AttachStatusMonitor();

            RouterHelper.FootVM.NoShowToolBox();
            //IoC.Get<IEventAggregator>().Unsubscribe(this);
            //IoC.Get<IEventAggregator>().Subscribe(this);
            base.OnViewLoaded();
        }

        /// <summary>
        /// 界面Unload事件
        /// </summary>
        public void HomeView_Unloaded()
        {
            ManualOperationManager.Instance.DetachStatusMonitor();
        }

        /// <summary>
        /// 手动对准
        /// </summary>
        public void ManualAlignmentCmd()
        {
            if (ManualOperationManager.Instance.IsRunning || IsRunning)
            {
                LogService.LogShowString("手动操作运行中，请勿操作其他界面");
                return;
            }
            RouterHelper.Jump(RouterHelper.ManualAlignment, RouterHelper.ManualOperationHome);
        }

        /// <summary>
        /// 自动切割
        /// </summary>
        public void AutoCuttingCmd()
        {
            if (ManualOperationManager.Instance.IsRunning || IsRunning)
            {
                LogService.LogShowString("手动操作运行中，请勿操作其他界面");
                return;
            }
            RouterHelper.Jump(RouterHelper.AutoCut, RouterHelper.ManualOperationHome);
        }

        /// <summary>
        /// 半自动切割
        /// </summary>
        public void SemiAutoCuttingCmd()
        {
            if (ManualOperationManager.Instance.IsRunning || IsRunning)
            {
                LogService.LogShowString("手动操作运行中，请勿操作其他界面");
                return;
            }
            RouterHelper.Jump(RouterHelper.SemiAutoCut, RouterHelper.ManualOperationHome);
        }

        /// <summary>
        /// 返回主界面
        /// </summary>
        public void Goback()
        {
            if (ManualOperationManager.Instance.IsRunning || IsRunning)
            {
                LogService.LogShowString("手动操作运行中，请勿操作其他界面");
                return;
            }
            //IoC.Get<IEventAggregator>().Unsubscribe(this);
            RouterHelper.Jump(RouterHelper.Home);
        }

        /// <summary>
        /// 显示目标识别界面
        /// </summary>
        public void ShowAlignTeachAction()
        {
            if (ManualOperationManager.Instance.IsRunning || IsRunning)
            {
                LogService.LogShowString("手动操作运行中，请勿操作其他界面");
                return;
            }

            var parameter = SDCManager.Instance.ParamterManager.Parameter;

            List<EChannelType> channelList = new List<EChannelType>() { EChannelType.CH1, EChannelType.CH2 };

            //当前BindingCH无法为空则暂不考虑SubIndex通道启用不启用时对于模板制作的影响
            if (SDCManager.Instance.ParamterManager.Parameter.RecipeInfoItem.CutMode == Models.EnumType.CutMode.Sub_Index)
            {

            }

            if (!AlignTeachFlowManager.Instance.InitialStep("/" + LangGet.GetMessage("ManualOperationHome"), channelList))
            {
                LogService.LogShowString("当前无选择配方，目标识别初始化失败");
            }

            AlignTeachStepItem item = AlignTeachFlowManager.Instance.GetNextItem();

            if (item != null)
            {
                SDCManager.Instance.DeviceManager.SetRunSpeed();

                RouterHelper.FootVM.NoShowToolBox();
                RouterHelper.Jump(RouterHelper.SemiLowAngleAlign, item.WaferChannel);
            }
        }

        /// <summary>
        /// 装片
        /// </summary>
        public void LoadWaferAction()
        {
            SingleOpeate("上料", "TL_162", 
                ()=> {
                    //写入当前界面设定的料盒取料参数
                    SDCManager.Instance.ParamterManager.Parameter.ProcessSettingParameter.Item.StartLayer = ProcessSettingItem.StartLayer;
                    SDCManager.Instance.ParamterManager.Parameter.ProcessSettingParameter.Item.EndLayer = ProcessSettingItem.EndLayer;
                    SDCManager.Instance.ParamterManager.Parameter.ProcessSettingParameter.Write();
                    SDCManager.Instance.ParamterManager.UpdateSystemParamter(SDCManager.Instance.ParamterManager.Parameter.ProcessSettingParameter);
                    return ManualOperationManager.Instance.LoadWafer(); 
                });
            
        }


        /// <summary>
        /// 晶片移动
        /// </summary>
        /// <param name="sender">UI</param>
        /// <param name="e">参数</param>
        public void MoveStageToCleanAction(object sender, RoutedEventArgs e)
        {
            SingleOpeate("晶片移动", "TL_163", ManualOperationManager.Instance.MoveToClean);
        }

        /// <summary>
        /// 洗净
        /// </summary>
        public void CleanAction()
        {
            if (ManualOperationManager.Instance.IsRunning || IsRunning)
            {
                LogService.LogShowString("手动操作运行中，请勿操作其他界面");
                return;
            }

            if (!SDCManager.Instance.DeviceManager.PLCControler.IsCleanBlowOn())
            {
                LogService.LogShowString("清洗盘无真空吸附，无法进行清洗动作");
                return;
            }
            SingleOpeate("洗净", "TL_164", ManualOperationManager.Instance.Clean);
        }

        /// <summary>
        /// 卸片
        /// </summary>
        public void UnloadWaferAction()
        {
            SingleOpeate("卸片", "TL_166", ManualOperationManager.Instance.UnloadWafer);
        }

        /// <summary>
        /// 全部加工物卸片
        /// </summary>
        public void AllWaferUnloadAction()
        {
            SingleOpeate("全部加工物卸片", "TL_166", ManualOperationManager.Instance.UnloadAllWafer);
        }

        /// <summary>
        /// 手动UV
        /// </summary>
        public void ManualUVAction()
        {
            SingleOpeate("手动UV", "TL_5", ManualOperationManager.Instance.ManualUV);
        }

        /// <summary>
        /// 暖机
        /// </summary>
        public void WarmUpAction()
        {
            if (ManualOperationManager.Instance.IsRunning || IsRunning)
            {
                LogService.LogShowString("手动操作运行中，请勿操作其他界面");
                return;
            }

            WarmUpAction warmUpAction = IoC.Get<WarmUpAction>();
            warmUpAction.Do();
        }

        /// <summary>
        /// 上手臂移动
        /// </summary>
        public void UpperArmMoveAction()
        {
            SingleOpeate("上手臂移动", "TL_28", ManualOperationManager.Instance.UpperArmMove, false);
        }

        /// <summary>
        /// 下手臂移动
        /// </summary>
        public void LowerArmMoveAction()
        {
            SingleOpeate("下手臂移动", "TL_29", ManualOperationManager.Instance.LowerArmMove, false);
        }

        /// <summary>
        /// 手动清洗
        /// </summary>
        public void ManualCleanAction()
        {
            SingleOpeate("手动清洗", "TL_170", ManualOperationManager.Instance.ManualClean);
        }

        /// <summary>
        /// 目标识别验证
        /// </summary>
        public void TargetCheckAction()
        {
            if (ManualOperationManager.Instance.IsRunning || IsRunning)
            {
                LogService.LogShowString("手动操作运行中，请勿操作其他界面");
                return;
            }

            //判断参数设置内对准功能是否开启
            if (!SDCManager.Instance.ParamterManager.Parameter.FunctionSelectParameter.Item.AlignIsWork)
            {
                LogService.LogShowString("参数设置-功能选择-对准功能未开启，无法进行目标识别验证");
                return;
            }

            TaskHelper.TaskRunWithoutToken("TargetVertify", () =>
            {
                if (SDCManager.Instance.MotionBaseCheck.Check())
                {
                    if (SDCManager.Instance.ProcessAlignMotion.StartAlignVertify())
                    {
                        //切入自动对准界面
                        RouterHelper.Jump(RouterHelper.AlignVertifyVision, RouterHelper.ManualOperationHome, true);
                    }
                }
            });
        }

        public void Handle(ForbidDirectViewEventArgs message)
        {
            this.IsRunning = message.IsForbid;
        }

        private void SingleOpeate(string operateName, string tlName, Func<bool> func, bool isWait = true)
        {
            if (ManualOperationManager.Instance.IsRunning || IsRunning)
            {
                if ((RunningOperates.All(p => p == "上手臂移动") && operateName == "下手臂移动")
                    || (RunningOperates.All(p => p == "下手臂移动") && operateName == "上手臂移动"))
                {
                    //上手臂移动 和 下手臂移动 相互不干涉
                }
                else
                {
                    LogService.LogShowString("手动操作运行中，请勿操作其他界面");
                    return;
                }
            }
            TaskHelper.TaskRunWithoutToken(operateName, () =>
            {
                try
                {
                    RunningOperates.Add(operateName);
                    IoC.Get<IEventAggregator>().Publish(new ForbidDirectViewEventArgs(true));
                    if (func() && isWait)
                    {
                        Thread.Sleep(200);
                        DeviceManager.Instance.PLCControler.WaitTL(tlName, operateName);
                    }
                    //LogService.LogShowString($"{operateName}操作结束!");
                }
                catch (Exception ex)
                {
                    LogService.LogInfoException(ex, true);
                }
                finally
                {
                    IoC.Get<IEventAggregator>().Publish(new ForbidDirectViewEventArgs(false));
                    RunningOperates.Remove(operateName);
                }
            });
        }

        public void Handle(ManualOperateEvent message)
        {
            switch (message.StepType)
            {
                case ManualOperationManager.EManualOpStep.UpperArmMove:
                    UpperArmMoveAction();
                    break;
                case ManualOperationManager.EManualOpStep.LowerArmMove:
                    LowerArmMoveAction();
                    break;
                default:break;
            }
        }
    }
}
