using MaxWellData;
using MXSDC2023.Device.PLC;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace MXSDC2023.BLL.ManualOperation
{
    /// <summary>
    /// 料盒检测管理类
    /// </summary>
    public class InspectOperationManager
    {
        #region properties

        /// <summary>
        /// 手动操作是否正在运行中
        /// </summary>
        public bool IsRunning
        {
            get
            {
                return !IsExistOtherStepStatus(out _);
            }
        }

        /// <summary>
        /// 单例对象
        /// </summary>
        public static InspectOperationManager Instance
        {
            get
            {
                if (_instance == null)
                {
                    CreateInstance();
                }
                return _instance;
            }
        }

        #endregion

        #region Fields

        private static InspectOperationManager _instance;

        /// <summary>
        /// PLC控制器
        /// </summary>
        private PLCControler _plcControler;

        private List<InspectStepItem> _inspectOpMonitorList;

        #endregion

        #region Initialize Function

        public InspectOperationManager()
        {
            _plcControler = SDCManager.Instance.DeviceManager.PLCControler;

            //初始化步骤集合
            _inspectOpMonitorList = new List<InspectStepItem>()
            {
                new InspectStepItem() { InspectStep = EInspectStep.InspectAppointment },
                new InspectStepItem() { InspectStep = EInspectStep.ReturnWaferAndContinue },
                new InspectStepItem() { InspectStep = EInspectStep.ContinueWithoutReturnWafer },
                new InspectStepItem() { InspectStep = EInspectStep.MoveCassetteToInspectPos },
                new InspectStepItem() { InspectStep = EInspectStep.RemoveInspectWafer },
            };
        }

        #endregion

        #region Public Function


        /// <summary>
        /// 初始化状态
        /// </summary>
        public void InitialStatus()
        {
            foreach (var item in _inspectOpMonitorList)
            {
                item.InspectOpStatus = EInspectOpStatus.Standby;
            }
        }

        /// <summary>
        /// 添加事件监控
        /// </summary>
        public void AttachStatusMonitor()
        {
            OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.PropertyChanged -= SDC_DATA_Struct_Block_PropertyChanged;
            OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.PropertyChanged += SDC_DATA_Struct_Block_PropertyChanged;
        }

        /// <summary>
        /// 解除事件监控
        /// </summary>
        public void DetachStatusMonitor()
        {
            OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.PropertyChanged -= SDC_DATA_Struct_Block_PropertyChanged;
        }

        /// <summary>
        /// 检测预约（当前加工片进行料检测）
        /// </summary>
        public void InspectAppointment()
        {
            _plcControler.InspectAppointment();
        }

        /// <summary>
        /// 归还料片后继续加工
        /// </summary>
        public void ReturnWaferAndContinue()
        {
            _plcControler.ReturnWaferAndContinue();
        }

        /// <summary>
        /// 检查时继续加工
        /// </summary>
        public void ContinueWithoutReturnWafer()
        {
            _plcControler.ContinueWithoutReturnWafer();
        }

        /// <summary>
        /// 移动料片至检查层位置
        /// </summary>
        public void MoveCassetteToInspectPos()
        {
            _plcControler.MoveCassetteToInspectPos();
        }

        /// <summary>
        /// 移除检查层料片信息
        /// </summary>
        public void RemoveInspectWafer()
        {
            _plcControler.RemoveInspectWafer();
        }

        #endregion

        #region Private Function

        /// <summary>
        /// 创建单例对象
        /// </summary>
        [MethodImpl(MethodImplOptions.Synchronized)]
        private static void CreateInstance()
        {
            if (_instance is null)
            {
                _instance = new InspectOperationManager();
            }
        }

        /// <summary>
        /// PLC事件监控
        /// </summary>
        /// <param name="sender">ui对象</param>
        /// <param name="e">参数</param>
        private void SDC_DATA_Struct_Block_PropertyChanged(object sender, System.ComponentModel.PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_247))
            {
                if(OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_247)
                {
                    SetStepStatus(EInspectStep.InspectAppointment, EInspectOpStatus.Done);
                }
            }
            else if (e.PropertyName == nameof(OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_248))
            {
                if (OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_248)
                {
                    SetStepStatus(EInspectStep.ReturnWaferAndContinue, EInspectOpStatus.Done);
                }
            }
            else if (e.PropertyName == nameof(OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_249))
            {
                if (OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_249)
                {
                    SetStepStatus(EInspectStep.ContinueWithoutReturnWafer, EInspectOpStatus.Done);
                }
            }
            else if (e.PropertyName == nameof(OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_250))
            {
                if (OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_250)
                {
                    SetStepStatus(EInspectStep.MoveCassetteToInspectPos, EInspectOpStatus.Done);
                }
            }
            else if (e.PropertyName == nameof(OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_252))
            {
                if (OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_252)
                {
                    SetStepStatus(EInspectStep.RemoveInspectWafer, EInspectOpStatus.Done);
                }
            }
        }

        /// <summary>
        /// 设置单步操作步骤状态，若不存在则设置失败
        /// </summary>
        /// <param name="step">选择步骤</param>
        /// <param name="status">设置状态</param>
        private void SetStepStatus(EInspectStep step, EInspectOpStatus status)
        {
            var item = _inspectOpMonitorList.Find(w => w.InspectStep == step);

            if (item != null)
            {
                item.InspectOpStatus = status;
            }
        }

        /// <summary>
        /// 确认是否存在单步操作执行中
        /// </summary>
        /// <returns>允许执行</returns>
        private bool IsExistOtherStepStatus(out EInspectStep step)
        {
            step = EInspectStep.Default;

            var item = _inspectOpMonitorList.Find(w => w.InspectOpStatus == EInspectOpStatus.Excuting);

            if (item != null)
            {
                step = item.InspectStep;
                return false;
            }

            return true;
        }

        /// <summary>
        /// 料片检测步骤
        /// </summary>
        private enum EInspectStep
        {
            /// <summary>
            /// 默认步骤
            /// </summary>
            Default,

            /// <summary>
            /// 检测预约（当前加工片进行料检测）
            /// </summary>
            InspectAppointment,

            /// <summary>
            /// 归还料片后继续加工
            /// </summary>
            ReturnWaferAndContinue,

            /// <summary>
            /// 检查时继续加工
            /// </summary>
            ContinueWithoutReturnWafer,

            /// <summary>
            /// 移动料片至检查层位置
            /// </summary>
            MoveCassetteToInspectPos,

            /// <summary>
            /// 移除检查层料片信息
            /// </summary>
            RemoveInspectWafer,
        }

        /// <summary>
        /// 单步操作执行状态
        /// </summary>
        private enum EInspectOpStatus
        {
            /// <summary>
            /// 待机
            /// </summary>
            Standby,

            /// <summary>
            /// 执行中
            /// </summary>
            Excuting,

            /// <summary>
            /// 已完成
            /// </summary>
            Done,
        }

        /// <summary>
        /// 手动操作步骤
        /// </summary>
        private class InspectStepItem
        {
            public EInspectStep InspectStep { get; set; }

            public EInspectOpStatus InspectOpStatus { get; set; } = EInspectOpStatus.Standby;
        }

        #endregion
    }
}
