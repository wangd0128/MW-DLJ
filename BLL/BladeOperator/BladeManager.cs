using MaxwellFramework.Core.Interfaces;
using MwFramework.ManagerService;
using MXSDC2023.BLL.DeviceOperator;
using MXSDC2023.Models.Parameter.System;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using Stylet;
using MXSDC2023.Models.EnumType;
using MXSDC2023.Models.Parameter.System.BladeAbout;
using System.Collections.ObjectModel;
using MessageBox = MaxwellControl.Controls.MessageBox;
using System.Windows;
using System.Windows.Controls;
using MXSDC2023.Models.Parameter;
using MXSDC2023.BLL.ParameterOperator;
using MXSDC2023.Common;
using System.Collections;
using System.Data.Common;

namespace MXSDC2023.BLL.BladeOperator
{
    /// <summary>
    /// 刀片管理
    /// (状态、数据、操作)
    /// </summary>
    public class BladeManager : PropertyChangedBase
    {
        #region field
        private static BladeManager _instance;

        /// <summary>
        /// 平台参数服务
        /// </summary>
        private IParamList _paraService;

        /// <summary>
        /// 参数
        /// </summary>
        private SDCParameter _parameter = null;
        #endregion

        #region propertys

        /// <summary>
        /// 单例对象
        /// </summary>
        public static BladeManager Instance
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


        /// <summary>
        /// Z1刀片信息
        /// </summary>
        public BladeInfoItem Z1BladeInfoItem
        {
            get { return this._parameter.BladeInfoParameter.Item.Z1BladeInfoItem; }
            set
            {
                this._parameter.BladeInfoParameter.Item.Z1BladeInfoItem = value;
                NotifyOfPropertyChange(nameof(Z1BladeInfoItem));
            }
        }

        /// <summary>
        /// Z2刀片信息
        /// </summary>
        /// 
        public BladeInfoItem Z2BladeInfoItem
        {
            get { return this._parameter.BladeInfoParameter.Item.Z2BladeInfoItem; }
            set
            {
                this._parameter.BladeInfoParameter.Item.Z2BladeInfoItem = value;
                NotifyOfPropertyChange(nameof(Z2BladeInfoItem));
            }
        }


        /// <summary>
        /// 标识刀具是否正在进行基准线校准
        /// 
        /// 仅用于区分常规切割完成通知与基准线校准切割完成通知
        /// </summary>
        public bool IsBladeBaselineCalibing { get; set; } = false;

        #endregion

        #region Initialize function

        /// <summary>
        /// 构造函数
        /// </summary>
        private BladeManager()
        {
            this._paraService = IoC.Get<IParameterManager>() as IParamList;
            this._parameter = ParameterManager.Instance.Parameter;
        }
        #endregion

        #region public function

        /// <summary>
        /// 更新刀片切割信息
        /// </summary>
        /// <param name="z1">主轴类型</param>
        /// <param name="cuttingStartX">开始切割位置</param>
        /// <param name="cuttingStopX">结束切割位置</param>
        public void UpdateBaldeCutLine(MainAxis z1, float cuttingStartX, float cuttingStopX)
        {
            double cutLength = Math.Abs(cuttingStartX - cuttingStopX) / 1000;

            //更新统计
            if (z1 == MainAxis.Z1)
            {
                //新装刀片
                Z1BladeInfoItem.CumulativeCutLength += cutLength;
                Z1BladeInfoItem.CumulativeCutLines += 1;

                //测高
                Z1BladeInfoItem.CumulativeCutLengthSetup += cutLength;
                Z1BladeInfoItem.CumulativeCutLinesSetup += 1;

                //清零
                Z1BladeInfoItem.CumulativeCutLengthReset += cutLength;
                Z1BladeInfoItem.CumulativeCutLinesReset += 1;

                //磨刀
                Z1BladeInfoItem.CumulativeCutLengthLastSharpen += cutLength;
                Z1BladeInfoItem.CumulativeCutLinesLastSharpen += 1;
            }

            if (z1 == MainAxis.Z2)
            {
                //新装刀片
                Z2BladeInfoItem.CumulativeCutLength += cutLength;
                Z2BladeInfoItem.CumulativeCutLines += 1;

                //测高
                Z2BladeInfoItem.CumulativeCutLengthSetup += cutLength;
                Z2BladeInfoItem.CumulativeCutLinesSetup += 1;

                //清零
                Z2BladeInfoItem.CumulativeCutLengthReset += cutLength;
                Z2BladeInfoItem.CumulativeCutLinesReset += 1;

                //磨刀
                Z2BladeInfoItem.CumulativeCutLengthLastSharpen += cutLength;
                Z2BladeInfoItem.CumulativeCutLinesLastSharpen += 1;
            }

            //持久化
            _parameter.BladeInfoParameter.Write();
        }

