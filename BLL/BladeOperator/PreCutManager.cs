using MXSDC2023.BLL.ParameterOperator;
using MXSDC2023.Models.EnumType;
using MXSDC2023.Models.Parameter;
using MXSDC2023.Models.Parameter.Recipe;
using Stylet;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using MessageBox= MaxwellControl.Controls.MessageBox;
using System.Collections.ObjectModel;
using System.Reflection.Emit;
using System.Windows;
using MXSDC2023.Common;
using MaxWellGeneralLog.Extension;
using MwFramework.ManagerService;
using MXSDC2023.Models.Parameter.System;
using System.Data.Common;
using MXSDC2023.Models.ProcessData;
using System.Windows.Markup.Localizer;
using Maxwell.SemiFramework.Data.SemiTermDef;
using MXSDC2023.BLL.DeviceOperator;

namespace MXSDC2023.BLL.BladeOperator
{
    /// <summary>
    /// 预切割程序管理
    /// </summary>
    public class PreCutManager : PropertyChangedBase
    {
        #region field

        /// <summary>
        /// 默认预切割名称
        /// </summary>
        private string _defaultName = "Maxwell";

        private static PreCutManager _instance;

        /// <summary>
        /// 参数
        /// </summary>
        private SDCParameter _parameter = null;

        /// <summary>
        /// 刀片信息管理
        /// </summary>
        private BladeManager _bladeManager = null;
        #endregion

        #region propertys

        /// <summary>
        /// 单例对象
        /// </summary>
        public static PreCutManager Instance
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
        /// 应用的预切割参数
        /// </summary>
        public PreCutParamItem PreCutParamApply { get; private set; } = null;

        /// <summary>
        /// 预切割程序集合
        /// </summary>
        public ObservableCollection<PreCutParamItem> PreCutProgramList { get => ParameterManager.Instance.Parameter.PreCutParameter.PreCutParamList; }

        /// <summary>
        /// 预切割是否运行中
        /// </summary>
        public bool IsRunning { get => ParameterManager.Instance.Parameter.PreCutParameter.PreCutState.IsRunning; }

        /// <summary>
        /// 标识在Step模式下Z2是否开始切割
        /// </summary>
        public bool IsZ2StartCuttingInStep { get; set; } = false;

        #endregion

        #region initialize function
        private PreCutManager()
        {
            this._parameter = ParameterManager.Instance.Parameter;
            _bladeManager = BladeManager.Instance;
        }
        #endregion

        #region public function

        /// <summary>
        /// 初始化预切割任务
        /// </summary>
        /// <param name="id">应用配方的预切割程式序号</param>
        public void InitializePreTasks(string id)
        {
            if (!string.IsNullOrEmpty(id))
            {
                //创建默认程序
                if (!_parameter.PreCutParameter.PreCutParamList.ToList().Exists(r => r.Id == id))
                {
                    this.CreatePreCutProgram(id);
                }

                this.ApplyPreCutPorcess(id);
            }
            else
            {
                if (_parameter.PreCutParameter.PreCutParamList.Count() == 0)
                {
                    this.CreatePreCutProgram("0");
                }
            }
        }

        /// <summary>
        /// 应用预切割程式名称
        /// </summary>
        /// <param name="id">程式唯一id</param>
        public void ApplyPreCutPorcess(string id)
        {
            if (!_parameter.PreCutParameter.PreCutParamList.ToList().Exists(r => r.Id == id))
            {
                throw new Exception($"不存在预切割程式：{id},请确认预切割程序集是否包含。");
            }

            this.PreCutParamApply = _parameter.PreCutParameter.PreCutParamList.Where(r => r.Id == id).Select(r => r.Clone() as PreCutParamItem).First();
        }

        /// <summary>
        /// 新建预切割程序
        /// </summary>
        /// <param name="id">预切割程序id</param>
        public void CreatePreCutProgram(string id)
        {
            Application.Current.Dispatcher.Invoke(() =>
            {
                _parameter.PreCutParameter.PreCutParamList.Add(new PreCutParamItem() { Id = id, Name = _defaultName });
                _parameter.PreCutParameter.Write();
            });
        }

