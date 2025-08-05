using Maxwell.SemiFramework.Data.ProcessData;
using Maxwell.SemiFramework.Data.Recipes;
using Maxwell.SemiFramework.Data.SemiTermDef;
using Maxwell.SemiFramework.Models.Events;
using Maxwell.SemiFramework.Models.FullAutoMotion.Interfaces;
using Maxwell.SemiFramework.Models.Helper;
using MaxwellFramework.Core.Interfaces;
using MwFramework.ManagerService;
using MXSDC2023.BLL.DeviceOperator;
using MXSDC2023.BLL.ParameterOperator;
using MXSDC2023.BLL.Process.Cutting;
using MXSDC2023.Common;
using MXSDC2023.Models.ProcessData;
using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace MXSDC2023.BLL.SemiFramework
{
    /// <summary>
    /// 获取加工中所需要的参数
    /// </summary>
    [Export(typeof(IGetProcessPara))]
    public class SemiGetProcessPara : IGetProcessPara
    {
        private ProcessTempData _processTempData;

        private IParamList _paramList;

        public SemiGetProcessPara(ProcessTempData processTempData, IParameterManager paraManager)
        {
            _processTempData = processTempData;
            _paramList = paraManager as IParamList;
        }

        /// <summary>
        /// 判断当前对准时间是否超过额定时间
        /// </summary>
        /// <returns>false:对准时间超过额定时间 true:对准时间小于额定时间</returns>
        public bool CheckAlignTimeLimit()
        {
            try
            {
                double alignTimeLimit = SDCManager.Instance.ParamterManager.Parameter.AlignInfoItem.AlignLimitSeconds;

                if (_processTempData.AlignRealTime > alignTimeLimit)
                {
                    return false;
                }

                return true;
            }
            catch(Exception ex)
            {
                LogService.LogInfoException(ex, false);
                return false;
            }
        }

        /// <summary>
        /// 获取对位延时时间
        /// </summary>
        /// <param name="cameraName">相机ID</param>
        /// <returns>对位延迟时间ms</returns>
        public int GetAlignDelayMillisecond(string cameraName)
        {
            return ParameterManager.Instance.Parameter.EquipmentParameter.AlignOtherItem.DelayTime;
        }

        /// <summary>
        /// 判断对准流程对焦功能是否启用
        /// </summary>
        /// <returns>true:启用 false:不启用</returns>
        public bool GetAlignFocusFuncUsed()
        {
            return ParameterManager.Instance.Parameter.FunctionSelectParameter.Item.AlignAutoFocus;
        }

        /// <summary>
        /// 获取对位参数配方
        /// </summary>
        /// <returns>对位配方参数对象</returns>
        public AlignInfoRecipe GetAlignInfoRecipe()
        {
            return ParameterManager.Instance.Parameter.AlignInfoItem;
        }

        /// <summary>
        /// 获取转面角度限制
        /// </summary>
        /// <returns>CH2与CH1的角度差</returns>
        public double GetCHAngleOffsetLimit()
        {
            return ParameterManager.Instance.Parameter.UserDefine.Item.AngleLimitate;
        }

        /// <summary>
        /// 获取边缘识别模板路径
        /// </summary>
        /// <returns>边缘识别模板路径</returns>
        public string GetEdgePatternModelPath()
        {
            return AppDomain.CurrentDomain.BaseDirectory + "CalibData";
        }

        /// <summary>
        /// 获取边缘识别重试次数
        /// </summary>
        /// <returns>边缘识别重试次数</returns>
        public double GetEdgePatternRetryStep()
        {
            return SDCManager.Instance.ParamterManager.Parameter.AlignInfoItem.AutoRetryTimes;
        }

        /// <summary>
        /// 获取高倍调整重试次数配置
        /// </summary>
        /// <param name="retryCount">高倍调整重试次数</param>
        public void GetHighAngleRetryConfig(out int retryCount)
        {
            retryCount = SDCManager.Instance.ParamterManager.Parameter.AlignInfoItem.AutoRetryTimes;
        }

        /// <summary>
        /// 判断是否为空跑
        /// </summary>
        /// <returns>是否为空跑</returns>
        public bool GetIfDryRun()
        {
            return false;
        }

        /// <summary>
        /// 判断是否需要保存图片
        /// </summary>
        /// <param name="alignType">所属对位流程</param>
        /// <param name="isError">是否为异常</param>
        /// <param name="dir">图片保存路径</param>
        /// <returns>是否需要保存图片</returns>
        public bool GetIfSaveImage(EImageAlignType alignType, bool isError, out string dir)
        {
            dir = string.Empty;

            if (alignType == EImageAlignType.EdgePattern)
            {
                if (isError && ParameterManager.Instance.Parameter.EquipmentParameter.AlignOtherItem.IsPatternErrorSaveImage)
                {
                    string dateTime = DateTime.Now.ToString("yyyy-MM-dd");
                    dir = "D:\\EdgeErrorImage\\" + dateTime;

                    return true;
                }
            }
            else if (alignType == EImageAlignType.LowAnglePattern)
            {
                if (isError && ParameterManager.Instance.Parameter.EquipmentParameter.AlignOtherItem.IsPatternErrorSaveImage)
                {
                    string dateTime = DateTime.Now.ToString("yyyy-MM-dd");
                    dir = "D:\\LowErrorImage\\" + dateTime;

                    return true;
                }
            }
            else if (alignType == EImageAlignType.HighAnglePattern)
            {
                if (isError)
                {
                    if (ParameterManager.Instance.Parameter.EquipmentParameter.AlignOtherItem.IsPatternErrorSaveImage)
                    {
                        string dateTime = DateTime.Now.ToString("yyyy-MM-dd");
                        dir = "D:\\HighErrorImage\\" + dateTime;

                        return true;
                    }
                }
                else
                {
                    if (ParameterManager.Instance.Parameter.EquipmentParameter.AlignOtherItem.IsHighAlignSaveImage)
                    {
                        string dateTime = DateTime.Now.ToString("yyyy-MM-dd");
                        dir = "D:\\HighImage\\" + dateTime;

                        return true;
                    }
                }
            }

            else if (alignType == EImageAlignType.StepConfirm)
            {
                string dateTime = DateTime.Now.ToString("yyyy-MM-dd");
                dir = "D:\\StepConfirmImage\\" + dateTime;

                return true;
            }

            return false;
        }

        /// <summary>
        /// 获取日志缩略图路径
        /// </summary>
        /// <param name="dir">文件夹路径</param>
        public void GetLogImagePath(out string dir)
        {
            string dateTime = DateTime.Now.ToString("yyyy-MM-dd");
            dir = "D:\\AlignLogImage\\" + dateTime;
        }

        /// <summary>
        /// 获取低倍调整重试配置
        /// </summary>
        /// <param name="retryCount">低倍重试次数</param>
        /// <param name="sprialStep">九宫格重试间隔</param>
        public void GetLowAngleRetryConfig(out int retryCount, out double sprialStep)
        {
            retryCount = SDCManager.Instance.ParamterManager.Parameter.AlignInfoItem.AutoRetryTimes;
                //ParameterManager.Instance.Parameter.UserDefine.Item.RetryCount;

            sprialStep = 0.5;//暂无参数设置界面
        }

        /// <summary>
        /// 获取自动对焦流程步骤跳转序号
        /// </summary>
        /// <param name="imageAlignType">对位步骤</param>
        /// <returns>步骤序号</returns>
        public int GetReFocusProcessIndex(EImageAlignType imageAlignType)
        {
            if (imageAlignType == EImageAlignType.HighAnglePattern)
            {
                return 2;
            }
            else if (imageAlignType == EImageAlignType.StepConfirm)
            {
                return 3;
            }
            else
            {
                return 1;
            }
        }

        /// <summary>
        /// 获取指定角度下晶圆中心位置
        /// </summary>
        /// <param name="angle">当前角度</param>
        /// <param name="waferCenter">晶圆中心</param>
        /// <param name="radius">半径</param>
        public void GetWaferCircleData(double angle, out Point waferCenter, out double radius)
        {
            waferCenter = Algorithm.Instance.GetPlateRotateCenterRealPos();
            radius = 150;

            if (ParameterManager.Instance.Parameter.RecipeInfoItem != null)
            {
                radius = ParameterManager.Instance.Parameter.RecipeInfoItem.ODiameter / 2;
            }
        }

        /// <summary>
        /// 获取晶圆信息配方参数
        /// </summary>
        /// <returns>晶圆参数</returns>
        public WaferInfoRecipe GetWaferInfoRecipe()
        {
            return ParameterManager.Instance.Parameter.WaferInfoItem;
        }

        /// <summary>
        /// 刷新行业平台封装步骤中使用的数据
        /// </summary>
        /// <param name="procedureData">加工数据</param>
        public void RefreshAlignProcedureData(AlignProcedureData procedureData)
        {
            //更新低倍Offset数据
            foreach (var item in procedureData.ChannelAngleList)
            {
                var channelItem = SDCManager.Instance.ParamterManager.Parameter.WaferInfoItem.ChannelInfoItemList.Find(w => w.WaferChannel == item.ChannelType);

                if (channelItem != null)
                {
                    channelItem.AngleOffset = item.ChannelAngle - channelItem.Angle;
                }

                double refLineX = item.RefPointX + SDCManager.Instance.ParamterManager.Parameter.AlignInfoItem.HighAngleAlignInfoItem.HighAngleCHInfoItemCollection.Find(w => w.CurrentCH == item.ChannelType).XOffsetToStreetCenter;
                double refLineY = item.RefPointY + SDCManager.Instance.ParamterManager.Parameter.AlignInfoItem.HighAngleAlignInfoItem.HighAngleCHInfoItemCollection.Find(w => w.CurrentCH == item.ChannelType).YOffsetToStreetCenter;

                SDCManager.Instance.SetCHFirstPos(item.ChannelType, new Point(refLineX, refLineY), true);

                SDCManager.Instance.ProcessData.SetCHScore(item.ChannelType, item.PatternScore);

                var cutHelper = IoC.Get<CutHelper>();

                cutHelper.CutPosData.UpdateCHCutlineData(true, new CHCutlineData()
                {
                    ChannelType = item.ChannelType,
                    FirstLineX = refLineX,
                    FirstLineY = refLineY,
                });

                cutHelper.CutPosData.UpdateCHAlignData(item.ChannelType, new Point(refLineX, refLineY));
            }

            if (SDCManager.Instance.ParamterManager.Parameter.RecipeInfoItem.CutMode == Models.EnumType.CutMode.Sub_Index)
            {
                //处理CH3 CH4对准数据
                if (SDCManager.Instance.ParamterManager.Parameter.Sub_IndexItem.CH3Parameter.BindingCH == "CH1")
                {
                    RefreshChannelData(procedureData.ChannelAngleList.Find(w => w.ChannelType == EChannelType.CH1), EChannelType.CH3);
                }
                else if (SDCManager.Instance.ParamterManager.Parameter.Sub_IndexItem.CH3Parameter.BindingCH == "CH2")
                {
                    RefreshChannelData(procedureData.ChannelAngleList.Find(w => w.ChannelType == EChannelType.CH2), EChannelType.CH3);
                }

                if (SDCManager.Instance.ParamterManager.Parameter.Sub_IndexItem.CH4Parameter.BindingCH == "CH1")
                {
                    RefreshChannelData(procedureData.ChannelAngleList.Find(w => w.ChannelType == EChannelType.CH1), EChannelType.CH4);
                }
                else if (SDCManager.Instance.ParamterManager.Parameter.Sub_IndexItem.CH4Parameter.BindingCH == "CH2")
                {
                    RefreshChannelData(procedureData.ChannelAngleList.Find(w => w.ChannelType == EChannelType.CH2), EChannelType.CH4);
                }
            }

            SDCManager.Instance.ProcessData.LowAngleAdjustScore = procedureData.LowAnglePatternScore;

            SDCManager.Instance.ProcessData.SetLowCalibOffset(procedureData.LowAngleOffsetX, procedureData.LowAngleOffsetY);

            SDCManager.Instance.ProcessData.SetAlignPath(procedureData.CH1AlignImagePath, procedureData.CH2AlignImagePath);

            //修正完角度后需保存
            _paramList.Write(SDCManager.Instance.ParamterManager.Parameter.WaferInfoItem);
        }

        public bool SetSemiLightIntensity(MwLight mwLight, int intensity)
        {
            return MXSDC2023.BLL.DeviceOperator.DeviceManager.Instance.SetSemiLightIntensity(mwLight, intensity);
        }

        private void RefreshChannelData(ChannelAngleData item, EChannelType subIndexChannel)
        {
            if (item == null)
                return;

            var channelItem = SDCManager.Instance.ParamterManager.Parameter.WaferInfoItem.ChannelInfoItemList.Find(w => w.WaferChannel == subIndexChannel);

            if (channelItem != null)
            {
                channelItem.AngleOffset = item.ChannelAngle - channelItem.Angle;
            }

            double refLineX = item.RefPointX + SDCManager.Instance.ParamterManager.Parameter.AlignInfoItem.HighAngleAlignInfoItem.HighAngleCHInfoItemCollection.Find(w => w.CurrentCH == item.ChannelType).XOffsetToStreetCenter;
            double refLineY = item.RefPointY + SDCManager.Instance.ParamterManager.Parameter.AlignInfoItem.HighAngleAlignInfoItem.HighAngleCHInfoItemCollection.Find(w => w.CurrentCH == item.ChannelType).YOffsetToStreetCenter;

            SDCManager.Instance.SetCHFirstPos(subIndexChannel, new Point(refLineX, refLineY), true);

            SDCManager.Instance.ProcessData.SetCHScore(subIndexChannel, item.PatternScore);

            var cutHelper = IoC.Get<CutHelper>();

            cutHelper.CutPosData.UpdateCHCutlineData(true, new CHCutlineData()
            {
                ChannelType = subIndexChannel,
                FirstLineX = refLineX,
                FirstLineY = refLineY,
            });

            cutHelper.CutPosData.UpdateCHAlignData(subIndexChannel, new Point(refLineX, refLineY));
        }
    }
}