        /// <summary>
        /// 更新刀片刀刃必须量
        /// </summary>
        /// <param name="mainAxis">轴类型</param>
        /// <param name="thickness">加工物体总厚度</param>
        /// <param name="highValue">刀高</param>
        public void UpdateBladeNecessaryLength(MainAxis mainAxis, double thickness, double highValue)
        {
            if (mainAxis == MainAxis.Z1)
            {
                Z1BladeInfoItem.BladeLimit = thickness + _parameter.BladeSetupParameter.SetupParameter.ClearanceBetweenFlangeAndSurface - highValue;
            }
            else
            {
                Z2BladeInfoItem.BladeLimit = thickness + _parameter.BladeSetupParameter.SetupParameter.ClearanceBetweenFlangeAndSurface - highValue;
            }

            _parameter.BladeInfoParameter.Write();
        }

        /// <summary>
        /// 刀片是否可以使用
        /// </summary>
        /// <param name="mainAxis">轴类型</param>
        /// <param name="bladeLimit">刀刃必须量</param>
        /// <param name="secondConfirmAction">二次确认动作</param>
        /// <returns>允许/禁止</returns>
        public bool CanBladeAxisUse(MainAxis mainAxis, double? bladeLimit = null, Func<string, bool> secondConfirmAction = null)
        {
            if (mainAxis == MainAxis.Z1)
            {
                if (!_parameter.FunctionSelectParameter.Item.Axis_Main_1IsWork)
                {
                    LogService.LogShowString("主轴1状态未开启");
                    return false;
                }

                if (Z1BladeInfoItem.Broken != SensorState.Intact)
                {
                    LogService.LogShowString("Z1刀磨损/破损,请先更换刀片");
                    return false;
                }

                if (Z1BladeInfoItem.NeedNCS)
                {
                    LogService.LogShowString("Z1刀换刀后未测高");
                    return false;
                }

                if (CheckBladeWear(MainAxis.Z1))
                {
                    if (secondConfirmAction != null)
                    {
                        return secondConfirmAction("Z1已达到最大磨耗量，是否强制继续？");
                    }
                    else
                    {
                        LogService.LogShowString("Z1已达到最大磨耗量");
                        return false;
                    }
                }

                if (CheckBladeLinesWear(MainAxis.Z1))
                {
                    if (secondConfirmAction != null)
                    {
                        return secondConfirmAction("Z1切割行数已达最大管控值，是否强制继续？");
                    }
                    else
                    {
                        LogService.LogShowString("Z1切割行数已达最大管控值");
                        return false;
                    }
                }

                if (CheckBladeLengthWear(MainAxis.Z1))
                {
                    if (secondConfirmAction != null)
                    {
                        return secondConfirmAction("Z1切割米数已达最大管控值，是否强制继续？");
                    }
                    else
                    {
                        LogService.LogShowString("Z1切割米数已达最大管控值");
                        return false;
                    }
                }

                if (_parameter.BladeSetupParameter.Z1SetupInformation.NeedCTSetup)
                {
                    if (secondConfirmAction != null)
                    {
                        return secondConfirmAction("台盘破真空后，需要进行接触式测高，是否强制继续？");
                    }
                    else
                    {
                        LogService.LogShowString("台盘破真空后，需要进行接触式测高！");
                        return false;
                    }
                }

                if (!bladeLimit.HasValue)
                {
                    bladeLimit = Z1BladeInfoItem.BladeLimit;
                }

                if (Z1BladeInfoItem.BladeOutNow < 0)
                {
                    if (secondConfirmAction != null)
                    {
                        return secondConfirmAction($"当前{mainAxis}刀刃露出量{Z1BladeInfoItem.BladeOutNow:f4}小于0，是否强制继续？");
                    }
                    else
                    {
                        LogService.LogShowString($"当前{mainAxis}刀刃露出量{Z1BladeInfoItem.BladeOutNow:f4}小于0");
                        return false;
                    }
                }

                if (bladeLimit > Z1BladeInfoItem.BladeOutNow)
                {
                    if (secondConfirmAction != null)
                    {
                        return secondConfirmAction($"当前{mainAxis}刀刃露出量{Z1BladeInfoItem.BladeOutNow:f4}小于刀刃必须量{bladeLimit:f4}，是否强制继续？");
                    }
                    else
                    {
                        LogService.LogShowString($"当前{mainAxis}刀刃露出量{Z1BladeInfoItem.BladeOutNow:f4}小于刀刃必须量{bladeLimit:f4}");
                        return false;
                    }
                }
            }
            else
            {
                if (!_parameter.FunctionSelectParameter.Item.Axis_Main_2IsWork)
                {
                    LogService.LogShowString("主轴2状态未开启");
                    return false;
                }

                if (Z2BladeInfoItem.Broken != SensorState.Intact)
                {
                    LogService.LogShowString("Z2刀磨损/破损,请先更换刀片");
                    return false;
                }

                if (Z2BladeInfoItem.NeedNCS)
                {
                    LogService.LogShowString("Z2刀换刀后未测高");
                    return false;
                }

                if (CheckBladeWear(MainAxis.Z2))
                {
                    if (secondConfirmAction != null)
                    {
                        return secondConfirmAction("Z2已达到最大磨耗量，是否强制继续？");
                    }
                    else
                    {
                        LogService.LogShowString("Z2已达到最大磨耗量");
                        return false;
                    }
                }

                if (CheckBladeLinesWear(MainAxis.Z2))
                {
                    if (secondConfirmAction != null)
                    {
                        return secondConfirmAction("Z2切割行数已达最大管控值，是否强制继续？");
                    }
                    else
                    {
                        LogService.LogShowString("Z2切割行数已达最大管控值");
                        return false;
                    }
                }

                if (CheckBladeLengthWear(MainAxis.Z2))
                {
                    if (secondConfirmAction != null)
                    {
                        return secondConfirmAction("Z2切割米数已达最大管控值，是否强制继续？");
                    }
                    else
                    {
                        LogService.LogShowString("Z2切割米数已达最大管控值");
                        return false;
                    }
                }

                if (_parameter.BladeSetupParameter.Z2SetupInformation.NeedCTSetup)
                {
                    if (secondConfirmAction != null)
                    {
                        return secondConfirmAction("台盘破真空后，需要进行接触式测高，是否强制继续？");
                    }
                    else
                    {
                        LogService.LogShowString("台盘破真空后，需要进行接触式测高！");
                        return false;
                    }
                }

                if (!bladeLimit.HasValue)
                {
                    bladeLimit = Z2BladeInfoItem.BladeLimit;
                }

                if (Z2BladeInfoItem.BladeOutNow < 0)
                {
                    if (secondConfirmAction != null)
                    {
                        return secondConfirmAction($"当前{mainAxis}刀刃露出量{Z2BladeInfoItem.BladeOutNow:f4}小于0，是否强制继续？");
                    }
                    else
                    {
                        LogService.LogShowString($"当前{mainAxis}刀刃露出量{Z2BladeInfoItem.BladeOutNow:f4}小于0");
                        return false;
                    }
                }

                if (bladeLimit > Z2BladeInfoItem.BladeOutNow)
                {
                    if (secondConfirmAction != null)
                    {
                        return secondConfirmAction($"当前{mainAxis}刀刃露出量{Z2BladeInfoItem.BladeOutNow:f4}小于刀刃必须量{bladeLimit:f4}，是否强制继续？");
                    }
                    else
                    {
                        LogService.LogShowString($"当前{mainAxis}刀刃露出量{Z2BladeInfoItem.BladeOutNow:f4}小于刀刃必须量{bladeLimit:f4}");
                        return false;
                    }
                }
            }

            return true;
        }

