using MaxwellFramework.Core.Common;
using MaxwellFramework.Core.Interfaces;
using MXSDC2023.BLL.DeviceOperator;
using MXSDC2023.BLL.ManualOperation;
using MXSDC2023.Common;
using MXSDC2023.Models.Alarm;
using Stylet;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MXSDC2023.UIComponent.AutoOperation.ViewModel
{
    /// <summary>
    /// 料片检测操作界面
    /// </summary>
    public class InspectWaferViewModel : Screen, IPage
    {
        /// <summary>
        /// 页面名称
        /// </summary>
        public string Name { get; set; } = "InspectWaferView";

        /// <summary>
        /// 传递报警信息
        /// </summary>
        private AlarmVMContent _alarmVMContent;

        public InspectWaferViewModel()
        {
            
        }

        /// <summary>
        /// 界面加载事件
        /// </summary>
        protected override void OnViewLoaded()
        {
            InspectOperationManager.Instance.InitialStatus();
            InspectOperationManager.Instance.AttachStatusMonitor();

            RouterHelper.FootVM.ShowDirect();
            
            base.OnViewLoaded();
        }

        /// <summary>
        /// 界面拆离事件
        /// </summary>
        public void InspectWaferView_Unloaded()
        {
            InspectOperationManager.Instance.DetachStatusMonitor();
        }

        /// <summary>
        /// 检测预约
        /// </summary>
        public void InspectLater()
        {
            if (InspectOperationManager.Instance.IsRunning)
            {
                LogService.LogShowString("料检操作运行中，请勿操作其他界面");
                return;
            }

            _alarmVMContent?.HandleCallBack?.Invoke(HandleResult.Continue);
            _alarmVMContent?.ManualResetEvent?.Set();
            InspectOperationManager.Instance.InspectAppointment();

            RouterHelper.Jump(RouterHelper.AutoCutStart);
        }

        /// <summary>
        /// 全自动继续（加工物返还）
        /// </summary>
        public void ResumeProcess()
        {
            if (!DeviceManager.Instance.PLCControler.IsCutSafeState(true))
            {
                LogService.LogShowString("切割安全门打开，请关闭后重试!");
                return;
            }

            if (!DeviceManager.Instance.PLCControler.IsLoadDoorClosed())
            {
                LogService.LogShowString("上料门打开，请关闭后重试!");
                return;
            }

            if (InspectOperationManager.Instance.IsRunning)
            {
                LogService.LogShowString("料检操作运行中，请勿操作其他界面");
                return;
            }

            _alarmVMContent?.HandleCallBack?.Invoke(HandleResult.Continue);
            _alarmVMContent?.ManualResetEvent?.Set();
            InspectOperationManager.Instance.ReturnWaferAndContinue();
            RouterHelper.Jump(RouterHelper.AutoCutStart);
        }

        /// <summary>
        /// 全自动继续（检测中）
        /// </summary>
        public void ContinueProcess()
        {
            if (InspectOperationManager.Instance.IsRunning)
            {
                LogService.LogShowString("料检操作运行中，请勿操作其他界面");
                return;
            }

            _alarmVMContent?.HandleCallBack?.Invoke(HandleResult.Continue);
            _alarmVMContent?.ManualResetEvent?.Set();
            InspectOperationManager.Instance.ContinueWithoutReturnWafer();

            RouterHelper.Jump(RouterHelper.AutoCutStart);
        }

        /// <summary>
        /// 升降机移动（检测位置）
        /// </summary>
        public void MoveElevatorToInspectionPos()
        {
            if (InspectOperationManager.Instance.IsRunning)
            {
                LogService.LogShowString("料检操作运行中，请勿操作其他界面");
                return;
            }

            _alarmVMContent?.HandleCallBack?.Invoke(HandleResult.Continue);
            _alarmVMContent?.ManualResetEvent?.Set();
            InspectOperationManager.Instance.MoveCassetteToInspectPos();
        }

        /// <summary>
        /// 检测中加工物去除
        /// </summary>
        public void RemoveInspectedWorkspace()
        {
            if (InspectOperationManager.Instance.IsRunning)
            {
                LogService.LogShowString("料检操作运行中，请勿操作其他界面");
                return;
            }

            _alarmVMContent?.HandleCallBack?.Invoke(HandleResult.Continue);
            _alarmVMContent?.ManualResetEvent?.Set();
            InspectOperationManager.Instance.RemoveInspectWafer();

            RouterHelper.Jump(RouterHelper.AutoCutStart);
        }

        /// <summary>
        /// 返回前一界面
        /// </summary>
        public void Goback()
        {
            if (InspectOperationManager.Instance.IsRunning)
            {
                LogService.LogShowString("料检操作运行中，请勿操作其他界面");
                return;
            }

            _alarmVMContent?.HandleCallBack?.Invoke(HandleResult.Continue);
            _alarmVMContent?.ManualResetEvent?.Set();
            RouterHelper.Jump(RouterHelper.AutoCutStart);
        }

        public void BeforePush(params object[] args)
        {
            //默认传递的第二个参数为报警信息
            if (args.Length > 0)
            {
                _alarmVMContent = args[0] as AlarmVMContent;
            }
        }
    }
}