        /// <summary>
        /// 删除预切割程式
        /// </summary>
        /// <param name="id">程序Id</param>
        /// <param name="programName">程序名</param>
        /// <returns>是否删除成功</returns>
        public bool RemovePreCutProgram(string id, string programName)
        {
            if (_parameter.PreCutParameter.PreCutParamList.Count() == 1)
            {
                LogService.LogShowString("删除失败，至少需要存在一个预切割程式！");
                return false;
            }

            if (PreCutParamApply != null)
            {
                if (PreCutParamApply.Id == id)
                {
                    LogService.LogShowString("删除程式为当前应用配方选中的预切割程式，无法删除！");
                    return false;
                }
            }

            var targetProgram = _parameter.PreCutParameter.PreCutParamList.ToList().Find(r => r.Id == id);
            if (targetProgram is null)
            {
                throw new Exception($"不存在预切割程式：{programName},请确认预切割程式集是否包含。");
            }

            Application.Current.Dispatcher.Invoke(() =>
            {
                _parameter.PreCutParameter.PreCutParamList.Remove(targetProgram);
                _parameter.PreCutParameter.Write();
            });

            return true;
        }

        /// <summary>
        /// 复制预切割程序
        /// </summary>
        /// <param name="sourceID">选中预切割ID</param>
        /// <param name="targetID">新程序ID</param>
        public void CopyPreCutProgram(string sourceID, string targetID)
        {
            if (_parameter.PreCutParameter.PreCutParamList.ToList().Exists(r => r.Id == targetID))
            {
                throw new Exception($"已存在预切割程式：{targetID},无法重复创建！");
            }

            var sourceProgram = _parameter.PreCutParameter.PreCutParamList.ToList().Find(r => r.Id == sourceID);
            if (sourceProgram is null)
            {
                throw new Exception($"不存在预切割程式：{sourceID},请确认预切割程序集是否包含。");
            }

            var targetProgram = sourceProgram.Clone() as PreCutParamItem;
            targetProgram.Id = targetID;
            Application.Current.Dispatcher.Invoke(() =>
            {
                _parameter.PreCutParameter.PreCutParamList.Add(targetProgram);
                _parameter.PreCutParameter.PreCutParamList = new ObservableCollection<PreCutParamItem>(_parameter.PreCutParameter.PreCutParamList.OrderBy(s => s.Id));
                this.SavePreCutProgram(targetProgram);
            });
        }

        /// <summary>
        /// 获取选中预切割程序备份
        /// </summary>
        /// <param name="programName">选中的程式名称</param>
        /// <returns>预切割程序</returns>
        public PreCutParamItem GetSelectedCopy(string programName)
        {
            var targetProgram = _parameter.PreCutParameter.PreCutParamList.ToList().Find(r => r.Name == programName);
            if (targetProgram is null)
            {
                throw new Exception($"不存在预切割程式：{programName},请确认预切割程序集是否包含。");
            }

            return targetProgram.Clone() as PreCutParamItem;
        }

        /// <summary>
        /// 保存预切割程序
        /// </summary>
        /// <param name="preCutParam">要保存的预切割程序</param>
        public void SavePreCutProgram(PreCutParamItem preCutParam)
        {
            var targetProgram = _parameter.PreCutParameter.PreCutParamList.ToList().Find(r => r.Id == preCutParam.Id);
            LogService.LogParameterChange(true);
            targetProgram.CopyValue(preCutParam);
            LogService.LogParameterChange(false);
            if (PreCutParamApply != null && PreCutParamApply.Id == preCutParam.Id)
            {
                PreCutParamApply.CopyValue(preCutParam);
            }

            _parameter.PreCutParameter.Write();
        }

        /// <summary>
        /// 预切割重新启动
        /// </summary>
        public void ReStartPreCut()
        {
            LogService.LogDebugInfo("预切割重新启动");
            StopPreCut();
            StartPreCut();
        }

