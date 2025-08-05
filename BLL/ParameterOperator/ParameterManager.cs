using Maxwell.SemiFramework.Data.Events;
using Maxwell.SemiFramework.Data.Recipes;
using Maxwell.SemiFramework.Data.SemiTermDef;
using Maxwell.SemiFramework.UIComponent.AlignRecipe.ViewModel;
using MaxwellFramework.Common;
using MaxwellFramework.Core.Common;
using MaxwellFramework.Core.Events;
using MaxwellFramework.Core.Interfaces;
using MwFramework.Controls.UIControl.ViewModel;
//using MwFramework.DeviceShared.Log;
using MwFramework.ManagerService;
using MXSDC2023.BLL.BladeOperator;
using MXSDC2023.BLL.DeviceOperator;
using MXSDC2023.Common;
using MXSDC2023.Device.PLC;
using MXSDC2023.Models.Parameter;
using MXSDC2023.Models.Parameter.ManufacturerMaintenance;
using MXSDC2023.Models.Parameter.Recipe;
using MXSDC2023.Models.Parameter.System;
using MXSDC2023.Models.ProcessData;
using MXSDC2023.UIComponent.HomePage.Graph;
using MXSDC2023.UIComponent.Recipe.ViewModel;
using Stylet;
using StyletIoC.Internal;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data.Common;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Xml.Serialization;

namespace MXSDC2023.BLL.ParameterOperator
{

    /// <summary>
    /// 参数管理
    /// </summary>
    public class ParameterManager : IHandle<RecipeChanged>,IHandle<UpdateParaEvent<AlignInfoRecipe>>
    {
        #region Fields

        /// <summary>
        /// 平台参数服务
        /// </summary>
        private IParamList _paraService;

        /// <summary>
        /// 平台参数管理
        /// </summary>
        private IParameterManager _parameterManager;

        /// <summary>
        /// PLC控制器
        /// </summary>
        private PLCControler _plcControler = null;

        /// <summary>
        /// 事件聚合器
        /// </summary>
        private IEventAggregator _eventAggregator = null;

        /// <summary>
        /// 数据监控
        /// </summary>
        private VisualDataServicer _visualDataServicer;

        #endregion

        #region Propertys

        private static ParameterManager _instance;

        /// <summary>
        /// 单例对象
        /// </summary>
        public static ParameterManager Instance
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
        /// 系统参数
        /// </summary>
        public SDCParameter Parameter { get; private set; }

        /// <summary>
        /// 应用配方名称
        /// </summary>
        public string ApplyRecipeName { get; private set; } = string.Empty;

        /// <summary>
        /// 应用配方PPID
        /// </summary>
        public string PPID { get; private set; } = string.Empty;
        #endregion

        #region Initialize Function
        private ParameterManager()
        {
            this.Parameter = IoC.Get<SDCParameter>();
            this._parameterManager = IoC.Get<IParameterManager>();
            this._paraService = _parameterManager as IParamList;
            this._plcControler = DeviceManager.Instance.PLCControler;
            this._visualDataServicer = VisualDataServicer.Instance;
            var eventAggregrtor = IoC.Get<IEventAggregator>();
            eventAggregrtor.Unsubscribe(this);
            eventAggregrtor.Subscribe(this);
        }
        #endregion

        #region Public Function