        /// <summary>
        /// 刀片是否寿命到期
        /// </summary>
        /// <param name="isSkipZ1Check">启用z1检查</param>
        /// <param name="isSkipZ2Check">自用z2检查</param>
        /// <param name="cutMethod">使用切割模式</param>
        /// <param name="msg">检查信息</param>
        /// <param name="z1Alarm">z1报警</param>
        /// <param name="z2Alarm">z2报警</param>
        /// <returns>可用/不可用</returns>
        public bool IsBladeExpired(bool isSkipZ1Check, bool isSkipZ2Check, CutMethod cutMethod, out string msg, out bool z1Alarm, out bool z2Alarm)
        {
            bool retult = true;
            msg = string.Empty;
            z1Alarm = false;
            z2Alarm = false;

            bool isZ1ReachLengthLimit = Z1BladeInfoItem.CutLength > 0 && Z1BladeInfoItem.CumulativeCutLength >= Z1BladeInfoItem.CutLength;
            bool isZ1ReachLinesLimit = Z1BladeInfoItem.CutNum > 0 && Z1BladeInfoItem.CumulativeCutLines >= Z1BladeInfoItem.CutNum;
            bool isZ2ReachLengthLimit = Z2BladeInfoItem.CutLength > 0 && Z2BladeInfoItem.CumulativeCutLength >= Z2BladeInfoItem.CutLength;
            bool isZ2ReachLinesLimit = Z2BladeInfoItem.CutNum > 0 && Z2BladeInfoItem.CumulativeCutLines >= Z2BladeInfoItem.CutNum;

            if (!isSkipZ1Check && cutMethod != CutMethod.Z2)
            {
                if (isZ1ReachLengthLimit || isZ1ReachLinesLimit)
                {
                    retult = false;
                    z1Alarm = true;
                }
            }

            if (!isSkipZ2Check && cutMethod != CutMethod.Z1)
            {
                if (isZ2ReachLengthLimit || isZ2ReachLinesLimit)
                {
                    retult = false;
                    z2Alarm = true;
                }
            }

            if ((!isSkipZ1Check && isZ1ReachLengthLimit) || (!isSkipZ2Check && isZ2ReachLengthLimit))
            {
                msg = ((!isSkipZ1Check && isZ1ReachLengthLimit) ? "Z1" : "") + ((!isSkipZ2Check && isZ2ReachLengthLimit) ? "Z2" : "") + "已达到最大切割米数 ";
            }

            if ((!isSkipZ1Check && isZ1ReachLinesLimit) || (!isSkipZ2Check && isZ2ReachLinesLimit))
            {
                msg += ((!isSkipZ1Check && isZ1ReachLinesLimit) ? "Z1" : "") + ((!isSkipZ2Check && isZ2ReachLinesLimit) ? "Z2" : "") + "已达到最大切割行数";
            }

            //将刀片刃长作为刀片寿命判断的一部分
            if (!isSkipZ1Check && cutMethod != CutMethod.Z2)
            {
                if (this.Z1BladeInfoItem.BladeOutNow < 0)
                {
                    retult = false;
                    z1Alarm = true;

                    msg += $"Z1刀刃长度异常,刀刃露出量：{Z1BladeInfoItem.BladeOutNow:f5} < 0";
                }
                else
                {
                    //将刀片刃长作为刀片寿命判断的一部分
                    if (this.Z1BladeInfoItem.BladeOutNow < this.Z1BladeInfoItem.BladeLimit)
                    {
                        retult = false;
                        z1Alarm = true;

                        msg += $"Z1刀刃长度异常,刀刃露出量：{Z1BladeInfoItem.BladeOutNow:f5} 小于 刀刃必需量{Z1BladeInfoItem.BladeLimit:f5}";
                    }
                }
            }

            if(!isSkipZ2Check && cutMethod != CutMethod.Z1)
            {
                //将刀片刃长作为刀片寿命判断的一部分
                if (this.Z2BladeInfoItem.BladeOutNow < 0)
                {
                    retult = false;
                    z2Alarm = true;

                    msg += $" Z2刀刃长度异常,刀刃露出量：{Z2BladeInfoItem.BladeOutNow:f5} < 0";
                }
                else
                {
                    if (this.Z2BladeInfoItem.BladeOutNow < this.Z2BladeInfoItem.BladeLimit)
                    {
                        retult = false;
                        z2Alarm = true;

                        msg += $" Z2刀刃长度异常,刀刃露出量：{Z2BladeInfoItem.BladeOutNow:f5} 小于 刀刃必需量{Z2BladeInfoItem.BladeLimit:f5}";
                    }
                }
            }

            return retult;
        }

