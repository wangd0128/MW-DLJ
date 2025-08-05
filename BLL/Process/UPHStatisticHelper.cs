using MaxwellFramework.Core.Attributes;
using MXSDC2023.BLL.Process.Cutting;
using MXSDC2023.Common;
using MXSDC2023.Models.EnumType;
using MXSDC2023.Models.Parameter;
using MXSDC2023.Models.Parameter.System;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace MXSDC2023.BLL.Process
{
    /// <summary>
    /// UPH统计辅助类
    /// </summary>
    [Singleton]
    public class UPHStatisticHelper
    {
        private SDCParameter _sdcParameter;
        private CutHelper _cutHelper;

        /// <summary>
        /// 当次加工加工晶圆数
        /// </summary>
        private int _processLayerCount = 0;

        /// <summary>
        /// 当次加工加工晶圆编号
        /// </summary>
        private int _processCHCounter = 0;

        /// <summary>
        /// 是否是首次进行统计
        /// </summary>
        public bool IsInitialStatistics { get; set; } = true;

        /// <summary>
        /// 加工完成产品数
        /// </summary>
        public int ProcessedCounter { get; set; } = 0;

        private bool _isInitialCutStatistics = true;

        private bool _isInitialProcessTime = true;

        /// <summary>
        /// intialize function
        /// </summary>
        public UPHStatisticHelper()
        {
            _sdcParameter = SDCManager.Instance.ParamterManager.Parameter;
            _cutHelper = IoC.Get<CutHelper>();
        }

        /// <summary>
        /// 开启全自动加工计时统计计算预期加工完成时间
        /// </summary>
        public void StartStatistics()
        {
            IsInitialStatistics = false;
            _isInitialProcessTime = true;

            _sdcParameter = SDCManager.Instance.ParamterManager.Parameter;

            _sdcParameter.UPHStatisticsParameter.Item.ProcessStartTime = DateTime.Now;

            var processLayerList = SDCManager.Instance.DeviceManager.CassetteControl.CassetteFloorStatusCollection.FindAll(w => w != Device.PLC.FloorStatus.未选择 && w != Device.PLC.FloorStatus.无料片);

            _processLayerCount = processLayerList.Count;

            _processCHCounter = 0;

            if (_sdcParameter.RecipeInfoItem.CutMode == CutMode.Sub_Index)
            {
                if (_sdcParameter.Sub_IndexItem.CH1Parameter.EnableCH)
                {
                    _processCHCounter++;
                }

                if (_sdcParameter.Sub_IndexItem.CH2Parameter.EnableCH)
                {
                    _processCHCounter++;
                }

                if (_sdcParameter.Sub_IndexItem.CH3Parameter.EnableCH && _sdcParameter.Sub_IndexItem.CH1Parameter.BindingCH == "None")
                {
                    _processCHCounter++;
                }

                if (_sdcParameter.Sub_IndexItem.CH4Parameter.EnableCH && _sdcParameter.Sub_IndexItem.CH1Parameter.BindingCH == "None")
                {
                    _processCHCounter++;
                }
            }
            else
            {
                _processCHCounter = 2;
            }
        }

        /// <summary>
        /// 预估加工时间
        /// </summary>
        public void EstimateProcessTime()
        {
            try
            {
                if (!_isInitialProcessTime)
                    return;

                _isInitialProcessTime = false;

                //计算单片对位时间
                double alignTime = _sdcParameter.FunctionSelectParameter.Item.AlignIsWork ? CalAlignTimeMilliSeconds() : 0;

                //计算单片切割时间
                double cutTime = _sdcParameter.FunctionSelectParameter.Item.CutIsWork ? CalCuttingTimeMilliSecond() : 0;

                //计算单片清洗时间
                double cleanTime = _sdcParameter.FunctionSelectParameter.Item.CleanIsWork ? CalCleanTimeMilliSecond() : 0;

                double totalTime = alignTime + cutTime + cleanTime + 5 * 1000;

                _sdcParameter.UPHStatisticsParameter.Item.ProcessEndTime = _sdcParameter.UPHStatisticsParameter.Item.ProcessStartTime.AddMilliseconds(totalTime * _processLayerCount);
            }
            catch(Exception)
            {

            }
        }

        /// <summary>
        /// 记录切割开始时间 推算切割完成时间
        /// </summary>
        public void EstimateCuttingTime()
        {
            try
            {
                if (!_isInitialCutStatistics)
                    return;

                _isInitialCutStatistics = false;

                _sdcParameter.UPHStatisticsParameter.Item.CuttingStartTime = DateTime.Now;

                //计算单片切割时间
                double cutTime = _sdcParameter.FunctionSelectParameter.Item.CutIsWork ? CalCuttingTimeMilliSecond() : 0;

                _sdcParameter.UPHStatisticsParameter.Item.CuttingEndTime = _sdcParameter.UPHStatisticsParameter.Item.CuttingStartTime.AddMilliseconds(cutTime);
            }
            catch(Exception)
            {

            }
        }

        /// <summary>
        /// 当前片完成后终止当前片计时
        /// </summary>
        public void TerminateCuttingTime()
        {
            _isInitialCutStatistics = true;
        }

        public void CounterCutProcessRate(double rate)
        {
            _processLayerCount = _processLayerCount == 0 ? 1 : _processLayerCount;

            _sdcParameter.UPHStatisticsParameter.Item.CuttingProgressRate = rate;

            _sdcParameter.UPHStatisticsParameter.Item.ProcessRatePercent = rate / _processLayerCount + 100 / _processLayerCount * ProcessedCounter;
        }

        /// <summary>
        /// 预估对位所需时间（主要考虑精拉直与步进确认）
        /// </summary>
        /// <param name="offsetTime">补偿时间</param>
        /// <returns>对位所需时间</returns>
        private double CalAlignTimeMilliSeconds(int offsetTime = 0)
        {
            try
            {
                double diameter = _sdcParameter.RecipeInfoItem.ODiameter;
                double percent = _sdcParameter.AlignInfoItem.ThetaAdjustXAmplitudePercent;

                double range = diameter * percent;

                //获取轴速度
                double axisXSpeed = SDCManager.Instance.DeviceManager.PLCControler.GetAxisXSpeed();

                //计算轴运动耗时s 单次识别平均10ms
                double alignTime = range / axisXSpeed * 1000 + 20;

                //单CH拉直*3 步进确认*2
                return alignTime * _processCHCounter * (3 + 2);
            }
            catch (Exception ex)
            {
                LogService.LogInfoException(ex);
                return 0;
            }
        }

        /// <summary>
        /// 预估切割所需时间(ms)
        /// </summary>
        /// <returns>切割所需时间</returns>
        private double CalCuttingTimeMilliSecond()
        {
            try
            {
                double cutAllTime = 0;

                for (int i = 0; i < _cutHelper.CutCmdData.Count; i++)
                {
                    var z1CutInfo = _cutHelper.CutCmdData[i].Z1Info;
                    var z2CutInfo = _cutHelper.CutCmdData[i].Z2Info;
                    var z1CutTime = z1CutInfo.Enable ? Math.Abs(z1CutInfo.CuttingStopX - z1CutInfo.CuttingStartX) / _cutHelper.CutCmdData[i].Speed : 0;
                    var z2CutTime = z2CutInfo.Enable ? Math.Abs(z2CutInfo.CuttingStopX - z2CutInfo.CuttingStartX) / _cutHelper.CutCmdData[i].Speed : 0;
                    var cutTime = Math.Max(z1CutTime, z2CutTime);
                    /*todo：暂定kerf 30s target 10s  磨刀时间与IndexCheck时间动态加*/
                    var z1kerfTime = z1CutInfo.Enable && z1CutInfo.KerfCheckEnable ? 30 : 0;
                    var z2kerfTime = z2CutInfo.Enable && z2CutInfo.KerfCheckEnable ? 30 : 0;
                    var z1targetTime = z1CutInfo.Enable && z1CutInfo.TargetCheckEnable ? 10 : 0;
                    var z2targetTime = z2CutInfo.Enable && z2CutInfo.TargetCheckEnable ? 10 : 0;
                    var z1ncs = z1CutInfo.Enable && z1CutInfo.NCSEnable ? 15 : 0;
                    var z2ncs = z2CutInfo.Enable && z2CutInfo.NCSEnable ? 15 : 0;
                    var moveTime = 3; //轴移动时间与加减速时间算3s;
                    cutAllTime += cutTime + z1kerfTime + z2kerfTime + z1targetTime + z2targetTime + Math.Max(z1ncs, z2ncs) + moveTime;
                }

                return cutAllTime * _processCHCounter * 1000;
            }
            catch (Exception ex)
            {
                LogService.LogInfoException(ex);
                return 0;
            }
        }

        /// <summary>
        /// 预估清洗所需时间(ms)
        /// </summary>
        /// <returns>切割所需时间</returns>
        private double CalCleanTimeMilliSecond()
        {
            try
            {
                double cleanTime = 0;

                if (!_sdcParameter.RecipeInfoItem.IsGeneralCutWash)
                {
                    cleanTime = _sdcParameter.CleaningRecipeItem.WashRecipeItem.WashingTime + _sdcParameter.CleaningRecipeItem.WashRecipeItem.RinsingTime + _sdcParameter.CleaningRecipeItem.WashRecipeItem.DryingRPM;
                }
                else
                {
                    cleanTime = _sdcParameter.WashSetting.Item.WashSetUpItem.WashingTime + _sdcParameter.WashSetting.Item.WashSetUpItem.RinsingTime + _sdcParameter.WashSetting.Item.WashSetUpItem.DryingRPM;
                }

                return cleanTime * 1000;
            }
            catch (Exception ex)
            {
                LogService.LogInfoException(ex);
                return 0;
            }
        }
    }
}