        /// <summary>
        /// 初始化参数
        /// </summary>
        public void InitializeParam()
        {
            this._parameterManager.Read();

            this.LoadSystemParameter(this.Parameter);

            IRouter router = IoC.Get<IRouter>();
            _eventAggregator = IoC.Get<IEventAggregator>();

            //平台的旧账
            ObservableCollection<RecipeItemViewModel> recipeItemViewModels = new ObservableCollection<RecipeItemViewModel>()
            {
                new RecipeItemViewModel() { Header = "切割参数", TabModel = new RecipeInfoViewModel() },

                //new RecipeFileItemViewModel() { Header = "切割参数2", TabModel = new RecipeInfo2ViewModel() },
                new RecipeItemViewModel() { Header = "对准参数", TabModel = new AlignParaRecipeViewModel(router, IoC.Get<IParameterManager>()) },
                new RecipeItemViewModel() { Header = "清洗参数", TabModel = new CleaningParameterViewModel() },
                new RecipeItemViewModel() { Header = "刀痕检测参数", TabModel = new KerfCheckViewModel() },

                //new RecipeFileItemViewModel() { Header = "刀痕检测参数2", TabModel = new KerfCheck2ViewModel() },
                new RecipeItemViewModel() { Header = "镭痕检测", TabModel = new LGKerfCheckViewModel() },
                new RecipeItemViewModel() { Header = "SubIndex", TabModel = new Sub_IndexViewModel() },
                new RecipeItemViewModel() { Header = "晶圆信息", TabModel = new WaferInfoFakeViewModel(router) },
            };

            _paraService.IMessage = IoC.Get<IRecipeService>();
            _paraService.IMessage.RecipeItemList = recipeItemViewModels;

            var recipeService = IoC.Get<IRecipeService>() as RecipeFileService;
            recipeService.RecipeComponent = IoC.Get<IRecipeComponent>();

            // 创建默认配方并保存
            if (_paraService.IMessage.RecipeList.Count() == 0)
            {
                recipeService.NewRecipe("Default", "");
                recipeService.SaveRecipe();
            }

            recipeService.Open();
            recipeService.Apply();
    
            WaferInfoRecipe waferInfoRecipe = _paraService.GetRecipeParameter<WaferInfoRecipe>().Clone() as WaferInfoRecipe;

            if (waferInfoRecipe != null)
            {
                if (Parameter.RecipeInfoItem.CutMode == Models.EnumType.CutMode.A || Parameter.RecipeInfoItem.CutMode == Models.EnumType.CutMode.A_UP)
                {
                    waferInfoRecipe.Initial(2);
                }
                else if (Parameter.RecipeInfoItem.CutMode == Models.EnumType.CutMode.Sub_Index)
                {
                    waferInfoRecipe.Initial(4);
                }
            }

            UpdateApplyRecipeParameter(waferInfoRecipe);

            RecipeInfoItem recipeInfoItem = _paraService.GetRecipeParameter<RecipeInfoItem>();

            if (recipeInfoItem != null)
            {
                recipeInfoItem.Initial();
            }

            UpdateApplyRecipeParameter(recipeInfoItem);

            AlignInfoRecipe alignInfoRecipe = _paraService.GetRecipeParameter<AlignInfoRecipe>().Clone() as AlignInfoRecipe;

            if (alignInfoRecipe != null)
            {
                alignInfoRecipe.Initial(4);
            }

            Sub_IndexItem subIndexItem = _paraService.GetRecipeParameter<Sub_IndexItem>().Clone() as Sub_IndexItem;

            if (subIndexItem != null)
            {
                if (recipeInfoItem.CutMode == Models.EnumType.CutMode.A)
                {
                    subIndexItem.CH1Parameter.EnableCH = true;
                    subIndexItem.CH2Parameter.EnableCH = true;

                    subIndexItem.CH3Parameter.EnableCH = false;
                    subIndexItem.CH4Parameter.EnableCH = false;
                }
            }

            UpdateApplyRecipeParameter(alignInfoRecipe);

            this.Parameter.Load();

            #region 数据监控

            this._visualDataServicer.CreateDB();
            this._visualDataServicer.CreateDataTable("MonitorItem", new Dictionary<string, Type>()
            {
                { "Name", typeof(string) },
                { "Date", typeof(DateTime) },
                { "Value", typeof(double) },
            });

            this._visualDataServicer.CycleDeletion("MonitorItem");
            //开启实时数据读写监控值开启
            this._visualDataServicer.RecordPressureData(this.Parameter.EquipmentParameter.EquipmentInfoItem.RatedCurrent);

            #endregion

        }

        private void AlignParaRecipeViewModel_UpdateParaEvent(AlignInfoRecipe updatePara)
        {
            this.Parameter.AlignInfoItem.UpdatePartRecipeParameter(updatePara);
        }

