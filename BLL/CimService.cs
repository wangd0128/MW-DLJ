using Maxwell.CIM.JsonSocketData;
using Maxwell.CIM.SocketDriver;
using Maxwell.SemiFramework.SecsGem;
using MaxwellControl.Controls;
using MaxWellData;
using MaxwellFramework.Core.Attributes;
using MaxwellFramework.Core.Events;
using MaxwellFramework.Core.Interfaces;
using MaxwellFramework.Events;
using MwFramework.AlarmManager;
using MwFramework.Controls.UIControl.ViewModel;
using MwFramework.ManagerService;
using MXSDC2023.BLL.Alarm;
using MXSDC2023.BLL.Cim;
using MXSDC2023.BLL.DeviceOperator;
using MXSDC2023.BLL.ParameterOperator;
using MXSDC2023.BLL.Process.Events;
using MXSDC2023.Common;
using MXSDC2023.Device.BBD;
using MXSDC2023.Device.PLC;
using MXSDC2023.Models.EnumType;
using MXSDC2023.Models.Parameter;
using MXSDC2023.Models.Parameter.Recipe;
using MXSDC2023.Models.Parameter.System;
using Stylet;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Data.Common;
using System.Diagnostics;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;

namespace MXSDC2023.BLL
{
    /// <summary>
    /// Cim数据上传
    /// SocketServiceProxy标记的方法内使用的成员必须为静态
    /// </summary>
    [Singleton]
    public class CimService : IHandle<AlarmEvent>
    {
        #region Fields

        /// <summary>
        /// 线程安全锁
        /// </summary>
        private static object _lockCIM = new object();

        private IEventAggregator uiNotifyObj = null;

        /// <summary>
        /// 参数
        /// </summary>
        private SDCParameter _parameter = null;

        /// <summary>
        /// Cim通讯对象 (接收发送共用一个，修改为静态)
        /// </summary>
        private static IAsyncSocket _driver = null;

        /// <summary>
        /// Cim相关对象
        /// </summary>
        private SocketServiceProxy _socketServiceProxy;

        /// <summary>
        /// 平台参数管理
        /// </summary>
        private IParamList _paramList;

        /// <summary>
        /// 配方参数
        /// </summary>
        private ParameterManager _parameterManager = null;

        /// <summary>
        /// Cim下发暂停或启动信号
        /// </summary>
        private bool _isCimControl = false;

        /// <summary>
        /// 框架报警对象
        /// </summary>
        private IAlarmManager _alarmManager;

        /// <summary>
        /// 远程模式/本地模式
        /// </summary>
        private bool _isOnline = true;

        /// <summary>
        /// Cim辅助方法
        /// </summary>
        private CimHelper _cimHelper = null;

        #endregion

        #region Porpertys

        /// <summary>
        /// 指示由CIM指令引起的切换配方 使用静态属性是因为CIM框架创建的对象与IOC Get获取的对象非同一对象
        /// </summary>
        public static bool IsApplyRecipeByCim = false;

        /// <summary>
        /// SECSGEM下发停机指令
        /// </summary>
        public static bool IsSecsGemStopped { get; set; }

        /// <summary>
        /// Cim连接状态
        /// </summary>
        public bool IsCimConnected
        {
            get
            {
                if (_driver == null)
                {
                    return false;
                }

                return _driver.IsConnected();
            }
        }

        public eCIMMode ECIMMode { get; set; }

        /// <summary>
        /// 从全自动流程开始，到上报事件为止，共做了多少片
        /// </summary>
        public int CountWork { get; set; } = 0;

        /// <summary>
        /// 料盒正常有料的数量
        /// </summary>
        public int PeaceFin { get; set; } = 0;

        public int WorkGuide { get; set; } = 0;

        /// <summary>
        /// 切割中的料片层数
        /// </summary>
        public int WorkCT { get { return SDCManager.Instance.DeviceManager.PLCControler.IsStageVacuumOn() ? 0 :  -1; } }

        /// <summary>
        /// 清洗中的层数
        /// </summary>
        public int WorkST { get { return SDCManager.Instance.DeviceManager.PLCControler.IsCleanBlowOn() ? 0 : -1; } }

        /// <summary>
        /// UV中的层数
        /// </summary>
        public int WorkUV { get; set; } = 0;

        /// <summary>
        /// 上料吸盘的料片层数
        /// </summary>
        public int WorkLoadarm { get; set; } = 0;

        /// <summary>
        /// 下料洗盘的料片层数
        /// </summary>
        public int WorkClnarm { get; set; } = 0;

        public int Alignment_Q1 { get; set; } = 0;

        public int Alignment_Q2 { get; set; } = 0;

        public int Alignment_Q3 { get; set; } = 0;

        public int Alignment_Q4 { get; set; } = 0;

        /// <summary>
        /// 报警代码
        /// </summary>
        public string AlarmCode { get; set; } = "";

        public string CarrierID { get; set; } = string.Empty;

        private eEqStatus _preProcessState = eEqStatus.IDLE;

        public eEqStatus PreProcessState
        {
            get { return _preProcessState; }
            set { if (_preProcessState != value) { _preProcessState = value; } }
        }

        private eEqStatus _processState = eEqStatus.IDLE;

        public eEqStatus ProcessState
        {
            get => _processState;
            set
            {
                if (_processState != value)
                {
                    this.PreProcessState = _processState;
                    _processState = value;
                    ProcessStateChange(value);
                }
            }
        }
        #endregion

        #region Initialize Function

        /// <summary>
        /// 构造函数
        /// </summary>
        public CimService()
        {
            _paramList = IoC.Get<IParameterManager>() as IParamList;
            _parameter = ParameterManager.Instance.Parameter;
            _parameterManager = ParameterManager.Instance;
            _alarmManager = IoC.Get<IAlarmManager>();
            this.uiNotifyObj = IoC.Get<IEventAggregator>();
            uiNotifyObj.Unsubscribe(this);
            uiNotifyObj.Subscribe(this);
            _cimHelper = new CimHelper();
            //OrmonDataManager.SDC_CMD.SDC_CMD_Struct_Block.PropertyChanged -= SDC_CMD_Struct_Block_PropertyChanged;
            //OrmonDataManager.SDC_CMD.SDC_CMD_Struct_Block.PropertyChanged += SDC_CMD_Struct_Block_PropertyChanged;
            //OrmonDataManager.SDC_STATUS.SDC_STATUS_Struct_Block.PropertyChanged -= SDC_STATUS_PropertyChanged;
            //OrmonDataManager.SDC_STATUS.SDC_STATUS_Struct_Block.PropertyChanged += SDC_STATUS_PropertyChanged;       
        }
        public void Register() {
            OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.PropertyChanged -= SDC_DATA_Struct_Block_PropertyChanged;
            OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.PropertyChanged += SDC_DATA_Struct_Block_PropertyChanged;
        }

        private void SDC_DATA_Struct_Block_PropertyChanged(object sender, System.ComponentModel.PropertyChangedEventArgs e)
        {
            if (e.PropertyName==nameof(OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_127))
            {
              
                // 料盒状态改变上报信息给cim
                CasstteStateUpLoad(OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_127);
            }
            else if (e.PropertyName == nameof(OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_171))
            {
                if (OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_171)
                {
                    Thread.Sleep(100);
                    CarrierSlotMapReport();
                }
            }
        }
        private bool _isCasstteStateUpLoad = false;
        /// <summary>
        /// 料盒状态更新
        /// </summary>
        /// <param name="casstteState">料盒是否在位</param>
        /// <returns>
        /// true : 成功
        /// <br/>
        /// false: 失败
        /// </returns>
        public bool CasstteStateUpLoad(bool casstteState)
        {
            if (_isCasstteStateUpLoad) return true;
            try
            {
               
                if (this.IsCimConnected)
                {
                      
                        CarrierMoveStateEvent_I carrierMoveStateEvent_I = new CarrierMoveStateEvent_I();
                        carrierMoveStateEvent_I.PortID = 1;
                        carrierMoveStateEvent_I.State = casstteState == true ?eCarrierMoveState.Arrived :eCarrierMoveState.Removed;
                        string json=carrierMoveStateEvent_I.SerlizeToSocketMessage();
                        _driver.Send(json, "", "");
                        this._isCasstteStateUpLoad = true;
                        return true;
                }
                else
                {
                    return false;
                }
            }
            catch (Exception ex)
            {
                LogService.LogShowString(ex.Message);
                LogService.LogErrorAlarm(ex.ToString());
                return false;
            }
            finally
            {
                this._isCasstteStateUpLoad = false;
            }
        }

        /// <summary>
        /// 单片状态报告
        /// </summary>
        /// <param name="eStatus">状态</param>
        /// <param name="carrierID">状态码</param>
        /// <param name="slotID">当前配方名</param>
        /// <returns>
        /// true : 成功
        /// <br/>
        /// false: 失败
        /// </returns>
        public bool SlotStatusReport(eStatus eStatus, string carrierID, string slotID)
        {
            try
            {
                if (this.IsCimConnected)
                {
                    if (_driver != null)
                    {
                        SlotMappingJobReport_I slotMappingJobReport= new SlotMappingJobReport_I();
                        slotMappingJobReport.eStatus = eStatus;
                        slotMappingJobReport.CarrierID = carrierID;
                        slotMappingJobReport.SlotID = slotID;
                        string json = slotMappingJobReport.SerlizeToSocketMessage();
                        _driver.Send(json, "", "");
                        return true;
                    }
                    else
                    {
                        return false;
                    }
                }
                else
                {
                    return false;
                }
            }
            catch (Exception ex)
            {
                LogService.LogShowString(ex.Message);
                LogService.LogErrorAlarm(ex.ToString());
                return false;
            }
        }
        #endregion

        #region Public Function

        #endregion

        #region Private Function

        //private readonly OtherSetting _otherSetting;
        //private void SDC_CMD_Struct_Block_PropertyChanged(object sender, PropertyChangedEventArgs e)
        //{
        //    if (e.PropertyName == nameof(OrmonDataManager.SDC_CMD.SDC_CMD_Struct_Block.Reset))
        //    {
        //        ClearAlarm();
        //    }
        //}

        //private void SDC_STATUS_PropertyChanged(object sender, PropertyChangedEventArgs e)
        //{
        //    if (e.PropertyName == nameof(OrmonDataManager.SDC_STATUS.SDC_STATUS_Struct_Block.Alarm))
        //    {
        //        if (OrmonDataManager.SDC_STATUS.SDC_STATUS_Struct_Block.Alarm)
        //        {

        //            ReportAlarm();

        //        }
        //    }
        //}


        #endregion

        #region Destruct Function

        #endregion

        public static AutoResetEvent autoResetEvent = new AutoResetEvent(false);

        /// <summary>
        /// 开始全自动流程切割
        /// </summary>
        public void StartProcess()
        {
        }

        #region Cim上报事件

        /// <summary>
        /// Cim连接(多次点击？会开出多个线程)
        /// </summary>
        /// <param name="ip">IP</param>
        /// <param name="port">端口</param>
        /// <returns>
        /// true : 连接成功
        /// <br/>
        /// false: 连接失败
        /// </returns>
        public bool CimConnect(string ip, string port)
        {
            try
            {
                if (this.IsCimConnected)
                {
                    LogService.LogShowString("已连接Cim，请勿重复操作");
                    return true;
                }

                _driver = AsyncSocketFactory.CreateClient(0x8000);
                _driver.Init(ip, port);
                _driver.ConnectedEvent -= new SocketConnectedEventHandler(ConnectEvent);
                _driver.ConnectedEvent += new SocketConnectedEventHandler(ConnectEvent);
                _driver.CloseEvent -= new SocketCloseEventHandler(DisConnectEvent);
                _driver.CloseEvent += new SocketCloseEventHandler(DisConnectEvent);
                _driver.Start();
                _socketServiceProxy = new SocketServiceProxy(_driver);
                _socketServiceProxy.StartServiceProxy(null, null);
                CimReport.Instance.Init(_driver);
                this.Register();
                #region 弃用
                //Thread thread = new Thread(HandleMessage) { IsBackground = true };
                //thread.Start();
                #endregion
                return true;
            }
            catch (Exception ex)
            {
                LogService.LogShowString(ex.Message);
                LogService.LogErrorAlarm(ex.ToString());
                return false;
            }
        }

        /// <summary>
        /// Cim断开连接
        /// </summary>
        /// <returns>
        /// true : 断开成功
        /// <br/>
        /// false: 断开失败
        /// </returns>
        public bool CimDisConnect()
        {
            try
            {
                if (_driver != null)
                    _driver.Stop();
                _socketServiceProxy?.Dispose();
                return true;
            }
            catch (Exception ex)
            {
                LogService.LogShowString(ex.Message);
                LogService.LogErrorAlarm(ex.ToString());
                return false;
            }
        }

