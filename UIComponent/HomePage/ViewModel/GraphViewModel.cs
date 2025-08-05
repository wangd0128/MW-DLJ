using LiveCharts;
using LiveCharts.Helpers;
using LiveCharts.Wpf;
using MaxWellData;
using MaxwellFramework.Core.Interfaces;
using MwFramework.ManagerService;
using MXSDC2023.BLL;
using MXSDC2023.Common;
using MXSDC2023.Device.BBD;
using MXSDC2023.Models.Parameter.System;
using MXSDC2023.UIComponent.HomePage.Events;
using MXSDC2023.UIComponent.HomePage.Graph;
using MXSDC2023.UIComponent.HomePage.View;
using Stylet;
using StyletIoC;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace MXSDC2023.UIComponent.HomePage.ViewModel
{
    /// <summary>
    /// 左侧工具箱-曲线图VM
    /// </summary>
    [Inject(Key = "Graph")]
    public class GraphViewModel : Screen, IView
    {
        /// <summary>
        /// 单页显示数据量 显示半小时内的数据量
        /// </summary>
        private const int SINGLEPAGEDATACOUNT = 30 * 60;

        /// <summary>
        /// 单次调整显示数据量
        /// </summary>
        private const int SINGLESTEPDATACOUNT = 30;

        #region Fields

        private IParamList _paramList;
        private SDCManager _sdcManager;
        private event Action<bool, int> BBDChanged;
        private Sodron_BBDDevice _bbdDevice;
        private SeriesCollection _seriesCollection = new SeriesCollection();
        private ObservableCollection<IMonitorTempData> _monitorTempDatas = new ObservableCollection<IMonitorTempData>();
        private CancellationTokenSource _readDataTokenSource = new CancellationTokenSource();
        private SemaphoreSlim _semaphoreSlim = new SemaphoreSlim(1, 1);
        private bool isLoaded = false;
        private VisualDataServicer _visualDataServicer;
        private double axisMax = 0;
        private double axisMin = 0;
        private double yAxisMax = 0;
        private double yAxisMin = -100;
        private double yAxisStep = 5;
        private double _xPointer;
        private double _yPointer;
        private SensorRealTimeMonitorDataParameter _showMonitorDatas;
        private DateTime? _endDateTime;
        private DateTime? _startDateTime;
        private Visibility _isHistoryVisible = Visibility.Visible;
        private Dictionary<IMonitorTempData, List<Tuple<DateTime?, double>>> _inquireDataDic = new Dictionary<IMonitorTempData, List<Tuple<DateTime?, double>>>();
        private double _xAxisSliderValue;
        private double _yAxisSliderValue;
        private bool _saveBtnIsEnabled = false;

        /// <summary>
        /// 筛选出的历史数据
        /// </summary>
        private List<GraphDataItem> _histroyDataList = new List<GraphDataItem>();

        /// <summary>
        /// 事件聚合器
        /// </summary>
        private IEventAggregator _eventAggregator;

        /// <summary>
        /// 界面数据显示锚点
        /// </summary>
        private int _dataDisplayAnchor = 0;

        #endregion

        #region Porpertys

        /// <summary>
        /// 名称
        /// </summary>
        public string Name { get; set; } = "Graph";

        private bool _isGraphEnable = true;

        /// <summary>
        /// 查询数据量过大时新增界面置灰防呆
        /// </summary>
        public bool IsGraphEnable
        {
            get => _isGraphEnable;
            set
            {
                if (_isGraphEnable != value)
                {
                    _isGraphEnable = value;
                    OnPropertyChanged(nameof(IsGraphEnable));
                }
            }
        }

        /// <summary>
        /// 31种需要监视的数据
        /// </summary>
        public ObservableCollection<IMonitorTempData> MonitorTempDatas
        {
            get
            {
                return this._monitorTempDatas;
            }
            private set
            {
                this._monitorTempDatas = value;
            }
        }

        /// <summary>
        /// 传感器实时监控数据参数，即设定页面绑定参数
        /// </summary>
        public SensorRealTimeMonitorDataParameter ShowMonitorDatas
        {
            get { return this._showMonitorDatas; }
            set
            {
                this._showMonitorDatas = value;
                this.OnPropertyChanged(nameof(ShowMonitorDatas));
            }
        }

        /// <summary>
        /// 主轴电流
        /// </summary>
        public double RatedCurrent { get; set; }

        #region 实时数据相关

        /// <summary>
        /// 需要显示的曲线集合
        /// </summary>
        public SeriesCollection SeriesCollection
        {
            get => _seriesCollection;
            set
            {
                _seriesCollection = value;
                OnPropertyChanged(nameof(SeriesCollection));
            }
        }

        /// <summary>
        /// 当前被选中的数据集合
        /// </summary>
        public ObservableCollection<IMonitorTempData> SelectedDataList { get; set; } = new ObservableCollection<IMonitorTempData>();

        /// <summary>
        /// 监控数据临时字典
        /// </summary>
        public Dictionary<string, List<GraphMeasureModel>> MonitorData { get; set; } = new Dictionary<string, List<GraphMeasureModel>>();

        /// <summary>
        /// 鼠标X点
        /// </summary>
        public double XPointer
        {
            get { return _xPointer; }
            set
            {
                _xPointer = value;
                OnPropertyChanged(nameof(XPointer));
            }
        }

        /// <summary>
        /// 鼠标Y点
        /// </summary>
        public double YPointer
        {
            get { return _yPointer; }
            set
            {
                _yPointer = value;
                OnPropertyChanged(nameof(YPointer));
            }
        }

        #region X轴数据

        /// <summary>
        /// X轴最大值
        /// </summary>
        public double AxisMax
        {
            get { return this.axisMax; }
            set
            {

                if (DateTime.MaxValue.Ticks / 2 < AxisMax)
                {
                    string dateString = "3000-01-01";
                    this.axisMax = DateTime.Parse(dateString).Ticks;
                }
                else
                {
                    this.axisMax = value;
                }
                OnPropertyChanged(nameof(AxisMax));
            }
        }

        /// <summary>
        /// X轴最小值
        /// </summary>
        public double AxisMin
        {
            get { return this.axisMin; }
            set
            {
                if (DateTime.MinValue.Ticks / 2 > axisMin)
                {
                    string dateString = "2000-01-01";
                    this.axisMin = DateTime.Parse(dateString).Ticks;
                }
                else
                {
                    this.axisMin = value;
                }
                OnPropertyChanged(nameof(AxisMin));
            }
        }

        /// <summary>
        /// X轴数据格式化
        /// </summary>
        public Func<double, string> DateTimeFormatter { get; set; }

        /// <summary>
        /// x轴最小单位
        /// </summary>
        public double AxisUnit { get; set; }

        #endregion

        #region Y轴数据

        /// <summary>
        /// Y轴最大值
        /// </summary>
        public double YAxisMax
        {
            get { return this.yAxisMax; }
            set
            {
                if (value > 100000)
                {
                    return;
                }
                this.yAxisMax = Math.Round(value, 3);
                OnPropertyChanged(nameof(YAxisMax));
            }
        }

        /// <summary>
        /// Y轴最小值
        /// </summary>
        public double YAxisMin
        {
            get { return this.yAxisMin; }
            set
            {
                if (value < -100000)
                {
                    return;
                }
                this.yAxisMin = Math.Round(value, 3);
                OnPropertyChanged(nameof(YAxisMin));
            }
        }

        /// <summary>
        /// Y轴数据格式化
        /// </summary>
        public Func<double, string> YFormatter { get; set; }

        /// <summary>
        /// Y轴数据限制集合
        /// </summary>
        public Dictionary<string, MonitorUnitLimit> MonitorUnits { get; set; } = new Dictionary<string, MonitorUnitLimit>();

        /// <summary>
        /// Y轴步进
        /// </summary>
        public double YAxisStep
        {
            get { return this.yAxisStep; }
            set
            {
                this.yAxisStep = value;
                this.OnPropertyChanged(nameof(YAxisStep));
            }
        }

        /// <summary>
        /// X轴滑动条值
        /// </summary>
        public double XAxisSliderValue
        {
            get => _xAxisSliderValue;
            set
            {
                _xAxisSliderValue = value;
                OnPropertyChanged(nameof(XAxisSliderValue));
            }
        }

        /// <summary>
        /// Y轴滑动条值
        /// </summary>
        public double YAxisSliderValue
        {
            get { return _yAxisSliderValue; }
            set
            {
                _yAxisSliderValue = value;
                OnPropertyChanged(nameof(YAxisSliderValue));
            }
        }

        #endregion

        #endregion

        /// <summary>
        /// 设置窗口
        /// </summary>
        public SettingView SettingView { get; set; }

        /// <summary>
        /// 日期查询窗口
        /// </summary>
        public JumpToDateView JumpToDateView { get; set; }

        /// <summary>
        /// 导出窗口
        /// </summary>
        public ExportToUSBView ExportToUSBView { get; set; }

        /// <summary>
        /// 开始时间
        /// </summary>
        public DateTime? StartDateTime
        {
            get
            {
                return _startDateTime;
            }
            set
            {
                if (value < DateTime.Parse("1970-01-01 00:00:00"))
                {
                    this._startDateTime = DateTime.Parse("1970-01-01 00:00:00");
                }
                else
                {
                    this._startDateTime = value;
                }
                OnPropertyChanged(nameof(StartDateTime));
            }
        }

        /// <summary>
        /// 结束时间
        /// </summary>
        public DateTime? EndDateTime
        {
            get
            {
                return _endDateTime;
            }
            set
            {
                if (value < DateTime.Parse("1970-01-01 00:00:00"))
                {
                    this._endDateTime = DateTime.Parse("1970-01-01 00:00:00");
                }
                else
                {
                    this._endDateTime = value;
                }
                OnPropertyChanged(nameof(EndDateTime));
            }
        }

        /// <summary>
        /// 历史数据是否可见
        /// </summary>
        public Visibility IsHistoryVisible
        {
            get => _isHistoryVisible;
            set
            {
                _isHistoryVisible = value;
                OnPropertyChanged(nameof(IsHistoryVisible));
            }
        }

        /// <summary>
        /// 导出按钮是否可用
        /// </summary>
        public bool SaveBtnIsEnabled
        {
            get => _saveBtnIsEnabled;
            set
            {
                _saveBtnIsEnabled = value;
                OnPropertyChanged(nameof(SaveBtnIsEnabled));
            }
        }

        private string _unitName = string.Empty;

        /// <summary>
        /// 单位名
        /// </summary>
        public string UnitName
        {
            get => _unitName;
            set
            {
                _unitName = value;
                OnPropertyChanged(nameof(UnitName));
            }
        }
        #endregion

        #region Initialize Function

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="sodron_BBD">BBD</param>
        /// <param name="eventAggregator">事件聚合器</param>
        public GraphViewModel(Sodron_BBDDevice sodron_BBD, IEventAggregator eventAggregator)
        {
            this._paramList = IoC.Get<IParameterManager>() as IParamList;
            this._sdcManager = SDCManager.Instance;
            this._bbdDevice = sodron_BBD;
            this.DateTimeFormatter = GetCurrentDate;
            this.YFormatter = value => value.ToString("F2");
            this.AxisUnit = TimeSpan.TicksPerSecond;
            _visualDataServicer = VisualDataServicer.Instance;
            _eventAggregator = eventAggregator;

            InitializeDataDict();

            SetAxisLimits(DateTime.Now);

            Task.Factory.StartNew(this.ScanSensorData, TaskCreationOptions.LongRunning);
        }

        #endregion

        #region Public Function

        #region 显示子窗口

        /// <summary>
        /// 显示实时曲线
        /// </summary>
        /// <param name="sender">UI</param>
        /// <param name="e">参数</param>
        public void DisplayRealTimeData(object sender, RoutedEventArgs e)
        {
            IsHistoryVisible = Visibility.Visible;
            SaveBtnIsEnabled = false;

            UnitName = string.Empty;

            foreach (var item in ShowMonitorDatas.Item.Items)
            {
                var eachData = MonitorTempDatas.FirstOrDefault(s => s.Title == item.SelectedTitle);

                if (eachData != null)
                {
                    item.IsCheckEnable = true;
                }
            }
        }

        /// <summary>
        /// 显示设定窗口
        /// </summary>
        /// <param name="sender">UI</param>
        /// <param name="e">参数</param>
        public void SettingAction(object sender, RoutedEventArgs e)
        {
            SettingView = new SettingView(MonitorTempDatas);
            SettingView.Owner = Application.Current.MainWindow;
            SettingView.ShowDialog();
            ShowMonitorDatas = _paramList.GetParameter<SensorRealTimeMonitorDataParameter>();
        }

        /// <summary>
        /// 显示日期选择窗口
        /// </summary>
        /// <param name="sender">UI</param>
        /// <param name="e">参数</param>
        public void JumpToDateAction(object sender, RoutedEventArgs e)
        {
            JumpToDateView = new JumpToDateView();
            JumpToDateView.Owner = Application.Current.MainWindow;
            JumpToDateView.ShowDialog();
            StartDateTime = JumpToDateView.StartDateTime;
            EndDateTime = JumpToDateView.EndDateTime;

            if (StartDateTime != null && EndDateTime != null)
            {
                IsHistoryVisible = Visibility.Collapsed;
                SaveBtnIsEnabled = true;

                TaskHelper.TaskRunWithoutToken("JumpToDate", () =>
                {
                    try
                    {
                        IsGraphEnable = false;

                        IoC.Get<IEventAggregator>().PublishOnUIThread(new LockViewEventArgs(true));
    
                        Stopwatch sw = new Stopwatch();
                        sw.Restart();

                        _histroyDataList = InquireSensorData(StartDateTime, EndDateTime, ShowMonitorDatas);

                        sw.Stop();

                        Debug.WriteLine(sw.ElapsedMilliseconds);

                        sw.Restart();

                        //将筛选出的历史数据取固定数量显示
                        List<GraphDataItem> graphDataList = new List<GraphDataItem>();

                        foreach (var item in _histroyDataList)
                        {
                            List<Tuple<DateTime?, double>> graphDataSourceList = item.GraphDataList.Take(SINGLEPAGEDATACOUNT).ToList();

                            GraphDataItem graphDataItem = new GraphDataItem(item.ColorStr, graphDataSourceList);

                            graphDataList.Add(graphDataItem);
                        }

                        sw.Stop();

                        Debug.WriteLine(sw.ElapsedMilliseconds);

                        _dataDisplayAnchor = 0;

                        _eventAggregator.PublishOnUIThread(new RefreshGraphDataEventArgs(graphDataList));
                    }
                    catch (Exception ex)
                    {
                        LogService.LogInfoException(ex);
                    }
                    finally
                    {
                        IsGraphEnable = true;

                        IoC.Get<IEventAggregator>().PublishOnUIThread(new LockViewEventArgs(false));
                    }
                });
            }
        }

        /// <summary>
        /// 显示导出窗口
        /// </summary>
        /// <param name="sender">UI</param>
        /// <param name="e">参数</param>
        public void SaveAction(object sender, RoutedEventArgs e)
        {
            ExportToUSBView = new ExportToUSBView(StartDateTime, EndDateTime, ShowMonitorDatas, MonitorTempDatas);
            ExportToUSBView.Owner = Application.Current.MainWindow;
            ExportToUSBView.ShowDialog();
        }

        #endregion

        /// <summary>
        /// 页面加载
        /// </summary>
        protected override void OnViewLoaded()
        {
            this.isLoaded = true;
            ShowMonitorDatas = _paramList.GetParameter<SensorRealTimeMonitorDataParameter>();

            this._bbdDevice.LightValueChange -= BBDDevice_LightValueChange;
            this._bbdDevice.LightValueChange += BBDDevice_LightValueChange;

            this.SeriesCollection = new SeriesCollection();

            if (SelectedDataList.Count > 0)
            {
                foreach (var item in SelectedDataList)
                {
                    this.SeriesCollection.Add(item.LineSerie);
                }
            }

            base.OnViewLoaded();
        }

        /// <summary>
        /// 页面退出
        /// </summary>
        /// <param name="sender">UI</param>
        /// <param name="e">参数</param>
        public void UnLoadedEvent(object sender, RoutedEventArgs e)
        {
            this.SeriesCollection = new SeriesCollection();

            this.isLoaded = false;
            this._bbdDevice.LightValueChange -= BBDDevice_LightValueChange;
        }

        /// <summary>
        /// 鼠标移动事件
        /// </summary>
        /// <param name="sender">UI</param>
        /// <param name="e">参数</param>
        public void UIElement_OnMouseMove(object sender, RoutedEventArgs e)
        {
            var chart = (CartesianChart)sender;
            if (chart.Series.Count < 1) return;

            var mouseCoordinate = Mouse.GetPosition(chart);

            // 将其缩放到图标比例
            var p = chart.ConvertToChartValues(mouseCoordinate);

            // 获得Y点
            this.YPointer = p.Y;

            // 获得最近的X点
            var series = chart.Series[0];
            var closetsPoint = series.ClosestPointTo(p.X, AxisOrientation.X);

            if (closetsPoint != null)
            {
                this.XPointer = closetsPoint.X;
            }
        }

        /// <summary>
        /// 选中触发事件
        /// </summary>
        /// <param name="obj">控件</param>
        /// <param name="e">值</param>
        public void CheckMonitorData(object obj, RoutedEventArgs e)
        {
            try
            {
                var control = obj as CheckBox;
                var param = ShowMonitorDatas.Item.Items.FirstOrDefault(s => s.RepresentBrush == control.CommandParameter.ToString());
                var title = param.SelectedTitle;
                var data = MonitorTempDatas.FirstOrDefault(s => s.Title == title);

                if (data != null)
                {
                    _visualDataServicer.SelectDataTitle.Add(data.Title);
                    if (MonitorUnits.ContainsKey(data.Unit))
                    {
                        YAxisMax = MonitorUnits[data.Unit].MaxValue;
                        YAxisMin = MonitorUnits[data.Unit].MinValue;
                        YAxisStep = MonitorUnits[data.Unit].Step;
                    }

                    UnitName = data.Unit;

                    foreach (var item in ShowMonitorDatas.Item.Items)
                    {
                        var eachData = MonitorTempDatas.FirstOrDefault(s => s.Title == item.SelectedTitle);

                        if (eachData != null)
                        {
                            if (eachData.Unit != data.Unit)
                            {
                                item.IsCheckEnable = false;
                            }
                        }
                    }

                    this._semaphoreSlim.Wait();

                    BrushConverter brushConverter = new BrushConverter();
                    data.LineSerie.Stroke = (Brush)brushConverter.ConvertFromString(control.CommandParameter.ToString());

                    if (!this.SeriesCollection.Contains(data.LineSerie))
                    {
                        data.ChartValues.Clear();
                        this.SeriesCollection.Add(data.LineSerie);
                    }

                    if (!this.SelectedDataList.Contains(data))
                    {
                        this.SelectedDataList.Add(data);
                    }
                }
            }
            catch (Exception ex)
            {
                LogService.LogInfoException(ex);
            }
            finally
            {
                this._semaphoreSlim.Release();
            }
        }

        /// <summary>
        /// 取消选中触发事件
        /// </summary>
        /// <param name="obj">控件</param>
        /// <param name="e">值</param>
        public void UnCheckMonitorData(object obj, RoutedEventArgs e)
        {
            try
            {
                var control = obj as CheckBox;
                var param = ShowMonitorDatas.Item.Items.FirstOrDefault(s => s.RepresentBrush == control.CommandParameter.ToString());
                var title = param.SelectedTitle;
                var data = MonitorTempDatas.FirstOrDefault(s => s.Title == title);

                if (data != null)
                {
                    _visualDataServicer.SelectDataTitle.Remove(data.Title);

                    if (this.SeriesCollection.Contains(data.LineSerie))
                    {
                        this.SeriesCollection.Remove(data.LineSerie);
                    }

                    if (this.SelectedDataList.Contains(data))
                    {
                        this.SelectedDataList.Remove(data);
                    }

                    if (SelectedDataList.Count > 0)
                    {
                        if (MonitorUnits.ContainsKey(SelectedDataList[0].Unit))
                        {
                            YAxisMax = MonitorUnits[SelectedDataList[0].Unit].MaxValue;
                            YAxisMin = MonitorUnits[SelectedDataList[0].Unit].MinValue;
                            YAxisStep = MonitorUnits[SelectedDataList[0].Unit].Step;
                        }
                    }
                    else
                    {
                        UnitName = string.Empty;

                        foreach (var item in ShowMonitorDatas.Item.Items)
                        {
                            var eachData = MonitorTempDatas.FirstOrDefault(s => s.Title == item.SelectedTitle);

                            if (eachData != null)
                            {
                                item.IsCheckEnable = true;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                LogService.LogInfoException(ex);
            }
        }

        /// <summary>
        /// Y轴滑动条滑动事件
        /// </summary>
        /// <param name="sender">UI</param>
        /// <param name="e">参数</param>
        public void YAxisSliderValueChanged(object sender, RoutedEventArgs e)
        {
            var control = sender as Slider;

            if (control.Value >= 0 && control.Value <= 10)
            {
                YAxisMin = -100;
                YAxisMax = 0;
            }
            else if (control.Value > 10 && control.Value <= 20)
            {
                YAxisMin = 0;
                YAxisMax = 1;
            }
            else if (control.Value > 20 && control.Value <= 30)
            {
                YAxisMin = 0;
                YAxisMax = 3;
            }
            else if (control.Value > 30 && control.Value <= 40)
            {
                YAxisMin = 0;
                YAxisMax = 20;
            }
            else if (control.Value > 40 && control.Value <= 50)
            {
                YAxisMin = 0;
                YAxisMax = 30;
            }
            else if (control.Value > 50 && control.Value <= 60)
            {
                YAxisMin = 0;
                YAxisMax = 100;
            }
            else
            {
                YAxisMin = 6000;
                YAxisMax = 60000;
            }
        }

        /// <summary>
        /// 实时曲线X轴滑动条滑动事件
        /// </summary>
        /// <param name="sender">UI</param>
        /// <param name="e">参数</param>
        public void XAxisSliderValueChanged(object sender, RoutedEventArgs e)
        {
            SetAxisLimits(DateTime.Now);
        }

        /// <summary>
        /// 数据界面显示最左侧的数据
        /// </summary>
        /// <param name="sender">事件源</param>
        /// <param name="e">事件对象</param>
        public void BtnToLeftLimit(object sender, RoutedEventArgs e)
        {
            try
            {
                //将筛选出的历史数据取固定数量显示
                List<GraphDataItem> graphDataList = new List<GraphDataItem>();

                foreach (var item in _histroyDataList)
                {
                    List<Tuple<DateTime?, double>> graphDataSourceList = item.GraphDataList.Take(SINGLEPAGEDATACOUNT).ToList();

                    GraphDataItem graphDataItem = new GraphDataItem(item.ColorStr, graphDataSourceList);

                    graphDataList.Add(graphDataItem);
                }

                _dataDisplayAnchor = 0;

                _eventAggregator.Publish(new RefreshGraphDataEventArgs(graphDataList));
            }
            catch (Exception ex)
            {
                LogService.LogInfoException(ex);
            }
        }

        /// <summary>
        /// 数据界面向左多显示部分数据
        /// </summary>
        /// <param name="sender">事件源</param>
        /// <param name="e">事件对象</param>
        public void BtnToLeft(object sender, RoutedEventArgs e)
        {
            try
            {
                //将筛选出的历史数据取固定数量显示
                List<GraphDataItem> graphDataList = new List<GraphDataItem>();

                int counter = _dataDisplayAnchor - SINGLESTEPDATACOUNT;

                if (counter < 0)
                {
                    return;
                }

                _dataDisplayAnchor -= SINGLESTEPDATACOUNT;

                foreach (var item in _histroyDataList)
                {
                    List<Tuple<DateTime?, double>> graphDataSourceList = item.GraphDataList.Skip(_dataDisplayAnchor).Take(SINGLEPAGEDATACOUNT).ToList();

                    GraphDataItem graphDataItem = new GraphDataItem(item.ColorStr, graphDataSourceList);

                    graphDataList.Add(graphDataItem);
                }

                _eventAggregator.Publish(new RefreshGraphDataEventArgs(graphDataList));
            }
            catch (Exception ex)
            {
                LogService.LogInfoException(ex);
            }
        }

        /// <summary>
        /// 数据界面向右多显示部分数据
        /// </summary>
        /// <param name="sender">事件源</param>
        /// <param name="e">事件对象</param>
        public void BtnToRight(object sender, RoutedEventArgs e)
        {
            try
            {
                //将筛选出的历史数据取固定数量显示
                List<GraphDataItem> graphDataList = new List<GraphDataItem>();

                int counter = _dataDisplayAnchor + SINGLESTEPDATACOUNT;

                if (_histroyDataList.Count > 0)
                {
                    if (counter > _histroyDataList[0].GraphDataList.Count)
                    {
                        return;
                    }
                }

                _dataDisplayAnchor += SINGLESTEPDATACOUNT;

                foreach (var item in _histroyDataList)
                {
                    List<Tuple<DateTime?, double>> graphDataSourceList = item.GraphDataList.Skip(_dataDisplayAnchor).Take(SINGLEPAGEDATACOUNT).ToList();

                    GraphDataItem graphDataItem = new GraphDataItem(item.ColorStr, graphDataSourceList);

                    graphDataList.Add(graphDataItem);
                }

                _eventAggregator.Publish(new RefreshGraphDataEventArgs(graphDataList));
            }
            catch (Exception ex)
            {
                LogService.LogInfoException(ex);
            }
        }

        /// <summary>
        /// 数据界面显示最右侧的数据
        /// </summary>
        /// <param name="sender">事件源</param>
        /// <param name="e">事件对象</param>
        public void BtnToRightLimit(object sender, RoutedEventArgs e)
        {
            try
            {
                //将筛选出的历史数据取固定数量显示
                List<GraphDataItem> graphDataList = new List<GraphDataItem>();

                foreach (var item in _histroyDataList)
                {
                    int count = item.GraphDataList.Count;

                    int skipCount = SINGLEPAGEDATACOUNT;

                    if (count > SINGLEPAGEDATACOUNT)
                    {
                        skipCount = count - SINGLEPAGEDATACOUNT;
                    }
                    else
                    {
                        skipCount = 0;
                    }

                    List<Tuple<DateTime?, double>> graphDataSourceList = item.GraphDataList.Skip(skipCount).ToList();

                    _dataDisplayAnchor = skipCount;

                    GraphDataItem graphDataItem = new GraphDataItem(item.ColorStr, graphDataSourceList);

                    graphDataList.Add(graphDataItem);
                }

                _eventAggregator.Publish(new RefreshGraphDataEventArgs(graphDataList));
            }
            catch (Exception ex)
            {
                LogService.LogInfoException(ex);
            }
        }

        /// <summary>
        /// 查询曲线图数据
        /// </summary>
        /// <param name="startTime">起始时间</param>
        /// <param name="endTime">结束时间</param>
        /// <param name="showMonitorDatas">查询数据</param>
        /// <returns>曲线图数据</returns>
        private List<GraphDataItem> InquireSensorData(DateTime? startTime, DateTime? endTime, SensorRealTimeMonitorDataParameter showMonitorDatas)
        {
            try
            {
                // 读取数据
                if (startTime == null || endTime == null)
                {
                    LogService.LogShowString("时间段选择异常，请检查后再试!");
                    return null;
                }

                List<GraphDataItem> graphDataList = new List<GraphDataItem>();

                if (startTime > endTime)
                {
                    DateTime? Temp = startTime;
                    startTime = endTime;
                    endTime = Temp;
                }

                foreach (var item in showMonitorDatas.Item.Items)
                {
                    if (!item.SelectedTitle.Equals("None"))
                    {
                        ScatterPlotListDouble<double> plot = new ScatterPlotListDouble<double>();
                        var sqlData = this._visualDataServicer.ReadSelecteData(item.SelectedTitle, startTime, endTime).OrderBy(i => i.Item1).ToList();

                        GraphDataItem graphDataItem = new GraphDataItem(item.RepresentBrush, sqlData);

                        graphDataList.Add(graphDataItem);
                    }
                }

                _dataDisplayAnchor = 0;

                return graphDataList;
            }
            catch (Exception ex)
            {
                LogService.LogInfoException(ex);

                return null;
            }
        }

        #endregion

        #region Private Function

        /// <summary>
        /// 初始化数据集
        /// </summary>
        private void InitializeDataDict()
        {
            this.RatedCurrent = _sdcManager.ParamterManager.Parameter.EquipmentParameter.EquipmentInfoItem.RatedCurrent * 0.01;
            this.DataContainerAdd(new MonitorTempData("CDA总气压1", "mPa", "Data_40", OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block));
            this.DataContainerAdd(new MonitorTempData("CDA总气压2", "mPa", "Data_41", OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block));
            this.DataContainerAdd(new MonitorTempData("清洗气压", "mPa", "Data_74", OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block));
            this.DataContainerAdd(new MonitorTempData("厂务水压", "mPa", "Data_57", OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block));
            this.MonitorUnits.Add("mPa", new MonitorUnitLimit(0, 1));
            this.DataContainerAdd(new MonitorTempData("上料手臂真空", "kPa", "Data_42", OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block));
            this.DataContainerAdd(new MonitorTempData("下料手臂真空", "kPa", "Data_43", OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block));
            this.DataContainerAdd(new MonitorTempData("磨刀板1真空", "kPa", "Data_44", OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block));
            this.DataContainerAdd(new MonitorTempData("磨刀板2真空", "kPa", "Data_71", OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block));
            this.DataContainerAdd(new MonitorTempData("清洗吸盘真空", "kPa", "Data_45", OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block));
            this.DataContainerAdd(new MonitorTempData("加工盘真空", "kPa", "Data_47", OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block));
            this.DataContainerAdd(new MonitorTempData("加工物真空", "kPa", "Data_46", OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block));
            this.MonitorUnits.Add("kPa", new MonitorUnitLimit(-100, 0));
            this.DataContainerAdd(new MonitorTempData("Z1 BLADE温度", "℃", "Data_48", OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block));
            this.DataContainerAdd(new MonitorTempData("Z1 主轴冷却水温度", "℃", "Data_49", OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block));
            this.DataContainerAdd(new MonitorTempData("Z2 BLADE温度", "℃", "Data_50", OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block));
            this.DataContainerAdd(new MonitorTempData("Z2 主轴冷却水温度", "℃", "Data_51", OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block));
            this.MonitorUnits.Add("℃", new MonitorUnitLimit(0, 30));
            this.DataContainerAdd(new MonitorTempData("接触测高电压", "V", "Data_52", OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block));
            this.DataContainerAdd(new MonitorTempData("主轴1NCS电压", "V", "Data_54", OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block));
            this.DataContainerAdd(new MonitorTempData("主轴2NCS电压", "V", "Data_55", OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block));
            this.MonitorUnits.Add("V", new MonitorUnitLimit(0, 20));
            //monitorTempData = new MonitorTempData("切割水电阻率", "MΩ·cm", "Data_73", OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block, this.DataChange);
            //this.DataContainerAdd(monitorTempData);
            this.MonitorUnits.Add("MΩ·cm", new MonitorUnitLimit(0, 20));
            this.DataContainerAdd(new MonitorTempData("Z1 BLADE流量", "l/min", "Data_60", OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block));
            this.DataContainerAdd(new MonitorTempData("Z1 SHOWER流量", "l/min", "Data_61", OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block));
            this.DataContainerAdd(new MonitorTempData("Z1 SPARY流量", "l/min", "Data_62", OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block));
            this.DataContainerAdd(new MonitorTempData("Z2 BLADE流量", "l/min", "Data_64", OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block));
            this.DataContainerAdd(new MonitorTempData("Z2 SHOWER流量", "l/min", "Data_65", OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block));
            this.DataContainerAdd(new MonitorTempData("Z2 SPARY流量", "l/min", "Data_66", OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block));
            this.DataContainerAdd(new MonitorTempData("清洗水流量", "l/min", "Data_68", OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block));
            this.DataContainerAdd(new MonitorTempData("Z1 主轴冷却水流量", "l/min", "Data_69", OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block));
            this.DataContainerAdd(new MonitorTempData("Z2 主轴冷却水流量", "l/min", "Data_70", OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block));
            this.MonitorUnits.Add("l/min", new MonitorUnitLimit(0, 3));
            this.DataContainerAdd(new MonitorTempData("Z1主轴电流", "A", "ActTrq", OrmonDataManager.SDC_AXIS_STATUS.SDC_AXIS_STATUS_Struct_Block.ListOfAxisStatusStruct[5], this.RatedCurrent));
            this.DataContainerAdd(new MonitorTempData("Z2主轴电流", "A", "ActTrq", OrmonDataManager.SDC_AXIS_STATUS.SDC_AXIS_STATUS_Struct_Block.ListOfAxisStatusStruct[6], this.RatedCurrent));
            this.MonitorUnits.Add("A", new MonitorUnitLimit(0, 20));
            this.DataContainerAdd(new MonitorTempData("Z1主轴转速", "r/min", "ActPos", OrmonDataManager.SDC_AXIS_STATUS.SDC_AXIS_STATUS_Struct_Block.ListOfAxisStatusStruct[5]));
            this.DataContainerAdd(new MonitorTempData("Z2主轴转速", "r/min", "ActPos", OrmonDataManager.SDC_AXIS_STATUS.SDC_AXIS_STATUS_Struct_Block.ListOfAxisStatusStruct[6]));
            this.MonitorUnits.Add("r/min", new MonitorUnitLimit(6000, 60000));

            var z1BBDData = new BBDMonitorTempData("Z1 BBD光亮值", "N/A");
            this.DataContainerAdd(z1BBDData);
            this.BBDChanged += (a, b) => { if (a) { z1BBDData.ReciveData(b); } };
            var z2BBDData = new BBDMonitorTempData("Z2 BBD光亮值", "N/A");
            this.DataContainerAdd(z2BBDData);
            this.BBDChanged += (a, b) => { if (!a) { z2BBDData.ReciveData(b); } };
            this.MonitorUnits.Add("N/A", new MonitorUnitLimit(0, 100));
        }

        /// <summary>
        /// BBD光量变化
        /// </summary>
        /// <param name="arg1">是否是Z1</param>
        /// <param name="arg2">值</param>
        private void BBDDevice_LightValueChange(bool arg1, int arg2)
        {
            this.BBDChanged?.Invoke(arg1, arg2);
        }

        /// <summary>
        /// 将监视数据增加到集合
        /// </summary>
        /// <param name="item">增加的数据</param>
        private void DataContainerAdd(IMonitorTempData item)
        {
            this.MonitorTempDatas.Add(item);
        }

        /// <summary>
        /// 当前日期时间格式
        /// </summary>
        /// <param name="value">值</param>
        /// <returns>日期字符串</returns>
        private string GetCurrentDate(double value)
        {
            try
            {
                if (value > AxisMax)
                {
                    value -= AxisMax / 2;
                    return new DateTime((long)value).ToString("G");
                }
                else if (value < axisMin)
                {
                    value += AxisMax / 2;
                    return new DateTime((long)value).ToString("G");
                }
                return new DateTime((long)value).ToString("G");

            }
            catch (Exception ex)
            {
                LogService.LogErrorAlarm(ex.Message + ex.StackTrace);
                return DateTime.Now.ToString("G");
            }
        }

        /// <summary>
        /// 扫描数据
        /// </summary>
        private void ScanSensorData()
        {
            int count = 0;

            while (!this._readDataTokenSource.Token.IsCancellationRequested)
            {
                try
                {
                    this._semaphoreSlim.Wait();
                    if (this.isLoaded && count >= 50)
                    {
                        count = 0;

                        //刷新数据段
                        UpdateUI();
                        SetAxisLimits(DateTime.Now);
                    }
                }
                catch (Exception ex)
                {
                    LogService.LogInfoException(ex);
                }
                finally
                {
                    this._semaphoreSlim.Release();
                    Thread.Sleep(100);
                    count++;
                }
            }
        }

        /// <summary>
        /// 绘点
        /// </summary>
        private void UpdateUI()
        {
            try
            {
                var Count = _visualDataServicer.DataCollects.Count;

                if (Count > 0)
                {
                    MonitorData.Clear();
                    for (int i = 0; i < Count; i++)
                    {
                        Tuple<string, DateTime, double> Data;
                        if (_visualDataServicer.DataCollects.TryDequeue(out Data))
                        {
                            if (!MonitorData.Keys.Contains(Data.Item1))
                            {
                                MonitorData.Add(Data.Item1, new List<GraphMeasureModel>());
                            }

                            MonitorData[Data.Item1].Add(new GraphMeasureModel() { DateTime = Data.Item2, Value = Data.Item3 });
                        }
                    }
                    if (MonitorData != null && MonitorData.Count != 0)
                    {
                        foreach (var item in MonitorData.Keys)
                        {
                            var data = MonitorTempDatas.FirstOrDefault(s => s.Title == item);
                            data.ScanAddress(MonitorData[item]);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                LogService.LogInfoException(ex);
            }
        }

        /// <summary>
        /// 设定X显示间距
        /// </summary>
        /// <param name="dateTime">时间</param>
        private void SetAxisLimits(DateTime dateTime)
        {
            if (XAxisSliderValue >= 0 && XAxisSliderValue <= 10)
            {
                this.AxisMin = dateTime.Ticks - TimeSpan.FromSeconds(30).Ticks;
            }
            else if (XAxisSliderValue > 10 && XAxisSliderValue <= 20)
            {
                this.AxisMin = dateTime.Ticks - TimeSpan.FromMinutes(10).Ticks;
            }
            else if (XAxisSliderValue > 20 && XAxisSliderValue <= 30)
            {
                this.AxisMin = dateTime.Ticks - TimeSpan.FromHours(10).Ticks;
            }
            else
            {
                this.AxisMin = dateTime.Ticks - TimeSpan.FromDays(1).Ticks;
            }

            this.AxisMax = dateTime.Ticks + TimeSpan.FromSeconds(1).Ticks;
        }

        #endregion

        #region Destruct Function

        /// <summary>
        /// 析构函数
        /// </summary>
        ~GraphViewModel()
        {
            this._readDataTokenSource.Cancel();
        }

        #endregion
    }

    /// <summary>
    /// 曲线数据结构
    /// </summary>
    public class GraphMeasureModel
    {
        /// <summary>
        /// 时间
        /// </summary>
        public DateTime DateTime { get; set; }

        /// <summary>
        /// 值
        /// </summary>
        public double Value { get; set; }

        public GraphMeasureModel()
        {

        }

        public GraphMeasureModel(DateTime dateTime, double value)
        {
            this.DateTime = dateTime;
            this.Value = value;
        }
    }

    /// <summary>
    /// 监控数据接口
    /// </summary>
    public interface IMonitorTempData
    {
        /// <summary>
        /// 标题
        /// </summary>
        string Title { get; set; }

        /// <summary>
        /// 单位
        /// </summary>
        string Unit { get; set; }

        /// <summary>
        /// 是否选择
        /// </summary>
        bool Selected { get; set; }

        /// <summary>
        /// 监控数据对应的曲线
        /// </summary>
        LineSeries LineSerie { get; }

        /// <summary>
        /// 曲线数据
        /// </summary>
        ChartValues<GraphMeasureModel> ChartValues { get; }

        /// <summary>
        /// 扫描地址，更新数据
        /// </summary>
        /// <param name="measure">监控数据集合</param>
        void ScanAddress(List<GraphMeasureModel> measure);
    }

    /// <summary>
    /// 监控临时数据
    /// </summary>
    public class MonitorTempData : PropertyChangedBase, IMonitorTempData
    {
        private bool selected = false;
        private event Action<IMonitorTempData, bool> SelectedChanged;
        private BaseOrmonData baseOrmonData;
        private double zoomRatio = 1;
        private double tempV;

        /// <summary>
        /// 标题名称
        /// </summary>
        public string Title { get; set; } = string.Empty;

        /// <summary>
        /// Y轴显示单位
        /// </summary>
        public string Unit { get; set; } = string.Empty;

        /// <summary>
        /// 值地址
        /// </summary>
        public string Address { get; set; } = string.Empty;

        /// <summary>
        /// 曲线数据
        /// </summary>
        public ChartValues<GraphMeasureModel> ChartValues { get; private set; } = new ChartValues<GraphMeasureModel>();

        /// <summary>
        /// 监控数据对应的曲线
        /// </summary>
        public LineSeries LineSerie { get; private set; }

        /// <summary>
        /// 是否被选中显示
        /// </summary>
        public bool Selected
        {
            get
            {
                return this.selected;
            }
            set
            {
                this.selected = value;
                OnPropertyChanged(nameof(Selected));
            }
        }

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="title">标题</param>
        /// <param name="unit">单位</param>
        /// <param name="address">地址</param>
        /// <param name="baseOrmonData">PLC数据</param>
        /// <param name="changeAct">是否被选中触发事件</param>
        /// <param name="zoomRatio">主轴电流</param>
        public MonitorTempData(string title, string unit, string address, BaseOrmonData baseOrmonData, double zoomRatio = 1)
        {
            this.baseOrmonData = baseOrmonData;
            this.zoomRatio = zoomRatio;
            this.Title = title;
            this.Unit = unit;
            this.Address = address;
            this.LineSerie = new LineSeries()
            {
                Title = this.Title,
                Values = ChartValues,
                StrokeThickness = 2,
                Fill = Brushes.Transparent,
                PointGeometry = null,
            };
        }

        /// <summary>
        /// 扫描地址，更新数据
        /// </summary>
        /// <param name="measure">监控数据集合</param>
        public void ScanAddress(List<GraphMeasureModel> measure)
        {
            try
            {
                if (string.IsNullOrEmpty(this.Address))
                {
                    return;
                }
                else
                {
                    UpdateUI(measure);
                }
            }
            catch (SqlException ex)
            {
                LogService.LogInfoException(ex);
            }
        }

        /// <summary>
        /// 更新曲线数据
        /// </summary>
        /// <param name="data">监控数据集合</param>
        private void UpdateUI(List<GraphMeasureModel> data)
        {
            try
            {
                for (int j = 0; j < data.Count; j++)
                {
                    if (ChartValues.Count == 0)
                    {
                        ChartValues.Add(new GraphMeasureModel()
                        {
                            DateTime = data[j].DateTime,
                            Value = data[j].Value * this.zoomRatio,
                        });
                    }
                    else
                    {
                        if (ChartValues[ChartValues.Count - 1].DateTime.Minute + 4 != data[j].DateTime.Minute)
                        {
                            ChartValues.Add(new GraphMeasureModel()
                            {
                                DateTime = data[j].DateTime,
                                Value = data[j].Value * this.zoomRatio,
                            });
                        }
                    }
                }

                if (!bool.Parse(System.Configuration.ConfigurationManager.AppSettings["Demo"]))
                {
                    if (ChartValues[ChartValues.Count - 1].DateTime.Minute + 4 == DateTime.Now.Minute)
                    {
                        if (double.TryParse(baseOrmonData.ReadPropertyByName(this.Address).ToString(), out this.tempV))
                        {
                            ChartValues.Add(new GraphMeasureModel()
                            {
                                DateTime = DateTime.Now,
                                Value = this.tempV,
                            });
                        }
                    }
                }

                if (ChartValues.Count > 864)
                {
                    for (int i = ChartValues.Count; i > 864; i--)
                    {
                        ChartValues.RemoveAt(0);
                    }
                }
            }
            catch (SqlException ex)
            {
                LogService.LogInfoException(ex);
            }
        }
    }

    /// <summary>
    /// BBD监控临时数据
    /// </summary>
    public class BBDMonitorTempData : PropertyChangedBase, IMonitorTempData
    {
        private double tempV;
        private bool selected = false;
        private event Action<IMonitorTempData, bool> SelectedChanged;

        /// <summary>
        /// 标题名称
        /// </summary>
        public string Title { get; set; } = string.Empty;

        /// <summary>
        /// Y轴显示单位
        /// </summary>
        public string Unit { get; set; } = string.Empty;

        /// <summary>
        /// 监控数据对应的曲线
        /// </summary>
        public LineSeries LineSerie { get; private set; }

        /// <summary>
        /// 曲线数据
        /// </summary>
        public ChartValues<GraphMeasureModel> ChartValues { get; private set; } = new ChartValues<GraphMeasureModel>();

        /// <summary>
        /// 是否被选中显示
        /// </summary>
        public bool Selected
        {
            get { return this.selected; }
            set
            {
                this.selected = value;
                this.SelectedChanged?.Invoke(this, value);
                OnPropertyChanged(nameof(Selected));
            }
        }

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="title">标题</param>
        /// <param name="unit">单位</param>
        /// <param name="changeAct">是否被选中事件更改</param>
        public BBDMonitorTempData(string title, string unit)
        {
            this.Title = title;
            this.Unit = unit;
            this.LineSerie = new LineSeries()
            {
                Title = this.Title,
                Values = ChartValues,
                StrokeThickness = 2,
                Fill = Brushes.Transparent,
                PointGeometry = null,
            };
        }

        /// <summary>
        /// 处理BBD数据
        /// </summary>
        /// <param name="value">值</param>
        public void ReciveData(int value)
        {
            tempV = value / 100.0;
        }

        /// <summary>
        /// 扫描地址，更新数据
        /// </summary>
        /// <param name="measure">监控数据集合</param>
        public void ScanAddress(List<GraphMeasureModel> measure)
        {
            try
            {
                UpdateUI(measure);
            }
            catch (SqlException ex)
            {
                LogService.LogInfoException(ex);
            }
        }

        /// <summary>
        /// 更新曲线数据
        /// </summary>
        /// <param name="data">监控数据集合</param>
        private void UpdateUI(List<GraphMeasureModel> data)
        {
            try
            {
                for (int j = 0; j < data.Count; j++)
                {
                    if (ChartValues.Count == 0)
                    {
                        ChartValues.Add(new GraphMeasureModel()
                        {
                            DateTime = data[j].DateTime,
                            Value = data[j].Value,
                        });
                    }
                    else
                    {
                        if (ChartValues[ChartValues.Count - 1].DateTime.Minute + 1 != data[j].DateTime.Minute)
                        {
                            ChartValues.Add(new GraphMeasureModel()
                            {
                                DateTime = data[j].DateTime,
                                Value = data[j].Value,
                            });
                        }
                    }
                }

                if (!bool.Parse(System.Configuration.ConfigurationManager.AppSettings["Demo"]))
                {
                    if (ChartValues[ChartValues.Count - 1].DateTime.Minute + 1 == DateTime.Now.Minute)
                    {
                        ChartValues.Add(new GraphMeasureModel()
                        {
                            DateTime = DateTime.Now,
                            Value = this.tempV,
                        });
                    }
                }

                if (ChartValues.Count > 864)
                {
                    for (int i = ChartValues.Count; i > 864; i--)
                    {
                        ChartValues.RemoveAt(0);
                    }
                }
            }
            catch (Exception ex)
            {
                LogService.LogInfoException(ex);
            }
        }
    }

    /// <summary>
    /// 不同单位的Y轴数值限制
    /// </summary>
    public class MonitorUnitLimit
    {
        /// <summary>
        /// 间隔格数
        /// </summary>
        private const double UNIT_INTERVAL = 20;

        /// <summary>
        /// 最大值
        /// </summary>
        public double MaxValue { get; set; }

        /// <summary>
        /// 最小值
        /// </summary>
        public double MinValue { get; set; }

        /// <summary>
        /// 步长
        /// </summary>
        public double Step { get; set; }

        public MonitorUnitLimit(double minValue, double maxValue)
        {
            MaxValue = maxValue;
            MinValue = minValue;
            Step = Math.Abs(MaxValue - minValue) / UNIT_INTERVAL;
        }
    }
}
