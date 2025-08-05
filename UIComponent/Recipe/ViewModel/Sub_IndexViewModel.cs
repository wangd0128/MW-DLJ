using MaxwellControl.Language;
using MaxwellFramework.Core.Common;
using MaxwellFramework.Core.Interfaces;
using MwFramework.Device.Drivers;
using MwFramework.Device;
using MwFramework.ManagerService;
using MXSDC2023.BLL;
using MXSDC2023.BLL.DeviceOperator;
using MXSDC2023.BLL.ParameterOperator;
using MXSDC2023.Common;
using MXSDC2023.Models.Parameter;
using MXSDC2023.Models.Parameter.Recipe;
using Stylet;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using MwFramework.Device.Model;
using MaxwellControl.Data;
using MaxwellControl.Controls;
using System.Windows.Media;
using Maxwell.SemiFramework.Data.SemiTermDef;
using MXSDC2023.Models.EnumType;
using SemiconductorVisionAlgorithm.SemiWaferRecip;
using Maxwell.SemiFramework.Data.Recipes;
using Maxwell.SemiFramework.Data.Common;
using MessageBox = MaxwellControl.Controls.MessageBox;
using System.Data.Common;

namespace MXSDC2023.UIComponent.Recipe.ViewModel
{
    /// <summary>
    /// SubIndex VM
    /// </summary>
    public class Sub_IndexViewModel : RecipeTabModelBase<Sub_IndexItem>, IPage,IHandle<RefreshCutModeEventArgs>
    {
        #region Fields

        private IParamList _parameter;
        private Sub_IndexParameter _dataContextParam;
        private double _oDiameter;
        private bool _isNormal = true;
        private AxisMoveParamItem _thetaAxisParam;

        /// <summary>
        /// 当前编辑的CH
        /// </summary>
        private EChannelType _editChannel = EChannelType.CH1;

        #endregion

        #region Porpertys

        /// <summary>
        /// 页面名
        /// </summary>
        public string Name { get; set; } = "Sub_Index";

        /// <summary>
        /// 显示参数
        /// </summary>
        public Sub_IndexParameter DataContextParam
        {
            get => _dataContextParam;
            set
            {
                _dataContextParam = value;
                RaisePropertyChanged(nameof(DataContextParam));
            }
        }

        /// <summary>
        /// 晶圆直径
        /// </summary>
        public double ODiameter
        {
            get => _oDiameter;
            set
            {
                _oDiameter = value;
                RaisePropertyChanged(nameof(ODiameter));
            }
        }

        /// <summary>
        /// 晶圆直径
        /// </summary>
        public bool IsNormal
        {
            get => _isNormal;
            set
            {
                _isNormal = value;
                RaisePropertyChanged(nameof(IsNormal));
            }
        }

        /// <summary>
        /// theta轴参数
        /// </summary>
        public AxisMoveParamItem ThetaAxisParam
        {
            get => _thetaAxisParam;
            set
            {
                _thetaAxisParam = value;
                RaisePropertyChanged(nameof(ThetaAxisParam));
            }
        }

        #endregion

        #region Initialize Function

        /// <summary>
        /// 构造函数
        /// </summary>
        public Sub_IndexViewModel()
        {
            _parameter = IoC.Get<IParameterManager>() as IParamList;
            IoC.Get<IEventAggregator>().Subscribe(this);
        }

        #endregion

        #region Public Function