        public void DefaultRecipeInitial()
        {
            RecipeInfoItem recipeInfoItem = _paraService.GetRecipeParameter<RecipeInfoItem>().Clone() as RecipeInfoItem;
            if(recipeInfoItem.PreCutParam == string.Empty)
            {
                string id = "0";
                if (Parameter.PreCutParameter.PreCutParamList.Count() != 0)
                {
                    id = Parameter.PreCutParameter.PreCutParamList[0].Id;
                  
                }
                recipeInfoItem.PreCutParam = id;
                UpdateApplyRecipeParameter(recipeInfoItem);
                PreCutManager.Instance.InitializePreTasks(id);
            }
        }

        /// <summary>
        /// 料盒参数初始化
        /// </summary>
        public void ProductBoxInitialize()
        {
            Parameter.ProcessSettingParameter.Item.ProcessLayerList.Clear();
            Parameter.ProcessSettingParameter.Item.InspectLayerList.Clear();

            //料盒ID显示从1开始
            if (Parameter.SDCSizeChangeParameter != null)
            {
                if (Parameter.SDCSizeChangeParameter.CurrentFrame != null)
                {
                    for (int i = 0; i < Parameter.SDCSizeChangeParameter.CurrentFrame.Floor; i++)
                    {
                        Parameter.ProcessSettingParameter.Item.ProcessLayerList.Add(i + 1);
                        Parameter.ProcessSettingParameter.Item.InspectLayerList.Add(i);
                    }

                    Parameter.ProcessSettingParameter.Item.InspectLayerList.Add((int)Parameter.SDCSizeChangeParameter.CurrentFrame.Floor);
                }
            }

            Parameter.ProcessSettingParameter.Write();

            //更新内存的值
            Parameter.UpdateParameter(Parameter.ProcessSettingParameter);
        }

        /// <summary>
        /// 获取当前应用配方路径
        /// </summary>
        /// <returns>当前配方路径</returns>
        public string GetApplyRecipePath()
        {
            return _paraService.IMessage.CurApplyRecipePath;
        }

        /// <summary>
        /// 重新刷新项目中配方参数内存
        /// </summary>
        public void UpdateRecipe()
        {
            if (!string.IsNullOrEmpty(ApplyRecipeName) || !string.IsNullOrEmpty(PPID))
            {
                _eventAggregator.Publish(new RecipeChanged() { RecipeName = ApplyRecipeName, PPID = PPID });
            }
        }

        /// <summary>
        /// 配方变更通知
        /// </summary>
        /// <param name="message">配方变更参数</param>
        public void Handle(RecipeChanged message)
        {
            ApplyRecipeName = message.RecipeName;
            PPID = message.PPID;
            this.Parameter.UpdateRecipeParameter(_paraService.GetRecipeParameter<RecipeInfoItem>());
            this.Parameter.UpdateRecipeParameter(_paraService.GetRecipeParameter<Sub_IndexItem>());
            this.Parameter.UpdateRecipeParameter(_paraService.GetRecipeParameter<KerfCheckDataItem>());
            this.Parameter.UpdateRecipeParameter(_paraService.GetRecipeParameter<AlignInfoRecipe>());
            this.Parameter.UpdateRecipeParameter(_paraService.GetRecipeParameter<LGKerfCheckItem>());
            this.Parameter.UpdateRecipeParameter(_paraService.GetRecipeParameter<WaferInfoRecipe>());
            this.Parameter.UpdateRecipeParameter(_paraService.GetRecipeParameter<CleaningParamItem>());
            LogLights("RecipeChanged");
            SDCManager.Instance.ProcessEnter?.WaitForSecondConfirm?.Set(false);
        }

        /// <summary>
        /// 更新配方参数到当前应用的程式
        /// </summary>
        /// <param name="recipeParameters">配方参数对象</param>
        public void UpdateApplyRecipeParameter(params IRecipeParameter[] recipeParameters)
        {
            try
            {
                //LogService.LogParameterChange(true);

                foreach (var item in recipeParameters)
                {
                    _paraService.WriteApply(item);
                }

                //TODO:后续需注意是否有当前应用配方路径为空的情况
                _eventAggregator.Publish(new RecipeChanged() { RecipeName = this.ApplyRecipeName, PPID = PPID });
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                //LogService.LogParameterChange(false);
            }
        }


