using MaxWellData;
using MXSDC2023.BLL;
using MXSDC2023.Common;
using MXSDC2023.Models.EnumType;
using MXSDC2023.Models.Parameter;
using MXSDC2023.Models.Parameter.System;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace MXSDC2023.Device.PLC
{
    /// <summary>
    /// PLC三色灯控制
    /// </summary>
    public class SignalLampControler
    {

        #region Fields
        /// <summary>
        /// 设备状态
        /// </summary>
        private IndicatorItem _indicatorItem = null;

        private SDCParameter _sdcParameter = null;

        #endregion

        #region Propertys
        #endregion

        #region Initialize Function
        public SignalLampControler()
        {
            
        }
        #endregion

        #region Public Function

       
        /// <summary>
        /// 复位状态
        /// </summary>
        public void ResetStatus()
        {
            try
            {
                if (ProjectStaticResources.IsDemo)
                {
                    return;
                }
                if (_indicatorItem == null)
                    return;
                SetStatus(_indicatorItem);

            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        /// <summary>
        /// 待机
        /// </summary>
        public void SetIdle()
        {
            _sdcParameter = SDCManager.Instance.ParamterManager.Parameter;
            IndicatorItem item = _sdcParameter.StatusIndicatorParameter.Item.Idle;
            SetStatus(item);
        }

        /// <summary>
        /// 手动切割
        /// </summary>
        public void SetManualCut()
        {
            _sdcParameter = SDCManager.Instance.ParamterManager.Parameter;
            IndicatorItem item = _sdcParameter.StatusIndicatorParameter.Item.ManualCut;
            SetStatus(item);
            _indicatorItem = item;
        }

        /// <summary>
        /// 手动对准
        /// </summary>
        public void SetManualAlignment()
        {
            _sdcParameter = SDCManager.Instance.ParamterManager.Parameter;
            IndicatorItem item = _sdcParameter.StatusIndicatorParameter.Item.ManualAlignment;
            SetStatus(item);
            _indicatorItem = item;
        }

        /// <summary>
        /// 全自动
        /// </summary>
        public void SetFullAuto()
        {
            _sdcParameter = SDCManager.Instance.ParamterManager.Parameter;
            IndicatorItem item = _sdcParameter.StatusIndicatorParameter.Item.FullAuto;
            SetStatus(item);
            _indicatorItem = item;
        }

        /// <summary>
        /// 切割暂停
        /// </summary>
        public void SetCuttingPause()
        {
            _sdcParameter = SDCManager.Instance.ParamterManager.Parameter;
            IndicatorItem item = _sdcParameter.StatusIndicatorParameter.Item.CuttingPause;
            SetStatus(item);
            _indicatorItem = item;
        }

        /// <summary>
        /// 工艺完成
        /// </summary>
        public void SetCompleteOfProcess()
        {
            try
            {
                _sdcParameter = SDCManager.Instance.ParamterManager.Parameter;
                IndicatorItem item = _sdcParameter.StatusIndicatorParameter.Item.CompleteOfProcess;
                SetStatus(item);
                _indicatorItem = item;
            }
            catch (Exception ex)
            {
                LogService.LogDebugInfo(ex.ToString());
            }
        }

        /// <summary>
        /// 呼叫操作员
        /// </summary>
        public void SetOperatorCall()
        {
            _sdcParameter = SDCManager.Instance.ParamterManager.Parameter;
            IndicatorItem item = _sdcParameter.StatusIndicatorParameter.Item.OperatorCall;
            SetStatus(item);
        }

        /// <summary>
        /// 切割报警
        /// </summary>
        public void SetCuttingAlarm()
        {
            _sdcParameter = SDCManager.Instance.ParamterManager.Parameter;
            IndicatorItem item = _sdcParameter.StatusIndicatorParameter.Item.CuttingAlarm;
            SetStatus(item);
        }

        /// <summary>
        /// 报警处理中
        /// </summary>
        public void SetAlarmHandle()
        {
            _sdcParameter = SDCManager.Instance.ParamterManager.Parameter;
            if (ProjectStaticResources.IsDemo)
            {
                return;
            }
            int state = (int)OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.Recipe_9;

            if (state == _sdcParameter.StatusIndicatorParameter.Item.CuttingAlarm.GetSettingValue())
            {
                OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("Recipe_9", 256);
            }
            else if (state == _sdcParameter.StatusIndicatorParameter.Item.CompleteOfProcess.GetSettingValue())
            {
                SetIdle();
            }
        }

        public void SetStatus(IndicatorItem item)
        {
            if (ProjectStaticResources.IsDemo)
            {
                return;
            }
            int value = item.GetSettingValue();
            OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("Recipe_9", value);
        }


        #endregion

        #region Private Function
        #endregion

        #region Destruct Function

        #endregion 
    }
}