        /// <summary>
        /// 保存数据
        /// </summary>
        /// <param name="sender">UI</param>
        /// <param name="e">参数</param>
        public void SaveData(object sender, RoutedEventArgs e)
        {
            try
            {
                Save();

                //记录数据写入成功日志
                LogService.LogInfoProcess($"DMW,SubIndex,OK");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        public void Save(bool isSubIndexRefresh = false)
        {
            if (Parameter.ChOrder.ToString().GroupBy(c => c).Any(g => g.Count() > 1))
            {
                LogService.LogShowString("切割顺序不可有重复值！");
                Parameter.ChOrder = 1234;
            }

            var recipeParameterList = new List<IRecipeParameter>();
            // 如果当前是subindex模式 
            RecipeInfoItem recipeInfoItem = _parameter.GetRecipeOpenParameter<RecipeInfoItem>().Parameter as RecipeInfoItem;
            if (recipeInfoItem.CutMode == CutMode.Sub_Index || isSubIndexRefresh)
            {
                if (!CheckZHeight(Parameter.CH1Parameter))
                    return;
                if (!CheckZHeight(Parameter.CH2Parameter))
                    return;
                if (!CheckZHeight(Parameter.CH3Parameter))
                    return;
                if (!CheckZHeight(Parameter.CH4Parameter))
                    return;

                // 更新RecipeInfoItem的CH1 CH2
                double ch1 = 0;
                for (int i = 0; i < Parameter.CH1Parameter.CutLinesList.Count; i++)
                {
                    int count = Parameter.CH1Parameter.CutLinesList[i].CutCount == 0 ? 1 : Parameter.CH1Parameter.CutLinesList[i].CutCount;
                    if (Parameter.CH1Parameter.CutLinesList[i].Speed >= 0)
                        ch1 += Parameter.CH1Parameter.CutLinesList[i].Step * count;
                }
                double ch2 = 0;
                for (int i = 0; i < Parameter.CH2Parameter.CutLinesList.Count; i++)
                {
                    int count = Parameter.CH2Parameter.CutLinesList[i].CutCount == 0 ? 1 : Parameter.CH2Parameter.CutLinesList[i].CutCount;
                    if (Parameter.CH2Parameter.CutLinesList[i].Speed >= 0)
                        ch2 += Parameter.CH2Parameter.CutLinesList[i].Step * count;
                }
                double ch3 = 0;
                for (int i = 0; i < Parameter.CH3Parameter.CutLinesList.Count; i++)
                {
                    int count = Parameter.CH3Parameter.CutLinesList[i].CutCount == 0 ? 1 : Parameter.CH3Parameter.CutLinesList[i].CutCount;
                    if (Parameter.CH3Parameter.CutLinesList[i].Speed >= 0)
                        ch3 += Parameter.CH3Parameter.CutLinesList[i].Step * count;
                }
                double ch4 = 0;
                for (int i = 0; i < Parameter.CH4Parameter.CutLinesList.Count; i++)
                {
                    int count = Parameter.CH4Parameter.CutLinesList[i].CutCount == 0 ? 1 : Parameter.CH4Parameter.CutLinesList[i].CutCount;
                    if (Parameter.CH4Parameter.CutLinesList[i].Speed >= 0)
                        ch4 += Parameter.CH4Parameter.CutLinesList[i].Step * count;
                }

                Parameter.CH1Parameter.StepTotal = ch1;
                Parameter.CH2Parameter.StepTotal = ch2;
                Parameter.CH3Parameter.StepTotal = ch3;
                Parameter.CH4Parameter.StepTotal = ch4;
                recipeInfoItem.Ch1Index = ch1;
                recipeInfoItem.Ch2Index = ch2;
                //_parameter.Write(recipeInfoItem);
                recipeParameterList.Add(recipeInfoItem);

                // 更新ChannelInfoItemList中1234的角度
                WaferInfoRecipe waferInfoRecipe = _parameter.GetRecipeOpenParameter<WaferInfoRecipe>().Parameter as WaferInfoRecipe;
                ChannelInfoItem ch1InfoItem = waferInfoRecipe.ChannelInfoItemList.Find(r => r.WaferChannel == EChannelType.CH1);
                ChannelInfoItem ch2InfoItem = waferInfoRecipe.ChannelInfoItemList.Find(r => r.WaferChannel == EChannelType.CH2);
                if (_parameter.GetRecipeParameter<Sub_IndexItem>().CH1Parameter.ThetaValue != Parameter.CH1Parameter.ThetaValue)
                {
                    ch1InfoItem.Angle = Parameter.CH1Parameter.ThetaValue;
                }
                ch1InfoItem.Step = recipeInfoItem.Ch1Index;
                if (_parameter.GetRecipeParameter<Sub_IndexItem>().CH2Parameter.ThetaValue != Parameter.CH2Parameter.ThetaValue)
                {
                    ch2InfoItem.Angle = Parameter.CH2Parameter.ThetaValue;
                }
                ch2InfoItem.Step = recipeInfoItem.Ch2Index;

                ChannelInfoItem ch3InfoItem = waferInfoRecipe.ChannelInfoItemList.Find(r => r.WaferChannel == EChannelType.CH3);
                if (ch3InfoItem == null)
                {
                    ch3InfoItem = new ChannelInfoItem();
                    ch3InfoItem.WaferChannel = EChannelType.CH3;
                    waferInfoRecipe.ChannelInfoItemList.Add(ch3InfoItem);
                }
                ChannelInfoItem ch4InfoItem = waferInfoRecipe.ChannelInfoItemList.Find(r => r.WaferChannel == EChannelType.CH4);
                if (ch4InfoItem == null)
                {
                    ch4InfoItem = new ChannelInfoItem();
                    ch4InfoItem.WaferChannel = EChannelType.CH4;
                    waferInfoRecipe.ChannelInfoItemList.Add(ch4InfoItem);
                }
                if (Parameter.CH3Parameter.BindingCH == "CH1")
                {
                    var _step = ch3InfoItem.Step;
                    waferInfoRecipe.ChannelInfoItemList.Remove(ch3InfoItem);
                    ch3InfoItem = CommonReflectionExtension.DeepCloneRecipe(ch1InfoItem) as ChannelInfoItem;
                    ch3InfoItem.WaferChannel = EChannelType.CH3;
                    ch3InfoItem.Step = _step;
                    waferInfoRecipe.ChannelInfoItemList.Add(ch3InfoItem);
                }
                else if (Parameter.CH3Parameter.BindingCH == "CH2")
                {
                    var _step = ch3InfoItem.Step;
                    waferInfoRecipe.ChannelInfoItemList.Remove(ch3InfoItem);
                    ch3InfoItem = CommonReflectionExtension.DeepCloneRecipe(ch2InfoItem) as ChannelInfoItem;
                    ch3InfoItem.WaferChannel = EChannelType.CH3;
                    ch3InfoItem.Step = _step;
                    waferInfoRecipe.ChannelInfoItemList.Add(ch3InfoItem);
                }
                else
                {
                    ch3InfoItem.Angle = Parameter.CH3Parameter.ThetaValue;
                    ch3InfoItem.AngleOffset = Parameter.CH3Parameter.AlignYOffset;
                }
                if (Parameter.CH4Parameter.BindingCH == "CH1")
                {
                    var _step = ch4InfoItem.Step;
                    waferInfoRecipe.ChannelInfoItemList.Remove(ch4InfoItem);
                    ch4InfoItem = CommonReflectionExtension.DeepCloneRecipe(ch1InfoItem) as ChannelInfoItem;
                    ch4InfoItem.WaferChannel = EChannelType.CH4;
                    ch4InfoItem.Step = _step;
                    waferInfoRecipe.ChannelInfoItemList.Add(ch4InfoItem);
                }
                else if (Parameter.CH4Parameter.BindingCH == "CH2")
                {
                    var _step = ch4InfoItem.Step;
                    waferInfoRecipe.ChannelInfoItemList.Remove(ch4InfoItem);
                    ch4InfoItem = CommonReflectionExtension.DeepCloneRecipe(ch2InfoItem) as ChannelInfoItem;
                    ch4InfoItem.WaferChannel = EChannelType.CH4;
                    ch4InfoItem.Step = _step;
                    waferInfoRecipe.ChannelInfoItemList.Add(ch4InfoItem);
                }
                else
                {
                    ch4InfoItem.Angle = Parameter.CH4Parameter.ThetaValue;
                    ch4InfoItem.AngleOffset = Parameter.CH4Parameter.AlignYOffset;
                }
                ch3InfoItem.WaferChannel = EChannelType.CH3;
                ch3InfoItem.IsCHUsed = true;
                ch4InfoItem.WaferChannel = EChannelType.CH4;
                ch4InfoItem.IsCHUsed = true;
               // _parameter.Write(waferInfoRecipe);
                recipeParameterList.Add(waferInfoRecipe);

                //更新高倍角度拉直配方参数
                AlignInfoRecipe alignInfoRecipe = _parameter.GetRecipeOpenParameter<AlignInfoRecipe>().Parameter as AlignInfoRecipe;
                HighAngleAlignInfoRecipe highAngleAlignInfoRecipe = alignInfoRecipe.HighAngleAlignInfoItem;
                HighAngleCHInfoItem highAngleCH1InfoItem = highAngleAlignInfoRecipe.HighAngleCHInfoItemCollection.Find(w => w.CurrentCH == EChannelType.CH1);
                HighAngleCHInfoItem highAngleCH2InfoItem = highAngleAlignInfoRecipe.HighAngleCHInfoItemCollection.Find(w => w.CurrentCH == EChannelType.CH2);
                HighAngleCHInfoItem highAngleCH3InfoItem = highAngleAlignInfoRecipe.HighAngleCHInfoItemCollection.Find(w => w.CurrentCH == EChannelType.CH3);
                HighAngleCHInfoItem highAngleCH4InfoItem = highAngleAlignInfoRecipe.HighAngleCHInfoItemCollection.Find(w => w.CurrentCH == EChannelType.CH4);
                if (highAngleCH3InfoItem == null)
                {
                    highAngleCH3InfoItem = new HighAngleCHInfoItem();
                    highAngleCH3InfoItem.CurrentCH = EChannelType.CH3;
                    highAngleAlignInfoRecipe.HighAngleCHInfoItemCollection.Add(highAngleCH3InfoItem);
                }
                if (highAngleCH4InfoItem == null)
                {
                    highAngleCH4InfoItem = new HighAngleCHInfoItem();
                    highAngleCH4InfoItem.CurrentCH = EChannelType.CH4;
                    highAngleAlignInfoRecipe.HighAngleCHInfoItemCollection.Add(highAngleCH4InfoItem);
                }
                if (Parameter.CH3Parameter.BindingCH == "CH1")
                {
                    highAngleAlignInfoRecipe.HighAngleCHInfoItemCollection.Remove(highAngleCH3InfoItem);
                    highAngleCH3InfoItem = CommonReflectionExtension.DeepCloneRecipe(highAngleCH1InfoItem) as HighAngleCHInfoItem;
                    highAngleAlignInfoRecipe.HighAngleCHInfoItemCollection.Add(highAngleCH3InfoItem);
                }
                else if (Parameter.CH3Parameter.BindingCH == "CH2")
                {
                    highAngleAlignInfoRecipe.HighAngleCHInfoItemCollection.Remove(highAngleCH3InfoItem);
                    highAngleCH3InfoItem = CommonReflectionExtension.DeepCloneRecipe(highAngleCH2InfoItem) as HighAngleCHInfoItem;
                    highAngleAlignInfoRecipe.HighAngleCHInfoItemCollection.Add(highAngleCH3InfoItem);
                }
                if (Parameter.CH4Parameter.BindingCH == "CH1")
                {
                    highAngleAlignInfoRecipe.HighAngleCHInfoItemCollection.Remove(highAngleCH4InfoItem);
                    highAngleCH4InfoItem = CommonReflectionExtension.DeepCloneRecipe(highAngleCH1InfoItem) as HighAngleCHInfoItem;
                    highAngleAlignInfoRecipe.HighAngleCHInfoItemCollection.Add(highAngleCH4InfoItem);
                }
                else if (Parameter.CH4Parameter.BindingCH == "CH2")
                {
                    highAngleAlignInfoRecipe.HighAngleCHInfoItemCollection.Remove(highAngleCH4InfoItem);
                    highAngleCH4InfoItem = CommonReflectionExtension.DeepCloneRecipe(highAngleCH2InfoItem) as HighAngleCHInfoItem;
                    highAngleAlignInfoRecipe.HighAngleCHInfoItemCollection.Add(highAngleCH4InfoItem);
                }
                highAngleCH3InfoItem.CurrentCH = EChannelType.CH3;
                highAngleCH4InfoItem.CurrentCH = EChannelType.CH4;

               // _parameter.Write(alignInfoRecipe);
                recipeParameterList.Add(alignInfoRecipe);
            }

            // 更新刀片必需值
            var thickness = ParameterManager.Instance.Parameter.RecipeInfoItem.WorkThickness + ParameterManager.Instance.Parameter.RecipeInfoItem.TapeThickness;

            if (ParameterManager.Instance.Parameter.RecipeInfoItem.CutMode == CutMode.A || ParameterManager.Instance.Parameter.RecipeInfoItem.CutMode == CutMode.A_UP)
            {
                if (ParameterManager.Instance.Parameter.RecipeInfoItem.CutMethod != CutMethod.Z2)
                {
                    SDCManager.Instance.BladeManager.UpdateBladeNecessaryLength(MainAxis.Z1, thickness, ParameterManager.Instance.Parameter.RecipeInfoItem.DownLengthZ1);
                }

                if (ParameterManager.Instance.Parameter.RecipeInfoItem.CutMethod != CutMethod.Z1)
                {
                    SDCManager.Instance.BladeManager.UpdateBladeNecessaryLength(MainAxis.Z2, thickness, ParameterManager.Instance.Parameter.RecipeInfoItem.DownLengthZ2);
                }
            }
            else
            {
                Sub_IndexItem sub_IndexItem = _parameter.GetRecipeOpenParameter<Sub_IndexItem>()?.Parameter as Sub_IndexItem;

                double z1DownLength = sub_IndexItem.GetMinDownLength(MainAxis.Z1);
                double z2DownLength = sub_IndexItem.GetMinDownLength(MainAxis.Z2);

                if (!double.IsNaN(z1DownLength))
                {
                    SDCManager.Instance.BladeManager.UpdateBladeNecessaryLength(MainAxis.Z1, thickness, z1DownLength);
                }

                if (!double.IsNaN(z2DownLength))
                {
                    SDCManager.Instance.BladeManager.UpdateBladeNecessaryLength(MainAxis.Z2, thickness, z2DownLength);
                }
            }

            bool compareResult = SDCManager.Instance.ParamterManager.Parameter.Sub_IndexItem == Parameter;

            SDCManager.Instance.ParamterManager.Parameter.Sub_IndexItem.UpdatePartRecipeParameter(Parameter);

            //_parameter.Write(Parameter);
            recipeParameterList.Add(Parameter);
            SDCManager.Instance.ParamterManager.MultiWriteAsync(recipeParameterList.ToArray());

            ParameterManager.Instance.UpdateRecipe();

            SDCManager.Instance.ParamterManager.UpdateApplyRecipeParameter(Parameter);

            Parameter = _parameter.GetRecipeOpenParameter<Sub_IndexItem>().Parameter.Clone() as Sub_IndexItem;

            switch (_editChannel)
            {
                case EChannelType.CH1:
                    DataContextParam = Parameter.CH1Parameter;
                    break;
                case EChannelType.CH2:
                    DataContextParam = Parameter.CH2Parameter;
                    break;
                case EChannelType.CH3:
                    DataContextParam = Parameter.CH3Parameter;
                    break;
                case EChannelType.CH4:
                    DataContextParam = Parameter.CH4Parameter;
                    break;
            }
        }

        public bool CheckZHeight(Sub_IndexParameter param)
        {
            if (!param.EnableCH)
            {
                return true;
            }
            bool result = true;
            if (param.CutMode == CutMode_Sub.A || param.CutMode == CutMode_Sub.A_UP)
            {
                if (param.CutMethod == CutMethod.Dual)
                {
                    for (int i = 0; i < param.CutLinesList.Count; i++)
                    {
                        if (param.CutLinesList[i].Z1CutHight != param.CutLinesList[i].Z2CutHight)
                        {
                            LogService.LogShowString("参数应用失败，Daul 模式下，Z1刀片高度和Z2刀片高度必须一致！");
                            result = false;
                        }
                    }
                    
                }
            }
            return result;
        }

        /// <summary>
        /// 其他事件通知刷新参数
        /// </summary>
        public void Refresh(bool isSubIndexRefresh)
        {

            try
            {
                Parameter = _parameter.GetRecipeOpenParameter<Sub_IndexItem>().Parameter as Sub_IndexItem;
                Save(isSubIndexRefresh);
            }
            catch (Exception ex)
            {
                LogService.LogInfoException(ex);
            }

        }


        public void Step_LostFocus(object sender, EventArgs e)
        {
            var numberBox = sender as NumberBox;
            if(int.TryParse(numberBox.Tag?.ToString() ?? "", out int index))
            {
                DataContextParam.CutLinesList[index].Step = numberBox.Value;
            }
        }

        #region 页面跳转

        /// <summary>
        /// 跳转CH1页面
        /// </summary>
        /// <param name="sender">UI</param>
        /// <param name="e">参数</param>
        public void CH1Content(object sender, RoutedEventArgs e)
        {
            DataContextParam = Parameter.CH1Parameter;
            _editChannel = EChannelType.CH1;

            DataContextParam.CutMethod = DataContextParam.CutMethod;
        }

        /// <summary>
        /// 跳转CH2页面
        /// </summary>
        /// <param name="sender">UI</param>
        /// <param name="e">参数</param>
        public void CH2Content(object sender, RoutedEventArgs e)
        {
            DataContextParam = Parameter.CH2Parameter;
            _editChannel = EChannelType.CH2;

            DataContextParam.CutMethod = DataContextParam.CutMethod;
        }

        /// <summary>
        /// 跳转CH3页面
        /// </summary>
        /// <param name="sender">UI</param>
        /// <param name="e">参数</param>
        /// <param name="sender">ui对象</param>
        /// <param name="e">参数</param>
        public void CH3Content(object sender, RoutedEventArgs e)
        {
            DataContextParam = Parameter.CH3Parameter;
            _editChannel = EChannelType.CH3;

            DataContextParam.CutMethod = DataContextParam.CutMethod;
        }

        /// <summary>
        /// 跳转CH4页面
        /// </summary>
        /// <param name="sender">ui对象</param>
        /// <param name="e">参数</param>
        public void CH4Content(object sender, RoutedEventArgs e)
        {
            DataContextParam = Parameter.CH4Parameter;
            _editChannel = EChannelType.CH4;

            DataContextParam.CutMethod = DataContextParam.CutMethod;
        }

        /// <summary>
        /// 返回切割参数页
        /// </summary>
        /// <param name="sender">ui对象</param>
        /// <param name="e">参数</param>
        public void GoBack(object sender, RoutedEventArgs e)
        {
            RouterHelper.Jump(RouterHelper.RecipeInfo);
        }

        #endregion
        #endregion

        #region Private Function

        /// <summary>
        /// 页面加载
        /// </summary>
        protected override void OnViewLoaded()
        {
            Parameter = _parameter.GetRecipeOpenParameter<Sub_IndexItem>().Parameter.Clone() as Sub_IndexItem;
            DataContextParam = Parameter.CH1Parameter;
            _editChannel = EChannelType.CH1;

            DataContextParam.CutMethod = DataContextParam.CutMethod;
            ODiameter = SDCManager.Instance.ParamterManager.Parameter.RecipeInfoItem.ODiameter;
            IsNormal = SDCManager.Instance.ParamterManager.Parameter.AlignInfoItem.AlignModel == EAlignMode.Normal
                || SDCManager.Instance.ParamterManager.Parameter.AlignInfoItem.AlignModel == EAlignMode.Micro_Align;
            if (IsNormal)
            {
                DataContextParam.StartNo = Models.EnumType.SubStartNo.Auto;
                DataContextParam.LineTotalNub = 0;
            }

            MotionMoveParameter parameter = (IoC.Get<IParameterManager>() as IParamList).GetParameter<MotionMoveParameter>();
            IAxis axis = SDCManager.Instance.DeviceManager.GetAxisByName(AxisName.Axis_Theta);
            ThetaAxisParam = axis?.GetAxisMoveParamItem(parameter);
        }

        public void Handle(RefreshCutModeEventArgs message)
        {
            if (message.CurrentCutMode == CutMode.Sub_Index && message.IsUpdatePara == true && !message.IsHandle)
            {
                Refresh(true);
                message.IsHandle = true;
            }
        }

        #endregion

        #region Destruct Function

        #endregion

    }
}