        /// <summary>
        /// 提前判定当前道切割完后是否满足寿命卡控条件
        /// </summary>
        /// <param name="isSkipCheck">当前刀是否跳过检查 true:跳过 false:检查</param>
        /// <param name="cutLength">切割长度</param>
        /// <param name="isZ1">true:Z1刀 false:Z2刀</param>
        /// <returns>true:当前道切割完成需触发切割暂停 false:当前道切割完成后无需触发切割暂停</returns>
        public bool CheckBladeExpired(bool isSkipCheck, double cutLength, bool isZ1)
        {
            bool retult = false;

            double cumulativeCutLength = Z1BladeInfoItem.CumulativeCutLength + cutLength;
            double cumulativeCutLines = Z1BladeInfoItem.CumulativeCutLines + 1;

            if (!isZ1)
            {
                cumulativeCutLength = Z2BladeInfoItem.CumulativeCutLength + cutLength;
                cumulativeCutLines = Z2BladeInfoItem.CumulativeCutLines + 1;
            }

            bool isReachLengthLimit = Z1BladeInfoItem.CutLength > 0 && cumulativeCutLength >= Z1BladeInfoItem.CutLength;
            bool isReachLinesLimit = Z1BladeInfoItem.CutNum > 0 && cumulativeCutLines >= Z1BladeInfoItem.CutNum;

            if (!isZ1)
            {
                isReachLengthLimit = Z2BladeInfoItem.CutLength > 0 && cumulativeCutLength >= Z2BladeInfoItem.CutLength;
                isReachLinesLimit = Z2BladeInfoItem.CutNum > 0 && cumulativeCutLines >= Z2BladeInfoItem.CutNum;
            }

            if (!isSkipCheck)
            {
                if (isReachLengthLimit || isReachLinesLimit)
                {
                    retult = true;
                }
            }

            return retult;
        }