        /// <summary>
        /// 多配方文件写入
        /// </summary>
        /// <param name="recipeParameters">配方参数对象</param>
        public void MultiWriteAsync(params IRecipeParameter[] recipeParameters)
        {
            try
            {
                //后续可以考虑异步，IO操作最佳性能是异步写法
                var list = new Task[recipeParameters.Length];
                for (int i = 0; i < recipeParameters.Length; i++)
                {
                    var index = i;
                    list[i] = Task.Run(() =>
                    {
                        _paraService.Write(recipeParameters[index]);
                    });
                }
                Task.WaitAll(list);

            }
            catch (Exception ex)
            {
                LogService.LogInfoException(ex, true);
            }
        }

        /// <summary>
        /// 更新非配方参数
        /// </summary>
        /// <param name="parameter">参数对象</param>
        public void UpdateSystemParamter(IParameter parameter)
        {
            //更新文件
            parameter.Write();

            //更新内存
            Type type = parameter.GetType();
            var propertiesInfos = this.Parameter.GetType().GetProperties();
            var targetProperty = propertiesInfos.Where(r => r.PropertyType == type).FirstOrDefault();
            if (targetProperty != null)
            {
                //非索引属性
                if (targetProperty.GetIndexParameters().Length == 0)
                {
                    var propertyValue = targetProperty.GetValue(this.Parameter) as ParameterBase;
                    propertyValue.Copy(GetParameter(propertyValue));
                }
                else
                {
                    throw new Exception("void UpdateParameter(IParameter parameter)目前未包含索引属性处理！");
                }
            }
            else
            {
                throw new NullReferenceException($"参数对象中不包含属性类型为:{type.Name} 的参数属性。");
            }

        }

        /// <summary>
        /// 上传参数到PLC
        /// </summary>
        /// <param name="parameter">要写入的参数对象</param>
        /// <param name="notCanWriteProperties">不能写入PLC的参数名称(两个属性对应PLC一个寄存器的情况)</param>
        public void UpLoadToPLC<T>(T parameter, params string[] notCanWriteProperties)
        {
            var propertys = parameter.GetType().GetProperties();
            foreach (var item in propertys)
            {
                if (!notCanWriteProperties.Contains(item.Name))
                {
                    var res = AttributeHelper.GetAttributeFromProperty<PLCRegisterAddressAttribute>(parameter, item.Name);
                    if (res != null)
                    {
                        _plcControler.SetValueToRegister(res.GroupName, res.StructBlock, res.Address, item.GetValue(parameter), res.ValueType, true);
                    }
                }
            }
        }