        public bool CarrierSlotMapReport()
        {
            try
            {
                if (this.IsCimConnected)
                {
                    if (_driver != null)
                    {
                        //IoC.Get<CassetteControl>()
                        var a = SDCManager.Instance.DeviceManager.CassetteControl;
                        var b = IoC.Get<CassetteControl>();
                        var c = Object.ReferenceEquals(a, b);
                        var _slotmappingdata = SDCManager.Instance.DeviceManager.CassetteControl.GetSlotMappingData();
                        var _prgInfo = SDCManager.Instance.ParamterManager.Parameter.RecipeInfoItem;
                        string _carrierID = _prgInfo.RecipeName;
                        var logstr = string.Join(",", _slotmappingdata.Select(x => x.ToString()).ToList());
                        LogService.LogDebugInfo($"CarrierSlotMapReport {logstr}");
                        CarrierSlotMapStatus_I status = new CarrierSlotMapStatus_I();
                        status.PortID = "1";
                        status.CarrierID = _carrierID;
                        status.slotmappingdata = _slotmappingdata.ToList();
                        status.WaferCount = _slotmappingdata.Where(p => p).Count();
                        string json = status.SerlizeToSocketMessage();
                        _driver.Send(json, "", "");
                        return true;
                    }
                    else
                    {
                        return false;
                    }
                }
                else
                {
                    return false;
                }
            }
            catch (Exception ex)
            {
                LogService.LogShowString(ex.Message);
                LogService.LogErrorAlarm(ex.ToString());
                return false;
            }
        }

        /// <summary>
        /// 状态报告
        /// </summary>
        /// <param name="eOperationMode">模式</param>
        /// <param name="eEqStatus">状态</param>
        /// <param name="eqStatusCode">状态码</param>
        /// <param name="currentRecipeID">当前配方名</param>
        /// <returns>
        /// true : 成功
        /// <br/>
        /// false: 失败
        /// </returns>
        public bool StatusReport(eOperationMode eOperationMode, eEqStatus eEqStatus, string eqStatusCode, string currentRecipeID)
        {
            try
            {
                if (this.IsCimConnected)
                {
                    if (_driver != null)
                    {
                        //IAlarmManager _alarmManager = IoC.Get<IAlarmManager>();
                        //if (_alarmManager.UnresolvedAlarms.Count > 0)
                        //{
                        //    eEqStatus = eEqStatus.ALARM;
                        //}
                        this.ProcessState = eEqStatus;
                        var recipes = _paramList.GetParameter<MwFramework.ManagerService.Recipes>();
                        currentRecipeID = recipes.CurrentRecipeName;
                        EQStatusReport_I eQStatusReport_I = new EQStatusReport_I();
                        //eQStatusReport_I.trxHeader.Sno = CIMSno.NewSno.ToString();
                        //eQStatusReport_I.trxHeader.TimeStamp = DateTime.Now;
                        eQStatusReport_I.OperationMode = eOperationMode;
                        eQStatusReport_I.eqStatus = ProcessState;
                        eQStatusReport_I.eqStatusCode = eqStatusCode;
                        eQStatusReport_I.CurrentRecipeID = currentRecipeID;
                        //string json = JsonHelper.Serlize(eQStatusReport_I);
                        string json = eQStatusReport_I.SerlizeToSocketMessage();
                        _driver.Send(json, "", "");
                        //PreProcessState = ProcessState;
                        return true;
                    }
                    else
                    {
                        return false;
                    }
                }
                else
                {
                    return false;
                }
            }
            catch (Exception ex)
            {
                LogService.LogShowString(ex.Message);
                LogService.LogErrorAlarm(ex.ToString());
                return false;
            }
        }

        /// <summary>
        /// 发送报警
        /// </summary>
        /// <param name="eAlarmType">报警类型</param>
        /// <param name="eReportType">报告类型</param>
        /// <param name="alarmID">报警ID</param>
        /// <param name="alarmText">报警内容</param>
        /// <returns>        
        /// true : 成功
        /// <br/>
        /// false: 失败
        /// </returns>
        public bool AlarmSend(eAlarmType eAlarmType, eReportType eReportType, string alarmID, string alarmText)
        {
            try
            {
                if (this.IsCimConnected)
                {
                    if (_driver != null)
                    {
                        EQPAlarmReport_I eQPAlarmReport_I = new EQPAlarmReport_I();
                        //eQPAlarmReport_I.trxHeader.Sno = CIMSno.NewSno.ToString();
                        //eQPAlarmReport_I.trxHeader.TimeStamp = DateTime.Now;
                        eQPAlarmReport_I.AlarmType = eAlarmType;
                        eQPAlarmReport_I.ReportType = eReportType;
                        eQPAlarmReport_I.AlarmID = alarmID;
                        eQPAlarmReport_I.AlarmText = alarmText;
                        eQPAlarmReport_I.UnitNo = 1;
                        var json = eQPAlarmReport_I.SerlizeToSocketMessage();
                        //string json = JsonHelper.Serlize(eQPAlarmReport_I);
                        _driver.Send(json, "", "");
                        return true;
                    }
                    else
                    {
                        return false;
                    }
                }
                else
                {
                    return false;
                }
            }
            catch (Exception ex)
            {
                LogService.LogShowString(ex.Message);
                LogService.LogErrorAlarm(ex.ToString());
                return false;
            }
        }

        /// <summary>
        /// 发送配方
        /// </summary>
        /// <param name="type">配方报告类型</param>
        /// <param name="idList">ID集合</param>
        /// <param name="recipeParameter">配方参数</param>
        /// <returns>
        /// true : 成功
        /// <br/>
        /// false: 失败
        /// </returns>
        public bool RecipeSend(eRecipeReportType type, List<string> idList, Dictionary<string, Dictionary<string, string>> recipeParameter)
        {
            try
            {
                if (this.IsCimConnected)
                {
                    if (_driver != null)
                    {
                        RecipeReport_I recipeReport_I = new RecipeReport_I();
                        //recipeReport_I.trxHeader.Sno = CIMSno.NewSno.ToString();
                        //recipeReport_I.trxHeader.TimeStamp = DateTime.Now;
                        recipeReport_I.ReportType = type;
                        recipeReport_I.RecipeIDs = idList;
                        recipeReport_I.RecipeParameter = recipeParameter;
                        //string json = JsonHelper.Serlize(recipeReport_I);
                        var json = recipeReport_I.SerlizeToSocketMessage();
                        _driver.Send(json, "", "");
                        return true;
                    }
                    else
                    {
                        return false;
                    }
                }
                else
                {
                    return false;
                }
            }
            catch (Exception ex)
            {
                LogService.LogShowString(ex.Message);
                LogService.LogErrorAlarm(ex.ToString());
                return false;
            }
        }

        /// <summary>
        /// 配方操作上报
        /// </summary>
        /// <param name="ppid">配方ID</param>
        /// <returns>上报结果</returns>
        public bool RecipeReoprt(string ppid)
        {
            try
            {
                var recipes = _paramList.GetParameter<Recipes>();
                Dictionary<string, Dictionary<string, string>> recipeParameter = new Dictionary<string, Dictionary<string, string>>();
                List<string> ppidList = new List<string>() { ppid };
                RecipeItem recipeItem = recipes.Items.Find(x => x.PPID == ppid);
                Dictionary<string, string> recipe_dic = new Dictionary<string, string>();

                if (recipeItem.Comment == null) recipeItem.Comment = "";
                recipe_dic.Add("DEV_ID", recipeItem.Comment.Trim());
                List<IRecipeParameter> item = _parameterManager.ReadRecipe(recipeItem, _paramList.RecipeParameters);
                item?.ForEach(r =>
                {
                    recipe_dic = recipe_dic.Concat(r.GetPorperties().Dic).ToDictionary(k => k.Key, v => v.Value);
                });

                recipeParameter.Add(recipeItem.PPID, recipe_dic);

                if (this.IsCimConnected)
                {
                    if (!RecipeSend(eRecipeReportType.Create, ppidList, recipeParameter))
                    {
                        LogService.LogDebugInfo($"RecipeReoprt失败:{ppid}");
                        LogService.LogShowString($"RecipeReoprt失败:{ppid}");
                    }
                }
            }
            catch (Exception e)
            {
                LogService.LogDebugInfo($"RecipeReoprt异常:{ppid}");
                LogService.LogShowString($"RecipeReoprt异常:{ppid}");
            }

            return true;
        }

        /// <summary>
        /// 删除配方
        /// </summary>
        /// <param name="ppid">配方ID</param>
        /// <returns>操作结果</returns>
        public bool RecipeDelete(string ppid)
        {
            try
            {
                if (this.IsCimConnected)
                {
                    if (_driver != null)
                    {
                        RecipeReport_I recipeReport_I = new RecipeReport_I();
                        recipeReport_I.ReportType = eRecipeReportType.delete;
                        recipeReport_I.RecipeIDs = new List<string>() { ppid };
                        recipeReport_I.RecipeParameter = new Dictionary<string, Dictionary<string, string>>();
                        var json = recipeReport_I.SerlizeToSocketMessage();
                        _driver.Send(json, "", "");
                        return true;
                    }
                }

                return false;
            }
            catch (Exception ex)
            {
                LogService.LogShowString(ex.Message);
                LogService.LogErrorAlarm(ex.ToString());
                return false;
            }
        }