        /// <summary>
        /// 应用需要更换的刀片
        /// </summary>
        /// <param name="bladeItem">新刀片参数</param>
        /// <param name="axisType">输入轴的类型</param>
        public void ChangeBladeInfoByMainAxisType(BladeInfoItem bladeItem, MainAxis axisType)
        {
            if (axisType == MainAxis.Z1)
            {
                #region
                //_parameter.BladeInfoParameter.Item.Z1BladeInfoItem = bladeItem.Clone() as BladeInfoItem;
                //_parameter.BladeInfoParameter.Item.Z1BladeInfoItem.CumulativeCutLength = 0;
                //_parameter.BladeInfoParameter.Item.Z1BladeInfoItem.CumulativeCutLines = 0;
                //_parameter.BladeInfoParameter.Item.Z1BladeInfoItem.CumulativeCutLengthSetup = 0;
                //_parameter.BladeInfoParameter.Item.Z1BladeInfoItem.CumulativeCutLinesSetup = 0;
                //_parameter.BladeInfoParameter.Item.Z1BladeInfoItem.CumulativeCutLengthReset = 0;
                //_parameter.BladeInfoParameter.Item.Z1BladeInfoItem.CumulativeCutLinesReset = 0;
                //_parameter.BladeInfoParameter.Item.Z1BladeInfoItem.WearAmountTotal = 0;
                #endregion
                Z1BladeInfoItem = bladeItem.Clone() as BladeInfoItem;
                Z1BladeInfoItem.CumulativeCutLength = 0;
                Z1BladeInfoItem.CumulativeCutLines = 0;
                Z1BladeInfoItem.CumulativeCutLengthSetup = 0;
                Z1BladeInfoItem.CumulativeCutLinesSetup = 0;
                Z1BladeInfoItem.CumulativeCutLengthReset = 0;
                Z1BladeInfoItem.CumulativeCutLinesReset = 0;
                Z1BladeInfoItem.WearAmountTotal = 0;
            }
            if (axisType == MainAxis.Z2)
            {
                #region
                //_parameter.BladeInfoParameter.Item.Z2BladeInfoItem = bladeItem.Clone() as BladeInfoItem;
                //_parameter.BladeInfoParameter.Item.Z2BladeInfoItem.CumulativeCutLength = 0;
                //_parameter.BladeInfoParameter.Item.Z2BladeInfoItem.CumulativeCutLines = 0;
                //_parameter.BladeInfoParameter.Item.Z2BladeInfoItem.CumulativeCutLengthSetup = 0;
                //_parameter.BladeInfoParameter.Item.Z2BladeInfoItem.CumulativeCutLinesSetup = 0;
                //_parameter.BladeInfoParameter.Item.Z2BladeInfoItem.CumulativeCutLengthReset = 0;
                //_parameter.BladeInfoParameter.Item.Z2BladeInfoItem.CumulativeCutLinesReset = 0;
                //_parameter.BladeInfoParameter.Item.Z2BladeInfoItem.WearAmountTotal = 0;
                #endregion
                Z2BladeInfoItem = bladeItem.Clone() as BladeInfoItem;
                Z2BladeInfoItem.CumulativeCutLength = 0;
                Z2BladeInfoItem.CumulativeCutLines = 0;
                Z2BladeInfoItem.CumulativeCutLengthSetup = 0;
                Z2BladeInfoItem.CumulativeCutLinesSetup = 0;
                Z2BladeInfoItem.CumulativeCutLengthReset = 0;
                Z2BladeInfoItem.CumulativeCutLinesReset = 0;
                Z2BladeInfoItem.WearAmountTotal = 0;
            }
            _parameter.BladeInfoParameter.Write();
        }
       