        /// <summary>
        /// 上传参数到PLC(缓存)
        /// </summary>
        /// <param name="parameter">要写入的参数对象</param>
        /// <param name="notCanWriteProperties">不能写入PLC的参数名称(两个属性对应PLC一个寄存器的情况)</param>
        public void UpLoadToPLCUseBuff<T>(T parameter, params string[] notCanWriteProperties)
        {
            var propertys = parameter.GetType().GetProperties();
            var stopwatch = new System.Diagnostics.Stopwatch();
            Dictionary<PLCRegisterAddressAttribute, object> keyValues = new Dictionary<PLCRegisterAddressAttribute, object>();

            stopwatch.Start();
            // 01 获取当前参数中需要与PLC交互的数据项
            foreach (var item in propertys)
            {
                if (!notCanWriteProperties.Contains(item.Name))
                {
                    var res = AttributeHelper.GetAttributeFromProperty<PLCRegisterAddressAttribute>(parameter, item.Name);
                    if (res != null)
                    {
                        keyValues.Add(res, item.GetValue(parameter));
                    }
                }
            }

            int count = keyValues.Count;

            // 02 筛选与PLC缓存不一致的对象
            List<PLCRegisterAddressAttribute> removeList = new List<PLCRegisterAddressAttribute>();
            foreach (var key in keyValues.Keys)
            {
                object val = _plcControler.GetValueFromRegister(key.GroupName, key.StructBlock, key.Address, false);
                if (val != null && val.EqualsEx(keyValues[key]))
                {
                    removeList.Add(key);
                }
            }

            removeList.ForEach(r => keyValues.Remove(r));
            int writeCount = keyValues.Count;

            // 03 写入PLC
            foreach (var key in keyValues.Keys)
            {
                _plcControler.SetValueToRegister(key.GroupName, key.StructBlock, key.Address, keyValues[key], key.ValueType, true);
            }

            // 04 写入校验
            if (keyValues.Count > 0)
            {
                bool writeOK = false;
                int timeOut = 0;
                int delay = 100; // ms
                int timeMax = 20 * 1000 / delay; // 20S
                while (!writeOK && timeOut++ < timeMax)
                {
                    System.Threading.Thread.Sleep(delay);
                    writeOK = true;
                    removeList = new List<PLCRegisterAddressAttribute>();
                    foreach (var key in keyValues.Keys)
                    {
                        object val = _plcControler.GetValueFromRegister(key.GroupName, key.StructBlock, key.Address, false);
                        if (val != null && val.EqualsEx(keyValues[key]))
                        {
                            removeList.Add(key);
                        }
                        else
                        {
                            writeOK &= false;
                            LogService.LogDebugInfo($"Cur:{keyValues[key]},Plc:{val}");
                        }
                    }

                    if (!writeOK)
                    {
                        removeList.ForEach(r => keyValues.Remove(r));
                    }
                }

                stopwatch.Stop();
                LogService.LogDebugInfo($"写入用时:{stopwatch.ElapsedMilliseconds}ms 参数个数:{count},{writeCount}");
                stopwatch = null;

                if (timeOut >= 1000) MaxwellControl.Controls.MessageBox.Show("设置超时");
                if (!writeOK) MaxwellControl.Controls.MessageBox.Show("设置失败");
            }
            else
            {
                LogService.LogDebugInfo($"{parameter.GetType().Name}无需写入");
            }
        }