        /// <summary>
        /// 获取预切割速度
        /// </summary>
        /// <param name="cutMethod">切割模式</param>
        /// <param name="defaultSpeed">默认速度</param>
        /// <param name="cutLength">切割长度</param>
        /// <param name="finished">是否完成预切割</param>
        /// <returns>预切割速度</returns>
        public double GetPreCutSpeed(CutMethod cutMethod, double defaultSpeed, double cutLength, out bool finished)
        {
            finished = false;
            if (!_parameter.PreCutParameter.PreCutState.IsRunning)
            {
                return defaultSpeed;
            }
            else
            {
                //更新初始位置
                if (_parameter.PreCutParameter.PreCutState.CurrentIndex == -1)
                {
                    bool useNew = true;
                    switch (cutMethod)
                    {
                        case CutMethod.Z1:
                            useNew = _bladeManager.Z1BladeInfoItem.IsNew;
                            break;
                        case CutMethod.Z2:
                            useNew = _bladeManager.Z2BladeInfoItem.IsNew;
                            break;
                        case CutMethod.Dual:
                            useNew = _bladeManager.Z2BladeInfoItem.IsNew || _bladeManager.Z1BladeInfoItem.IsNew;
                            break;
                        case CutMethod.Step:
                            if (!IsZ2StartCuttingInStep)
                            {
                                //Z2未开始进行切割
                                useNew = _bladeManager.Z1BladeInfoItem.IsNew;
                            }
                            else
                            {
                                //Z2开始实切
                                useNew = _bladeManager.Z1BladeInfoItem.IsNew || _bladeManager.Z2BladeInfoItem.IsNew;
                                IsZ2StartCuttingInStep = false;
                            }
                            LogService.LogDebugInfo($"[预切割], step mode, use new = {useNew}");
                            break;
                        default:
                            break;
                    }

                    if (useNew)
                    {
                        _parameter.PreCutParameter.PreCutState.CurrentIndex = _parameter.PreCutParameter.PreCutState.StartIndexOfNew - 1;
                    }
                    else
                    {
                        _parameter.PreCutParameter.PreCutState.CurrentIndex = _parameter.PreCutParameter.PreCutState.StartIndexOfOld - 1;
                    }
                    //根据是否为新刀设置与切割停止的Index
                    _parameter.PreCutParameter.PreCutState.SetStopIndex(useNew);
                    LogService.LogDebugInfo($"【预切割】设定StopIndex, IsNewBlade={useNew}, StopIndex = {_parameter.PreCutParameter.PreCutState.UsingStopPreCutIndex}");
                }

                double speed = 0;

                if (_parameter.PreCutParameter.PreCutState.UsingStopPreCutIndex >= 0)
                {
                    while (_parameter.PreCutParameter.PreCutState.ExecuteContent.Count > _parameter.PreCutParameter.PreCutState.CurrentIndex)
                    {
                        var currentCondition = _parameter.PreCutParameter.PreCutState.ExecuteContent[_parameter.PreCutParameter.PreCutState.CurrentIndex];
                        if (currentCondition.Speed == 0 || currentCondition.Condition == 0)
                        {
                            Thread.Sleep(5);
                            LogService.LogDebugInfo($"【预切割】continue, CurrentIndex = {_parameter.PreCutParameter.PreCutState.CurrentIndex}");
                            //跳过非法数据
                            _parameter.PreCutParameter.PreCutState.CurrentIndex++;
                            continue;
                        }

                        // currentCondition.Index 用于记录length/Lines的累加值
                        if (currentCondition.Index < currentCondition.Condition)
                        {
                            speed = currentCondition.Speed;

                            if (_parameter.PreCutParameter.PreCutState.Unit == PreCutUnitType.Length)
                            {
                                //切割Length累加
                                currentCondition.Index += (cutLength / 1000);
                            }
                            else
                            {
                                //切割Lines累加
                                currentCondition.Index++;
                            }

                            break;
                        }
                        else
                        {
                            _parameter.PreCutParameter.PreCutState.CurrentIndex++;
                        }
                    }
                }

                if (_parameter.PreCutParameter.PreCutState.UsingStopPreCutIndex < 0 || _parameter.PreCutParameter.PreCutState.CurrentIndex == _parameter.PreCutParameter.PreCutState.UsingStopPreCutIndex || speed == 0)
                {
                    var lastCondition = _parameter.PreCutParameter.PreCutState.ExecuteContent[_parameter.PreCutParameter.PreCutState.CurrentIndex];

                    if(lastCondition.Index - lastCondition.Condition >=0 || speed == 0)
                    {
                        StopPreCut();
                        finished = true;
                        LogService.LogDebugInfo($"【预切割】关闭预切割, StopIndex Occured, OutSpeed = {speed}, CurrentIndex = {_parameter.PreCutParameter.PreCutState.CurrentIndex}");
                    }
                }

                LogService.LogDebugInfo($"【预切割】速度更新成功, OutSpeed = {speed}, CurrentIndex = {_parameter.PreCutParameter.PreCutState.CurrentIndex}");
                //记录预切割进度
                _parameter.PreCutParameter.Write();
                return speed == 0 ? defaultSpeed : speed;
            }
        }