        /// <summary>
        /// 根据型号信息获取存储刀片
        /// </summary>
        /// <param name="model">型号信息</param>
        /// <returns>刀片对象</returns>
        public BladeInfoItem GetBladeInfoItem(string model)
        {
            return _parameter.BladeDataBaseParameter.Item.BladeDataItems.ToList().Find(r => r.Model == model).Clone() as BladeInfoItem;
        }

        /// <summary>
        /// 新增刀片信息到刀片库
        /// </summary>
        /// <param name="newBladeInfoItem">新增的刀片信息</param>
        public void AddBladeInfoItem(BladeInfoItem newBladeInfoItem)
        {
            if (_parameter.BladeDataBaseParameter.Item.BladeDataItems.ToList().Exists(r => r.Model == newBladeInfoItem.Model))
            {
                LogService.LogShowString($"型号：{newBladeInfoItem.Model} 的刀片已存在，请勿重复添加！");
                return;
            }

            _parameter.BladeDataBaseParameter.Item.BladeDataItems.Add(newBladeInfoItem.Clone() as BladeInfoItem);
            _parameter.BladeDataBaseParameter.Write();
        }

        /// <summary>
        /// 删除刀片信息从信息库
        /// </summary>
        /// <param name="selectedBladeInfoItem">选中的刀片信息</param>
        public void DeleteBladeInfoItem(BladeInfoItem selectedBladeInfoItem)
        {
            if (MessageBox.Show($"是否确认删除型号：{selectedBladeInfoItem.Model}的刀片", button: MessageBoxButton.OKCancel) != MessageBoxResult.OK)
            {
                return;
            }

            if (selectedBladeInfoItem.Model == _parameter.BladeInfoParameter.Item.Z1BladeInfoItem.Model)
            {
                LogService.LogShowString("Z1正在使用该刀片，请更换刀片后再删除！");
                return;
            }

            if (selectedBladeInfoItem.Model == _parameter.BladeInfoParameter.Item.Z2BladeInfoItem.Model)
            {
                LogService.LogShowString("Z2正在使用该刀片，请更换刀片后再删除！");
                return;
            }

            _parameter.BladeDataBaseParameter.Item.BladeDataItems.Remove(selectedBladeInfoItem);
            _parameter.BladeDataBaseParameter.Write();
        }