        /// <summary>
        /// 开始切割
        /// </summary>
        /// <returns>
        /// true : 成功
        /// <br/>
        /// false: 失败
        /// </returns>
        public bool CutStart()
        {
            try
            {
                if (this.IsCimConnected)
                {
                    this.ProcessState = eEqStatus.EXECUTE;
                    CutStatusReport_I cutStatusReport_I = new CutStatusReport_I();
                    //cutStatusReport_I.trxHeader.Sno = CIMSno.NewSno.ToString();
                    //cutStatusReport_I.trxHeader.TimeStamp = DateTime.Now;
                    cutStatusReport_I.estatus = eStatus.Start;  //开始

                    cutStatusReport_I.CountWork = this.CountWork;
                    //cutStatusReport_I.PeaceFin = this.PeaceFin;
                    cutStatusReport_I.WorkCT = this.WorkCT;
                    cutStatusReport_I.WorkST = this.WorkST;
                    cutStatusReport_I.WorkLoadarm = this.WorkLoadarm;
                    cutStatusReport_I.WorkClnarm = this.WorkClnarm;
                    cutStatusReport_I.PreProcessState = this.PreProcessState;
                    cutStatusReport_I.ProcessState = this.ProcessState;
                    string json = cutStatusReport_I.SerlizeToSocketMessage();
                    _driver.Send(json, "", "");

                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch (Exception ex)
            {
                LogService.LogShowString(ex.Message);
                LogService.LogErrorAlarm(ex.ToString());
                return false;
            }
        }

        /// <summary>
        /// 结束切割
        /// </summary>
        /// <returns>
        /// true : 成功
        /// <br/>
        /// false: 失败
        /// </returns>
        public bool CutEnd()
        {
            try
            {

                if (this.IsCimConnected)
                {
                    this.ProcessState = eEqStatus.EXECUTE;
                    CutStatusReport_I cutStatusReport_I = new CutStatusReport_I();
                    //cutStatusReport_I.trxHeader.Sno = CIMSno.NewSno.ToString();
                    //cutStatusReport_I.trxHeader.TimeStamp = DateTime.Now;
                    cutStatusReport_I.estatus = eStatus.End;  //结束

                    cutStatusReport_I.CountWork = this.CountWork;
                    //cutStatusReport_I.PeaceFin = this.PeaceFin;
                    cutStatusReport_I.WorkCT = this.WorkCT;
                    cutStatusReport_I.WorkST = this.WorkST;
                    cutStatusReport_I.WorkLoadarm = this.WorkLoadarm;
                    cutStatusReport_I.WorkClnarm = this.WorkClnarm;
                    cutStatusReport_I.PreProcessState = this.PreProcessState;
                    cutStatusReport_I.ProcessState = this.ProcessState;
                    string json = cutStatusReport_I.SerlizeToSocketMessage();
                    _driver.Send(json, "", "");

                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch (Exception ex)
            {
                LogService.LogShowString(ex.Message);
                LogService.LogErrorAlarm(ex.ToString());
                return false;
            }
        }

        /// <summary>
        /// 开始清洗    
        /// </summary>
        /// <returns>
        /// true : 成功
        /// <br/>
        /// false: 失败
        /// </returns>
        public bool CleanStart()
        {
            try
            {
                if (this.IsCimConnected)
                {
                    this.ProcessState = eEqStatus.EXECUTE;
                    CleanStatusReport_I cleanStatusReport_I = new CleanStatusReport_I();
                    //cleanStatusReport_I.trxHeader.Sno = CIMSno.NewSno.ToString();
                    //cleanStatusReport_I.trxHeader.TimeStamp = DateTime.Now;
                    cleanStatusReport_I.estatus = eStatus.Start;

                    cleanStatusReport_I.CountWork = this.CountWork;
                    cleanStatusReport_I.WorkCT = this.WorkCT;
                    cleanStatusReport_I.WorkST = this.WorkST;
                    cleanStatusReport_I.WorkLoadarm = this.WorkLoadarm;
                    cleanStatusReport_I.WorkClnarm = this.WorkClnarm;
                    cleanStatusReport_I.PreProcessState = this.PreProcessState;
                    cleanStatusReport_I.ProcessState = this.ProcessState;
                    string json = cleanStatusReport_I.SerlizeToSocketMessage();
                    _driver.Send(json, "", "");

                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch (Exception ex)
            {
                LogService.LogShowString(ex.Message);
                LogService.LogErrorAlarm(ex.ToString());
                return false;
            }
        }

        /// <summary>
        /// 结束清洗
        /// </summary>
        /// <returns>
        /// true : 成功
        /// <br/>
        /// false: 失败
        /// </returns>
        public bool CleanEnd()
        {
            try
            {
                if (this.IsCimConnected)
                {
                    this.ProcessState = eEqStatus.EXECUTE;
                    CleanStatusReport_I cleanStatusReport_I = new CleanStatusReport_I();
                    //cleanStatusReport_I.trxHeader.Sno = CIMSno.NewSno.ToString();
                    //cleanStatusReport_I.trxHeader.TimeStamp = DateTime.Now;
                    cleanStatusReport_I.estatus = eStatus.End;

                    cleanStatusReport_I.CountWork = this.CountWork;
                    cleanStatusReport_I.WorkCT = this.WorkCT;
                    cleanStatusReport_I.WorkST = this.WorkST;
                    cleanStatusReport_I.WorkLoadarm = this.WorkLoadarm;
                    cleanStatusReport_I.WorkClnarm = this.WorkClnarm;
                    cleanStatusReport_I.PreProcessState = this.PreProcessState;
                    cleanStatusReport_I.ProcessState = this.ProcessState;
                    string json = cleanStatusReport_I.SerlizeToSocketMessage();
                    _driver.Send(json, "", "");

                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch (Exception ex)
            {
                LogService.LogShowString(ex.Message);
                LogService.LogErrorAlarm(ex.ToString());
                return false;
            }
        }

        #region 涂料 不需要
        //public bool CoatingStart()
        //{
        //    try
        //    {
        //        if (this.IsCimConnected)
        //        {
        //            CoatingStatusReport_I coatingStatusReport_I = new CoatingStatusReport_I();
        //            coatingStatusReport_I.trxHeader.Sno = CIMSno.NewSno.ToString();
        //            coatingStatusReport_I.trxHeader.TimeStamp = DateTime.Now;
        //            coatingStatusReport_I.estatus = eStatus.Start;

        //            coatingStatusReport_I.CountWork = this.CountWork;
        //            coatingStatusReport_I.PeaceFin = this.PeaceFin;
        //            coatingStatusReport_I.WorkGuide = this.WorkGuide;
        //            coatingStatusReport_I.WorkCT = this.WorkCT;
        //            coatingStatusReport_I.WorkST = this.WorkST;
        //            coatingStatusReport_I.WorkLoadarm = this.WorkLoadarm;
        //            coatingStatusReport_I.WorkClnarm = this.WorkClnarm;
        //            string json = JsonHelper.Serlize(coatingStatusReport_I);
        //            Driver.MultiSend(((char)2).ToString() + ((char)2).ToString() + ((char)2).ToString() + ((char)2).ToString() + json + ((char)3).ToString() + ((char)3).ToString() + ((char)3).ToString() + ((char)3).ToString(), "");
        //            return true;
        //        }
        //        else
        //        {
        //            return false;
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        LogService.LogShowString(ex.Message); IoC.Get<LogWriter>().LogAlarm(ex.ToString());
        //        return false;
        //    }
        //}
        //public bool CoatingEnd()
        //{
        //    try
        //    {
        //        if (this.IsCimConnected)
        //        {
        //            CoatingStatusReport_I coatingStatusReport_I = new CoatingStatusReport_I();
        //            coatingStatusReport_I.trxHeader.Sno = CIMSno.NewSno.ToString();
        //            coatingStatusReport_I.trxHeader.TimeStamp = DateTime.Now;
        //            coatingStatusReport_I.estatus = eStatus.End;

        //            coatingStatusReport_I.CountWork = this.CountWork;
        //            coatingStatusReport_I.PeaceFin = this.PeaceFin;
        //            coatingStatusReport_I.WorkGuide = this.WorkGuide;
        //            coatingStatusReport_I.WorkCT = this.WorkCT;
        //            coatingStatusReport_I.WorkST = this.WorkST;
        //            coatingStatusReport_I.WorkLoadarm = this.WorkLoadarm;
        //            coatingStatusReport_I.WorkClnarm = this.WorkClnarm;
        //            string json = JsonHelper.Serlize(coatingStatusReport_I);
        //            Driver.MultiSend(((char)2).ToString() + ((char)2).ToString() + ((char)2).ToString() + ((char)2).ToString() + json + ((char)3).ToString() + ((char)3).ToString() + ((char)3).ToString() + ((char)3).ToString(), "");
        //            return true;
        //        }
        //        else
        //        {
        //            return false;
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        LogService.LogShowString(ex.Message); IoC.Get<LogWriter>().LogAlarm(ex.ToString());
        //        return false;
        //    }
        //}
        #endregion 

        /// <summary>
        /// 料盒更新
        /// </summary>
        /// <param name="eEqStatus">状态</param>
        /// <returns>
        /// true : 成功
        /// <br/>
        /// false: 失败
        /// </returns>
        public bool NewCassette(eEqStatus eEqStatus)
        {
            try
            {
                if (this.IsCimConnected)
                {
                    this.ProcessState = eEqStatus;
                    NewCassetteSetReport_I newCassetteSetReport_I = new NewCassetteSetReport_I();
                    newCassetteSetReport_I.PreProcessState = this.PreProcessState;
                    newCassetteSetReport_I.ProcessState = this.ProcessState;

                    string json = newCassetteSetReport_I.SerlizeToSocketMessage();
                    _driver.Send(json, "", "");

                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch (Exception ex)
            {
                LogService.LogShowString(ex.Message);
                LogService.LogErrorAlarm(ex.ToString());
                return false;
            }
        }

        /// <summary>
        /// 映射开始
        /// </summary>
        /// <returns>
        /// true : 成功
        /// <br/>
        /// false: 失败
        /// </returns>
        public bool MappingStart()
        {
            try
            {
                if (this.IsCimConnected)
                {
                    MappingReport_I mappingReport_I = new MappingReport_I();
                    //mappingReport_I.trxHeader.Sno = CIMSno.NewSno.ToString();
                    //mappingReport_I.trxHeader.TimeStamp = DateTime.Now;
                    mappingReport_I.estatus = eStatus.Start;
                    mappingReport_I.ALCD = this.AlarmCode;
                    string json = mappingReport_I.SerlizeToSocketMessage();
                    _driver.Send(json, "", "");
                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch (Exception ex)
            {
                LogService.LogShowString(ex.Message);
                LogService.LogErrorAlarm(ex.ToString());
                return false;
            }
        }

        /// <summary>
        /// 映射结束
        /// </summary>
        /// <returns>
        /// true : 成功
        /// <br/>
        /// false: 失败
        /// </returns>
        public bool MappingEnd()
        {
            try
            {
                if (this.IsCimConnected)
                {
                    MappingReport_I mappingReport_I = new MappingReport_I();
                    //mappingReport_I.trxHeader.Sno = CIMSno.NewSno.ToString();
                    //mappingReport_I.trxHeader.TimeStamp = DateTime.Now;
                    mappingReport_I.estatus = eStatus.End;
                    mappingReport_I.ALCD = this.AlarmCode;
                    string json = mappingReport_I.SerlizeToSocketMessage();
                    _driver.Send(json, "", "");
                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch (Exception ex)
            {
                LogService.LogShowString(ex.Message);
                LogService.LogErrorAlarm(ex.ToString());
                return false;
            }
        }

        /// <summary>
        /// 全自动开始
        /// </summary>
        /// <returns>
        /// true : 成功
        /// <br/>
        /// false: 失败
        /// </returns>
        public bool FullAutoStart()
        {
            try
            {
                if (this.IsCimConnected)
                {
                    this.ProcessState = eEqStatus.EXECUTE;
                    FullAutomationStatusReport_I fullAutomationStatusReport_I = new FullAutomationStatusReport_I();
                    //fullAutomationStatusReport_I.trxHeader.Sno = CIMSno.NewSno.ToString();
                    //fullAutomationStatusReport_I.trxHeader.TimeStamp = DateTime.Now;
                    fullAutomationStatusReport_I.estatus = eStatus.Start;
                    fullAutomationStatusReport_I.CountWork = this.CountWork;
                    //fullAutomationStatusReport_I.PeaceFin = this.PeaceFin;

                    fullAutomationStatusReport_I.PreProcessState = this.PreProcessState;
                    fullAutomationStatusReport_I.ProcessState = this.ProcessState;
                    string json = fullAutomationStatusReport_I.SerlizeToSocketMessage();
                    _driver.Send(json, "", "");

                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch (Exception ex)
            {
                LogService.LogShowString(ex.Message);
                LogService.LogErrorAlarm(ex.ToString());
                return false;
            }
        }

        /// <summary>
        /// 全自动结束
        /// </summary>
        /// <returns>
        /// true : 成功
        /// <br/>
        /// false: 失败
        /// </returns>
        public bool FullAutoEnd()
        {
            try
            {
                if (this.IsCimConnected)
                {
                    this.ProcessState = eEqStatus.IDLE;
                    FullAutomationStatusReport_I fullAutomationStatusReport_I = new FullAutomationStatusReport_I();
                    //fullAutomationStatusReport_I.trxHeader.Sno = CIMSno.NewSno.ToString();
                    //fullAutomationStatusReport_I.trxHeader.TimeStamp = DateTime.Now;
                    fullAutomationStatusReport_I.estatus = eStatus.End;
                    fullAutomationStatusReport_I.CountWork = this.CountWork;
                    //fullAutomationStatusReport_I.PeaceFin = this.PeaceFin;

                    fullAutomationStatusReport_I.PreProcessState = this.PreProcessState;
                    fullAutomationStatusReport_I.ProcessState = this.ProcessState;
                    string json = fullAutomationStatusReport_I.SerlizeToSocketMessage();
                    _driver.Send(json, "", "");

                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch (Exception ex)
            {
                LogService.LogShowString(ex.Message);
                LogService.LogErrorAlarm(ex.ToString());
                return false;
            }
        }

        /// <summary>
        /// 流程暂停或停止
        /// </summary>
        /// <returns>
        /// true : 成功
        /// <br/>
        /// false: 失败
        /// </returns>
        public bool FullAutoPauseOrStop()
        {
            try
            {
                if (this.IsCimConnected)
                {
                    this.ProcessState = eEqStatus.PAUSE;
                    FullAutoMationPauseStopReport_I fullAutoMationPauseStopReport_I = new FullAutoMationPauseStopReport_I();
                    //fullAutoMationPauseStopReport_I.trxHeader.Sno = CIMSno.NewSno.ToString();
                    //fullAutoMationPauseStopReport_I.trxHeader.TimeStamp = DateTime.Now;
                    fullAutoMationPauseStopReport_I.PreProcessState = this.PreProcessState;
                    fullAutoMationPauseStopReport_I.ProcessState = this.ProcessState;
                    string json = fullAutoMationPauseStopReport_I.SerlizeToSocketMessage();
                    _driver.Send(json, "", "");

                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch (Exception ex)
            {
                LogService.LogShowString(ex.Message);
                LogService.LogErrorAlarm(ex.ToString());
                return false;
            }
        }

        /// <summary>
        /// 全自动继续
        /// </summary>
        /// <returns>
        /// true : 成功
        /// <br/>
        /// false: 失败
        /// </returns>
        public bool FullAutoRestart()
        {
            try
            {
                if (this.IsCimConnected)
                {
                    this.ProcessState = eEqStatus.EXECUTE;
                    FullAutomationStatusReport_I fullAutomationStatusReport_I = new FullAutomationStatusReport_I();
                    //fullAutomationStatusReport_I.trxHeader.Sno = CIMSno.NewSno.ToString();
                    //fullAutomationStatusReport_I.trxHeader.TimeStamp = DateTime.Now;
                    fullAutomationStatusReport_I.estatus = eStatus.ReStart;
                    fullAutomationStatusReport_I.CountWork = this.CountWork;
                    //fullAutomationStatusReport_I.PeaceFin = this.PeaceFin;

                    fullAutomationStatusReport_I.PreProcessState = this.PreProcessState;
                    fullAutomationStatusReport_I.ProcessState = this.ProcessState;
                    string json = fullAutomationStatusReport_I.SerlizeToSocketMessage();
                    _driver.Send(json, "", "");

                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch (Exception ex)
            {
                LogService.LogShowString(ex.Message);
                LogService.LogErrorAlarm(ex.ToString());
                return false;
            }
        }

        /// <summary>
        /// 流程状态改变
        /// </summary>
        /// <param name="eEqStatus">状态</param>
        /// <returns>
        /// true : 成功
        /// <br/>
        /// false: 失败
        /// </returns>
        public bool ProcessStateChange(eEqStatus eEqStatus)
        {
            try
            {
                if (this.IsCimConnected)
                {
                    //this.ProcessState = eEqStatus;
                    ProcessStateChangeReport_I processStateChange_I = new ProcessStateChangeReport_I();
                    //processStateChange_I.trxHeader.Sno = CIMSno.NewSno.ToString();
                    //processStateChange_I.trxHeader.TimeStamp = DateTime.Now;

                    processStateChange_I.PreProcessState = this.PreProcessState;
                    processStateChange_I.ProcessState = this.ProcessState;
                    string json = processStateChange_I.SerlizeToSocketMessage();
                    _driver.Send(json, "", "");

                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch (Exception ex)
            {
                LogService.LogShowString(ex.Message);
                LogService.LogErrorAlarm(ex.ToString());
                return false;
            }
        }

        /// <summary>
        /// 刀痕检查开始
        /// </summary>
        /// <param name="center"></param>
        /// <param name="chip_a"></param>
        /// <param name="chip_w"></param>
        /// <param name="half"></param>
        /// <param name="kerfMax"></param>
        /// <param name="kerfPoint"></param>
        /// <param name="kerfWidth"></param>
        /// <returns>
        /// true : 成功
        /// <br/>
        /// false: 失败
        /// </returns>
        public bool KerfCheckStart(double center, double chip_a, double chip_w, double half, double kerfMax, double kerfPoint, double kerfWidth)
        {
            try
            {
                if (this.IsCimConnected)
                {
                    this.ProcessState = eEqStatus.EXECUTE;
                    KerfCheckStatusReport_I kerfCheckStatusReport_I = new KerfCheckStatusReport_I();
                    //kerfCheckStatusReport_I.trxHeader.Sno = CIMSno.NewSno.ToString();
                    kerfCheckStatusReport_I.estatus = eStatus.Start;
                    //kerfCheckStatusReport_I.trxHeader.TimeStamp = DateTime.Now;
                    kerfCheckStatusReport_I.CLOCK = DateTime.Now.ToString("yyyy-MM-dd");

                    kerfCheckStatusReport_I.PreProcessState = this.PreProcessState;
                    kerfCheckStatusReport_I.ProcessState = this.ProcessState;
                    kerfCheckStatusReport_I.KERF_CENTER = center;
                    kerfCheckStatusReport_I.KERF_CHIP_A = chip_a;
                    kerfCheckStatusReport_I.KERF_CHIP_W = chip_w;
                    kerfCheckStatusReport_I.KERF_HALF = half;
                    kerfCheckStatusReport_I.KERF_MAX = kerfMax;
                    kerfCheckStatusReport_I.KERF_POINT = kerfPoint;
                    kerfCheckStatusReport_I.KERF_WIDTH = kerfWidth;
                    string json = kerfCheckStatusReport_I.SerlizeToSocketMessage();
                    _driver.Send(json, "", "");

                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch (Exception ex)
            {
                LogService.LogShowString(ex.Message);
                LogService.LogErrorAlarm(ex.ToString());
                return false;
            }
        }

        /// <summary>
        /// 刀痕检查结束
        /// </summary>
        /// <param name="center"></param>
        /// <param name="chip_a"></param>
        /// <param name="chip_w"></param>
        /// <param name="half"></param>
        /// <param name="kerfMax"></param>
        /// <param name="kerfPoint"></param>
        /// <param name="kerfWidth"></param>
        /// <returns>
        /// true : 成功
        /// <br/>
        /// false: 失败
        /// </returns>
        public bool KerfCheckEnd(double center, double chip_a, double chip_w, double half, double kerfMax, double kerfPoint, double kerfWidth)
        {
            try
            {
                if (this.IsCimConnected)
                {
                    this.ProcessState = eEqStatus.EXECUTE;
                    KerfCheckStatusReport_I kerfCheckStatusReport_I = new KerfCheckStatusReport_I();
                    kerfCheckStatusReport_I.estatus = eStatus.End;
                    //kerfCheckStatusReport_I.trxHeader.Sno = CIMSno.NewSno.ToString();
                    //kerfCheckStatusReport_I.trxHeader.TimeStamp = DateTime.Now;
                    kerfCheckStatusReport_I.CLOCK = DateTime.Now.ToString("yyyy-MM-dd");

                    kerfCheckStatusReport_I.PreProcessState = this.PreProcessState;
                    kerfCheckStatusReport_I.ProcessState = this.ProcessState;
                    kerfCheckStatusReport_I.KERF_CENTER = center;
                    kerfCheckStatusReport_I.KERF_CHIP_A = chip_a;
                    kerfCheckStatusReport_I.KERF_CHIP_W = chip_w;
                    kerfCheckStatusReport_I.KERF_HALF = half;
                    kerfCheckStatusReport_I.KERF_MAX = kerfMax;
                    kerfCheckStatusReport_I.KERF_POINT = kerfPoint;
                    kerfCheckStatusReport_I.KERF_WIDTH = kerfWidth;
                    string json = kerfCheckStatusReport_I.SerlizeToSocketMessage();
                    _driver.Send(json, "", "");

                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch (Exception ex)
            {
                LogService.LogShowString(ex.Message);
                LogService.LogErrorAlarm(ex.ToString());
                return false;
            }
        }

        /// <summary>
        /// 测高开始
        /// </summary>
        /// <returns>
        /// true : 成功
        /// <br/>
        /// false: 失败
        /// </returns>
        public bool BladeSetupStart()
        {
            try
            {
                if (this.IsCimConnected)
                {
                    this.ProcessState = eEqStatus.EXECUTE;
                    HeightFindingStatusReport_I heightFindingStatusReport_I = new HeightFindingStatusReport_I();
                    //heightFindingStatusReport_I.trxHeader.Sno = CIMSno.NewSno.ToString();
                    heightFindingStatusReport_I.estatus = eStatus.Start;
                    //heightFindingStatusReport_I.trxHeader.TimeStamp = DateTime.Now;
                    heightFindingStatusReport_I.WheelHeight_Z1 = 0;
                    heightFindingStatusReport_I.Abrasion_Z1 = 0;
                    heightFindingStatusReport_I.WheelHeight_Z2 = 0;
                    heightFindingStatusReport_I.Abrasion_Z2 = 0;
                    string json = heightFindingStatusReport_I.SerlizeToSocketMessage();
                    _driver.Send(json, "", "");

                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch (Exception ex)
            {
                LogService.LogShowString(ex.Message);
                LogService.LogInfoException(ex);
                return false;
            }
        }

        /// <summary>
        /// 测高结束
        /// </summary>
        /// <param name="bladeHeight1"></param>
        /// <param name="abrasion1"></param>
        /// <param name="bladeHeight2"></param>
        /// <param name="abrasion2"></param>
        /// <returns>
        /// true : 成功
        /// <br/>
        /// false: 失败
        /// </returns>
        public bool BladeSetupEnd(double bladeHeight1, double abrasion1, double bladeHeight2, double abrasion2)
        {
            try
            {
                if (this.IsCimConnected)
                {
                    this.ProcessState = eEqStatus.EXECUTE;
                    HeightFindingStatusReport_I heightFindingStatusReport_I = new HeightFindingStatusReport_I();
                    //heightFindingStatusReport_I.trxHeader.Sno = CIMSno.NewSno.ToString();
                    heightFindingStatusReport_I.estatus = eStatus.End;
                    //heightFindingStatusReport_I.trxHeader.TimeStamp = DateTime.Now;
                    heightFindingStatusReport_I.WheelHeight_Z1 = bladeHeight1;
                    heightFindingStatusReport_I.Abrasion_Z1 = abrasion1;
                    heightFindingStatusReport_I.WheelHeight_Z2 = bladeHeight2;
                    heightFindingStatusReport_I.Abrasion_Z2 = abrasion2;
                    string json = heightFindingStatusReport_I.SerlizeToSocketMessage();
                    _driver.Send(json, "", "");

                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch (Exception ex)
            {
                LogService.LogShowString(ex.Message);
                LogService.LogErrorAlarm(ex.ToString());
                return false;
            }
        }

        /// <summary>
        /// 磨刀开始
        /// </summary>
        /// <returns>
        /// true : 成功
        /// <br/>
        /// false: 失败
        /// </returns>
        public bool BladeSharpeStart()
        {
            try
            {
                if (this.IsCimConnected)
                {
                    this.ProcessState = eEqStatus.EXECUTE;
                    GrindStatusReport_I grindStatusReport_I = new GrindStatusReport_I();
                    //grindStatusReport_I.trxHeader.Sno = CIMSno.NewSno.ToString();
                    grindStatusReport_I.estatus = eStatus.Start;
                    //grindStatusReport_I.trxHeader.TimeStamp = DateTime.Now;
                    grindStatusReport_I.PreProcessState = this.PreProcessState;
                    grindStatusReport_I.ProcessState = this.ProcessState;
                    string json = grindStatusReport_I.SerlizeToSocketMessage();
                    _driver.Send(json, "", "");
                    LogService.LogDebugInfo("BladeSharpeStart");
                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch (Exception ex)
            {
                LogService.LogShowString(ex.Message);
                LogService.LogErrorAlarm(ex.ToString());
                return false;
            }
        }

        /// <summary>
        /// 磨刀结束
        /// </summary>
        /// <returns>
        /// true : 成功
        /// <br/>
        /// false: 失败
        /// </returns>
        public bool BladeSharpeEnd()
        {
            try
            {
                if (this.IsCimConnected)
                {
                    this.ProcessState = eEqStatus.EXECUTE;
                    GrindStatusReport_I grindStatusReport_I = new GrindStatusReport_I();
                    //grindStatusReport_I.trxHeader.Sno = CIMSno.NewSno.ToString();
                    grindStatusReport_I.estatus = eStatus.End;
                    //grindStatusReport_I.trxHeader.TimeStamp = DateTime.Now;
                    grindStatusReport_I.PreProcessState = this.PreProcessState;
                    grindStatusReport_I.ProcessState = this.ProcessState;
                    string json = grindStatusReport_I.SerlizeToSocketMessage();
                    _driver.Send(json, "", "");
                    LogService.LogDebugInfo("BladeSharpeEnd");
                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch (Exception ex)
            {
                LogService.LogShowString(ex.Message);
                LogService.LogErrorAlarm(ex.ToString());
                return false;
            }
        }

        /// <summary>
        /// UV开始
        /// </summary>
        /// <returns>
        /// true : 成功
        /// <br/>
        /// false: 失败
        /// </returns>
        public bool UVStart()
        {
            try
            {
                if (this.IsCimConnected)
                {
                    this.ProcessState = eEqStatus.EXECUTE;
                    UVDegumStatusReport_I uVDegumStatusReport_I = new UVDegumStatusReport_I();
                    //uVDegumStatusReport_I.trxHeader.Sno = CIMSno.NewSno.ToString();
                    uVDegumStatusReport_I.estatus = eStatus.End;
                    //uVDegumStatusReport_I.trxHeader.TimeStamp = DateTime.Now;
                    uVDegumStatusReport_I.WorkUV = this.WorkUV;
                    uVDegumStatusReport_I.PreProcessState = this.PreProcessState;
                    uVDegumStatusReport_I.ProcessState = this.ProcessState;
                    string json = uVDegumStatusReport_I.SerlizeToSocketMessage();
                    _driver.Send(json, "", "");

                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch (Exception ex)
            {
                LogService.LogShowString(ex.Message);
                LogService.LogErrorAlarm(ex.ToString());
                return false;
            }
        }

        /// <summary>
        /// UV结束
        /// </summary>
        /// <returns>
        /// true : 成功
        /// <br/>
        /// false: 失败
        /// </returns>
        public bool UVEnd()
        {
            try
            {
                if (this.IsCimConnected)
                {
                    this.ProcessState = eEqStatus.EXECUTE;
                    UVDegumStatusReport_I uVDegumStatusReport_I = new UVDegumStatusReport_I();
                    //uVDegumStatusReport_I.trxHeader.Sno = CIMSno.NewSno.ToString();
                    uVDegumStatusReport_I.estatus = eStatus.End;
                    //uVDegumStatusReport_I.trxHeader.TimeStamp = DateTime.Now;
                    uVDegumStatusReport_I.PreProcessState = this.PreProcessState;
                    uVDegumStatusReport_I.ProcessState = this.ProcessState;
                    string json = uVDegumStatusReport_I.SerlizeToSocketMessage();
                    _driver.Send(json, "", "");

                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch (Exception ex)
            {
                LogService.LogShowString(ex.Message);
                LogService.LogErrorAlarm(ex.ToString());
                return false;
            }
        }

        /// <summary>
        /// 应用的配方变更
        /// </summary>
        /// <param name="pporgname"></param>
        /// <returns>
        /// true : 成功
        /// <br/>
        /// false: 失败
        /// </returns>
        public bool ProcessProgramChange(string pporgname)
        {
            try
            {
                if (this.IsCimConnected)
                {
                    ProcessProgramChangeReport_I processprogramchangeReport_I = new ProcessProgramChangeReport_I();
                    //processprogramchangeReport_I.trxHeader.Sno = CIMSno.NewSno.ToString();
                    //processprogramchangeReport_I.trxHeader.TimeStamp = DateTime.Now;
                    processprogramchangeReport_I.PPORGNAME = pporgname;
                    string json = processprogramchangeReport_I.SerlizeToSocketMessage();
                    _driver.Send(json, "", "");

                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch (Exception ex)
            {
                LogService.LogShowString(ex.Message);
                LogService.LogErrorAlarm(ex.ToString());
                return false;
            }
        }

        /// <summary>
        /// 创建配方
        /// </summary>
        /// <param name="pporgname">创建的配方名称</param>
        /// <returns>
        /// true : 成功
        /// <br/>
        /// false: 失败
        /// </returns>
        public bool ProcessProgramCreated(string pporgname)
        {
            try
            {
                if (this.IsCimConnected)
                {
                    ProcessProgramCreatedReport_I processProgramCreatedReport_I = new ProcessProgramCreatedReport_I();
                    processProgramCreatedReport_I.PPORGNAME = pporgname;
                    string json = processProgramCreatedReport_I.SerlizeToSocketMessage();
                    _driver.Send(json, "", "");
                    return true;
                }

                return false;
            }
            catch (Exception ex)
            {
                LogService.LogShowString(ex.Message);
                LogService.LogErrorAlarm(ex.ToString());
                return false;
            }
        }

        /// <summary>
        /// 重命名配方
        /// </summary>
        /// <param name="pporgname">新配方名称</param>
        /// <param name="oldName">旧配方名称</param>
        /// <returns>
        /// true : 成功
        /// <br/>
        /// false: 失败
        /// </returns>
        public bool ProcessProgramRenamed(string pporgname, string oldName)
        {
            try
            {
                if (this.IsCimConnected)
                {
                    ProcessProgramRenamedReport_I processprogramchangeReport_I = new ProcessProgramRenamedReport_I();
                    processprogramchangeReport_I.PPORGNAME = oldName;
                    processprogramchangeReport_I.PPNEWNAME = pporgname;
                    string json = processprogramchangeReport_I.SerlizeToSocketMessage();
                    _driver.Send(json, "", "");
                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch (Exception ex)
            {
                LogService.LogShowString(ex.Message);
                LogService.LogErrorAlarm(ex.ToString());
                return false;
            }
        }

        /// <summary>
        /// 脱机状态，未使用
        /// </summary>
        /// <returns>
        /// true : 成功
        /// <br/>
        /// false: 失败
        /// </returns>
        public bool OFFLINEstatetransition()
        {
            try
            {
                if (this.IsCimConnected)
                {
                    OFFLINEstatetransition_I oFFLINEstatetransition_I = new OFFLINEstatetransition_I();
                    //oFFLINEstatetransition_I.trxHeader.Sno = CIMSno.NewSno.ToString();
                    //oFFLINEstatetransition_I.trxHeader.TimeStamp = DateTime.Now;
                    oFFLINEstatetransition_I.FA_Mode = FAMode.REMOTE;
                    oFFLINEstatetransition_I.ControlState = controlstate.HOSTOFFLINE;

                    string json = oFFLINEstatetransition_I.SerlizeToSocketMessage();
                    _driver.Send(json, "", "");
                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch (Exception ex)
            {
                LogService.LogShowString(ex.Message);
                LogService.LogErrorAlarm(ex.ToString());
                return false;
            }
        }

        /// <summary>
        /// 远程状态，未使用
        /// </summary>
        /// <returns>
        /// true : 成功
        /// <br/>
        /// false: 失败
        /// </returns>
        public bool REMOTEstatetransition()
        {
            try
            {
                if (this.IsCimConnected)
                {
                    REMOTEstatetransition_I rEMOTEstatetransition_I = new REMOTEstatetransition_I();
                    //rEMOTEstatetransition_I.trxHeader.Sno = CIMSno.NewSno.ToString();
                    //rEMOTEstatetransition_I.trxHeader.TimeStamp = DateTime.Now;
                    rEMOTEstatetransition_I.FA_Mode = FAMode.REMOTE;
                    rEMOTEstatetransition_I.ControlState = controlstate.ONLINE;

                    string json = rEMOTEstatetransition_I.SerlizeToSocketMessage();
                    _driver.Send(json, "", "");
                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch (Exception ex)
            {
                LogService.LogShowString(ex.Message);
                LogService.LogErrorAlarm(ex.ToString());
                return false;
            }
        }

        /// <summary>
        /// 开始对位
        /// </summary>
        /// <param name="ch0">ch0</param>
        /// <param name="ch1">ch1</param>
        /// <param name="ch2">ch2</param>
        /// <param name="ch3">ch3</param>
        /// <param name="ch4">ch4</param>
        /// <param name="ch5">ch5</param>
        /// <param name="ch6">ch6</param>
        /// <param name="ch7">ch7</param>
        /// <param name="ch8">ch8</param>
        /// <param name="ch9">ch9</param>
        /// <returns>
        /// true : 成功
        /// <br/>
        /// false: 失败
        /// </returns>
        public bool AlignmentStart(int ch0, int ch1, int ch2, int ch3, int ch4, int ch5, int ch6, int ch7, int ch8, int ch9)
        {
            try
            {
                if (this.IsCimConnected)
                {
                    AlignmentStatusReport_I alignmentStatusReport_I = new AlignmentStatusReport_I();
                    //alignmentStatusReport_I.trxHeader.Sno = CIMSno.NewSno.ToString();
                    //alignmentStatusReport_I.trxHeader.TimeStamp = DateTime.Now;
                    alignmentStatusReport_I.estatus = eStatus.Start;
                    alignmentStatusReport_I.CH_Q_0 = ch0;
                    alignmentStatusReport_I.CH_Q_1 = ch1;
                    alignmentStatusReport_I.CH_Q_2 = ch2;
                    alignmentStatusReport_I.CH_Q_3 = ch3;
                    alignmentStatusReport_I.CH_Q_4 = ch4;
                    alignmentStatusReport_I.CH_Q_5 = ch5;
                    alignmentStatusReport_I.CH_Q_6 = ch6;
                    alignmentStatusReport_I.CH_Q_7 = ch7;
                    alignmentStatusReport_I.CH_Q_8 = ch8;
                    alignmentStatusReport_I.CH_Q_9 = ch9;
                    string json = alignmentStatusReport_I.SerlizeToSocketMessage();
                    _driver.Send(json, "", "");
                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch (Exception ex)
            {
                LogService.LogShowString(ex.Message);
                LogService.LogErrorAlarm(ex.ToString());
                return false;
            }
        }

        /// <summary>
        /// 对位结束
        /// </summary>
        /// <param name="ch0">ch0</param>
        /// <param name="ch1">ch1</param>
        /// <param name="ch2">ch2</param>
        /// <param name="ch3">ch3</param>
        /// <param name="ch4">ch4</param>
        /// <param name="ch5">ch5</param>
        /// <param name="ch6">ch6</param>
        /// <param name="ch7">ch7</param>
        /// <param name="ch8">ch8</param>
        /// <param name="ch9">ch9</param>
        /// <returns>
        /// true : 成功
        /// <br/>
        /// false: 失败
        /// </returns>
        public bool AlignmentEnd(int ch0, int ch1, int ch2, int ch3, int ch4, int ch5, int ch6, int ch7, int ch8, int ch9)
        {
            try
            {
                if (this.IsCimConnected)
                {
                    AlignmentStatusReport_I alignmentStatusReport_I = new AlignmentStatusReport_I();
                    //alignmentStatusReport_I.trxHeader.Sno = CIMSno.NewSno.ToString();
                    //alignmentStatusReport_I.trxHeader.TimeStamp = DateTime.Now;
                    alignmentStatusReport_I.estatus = eStatus.End;
                    alignmentStatusReport_I.CH_Q_0 = ch0;
                    alignmentStatusReport_I.CH_Q_1 = ch1;
                    alignmentStatusReport_I.CH_Q_2 = ch2;
                    alignmentStatusReport_I.CH_Q_3 = ch3;
                    alignmentStatusReport_I.CH_Q_4 = ch4;
                    alignmentStatusReport_I.CH_Q_5 = ch5;
                    alignmentStatusReport_I.CH_Q_6 = ch6;
                    alignmentStatusReport_I.CH_Q_7 = ch7;
                    alignmentStatusReport_I.CH_Q_8 = ch8;
                    alignmentStatusReport_I.CH_Q_9 = ch9;
                    string json = alignmentStatusReport_I.SerlizeToSocketMessage();
                    _driver.Send(json, "", "");
                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch (Exception ex)
            {
                LogService.LogShowString(ex.Message);
                LogService.LogErrorAlarm(ex.ToString());
                return false;
            }
        }

        /// <summary>
        /// 系统初始化开始
        /// </summary>
        /// <returns>
        /// true : 成功
        /// <br/>
        /// false: 失败
        /// </returns>
        public bool FullautoInitializeStart()
        {
            try
            {
                if (this.IsCimConnected)
                {
                    this.ProcessState = eEqStatus.IDLE;
                    FullAutomationInitializeStatusReport_I fullAutomationInitializeStatusReport_I = new FullAutomationInitializeStatusReport_I();
                    //fullAutomationInitializeStatusReport_I.trxHeader.Sno = CIMSno.NewSno.ToString();
                    //fullAutomationInitializeStatusReport_I.trxHeader.TimeStamp = DateTime.Now;
                    fullAutomationInitializeStatusReport_I.estatus = eStatus.Start;
                    fullAutomationInitializeStatusReport_I.PreProcessState = this.PreProcessState;
                    fullAutomationInitializeStatusReport_I.ProcessState = this.ProcessState;
                    fullAutomationInitializeStatusReport_I.CountWork = this.CountWork;
                    //fullAutomationInitializeStatusReport_I.PeaceFin = this.PeaceFin;
                    string json = fullAutomationInitializeStatusReport_I.SerlizeToSocketMessage();
                    _driver.Send(json, "", "");

                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch (Exception ex)
            {
                LogService.LogShowString(ex.Message);
                LogService.LogErrorAlarm(ex.ToString());
                return false;
            }
        }

        /// <summary>
        /// 系统初始化结束
        /// </summary>
        /// <returns>
        /// true : 成功
        /// <br/>
        /// false: 失败
        /// </returns>
        public bool FullautoInitializeEnd()
        {
            try
            {
                if (this.IsCimConnected)
                {
                    this.ProcessState = eEqStatus.IDLE;
                    FullAutomationInitializeStatusReport_I fullAutomationInitializeStatusReport_I = new FullAutomationInitializeStatusReport_I();
                    //fullAutomationInitializeStatusReport_I.trxHeader.Sno = CIMSno.NewSno.ToString();
                    //fullAutomationInitializeStatusReport_I.trxHeader.TimeStamp = DateTime.Now;
                    fullAutomationInitializeStatusReport_I.estatus = eStatus.End;
                    fullAutomationInitializeStatusReport_I.PreProcessState = this.PreProcessState;
                    fullAutomationInitializeStatusReport_I.ProcessState = this.ProcessState;
                    fullAutomationInitializeStatusReport_I.CountWork = this.CountWork;
                    //fullAutomationInitializeStatusReport_I.PeaceFin = this.PeaceFin;
                    string json = fullAutomationInitializeStatusReport_I.SerlizeToSocketMessage();
                    _driver.Send(json, "", "");

                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch (Exception ex)
            {
                LogService.LogShowString(ex.Message);
                LogService.LogErrorAlarm(ex.ToString());
                return false;
            }
        }

        private bool _upLoadingAlarm = false;

        /// <summary>
        /// 上报报警
        /// </summary>
        /// <returns>
        /// true : 成功
        /// <br/>
        /// false: 失败
        /// </returns>
        public async Task<bool> ReportAlarm()
        {
            try
            {
                if (this._upLoadingAlarm) { return true; }
                this._upLoadingAlarm = true;
                if (this.IsCimConnected)
                {
                    await TaskHelper.TaskRunWithoutToken("ReportAlarm", () =>
                    {
                        CleanAlarmReport_I cleanAlarmReport_I = new CleanAlarmReport_I();
                        //cleanAlarmReport_I.trxHeader.Sno = CIMSno.NewSno.ToString();
                        //cleanAlarmReport_I.trxHeader.TimeStamp = DateTime.Now;
                        cleanAlarmReport_I.ALCD = this.AlarmCode;
                        string json = cleanAlarmReport_I.SerlizeToSocketMessage();
                        _driver.Send(json, "", "");
                    });
                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch (Exception ex)
            {
                LogService.LogShowString(ex.Message);
                LogService.LogErrorAlarm(ex.ToString());
                return false;
            }
            finally
            {
                this._upLoadingAlarm = false;
            }
        }

        private bool _isClearningAlarm = false;

        /// <summary>
        /// 清除报警
        /// </summary>
        /// <returns>
        /// true : 成功
        /// <br/>
        /// false: 失败
        /// </returns>
        public async Task<bool> ClearAlarm()
        {
            if (_isClearningAlarm) return true;
            try
            {
                this._isClearningAlarm = true;
                if (this.IsCimConnected)
                {
                    await TaskHelper.TaskRunWithoutToken("ClearAlarm", () =>
                    {
                        CleanAlarmReport_I cleanAlarmReport_I = new CleanAlarmReport_I();
                        //cleanAlarmReport_I.trxHeader.Sno = CIMSno.NewSno.ToString();
                        //cleanAlarmReport_I.trxHeader.TimeStamp = DateTime.Now;
                        cleanAlarmReport_I.ALCD = this.AlarmCode;
                        string json = cleanAlarmReport_I.SerlizeToSocketMessage();
                        _driver.Send(json, "", "");
                    });
                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch (Exception ex)
            {
                LogService.LogShowString(ex.Message);
                LogService.LogErrorAlarm(ex.ToString());
                return false;
            }
            finally
            {
                this._isClearningAlarm = false;
            }
        }

        /// <summary>
        /// 配方上传
        /// </summary>
        private void RecipeReport()
        {
            var recipes = _paramList.GetParameter<Recipes>();
            Dictionary<string, Dictionary<string, string>> recipeParameter = new Dictionary<string, Dictionary<string, string>>();
            List<string> ppidList = new List<string>();
            foreach (RecipeItem recipeItem in recipes.Items)
            {
                Dictionary<string, string> recipe_dic = new Dictionary<string, string>();
                if (recipeItem.Comment == null) recipeItem.Comment = "";
                recipe_dic.Add("DEV_ID", recipeItem.Comment.Trim());
                List<IRecipeParameter> item = _parameterManager.ReadRecipe(recipeItem, _paramList.RecipeParameters);
                item?.ForEach(r =>
                {
                    recipe_dic = recipe_dic.Concat(r.GetPorperties().Dic).ToDictionary(k => k.Key, v => v.Value);
                });

                recipeParameter.Add(recipeItem.PPID, recipe_dic);
                ppidList.Add(recipeItem.PPID);
                List<string> vs = new List<string>();
                foreach (var a in recipe_dic)
                {
                    vs.Add(a.Key + "  " + a.Value);
                }
            }

            if (this.IsCimConnected)
            {
                if (!RecipeSend(eRecipeReportType.RecipeInit, ppidList, recipeParameter))
                {
                    LogService.LogShowString("recipe上传失败");
                }
            }
        }

        /// <summary>
        /// 全部上传(配方及ECID)
        /// </summary>
        public void AllUpLoad()
        {
            try
            {
                this.RecipeReport();

                this.ECIDReport();
            }
            catch (Exception ex)
            {
                LogService.LogShowString(ex.Message);
                LogService.LogErrorAlarm(ex.ToString());
            }
        }

        /// <summary>
        /// 扫码枪扫描料片
        /// </summary>
        /// <param name="id">ID</param>
        /// <returns>
        /// true : 成功
        /// <br/>
        /// false: 失败
        /// </returns>
        public bool ScanWaferReport(string id)
        {
            try
            {
                if (this.IsCimConnected)
                {
                    autoResetEvent.Reset();
                    ScanWaferReport_I scanWaferReport_I = new ScanWaferReport_I();
                    scanWaferReport_I.WaferID = id;
                    string json = scanWaferReport_I.SerlizeToSocketMessage();
                    _driver.Send(json, "", "");
                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch (Exception ex)
            {
                LogService.LogShowString(ex.Message);
                LogService.LogErrorAlarm(ex.ToString());
                return false;
            }
        }

        /// <summary>
        /// 更新料盒状态
        /// </summary>
        /// <param name="slotmappingdata"></param>
        /// <param name="waferCount"></param>
        /// <returns>
        /// true : 成功
        /// <br/>
        /// false: 失败
        /// </returns>
        public bool CarrierSlotMapStatus(List<bool> slotmappingdata, int waferCount)
        {
            try
            {
                if (this.IsCimConnected && _parameter.UserDefine.Item.SemiVersion == ESemiType.Semi300)
                {
                    CarrierSlotMapStatus_I carrierSlotMapStatuss_I = new CarrierSlotMapStatus_I();
                    //carrierSlotMapStatuss_I.trxHeader.Sno = CIMSno.NewSno.ToString();
                    //carrierSlotMapStatuss_I.trxHeader.TimeStamp = DateTime.Now;
                    carrierSlotMapStatuss_I.PortID = "1";
                    carrierSlotMapStatuss_I.CarrierID = this.CarrierID;
                    carrierSlotMapStatuss_I.slotmappingdata = slotmappingdata;
                    carrierSlotMapStatuss_I.WaferCount = waferCount;
                    LogService.LogInfoProcess($"Semi300-CarrierSlotMapStatus CarrierID {CarrierID} WaferCount {waferCount}");

                    string json = carrierSlotMapStatuss_I.SerlizeToSocketMessage();
                    _driver.Send(json, "", "");

                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch (Exception ex)
            {
                LogService.LogShowString(ex.Message);
                LogService.LogErrorAlarm(ex.ToString());
                return false;
            }
        }

        /// <summary>
        /// Cim控制指令执行结果回复
        /// </summary>
        /// <param name="value">true:成功 false:失败</param>
        /// <param name="errorMessage">故障信息</param>
        /// <returns>
        /// true : 成功
        /// <br/>
        /// false: 失败
        /// </returns>
        public bool ControlEQStatusReply(bool value, string errorMessage)
        {

            if (this.IsCimConnected && _isCimControl)
            {
                ControlEQStatusCommand_I controlEQStatusCommand_I = new ControlEQStatusCommand_I();
                if (value)
                {
                    controlEQStatusCommand_I.code = eReturnCode.OK;
                }
                else
                {
                    controlEQStatusCommand_I.code = eReturnCode.NG;
                }

                string json = controlEQStatusCommand_I.SerlizeToSocketMessage();
                _driver.Send(json, string.Empty, string.Empty);
                return true;
            }
            else
            {
                return false;
            }
        }

        /// <summary>
        /// Local/Remote模式切换回复
        /// </summary>
        /// <param name="value">true:online false:local</param>
        /// <returns>
        /// true : 成功
        /// <br/>
        /// false: 失败
        /// </returns>
        public bool LocalRemoteChangeReply(bool value)
        {
            if (this.IsCimConnected)
            {
                LocalRemoteChangeCommand_I localRemoteChangeCommand_I = new LocalRemoteChangeCommand_I();
                if (value)
                {
                    localRemoteChangeCommand_I.code = eReturnCode.OK;
                    _isOnline = true;
                }
                else
                {
                    localRemoteChangeCommand_I.code = eReturnCode.OK;
                    _isOnline = false;
                }
                string json = localRemoteChangeCommand_I.SerlizeToSocketMessage();
                _driver.Send(json, "", "");
                return true;
            }
            else
            {
                return false;
            }
        }

        #endregion

        #region Cim接收事件

        /// <summary>
        /// 连接事件
        /// </summary>
        /// <param name="sender">事件源</param>
        /// <param name="e">事件数据</param>
        private void ConnectEvent(object sender, SocketConnectedEventArgs e)
        {
            LogService.LogDebugInfo("connect" + this.IsCimConnected.ToString());
            IParamList paramList = IoC.Get<IParameterManager>() as IParamList;
            IoC.Get<IEventAggregator>()?.Publish(new CIMStatusChanged(true));
            StatusReport(eOperationMode.NEUTRAL, eEqStatus.IDLE, string.Empty, paramList.GetParameter<MwFramework.ManagerService.Recipes>().CurrentRecipeName);
            AllUpLoad();
        }

        /// <summary>
        /// 断开连接事件
        /// </summary>
        /// <param name="sender">事件源</param>
        /// <param name="e">事件数据</param>
        private void DisConnectEvent(object sender, SocketCloseEventArgs e)
        {
            LogService.LogDebugInfo("disconnect" + this.IsCimConnected.ToString());
            IoC.Get<IEventAggregator>()?.Publish(new CIMStatusChanged(false));
        }

        //Cim状态
        [SocketServiceProxy("CIMStatusDownload_O")]
        public void CIMStatusDownload_O(CIMStatusDownload_O data)
        {
            lock (_lockCIM)
            {
                CIMStatusDownload_O cIMStatusDownload_O = data as CIMStatusDownload_O;
                this.ECIMMode = cIMStatusDownload_O.cimmode;
            }

        }

        /// <summary>
        /// CIM参数对比消息
        /// </summary>
        /// <param name="messageData">Message</param>
        /// <returns>反馈报文</returns>
        [SocketServiceProxy("CIMMessageCommand_O")]
        public CIMMessageCommand_I CIMMessageCommand_O(CIMMessageCommand_O messageData)
        {
            if (messageData.MessageData.ToLower().Equals("pass"))
            {
                LogService.LogShowString("参数对比成功");
            }
            else
            {
                // 参数对比失败禁止启动
                LogService.LogShowString("参数对比失败");
                // TODO
                // CommonPara.Instance.IsCimStartRequest = false;
            }

            return new CIMMessageCommand_I() { code = 0 };
        }

        /// <summary>
        /// 查询配方
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        [SocketServiceProxy("RecipeQueryCommand_O")]
        public RecipeQueryCommand_I RecipeQueryCommand_0(RecipeQueryCommand_O data)
        {
            RecipeQueryCommand_I recipeQuery = new RecipeQueryCommand_I();
            var recipes = _paramList.GetParameter<Recipes>();
            var recipeItem = recipes.Items.Find(i => i.PPID == data.RecipeID);

            Dictionary<string, string> recipe_dic = new Dictionary<string, string>();
            if (recipeItem.Comment == null) recipeItem.Comment = "";
            recipe_dic.Add("DEV_ID", recipeItem.Comment.Trim());
            List<IRecipeParameter> item = _parameterManager.ReadRecipe(recipeItem, _paramList.RecipeParameters);
            item.ForEach(r =>
            {
                recipe_dic = recipe_dic.Concat(r.GetPorperties().Dic).ToDictionary(k => k.Key, v => v.Value);
            });

            // 20240417 芯德需求，客户磨刀程式固定为 "DRESS"，此程序刀片型号固定且不在刀片型号库内
            if (bool.TryParse(ConfigurationManager.AppSettings["CimIngoreDreesProgram"], out bool res) && res && data.RecipeID.ToUpper().StartsWith("DRESS"))
            {
                recipe_dic.Remove("BladeSelectedNameZ1");
                recipe_dic.Remove("BladeSelectedNameZ2");
            }

            recipeQuery.RecipeID = data.RecipeID;
            recipeQuery.RecipeParameter = recipe_dic;
            recipeQuery.code = eReturnCode.OK;
            var preCutParameter = SDCManager.Instance.ParamterManager.Parameter.PreCutParameter;
            var recipeInfo = item.Find(x => x is RecipeInfoItem) as RecipeInfoItem;
            var preCutParameterItem = preCutParameter.PreCutParamList.ToList().Find(p => p.Id == recipeInfo.PreCutParam);
            if (preCutParameterItem != null)
            {
                recipeQuery.PreCutParameter = preCutParameterItem.GetPorperties().Dic;
            }

            return recipeQuery;
        }

        /// <summary>
        /// Recipe下载
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        [SocketServiceProxy("RecipeParameterCommand_O")]
        public RecipeParameterCommand_I RecipeParameterCommand_O(RecipeParameterCommand_O data)
        {
            lock (_lockCIM)
            {
                try
                {
                    if (GetProcessStateEvent is null || GetProcessStateEvent.Invoke() != Models.EnumType.ProcessState.Stop)
                    {
                        return new RecipeParameterCommand_I() { code = eReturnCode.NG, ErrorCode = 2 };
                    }

                    RecipeFileService recipeService = (RecipeFileService)_paramList.IMessage;
                    string recipeName = data.RecipeParameter.ElementAt(0).Key;
                    Dictionary<string, string> paramDict = data.RecipeParameter.ElementAt(0).Value;
                    string oldRecipeName = recipeService.CurRecipePath;
                    bool isrecipeExist = recipeService.RecipeList.ToList().Exists(r => r.PPID == recipeName);

                    // 配方不存在则创建，然后打开
                    paramDict.TryGetValue("DEV_ID", out string comment);
                    Application.Current.Dispatcher.Invoke(() =>
                    {
                        if (!isrecipeExist)
                        {
                            recipeService.NewRecipe(recipeName, comment);
                        }

                        recipeService.OpenRecipe(recipeName);
                    });

                    recipeService.SelecedRecipe.Comment = comment;

                    // 属性赋值
                    _paramList.RecipeParameters.ForEach(r => _cimHelper.PorpertiesValue(r.Parameter, true, paramDict));

                    // 保存配方
                    Application.Current.Dispatcher.Invoke(() =>
                    {
                        recipeService.SaveRecipe();
                    });

                    //获取下载配方的选择预切割程序名
                    RecipeInfoItem recipeInfoItem = (RecipeInfoItem)_paramList.GetRecipeOpenParameter<RecipeInfoItem>()?.Parameter;

                    int preCutErr = 0;
                    var preCutParameterItem = SDCManager.Instance.ParamterManager.Parameter.PreCutParameter.PreCutParamList.ToList().Find(p => p.Id == recipeInfoItem.PreCutParam);

                    if (preCutParameterItem != null)
                    {
                        PreCutParamItem cutParameterItem = new PreCutParamItem();

                        Dictionary<string, string> preCutparamDict = new Dictionary<string, string>();

                        preCutparamDict = data.PreCutParameter.ElementAt(0).Value;

                        _cimHelper.PorpertiesValue(cutParameterItem, true, preCutparamDict);

                        if (!preCutParameterItem.EqualEx(cutParameterItem))
                        {
                            LogService.LogDebugInfo($"程式下载失败,预切割程式不匹配");
                            LogService.LogShowString($"程式下载失败,预切割程式不匹配");
                            preCutErr = 2;
                        }
                    }
                    else
                    {
                        LogService.LogDebugInfo($"程式下载失败,预切割程式不存在");
                        LogService.LogShowString($"程式下载失败,预切割程式不存在");
                        preCutErr = 3;
                    }

                    if (preCutErr != 0)
                    {
                        if (isrecipeExist)
                        {
                            // 放弃修改
                        }
                        else
                        {
                            // 删除新建的配方
                            Execute.PostToUIThread(() =>
                            {
                                LogService.LogDebugInfo($"删除配方:{recipeName}");
                                recipeService.DeleteRecipe(recipeName);
                            });
                        }

                        recipeService.OpenRecipe(oldRecipeName); // 重新打开配方，恢复被修改的参数

                        return new RecipeParameterCommand_I() { code = eReturnCode.NG, ErrorCode = preCutErr };
                    }

                    return new RecipeParameterCommand_I() { code = eReturnCode.OK, ErrorCode = 0 };
                }
                catch (Exception ex)
                {
                    LogService.LogShowString("Recipe下载失败");
                    LogService.LogInfoException(ex);
                    return new RecipeParameterCommand_I() { code = eReturnCode.NG, ErrorCode = 1 };
                }
            }
        }

        /// <summary>
        /// 获取设备运行状态 [需定义为静态]
        /// </summary>
        public static Func<ProcessState> GetProcessStateEvent = null;
        /// <summary>
        /// Recipe选中项
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>

        [SocketServiceProxy("ChangeRecipeCommand_O")]
        public ChangeRecipeCommand_I ChangeRecipeCommand_O(ChangeRecipeCommand_O data)
        {
            lock (_lockCIM)
            {
                try
                {

                    if (GetProcessStateEvent is null || GetProcessStateEvent.Invoke() != Models.EnumType.ProcessState.Stop)
                    {
                        return new ChangeRecipeCommand_I() { code = eReturnCode.NG, ErrorCode = 2 };
                    }

                    ChangeRecipeCommand_O changeRecipeCommand_O = data as ChangeRecipeCommand_O;
                    RecipeFileService recipeService = (RecipeFileService)_paramList.IMessage;
                    string recipeName = "";
                    //recipeName = changeRecipeCommand_O.RCMD;
                    foreach (var a in changeRecipeCommand_O.RecipeParameter)
                    {
                        recipeName = a.Value;
                    }
                    System.Windows.Application.Current.Dispatcher.Invoke(() =>
                    {
                        recipeService.OpenRecipe(recipeName);
                        recipeService.IsApplyFunc = true;
                        recipeService.ApplyRecipe(recipeName);
                    });
                    return new ChangeRecipeCommand_I() { code = eReturnCode.OK, ErrorCode = 0 };
                }
                catch
                {
                    return new ChangeRecipeCommand_I() { code = eReturnCode.NG, ErrorCode = 64 };
                }
            }

        }

        /// <summary>
        /// 删除配方
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        [SocketServiceProxy("RecipeDeleteCommand_O")]
        public RecipeDeleteCommand_I RecipeDeleteCommand_O(RecipeDeleteCommand_O data)
        {
            lock (_lockCIM)
            {
                if (GetProcessStateEvent is null || GetProcessStateEvent.Invoke() != Models.EnumType.ProcessState.Stop)
                {
                    return new RecipeDeleteCommand_I() { code = eReturnCode.NG, ErrorCode = 2 };
                }
                try
                {
                    RecipeDeleteCommand_O recipeDeleteCommand_0 = data as RecipeDeleteCommand_O;
                    RecipeFileService recipeService = (RecipeFileService)_paramList.IMessage;
                    foreach (string name in recipeDeleteCommand_0.PPID)
                    {
                        foreach (RecipeItem a in recipeService.RecipeList)
                        {
                            if (a.PPID == name)
                            {
                                recipeService.SelecedRecipe = a;
                                System.Windows.Application.Current.Dispatcher.Invoke(() =>
                                {
                                    recipeService.DeleteRecipe(name, true);

                                });

                                break;
                            }
                        }
                    }

                    return new RecipeDeleteCommand_I() { code = eReturnCode.OK, ErrorCode = 0 };

                }
                catch (Exception ex)
                {
                    LogService.LogInfoException(ex);
                    return new RecipeDeleteCommand_I() { code = eReturnCode.NG, ErrorCode = 64 };
                }


            }
        }

        #region 流程控制事件 需定义为静态

        /// <summary>
        /// 全自动开始
        /// </summary>
        public static event Func<bool> AutoStartEvent = null;

        /// <summary>
        /// 全自动继续
        /// </summary>
        public static event Func<bool> AutoContinueEvent = null;

        /// <summary>
        /// 全自动暂停
        /// </summary>
        public static event Func<bool> AutoPauseEvent;

        /// <summary>
        /// 全自动停止
        /// </summary>
        public static event Func<bool> AutoStopEvent;

        #endregion

        /// <summary>
        ///   流程暂停，流程启动
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        [SocketServiceProxy("ControlEQStatusCommand_O")]
        public ControlEQStatusCommand_I ControlEQStatusCommand_O(ControlEQStatusCommand_O data)
        {
            lock (_lockCIM)
            {
                try
                {
                    _isCimControl = true;
                    LogService.LogDebugInfo(this.IsCimConnected.ToString());
                    if (!this.IsCimConnected) return new ControlEQStatusCommand_I() { code = eReturnCode.NG, ErrorCode = 2 };
                    if (data.reEqStatus == ReciveEQStatus.START)
                    {
                        LogService.LogInfoOperation("Cim下发全自动切割开始指令");
                        Stopwatch sw = new Stopwatch();
                        if (AutoStartEvent != null && AutoStartEvent.Invoke())
                        {
                            LogService.LogInfoOperation("Cim动作结束");
                            return new ControlEQStatusCommand_I() { code = eReturnCode.OK, ErrorCode = 0 };
                        }
                        else
                        {
                            LogService.LogInfoOperation("Cim动作结束");
                            return new ControlEQStatusCommand_I() { code = eReturnCode.NG, ErrorCode = 1 };
                        }
                    }
                    else if (data.reEqStatus == ReciveEQStatus.RESUME)
                    {

                        LogService.LogInfoOperation("Cim下发切割继续指令");

                        if (AutoContinueEvent != null && AutoContinueEvent.Invoke())
                        {
                            this.FullAutoRestart();
                            return new ControlEQStatusCommand_I() { code = eReturnCode.OK, ErrorCode = 0 };
                        }
                        else
                        {
                            return new ControlEQStatusCommand_I() { code = eReturnCode.NG, ErrorCode = 1 };
                        }
                    }
                    else if (data.reEqStatus == ReciveEQStatus.PAUSE)
                    {
                        LogService.LogInfoOperation("Cim下发切割暂停指令");
                        if (AutoPauseEvent != null && AutoPauseEvent.Invoke())
                        {
                            this.FullAutoPauseOrStop();
                            return new ControlEQStatusCommand_I() { code = eReturnCode.OK, ErrorCode = 0 };
                        }
                        else
                        {
                            return new ControlEQStatusCommand_I() { code = eReturnCode.NG, ErrorCode = 1 };
                        }
                    }
                    else if (data.reEqStatus == ReciveEQStatus.STOP)
                    {
                        LogService.LogInfoOperation("Cim下发停机指令");
                        FullAutoStop();
                        return new ControlEQStatusCommand_I() { code = eReturnCode.OK, ErrorCode = 0 };
                        //if (AutoStopEvent.Invoke())
                        //{
                        //    return new ControlEQStatusCommand_I() { code = eReturnCode.OK, ErrorCode = 0 };
                        //}
                    }
                    return new ControlEQStatusCommand_I() { code = eReturnCode.NG, ErrorCode = 2 };

                }
                catch (Exception e)
                {
                    LogService.LogInfoOperation(e.ToString());
                    ControlEQStatusReply(false, "指令执行失败");
                    return new ControlEQStatusCommand_I() { code = eReturnCode.NG, ErrorCode = 2 };
                }
                finally
                {
                    _isCimControl = false;
                    LogService.LogInfoOperation("ControlEQStatusCommand_O finally");
                }
            }
        }

        /// <summary>
        /// 全自动结束
        /// </summary>
        private void FullAutoStop()
        {
            if (SDCManager.Instance.ProcessEnter.State == Models.EnumType.ProcessState.Running)
            {
                LogService.LogShowString("设备暂停中，请等待全自动暂停完成");

                // 切割暂停
                SDCManager.Instance.ProcessEnter.Pause();


            }

            bool stopResult = false;

            if (SDCManager.Instance.ProcessEnter.State == Models.EnumType.ProcessState.Pause)
            {
                // 全自动中止
                SDCManager.Instance.ProcessEnter.StopAutoProcess();

                if (SDCManager.Instance.DeviceManager.PLCControler.IsOnAutoRunning())
                {
                    LogService.LogShowString("全自动未终止！");

                    IsSecsGemStopped = true;

                    AlarmManager.Instance.ShowAlarm(Models.EAlarmType.SecsGemPause, out _);

                    IsSecsGemStopped = false;

                    return;
                }

                IsSecsGemStopped = true;

                // 强制终止当前的报警处理行为 防止终止流程卡顿
                AlarmManager.Instance.TerminateAlarmHandle();
                stopResult = SDCManager.Instance.ProcessEnter.Stop();

                LogService.LogShowString("切割已终止！");
            }
            else
            {
                IsSecsGemStopped = true;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="data"></param>
        [SocketServiceProxy("CarrierlSlotMapingDownload_O")]
        public void CarrierlSlotMapingDownload_O(CarrierlSlotMapingDownload_O data)
        {
            lock (_lockCIM)
            {
                if (this.IsCimConnected && _parameter.UserDefine.Item.SemiVersion == ESemiType.Semi300)
                {
                    CarrierlSlotMapingDownload_O carrierlSlotMapingDownload_O = data as CarrierlSlotMapingDownload_O;
                    RecipeFileService recipeService = (RecipeFileService)_paramList.IMessage;
                    recipeService.OpenRecipe(carrierlSlotMapingDownload_O.RecipeID);
                    recipeService.ApplyRecipe(carrierlSlotMapingDownload_O.RecipeID);
                }
            }


        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="data"></param>
        [SocketServiceProxy("LotStartCommand_O")]
        public void LotStartCommand_O(LotStartCommand_O data)
        {
            lock (_lockCIM)
            {
                if (this.IsCimConnected && _parameter.UserDefine.Item.SemiVersion == ESemiType.Semi300)
                {
                    //LotStartCommand_O lotStartCommand_O = data as LotStartCommand_O;
                    //IsContinue = true;
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="data"></param>
        [SocketServiceProxy("CarrierCancelCommand_O")]
        public void CarrierCancelCommand_O(CarrierCancelCommand_O data)
        {
            lock (_lockCIM)
            {
                if (this.IsCimConnected && _parameter.UserDefine.Item.SemiVersion == ESemiType.Semi300)
                {
                    //  CarrierCancelCommand_O carrierCancelCommand_O = data as CarrierCancelCommand_O;
                    ////TODO:取消
                }
            }
        }

        private static eReturnCode scanWaferReportResult = eReturnCode.NG;

        public bool IsScanWaferReport { get; set; } = false;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="data"></param>
        [SocketServiceProxy("ScanWaferReport_O")]
        public void ScanWaferReport_O(ScanWaferReport_O data)
        {
            lock (_lockCIM)
            {
                if (IsCimConnected)
                {
                    ScanWaferReport_O scanWaferReport_O = data as ScanWaferReport_O;
                    if (scanWaferReport_O.code == eReturnCode.OK)
                    {
                        scanWaferReportResult = eReturnCode.OK;
                    }
                    else
                    {
                        scanWaferReportResult = eReturnCode.NG;
                    }
                    IsScanWaferReport = true;
                    autoResetEvent.Set();
                }
            }
        }

        /// <summary>
        /// 等待扫码结果上报完成
        /// </summary>
        /// <returns>等待结果</returns>
        public bool WaitScanWaferReport() => autoResetEvent.WaitOne(10000);

        /// <summary>
        /// 获取扫码上报结果
        /// </summary>
        /// <returns>扫码上报结果</returns>
        public eReturnCode GetScanWaferReportResult() => scanWaferReportResult;

        /// <summary>
        /// 切换为远程或本地状态
        /// </summary>
        /// <param name="data">切换命令</param>
        [SocketServiceProxy("LocalRemoteChangeCommand_O")]
        public void LocalRemoteChangeCommand_O(LocalRemoteChangeCommand_O data)
        {
            lock (_lockCIM)
            {
                try
                {
                    if (this.IsCimConnected)
                    {
                        LocalRemoteChangeCommand_O localRemoteChangeCommand_O = data as LocalRemoteChangeCommand_O;
                        if (localRemoteChangeCommand_O.OnlineModel == eOnlineModel.Remote)
                        {
                            LogService.LogShowString("当前为Remote状态，只允许远程启动");
                            this.LocalRemoteChangeReply(true);
                        }
                        else
                        {
                            LogService.LogShowString("当前为Local状态");
                            this.LocalRemoteChangeReply(false);
                        }
                    }

                }
                catch (Exception e)
                {
                    LogService.LogInfoOperation(e.ToString());
                    LocalRemoteChangeReply(false);
                }
            }
        }
        #endregion

        /// <summary>
        /// 
        /// </summary>
        /// <param name="ppid"></param>
        /// <param name="recipeParameter"></param>
        /// <param name="ppidList"></param>
        public void GetCimRecipePara(string ppid, out Dictionary<string, Dictionary<string, string>> recipeParameter, out List<string> ppidList)
        {
            var recipes = _paramList.GetParameter<Recipes>();

            recipeParameter = new Dictionary<string, Dictionary<string, string>>();
            ppidList = new List<string>();
            foreach (RecipeItem recipeItem in recipes.Items)
            {
                if (ppid == recipeItem.PPID)
                {
                    Dictionary<string, string> recipe_dic = new Dictionary<string, string>();
                    List<IRecipeParameter> item = _parameterManager.ReadRecipe(recipeItem, _paramList.RecipeParameters);
                    item?.ForEach(r =>
                    {
                        recipe_dic = recipe_dic.Concat((r as ICimRecipeItem).GetPorperties().Dic).ToDictionary(k => k.Key, v => v.Value);
                    });
                    recipeParameter.Add(recipeItem.PPID, recipe_dic);
                    ppidList.Add(recipeItem.PPID);
                }

            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="message"></param>
        public void Handle(AlarmEvent message)
        {
            this.ProcessState = eEqStatus.ALARM;

            AlarmTableItem item = _alarmManager.ToAlarmTableItem(message.AlarmID);
            eReportType eReportType = message.IsSolved ? eReportType.Reset : eReportType.Set;
            eAlarmType eAlarmType = eAlarmType.Alarm;
            AlarmCode = message.AlarmID.ToString();

            if (item.AlarmLevel.Contains("arm"))
            {
                eAlarmType = eAlarmType.Alarm;
            }
            else
            {
                eAlarmType = eAlarmType.Warning;
            }
            if (_alarmManager.UnresolvedAlarms.Count == 0)
            {
                AlarmCode = "";
            }
            AlarmSend(eAlarmType, eReportType, item.AlarmID.ToString(), item.AlarmMessage);
        }

        /// <summary>
        /// ECID参数上报
        /// </summary>
        public void ECIDReport()
        {
            try
            {
                
                ECIDReport_C2S data = new ECIDReport_C2S();
                Dictionary<string, string> prameter_dic = new Dictionary<string, string>();
                var item1 = SDCManager.Instance.ParamterManager.Parameter.FunctionSelectParameter.Item.GetPorperties().Dic;
                var item2 = SDCManager.Instance.ParamterManager.Parameter.UserDefine.Item.GetPorperties().Dic;
                var item3 = SDCManager.Instance.ParamterManager.Parameter.BladeSetupParameter.SetupParameter.GetPorperties().Dic;
                var item4 = SDCManager.Instance.ParamterManager.Parameter.PressureThresholdParam.Item.GetPorperties().Dic;
                var item5 = SDCManager.Instance.ParamterManager.Parameter.ExtendFunctionParameter.AdhesiveFilmItem.GetPorperties().Dic;

                //待确认添加顺序
                var item6 = SDCManager.Instance.ParamterManager.Parameter.WashSetting.Item.WaterProcessParameters.GetPorperties().Dic;
                var item9 = SDCManager.Instance.ParamterManager.Parameter.CleaningParameter.Item.GetPorperties().Dic;

                var item51 = SDCManager.Instance.ParamterManager.Parameter.ExtendFunctionParameter.IndexCheckItem.GetPorperties().Dic;
                var item52 = SDCManager.Instance.ParamterManager.Parameter.ExtendFunctionParameter.IonizerWindParameter.GetPorperties().Dic;
                var item53 = SDCManager.Instance.ParamterManager.Parameter.ExtendFunctionParameter.ScannerItem.GetPorperties().Dic;
                var item54 = SDCManager.Instance.ParamterManager.Parameter.ExtendFunctionParameter.SubCTExItem.GetPorperties().Dic;
                var item55 = SDCManager.Instance.ParamterManager.Parameter.ExtendFunctionParameter.SubCTSetupItem.GetPorperties().Dic;
                var item56 = SDCManager.Instance.ParamterManager.Parameter.ExtendFunctionParameter.SetupSafeItem.GetPorperties().Dic;

                var item7 = SDCManager.Instance.ParamterManager.Parameter.WarmParameter.Item.GetPorperties().Dic;
                var item8 = SDCManager.Instance.ParamterManager.Parameter.WashSetting.Item.CutWaterSetUpItem.GetPorperties().Dic;
                var item81 = SDCManager.Instance.ParamterManager.Parameter.WashSetting.Item.WashSetUpItem.GetPorperties().Dic;

                item1.Add("IsEnable", SDCManager.Instance.ParamterManager.Parameter.RecipeInfoItem.BladeMatchingEnabled.ToString());

                prameter_dic = prameter_dic.Concat(item1).ToDictionary(k => k.Key, v => v.Value);
                prameter_dic = prameter_dic.Concat(item2).ToDictionary(k => k.Key, v => v.Value);
                prameter_dic = prameter_dic.Concat(item3).ToDictionary(k => k.Key, v => v.Value);
                prameter_dic = prameter_dic.Concat(item4).ToDictionary(k => k.Key, v => v.Value);
                prameter_dic = prameter_dic.Concat(item5).ToDictionary(k => k.Key, v => v.Value);
                prameter_dic = prameter_dic.Concat(item51).ToDictionary(k => k.Key, v => v.Value);
                prameter_dic = prameter_dic.Concat(item52).ToDictionary(k => k.Key, v => v.Value);
                prameter_dic = prameter_dic.Concat(item53).ToDictionary(k => k.Key, v => v.Value);
                prameter_dic = prameter_dic.Concat(item54).ToDictionary(k => k.Key, v => v.Value);
                prameter_dic = prameter_dic.Concat(item55).ToDictionary(k => k.Key, v => v.Value);
                prameter_dic = prameter_dic.Concat(item56).ToDictionary(k => k.Key, v => v.Value);

                prameter_dic = prameter_dic.Concat(item7).ToDictionary(k => k.Key, v => v.Value);
                prameter_dic = prameter_dic.Concat(item8).ToDictionary(k => k.Key, v => v.Value);
                prameter_dic = prameter_dic.Concat(item81).ToDictionary(k => k.Key, v => v.Value);

                prameter_dic = prameter_dic.Concat(item6).ToDictionary(k => k.Key, v => v.Value);
                prameter_dic = prameter_dic.Concat(item9).ToDictionary(k => k.Key, v => v.Value);

                // SVID参数附加到ECID
                var svidParas = this.GetSVIDPara();
                prameter_dic = prameter_dic.Concat(svidParas).ToDictionary(k => k.Key, v => v.Value);

                data.ECIDDic = prameter_dic;
                data.ECIDChangeType = eECIDChange.Init;
                var reply = _driver.AsyncSendWithTimeOut(data, 1000, "");
                if (reply.IsGetReply)
                {

                }
            }
            catch (Exception ex)
            {
                LogService.LogShowString(ex.Message);
                LogService.LogErrorAlarm(ex.ToString());
            }
        }



        /// <summary>
        /// 获取SVID参数(客户定制)
        /// </summary>
        /// <returns>SVID参数集合</returns>
        public Dictionary<string, string> GetSVIDPara()
        {
            Dictionary<string, string> prameterDic = new Dictionary<string, string>();

            // 程式信息
            var prgInfo = SDCManager.Instance.ParamterManager.Parameter.RecipeInfoItem;
            prameterDic.Add("DEV-ID", prgInfo.RecipeName); // 4200
            prameterDic.Add("Z1-SPNDL-REV", prgInfo.SpindleRevZ1.ToString()); // 4204
            prameterDic.Add("Z2-SPNDL-REV", prgInfo.SpindleRevZ2.ToString()); // 4205
            prameterDic.Add("CUT-TYPE", prgInfo.CutMethod.ToString()); // 4220
            prameterDic.Add("WORK-SIZER", prgInfo.ODiameterRange.ToString()); // 4231
            prameterDic.Add("WORK-THICK", prgInfo.WorkThickness.ToString()); // 4234
            prameterDic.Add("TAPE-THICK", prgInfo.TapeThickness.ToString()); // 4235
            prameterDic.Add("INDEX-CH1", prgInfo.Ch1Index.ToString()); // 4236
            prameterDic.Add("INDEX-CH2", prgInfo.Ch2Index.ToString()); // 4237
            prameterDic.Add("SP1-HEIGHT", prgInfo.DownLengthZ1.ToString()); // 4240
            prameterDic.Add("SP2-HEIGHT", prgInfo.DownLengthZ2.ToString()); // 5752
            prameterDic.Add("CH1-SPD", prgInfo.CutSpeed.ToString()); // 4280

            // 刀痕管控
            var kerfDataInfo = SDCManager.Instance.ParamterManager.Parameter.KerfCheckItem;
            prameterDic.Add("KerfcenterZ1", kerfDataInfo.KerfCenterOffset_Z1.ToString()); // 1400
            prameterDic.Add("KerfcenterZ2", kerfDataInfo.KerfCenterOffset_Z2.ToString()); // 1401
            prameterDic.Add("KerfchipZ1", kerfDataInfo.KerfSizeChipping_Z1.ToString()); // 1404
            prameterDic.Add("KerfchipZ2", kerfDataInfo.KerfSizeChipping_Z2.ToString()); // 1405
            prameterDic.Add("KerfhalfZ1", kerfDataInfo.KerfCenterChipping_Z1.ToString()); // 1406
            prameterDic.Add("KerfhalfZ2", kerfDataInfo.KerfCenterChipping_Z2.ToString()); // 1407
            prameterDic.Add("KerfmaxZ1", kerfDataInfo.KerfWidthChipping_Z1.ToString()); // 1408
            prameterDic.Add("KerfmaxZ2", kerfDataInfo.KerfWidthChipping_Z2.ToString()); // 1409
            prameterDic.Add("KerfwidthZ1", kerfDataInfo.KerfMaxWidth_Z1.ToString()); // 1412
            prameterDic.Add("KerfwidthZ2", kerfDataInfo.KerfMaxWidth_Z2.ToString()); // 1413

            // 测高
            var bladeInfo = SDCManager.Instance.ParamterManager.Parameter.BladeInfoParameter;
            prameterDic.Add("SP1-BLADE-EDGE", bladeInfo.Item.Z1BladeInfoItem.BladeOutNow.ToString()); // 1302
            prameterDic.Add("SP2-BLADE-EDGE", bladeInfo.Item.Z2BladeInfoItem.BladeOutNow.ToString()); // 1303
            prameterDic.Add("BladewasterZ1", bladeInfo.Item.Z1BladeInfoItem.WearAmountTotal.ToString()); // 1304
            prameterDic.Add("BladewasterZ2", bladeInfo.Item.Z2BladeInfoItem.WearAmountTotal.ToString()); // 1305                                                                               
            prameterDic.Add("CutdisZ1", bladeInfo.Item.Z1BladeInfoItem.CumulativeCutLength.ToString()); // 1308
            prameterDic.Add("CutdisZ2", bladeInfo.Item.Z2BladeInfoItem.CumulativeCutLength.ToString()); // 1309

            // 测高管控
            var setupInfo = SDCManager.Instance.ParamterManager.Parameter.BladeSetupParameter;
            prameterDic.Add("Setup-LIM-L", setupInfo.SetupParameter.Z1ExcessiveWear.ToString()); // 4952
            prameterDic.Add("Setup-LI2-L", setupInfo.SetupParameter.Z2ExcessiveWear.ToString()); // 4953
            prameterDic.Add("Setup-LIM-G", setupInfo.SetupParameter.Z1InsufficientWear.ToString()); // 4954
            prameterDic.Add("Setup-LI2-G", setupInfo.SetupParameter.Z2InsufficientWear.ToString()); // 4955

            // BBD
            var bbdApi = DeviceManager.Instance.BBDControler;
            prameterDic.Add("SP1BBD", bbdApi.Sensor1State.SensorValue.ToString()); // 1761
            prameterDic.Add("SP2BBD", bbdApi.Sensor2State.SensorValue.ToString()); // 1762

            // 水流量
            var gengeralInfo = SDCManager.Instance.ParamterManager.Parameter.WashSetting;
            prameterDic.Add("Z1Bladecooler", gengeralInfo.Item.CutWaterSetUpItem.WaterFlowBladeZ1.ToString()); // 6601
            prameterDic.Add("Z1shower", gengeralInfo.Item.CutWaterSetUpItem.WaterFlowShowerZ1.ToString()); // 6603
            prameterDic.Add("Z1spray", gengeralInfo.Item.CutWaterSetUpItem.WaterFlowSprayZ1.ToString()); // 6604
            prameterDic.Add("Z2Bladecooler", gengeralInfo.Item.CutWaterSetUpItem.WaterFlowBladeZ2.ToString()); // 6605
            prameterDic.Add("Z2shower", gengeralInfo.Item.CutWaterSetUpItem.WaterFlowShowerZ2.ToString()); // 6607
            prameterDic.Add("Z2spray", gengeralInfo.Item.CutWaterSetUpItem.WaterFlowSprayZ2.ToString()); // 6608

            // 切割面次
            var waferData = SDCManager.Instance.ProcessData;
            var cutPosData = SDCManager.Instance.CutHelper.CutPosData;
            prameterDic.Add("CHANNEL", waferData.CurrentChannel.ToString()); // 6608
            prameterDic.Add("frameID", cutPosData.BarcodeString.ToString()); // 4432

            return prameterDic;
        }
    }
    

 }