        /// <summary>
        /// 检查PLC中参数是否与PC相同
        /// </summary>
        public void CheckParameterWhetherPLCSameToPC()
        {
            try
            {
                var propertys = this.Parameter.GetType().GetProperties();
                bool compareError = false;
                foreach (var item in propertys)
                {
                    var property = item.GetValue(Parameter);
                    if (property == null)
                        continue;
                    if (!CheckParameterItem(property))
                    {
                        compareError = true;
                    }
                }

                if (compareError)
                {
                    LogService.LogShowString("参数校验失败，请在日志中查看具体信息！");
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        /// <summary>
        ///  对比子参数
        /// </summary>
        /// <param name="sender">参数</param>
        /// <returns>
        /// true : 正常
        /// <br/>
        /// false: 异常
        /// </returns>
        public bool CheckParameterItem(object sender)
        {
            var subPropertys = sender.GetType().GetProperties();
            foreach (var subProperty in subPropertys)
            {
                var isNeedFindSubPros = AttributeHelper.GetAttributeFromProperty<NeedFindSubPropertysAttribute>(sender, subProperty.Name);
                if (isNeedFindSubPros != null)
                {
                    CheckParameterItem(subProperty.GetValue(sender));
                }

                var res = AttributeHelper.GetAttributeFromProperty<PLCRegisterAddressAttribute>(sender, subProperty.Name);
                if (res != null)
                {
                    if (res.IsSkipCheck)
                    {
                        continue;
                    }

                    var value = _plcControler.GetValueFromRegister(res.GroupName, res.StructBlock, res.Address);
                    if (value == null)
                    {
                        continue;
                    }

                    var subPropertyValue = subProperty.GetValue(sender);

                    //若参数类型为浮点型，需确认精度范围
                    if (value.GetType() == typeof(double) || value.GetType() == typeof(float))
                    {
                        if (subPropertyValue is Enum)
                        {
                            subPropertyValue = (int)subPropertyValue;
                        }

                        string valueStr = value.ToString();
                        string subPropertyValueStr = subPropertyValue.ToString();

                        if (!double.TryParse(valueStr, out double valueDouble))
                        {
                            throw new Exception($"非法数值类型,地址{res.GroupName}.{res.StructBlock}.{res.Address}值{valueStr}");
                        }

                        if (!double.TryParse(subPropertyValueStr, out double subPropertyValueDouble))
                        {
                            //针对枚举类型单独判断
                            if (subPropertyValue.GetType().IsEnum)
                            {
                                subPropertyValueDouble = (int)subPropertyValue;
                            }
                            else
                            {
                                throw new Exception($"非法数值类型,地址{res.GroupName}.{res.StructBlock}.{res.Address}值{subPropertyValueStr}");
                            }
                        }

                        if (!ValueCompareHelper.DoubleEqualityCompare(valueDouble, subPropertyValueDouble))
                        {
                            //记录日志，显示UI信息栏
                            var parameterInfo = AttributeHelper.GetAttributeFromProperty<ParameterInfoAttribute>(sender, subProperty.Name);
                            if (parameterInfo != null)
                            {
                                LogService.LogDebugInfo($"参数校验,{parameterInfo.PageName},{parameterInfo.GroupName},{parameterInfo.ValueName} PC={subPropertyValue}与PLC={value},不一致！");
                                return false;
                            }
                            else
                            {
                                throw new Exception($"参数{sender.GetType().Name}的属性{subProperty.Name}，未添加参数信息");
                            }
                        }
                    }
                    else
                    {
                        if (res.ValueType == ERegisterType.IntToBool)
                        {
                            if (subPropertyValue is Enum)
                            {
                                bool propertyValue = (int)subPropertyValue == 1 ? true : false;

                                subPropertyValue = propertyValue;
                            }
                        }

                        if (res.ValueType == ERegisterType.EnumToInt)
                        {
                            subPropertyValue = (int)subPropertyValue;
                        }

                        if (!value.Equals(subPropertyValue))
                        {
                            //记录日志，显示UI信息栏
                            var parameterInfo = AttributeHelper.GetAttributeFromProperty<ParameterInfoAttribute>(sender, subProperty.Name);
                            if (parameterInfo != null)
                            {
                                LogService.LogDebugInfo($"参数校验,{parameterInfo.PageName},{parameterInfo.GroupName},{parameterInfo.ValueName} PC={subPropertyValue}与PLC={value},不一致！");
                                return false;
                            }
                            else
                            {
                                throw new Exception($"参数{sender.GetType().Name}的属性{subProperty.Name}，未添加参数信息");
                            }
                        }
                    }
                }
            }

            return true;
        }

        /// <summary>
        /// 获取当前通道角度
        /// </summary>
        /// <param name="currentChannel">当前通道</param>
        /// <returns>通道角度</returns>
        public double GetCurrentCHAngle(EChannelType currentChannel)
        {
            var chParameter = Parameter.WaferInfoItem.ChannelInfoItemList.Find(r => r.WaferChannel == currentChannel);
            return chParameter.Angle + chParameter.AngleOffset;
        }

        /// <summary>
        /// 获取打开的配方参数
        /// </summary>
        /// <typeparam name="T">IRecipeParameter</typeparam>
        /// <returns>配方参数</returns>
        public T GetOpenRecipeItem<T>()
        where T : IRecipeParameter
        {
            return _paraService.GetRecipeParameter<T>();
        }

        /// <summary>
        /// 计算磨刀板剩余量
        /// </summary>
        public void CalcSharpenSurplus()
        {
            /*磨刀板中心、磨刀板长度、上次切割位置 计算剩余量*/
            var z1SharpCenterY = Parameter.ExtendFunctionParameter.SubCTSetupItem.Z1SubCTY;
            var z1SharpLength = Parameter.EquipmentParameter.SubCTEQParameter.Z1SubCTLength - Parameter.ExtendFunctionParameter.SubCTExItem.SubCTClearanceY * 2;
            var z2SharpCenterY = Parameter.ExtendFunctionParameter.SubCTSetupItem.Z2SubCTY;
            var z2SharpLength = Parameter.EquipmentParameter.SubCTEQParameter.Z2SubCTLength - Parameter.ExtendFunctionParameter.SubCTExItem.SubCTClearanceY * 2;
            var startPosZ1 = Parameter.EquipmentParameter.SubCTEQParameter.Z1SubCTStartPos > 0 ? Parameter.EquipmentParameter.SubCTEQParameter.Z1SubCTStartPos : z1SharpCenterY - z1SharpLength / 2.0;
            var startPosZ2 = Parameter.EquipmentParameter.SubCTEQParameter.Z2SubCTStartPos > 0 ? Parameter.EquipmentParameter.SubCTEQParameter.Z2SubCTStartPos : z2SharpCenterY + z2SharpLength / 2.0;
            Parameter.EquipmentParameter.SubCTEQParameter.Z1SharpenSurplus = z1SharpCenterY - startPosZ1 + z1SharpLength / 2.0;
            Parameter.EquipmentParameter.SubCTEQParameter.Z2SharpenSurplus = startPosZ2 - z2SharpCenterY + z2SharpLength / 2.0;
        }

        /// <summary>
        /// 获取配方下配方参数
        /// </summary>
        /// <param name="item">配方对象</param>
        /// <param name="recipeTabModels">参数类型集合</param>
        /// <returns>获取到的配方参数</returns>
        public List<IRecipeParameter> ReadRecipe(RecipeItem item, List<IRecipeTabModel> recipeTabModels)
        {
            List<IRecipeParameter> list = new List<IRecipeParameter>();
            string path = Path.Combine(GlobalPathHelper.G_RecipeConfigurePath, item.ParentPath, item.PPID);
            foreach (IRecipeTabModel tagModelItem in recipeTabModels)
            {
                string path2 = Path.Combine(path, tagModelItem.FileName);
                if (!File.Exists(path2))
                {
                    continue;
                }

                var paramItem = FileHelper.ReadXMLBackObject(path2, tagModelItem.ParameterType);
                if (paramItem != null && paramItem is IRecipeParameter recipeParam)
                {
                    list.Add(recipeParam);
                }
            }
            return list;
        }

        public void Handle(UpdateParaEvent<AlignInfoRecipe> message)
        {
            this.Parameter.AlignInfoItem.UpdatePartRecipeParameter(message.UpdatePara);

            LogLights("UpdateParaEvent");
            LogService.LogInfoProcess($"DMW,对准参数,OK");
        }


        private void LogLights(string prefix)
        {
            var sb = new StringBuilder();
            foreach (var item in Parameter.AlignInfoItem.HighAngleAlignInfoItem.HighAngleCHInfoItemCollection)
            {
                sb.Append(item.CurrentCH.ToString() + " : [");
                sb.Append(string.Join(",", item.LightConfigItemCollection.Select(p => p.Name + " : " + p.Value)));
                sb.Append(item.CurrentCH.ToString() + "]  ");
            }
            LogService.LogDebugInfo($"光量验证 {prefix} {sb.ToString()}");
        }
        #endregion

        #region Private Function

        /// <summary>
        /// 加载非配方参数
        /// </summary>
        /// <param name="parameter">系统参数对象</param>
        private void LoadSystemParameter(object parameter)
        {
            Type type = parameter.GetType();
            var propretys = type.GetProperties();
            foreach (var prop in propretys)
            {
                if (prop.PropertyType.GetBaseTypes().Contains(typeof(ParameterBase)))
                {
                    var value = prop.GetValue(parameter) as ParameterBase;
                    prop.SetValue(parameter, this.GetParameter(value), null);
                }
            }
        }

        /// <summary>
        /// 通过类型获取平台参数
        /// </summary>
        /// <typeparam name="T">参数类型</typeparam>
        /// <returns>系统参数</returns>
        private T GetParameter<T>(T parameter)
        where T : IParameter
        {
            return this._paraService.GetParameter(parameter);
        }

        /// <summary>
        /// 创建单例对象
        /// </summary>
        [MethodImpl(MethodImplOptions.Synchronized)]
        private static void CreateInstance()
        {
            if (_instance is null)
            {
                _instance = new ParameterManager();
            }
        }

        #endregion

        #region Destruct Function

        #endregion
    }
}