        /// <summary>
        /// 校验刀片磨耗量（开放为public方法校验）
        /// </summary>
        /// <param name="axis">轴类型</param>
        /// <returns>超过警戒/未超过警戒</returns>
        public bool CheckBladeWear(MainAxis axis)
        {
            if (axis == MainAxis.Z1)
            {
                return Z1BladeInfoItem.AmountOfWear != 0 && Z1BladeInfoItem.WearAmountTotal > Z1BladeInfoItem.AmountOfWear;
            }
            else
            {
                return Z2BladeInfoItem.AmountOfWear != 0 && Z2BladeInfoItem.WearAmountTotal > Z2BladeInfoItem.AmountOfWear;
            }
        }

        /// <summary>
        /// 校验刀片切割行数
        /// </summary>
        /// <param name="axis">轴类型</param>
        /// <returns>超过警戒/未超过警戒</returns>
        public bool CheckBladeLinesWear(MainAxis axis)
        {
            if (axis == MainAxis.Z1)
            {
                bool isZ1ReachLinesLimit = Z1BladeInfoItem.CutNum > 0 && Z1BladeInfoItem.CumulativeCutLines >= Z1BladeInfoItem.CutNum;

                return isZ1ReachLinesLimit;
            }
            else
            {
                bool isZ2ReachLinesLimit = Z2BladeInfoItem.CutNum > 0 && Z2BladeInfoItem.CumulativeCutLines >= Z2BladeInfoItem.CutNum;

                return isZ2ReachLinesLimit;
            }
        }

        /// <summary>
        /// 校验刀片切割米数
        /// </summary>
        /// <param name="axis">轴类型</param>
        /// <returns>超过警戒/未超过警戒</returns>
        public bool CheckBladeLengthWear(MainAxis axis)
        {
            if (axis == MainAxis.Z1)
            {
                bool isZ1ReachLengthLimit = Z1BladeInfoItem.CutLength > 0 && Z1BladeInfoItem.CumulativeCutLength >= Z1BladeInfoItem.CutLength;

                return isZ1ReachLengthLimit;
            }
            else
            {
                bool isZ2ReachLengthLimit = Z2BladeInfoItem.CutLength > 0 && Z2BladeInfoItem.CumulativeCutLength >= Z2BladeInfoItem.CutLength;

                return isZ2ReachLengthLimit;
            }
        }

        /// <summary>
        /// 保存刀片信息参数
        /// </summary>
        public void SaveBladeInformation()
        {
            _parameter.BladeInfoParameter.Write();
        }



        #endregion

        #region private function

        /// <summary>
        /// 创建单例对象
        /// </summary>
        [MethodImpl(MethodImplOptions.Synchronized)]
        private static void CreateInstance()
        {
            if (_instance is null)
            {
                _instance = new BladeManager();
            }
        }
        #endregion

        #region destruct function

        #endregion
    }
}