        /// <summary>
        /// 开始全自动预切割
        /// </summary>
        public void StartPreCut()
        {
            try
            {
                if (_parameter.PreCutParameter.PreCutState.IsRunning)
                {
                    return;
                }

                if (PreCutParamApply is null)
                {
                    throw new Exception($"应用配方使用预切割程序ID={_parameter.RecipeInfoItem.PreCutParam},无效！");
                }

                LogService.LogDebugInfo($"【预切割】开启，设定预切割参数");
                _parameter.PreCutParameter.PreCutState.ExecuteContent = PreCutParamApply.GetPreCutCondition();
                _parameter.PreCutParameter.PreCutState.Unit = PreCutParamApply.Unit;
                _parameter.PreCutParameter.PreCutState.CurrentIndex = -1;
                _parameter.PreCutParameter.PreCutState.StartIndexOfNew = PreCutParamApply.NewNum;
                _parameter.PreCutParameter.PreCutState.StartIndexOfOld = PreCutParamApply.UsedNum;
                _parameter.PreCutParameter.PreCutState.IsRunning = true;
                int stopIndex = GetPreCutStopIndex(out int oldStopIndex);
                _parameter.PreCutParameter.PreCutState.NewStopPreCutIndex = stopIndex;
                _parameter.PreCutParameter.PreCutState.OldStopPreCutIndex = oldStopIndex;
                _parameter.PreCutParameter.Write();

                LogService.LogInfoProcess("PRECUT,ON");
                LogService.LogDebugInfo($"【预切割】开始");
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        /// <summary>
        /// 结束全自动预切割
        /// </summary>
        public void StopPreCut()
        {
            if (!_parameter.PreCutParameter.PreCutState.IsRunning)
            {
                return;
            }

            _parameter.PreCutParameter.PreCutState.IsRunning = false;
            _parameter.PreCutParameter.Write();

            LogService.LogInfoProcess("PRECUT,OFF");

            LogService.LogDebugInfo("【预切割】关闭");
        }

        /// <summary>
        /// 计算预切割结束位置
        /// </summary>
        /// <param name="oldBladeStopIndex">预切割旧刀停止Index</param>
        /// <returns>预切割新刀停止Index</returns>
        public int GetPreCutStopIndex(out int oldBladeStopIndex)
        {
            var recipeInfo = SDCManager.Instance.ParamterManager.Parameter.RecipeInfoItem;
            double recipeSpeed = recipeInfo.CutSpeed;
            if (recipeInfo.CutMode == CutMode.Sub_Index)
            {
                var sub_Index = SDCManager.Instance.ParamterManager.Parameter.Sub_IndexItem;
                var subIndexCHParam = sub_Index.GetSubIndexDic();

                var orderList = StringHelper.Four_digit_integer_parse(sub_Index.ChOrder.ToString());
                var ch = (EChannelType)(orderList.FirstOrDefault() - 1);
                if (IoC.Get<ProcessTempData>().OnCutHandle.WaitOne(10) || DeviceManager.Instance.PLCControler.IsOnCutStart())
                {
                    ch = IoC.Get<ProcessTempData>().CurrentChannel;
                }
                var chParam = subIndexCHParam[ch];
                recipeSpeed = chParam.CutLinesList.FirstOrDefault()?.Speed ?? recipeSpeed;
            }
            var preCutParaList = _parameter.PreCutParameter.PreCutState.ExecuteContent;
            var tagList = preCutParaList.Select(x => { return x.Speed > 0 && x.Speed < recipeSpeed && x.Condition > 0; }).ToList();
            int newBladeStartIndex = _parameter.PreCutParameter.PreCutState.StartIndexOfNew - 1;
            int oldBladeStartIndex = _parameter.PreCutParameter.PreCutState.StartIndexOfOld - 1;

            int count = tagList.Count;
            var newBladeSpeedListTag = tagList.Skip(newBladeStartIndex).Take(count - newBladeStartIndex).ToList();
            int newBladeStopIndex = newBladeSpeedListTag.FindLastIndex(x => { return x == true; });
            newBladeStopIndex = newBladeStopIndex == -1 ? -1 : (newBladeStopIndex + newBladeStartIndex);
            var oldBladeSpeedListTag = tagList.Skip(oldBladeStartIndex).Take(count - oldBladeStartIndex).ToList();
            oldBladeStopIndex = oldBladeSpeedListTag.FindLastIndex(x => { return x == true; });
            oldBladeStopIndex = oldBladeStopIndex == -1 ? -1 : (oldBladeStopIndex + oldBladeStartIndex);

            LogService.LogDebugInfo($"【预切割】初始化计算StopIndex, 新刀={newBladeStopIndex}, 旧刀={oldBladeStopIndex}");
            return newBladeStopIndex;
        }

        /// <summary>
        /// 自动切割开始前，判断换刀后重启预切割
        /// </summary>
        /// <param name="cutMethod">当前切割模式</param>
        public void AutoStartPreCutIfBladeIsChanged(CutMethod cutMethod)
        {
            if (PreCutProgramList == null || PreCutProgramList.Count == 0)
            {
                LogService.LogDebugInfo($"【预切割】开启失败, 没有有效的预切割参数");
                return;
            }

            bool isAutoStartPreCut = false;
            bool isZ1Changed = BladeManager.Instance.Z1BladeInfoItem.IsChanged;
            bool isZ2Changed = BladeManager.Instance.Z2BladeInfoItem.IsChanged;
            var recipeInfo = SDCManager.Instance.ParamterManager.Parameter.RecipeInfoItem;
            var currentCutMethod = recipeInfo.CutMethod;
            switch (currentCutMethod)
            {
                case CutMethod.Z1:
                    if (cutMethod != CutMethod.Z2)
                    {
                        isAutoStartPreCut = isZ1Changed;
                    }
                    break;
                case CutMethod.Z2:
                    if (cutMethod != CutMethod.Z1)
                    {
                        isAutoStartPreCut = isZ2Changed;
                    }
                    break;
                case CutMethod.Dual:
                    isAutoStartPreCut = isZ1Changed || isZ2Changed;
                    break;
                case CutMethod.Step:
                    //Step模式，自动切割开始前，Z1更换自动开启预切割,
                    //Z2更换暂不自动开启，等Z2开始工作时再开启
                    isAutoStartPreCut = isZ1Changed;
                    break;
                default:
                    break;
            }

            if (isAutoStartPreCut)
            {
                LogService.LogDebugInfo($"【预切割】手动换刀后自动重启precut");
                ReStartPreCut();
            }
        }

        /// <summary>
        /// Step模式,Z2开始切割前换刀，Z2开始切割时的预切割处理逻辑
        /// </summary>
        public void RestartWhenZ2StartWorkInStepMode()
        {
            if (_bladeManager.Z2BladeInfoItem.IsNew)
            {
                //在Step模式下，Z2换新刀，重新开始预切割
                IsZ2StartCuttingInStep = true;
                ReStartPreCut();
            }
            else
            {
                //Z2换旧刀,如果预切割已开始，则不必重开，若预切割未开启，则开启
                bool isPrecutRunning = _parameter.PreCutParameter.PreCutState.IsRunning;
                if (!isPrecutRunning)
                {
                    IsZ2StartCuttingInStep = true;
                    StartPreCut();
                }
            }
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
                _instance = new PreCutManager();
            }
        }
        #endregion

        #region destruct function

        #endregion
    }
}
