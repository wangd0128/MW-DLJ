using LiveCharts;
using LiveCharts.Configurations;
using MXSDC2023.Common;
using MXSDC2023.Models.Parameter.System;
using MXSDC2023.UIComponent.HomePage.Events;
using MXSDC2023.UIComponent.HomePage.Graph;
using MXSDC2023.UIComponent.HomePage.ViewModel;
using ScottPlot.Plottable;
using Stylet;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Controls;

namespace MXSDC2023.UIComponent.HomePage.View
{
    /// <summary>
    /// GraphView.xaml 的交互逻辑
    /// </summary>
    public partial class GraphView : UserControl, IHandle<ShowHistoryChartEventArgs>, IHandle<RefreshGraphDataEventArgs>
    {
        private IEventAggregator _eventAggregator;
        private VisualDataServicer _visualDataServicer;
        private bool _isLoadData = false;
        private ScatterPlotListDouble<double> _realTimeSignalPlot;

        public GraphView()
        {
            InitializeComponent();

            // 建立数据映射
            var mapper = Mappers.Xy<GraphMeasureModel>()
                .X(model => model.DateTime.Ticks)
                .Y(model => model.Value);
            Charting.For<GraphMeasureModel>(mapper);

            _eventAggregator = IoC.Get<IEventAggregator>();
            _eventAggregator.Unsubscribe(this);
            _eventAggregator.Subscribe(this);

            _visualDataServicer = VisualDataServicer.Instance;

            historyScottPlot.RightClicked -= historyScottPlot.DefaultRightClickEvent;
        }

        public void Handle(ShowHistoryChartEventArgs message)
        {
            //InquireSensorData(message.StartTime, message.EndTime, message.ShowMonitorDatas);
        }

        public void Handle(RefreshGraphDataEventArgs message)
        {
            RefreshDataView(message.GraphDataList);
        }

        private void RefreshDataView(List<GraphDataItem> graphDataList)
        {
            historyScottPlot.Plot.Clear();

            foreach (var item in graphDataList)
            {
                ScatterPlotListDouble<double> plot = new ScatterPlotListDouble<double>();

                foreach (var data in item.GraphDataList)
                {
                    if (data.Item1 != null)
                    {
                        plot.Add(((DateTime)data.Item1).ToOADate(), data.Item2);
                    }
                }

                plot.Color = ColorTranslator.FromHtml(item.ColorStr);

                historyScottPlot.Plot.Add(plot);
            }

            historyScottPlot.Plot.XAxis.DateTimeFormat(true);
            historyScottPlot.Plot.AxisAuto();
            historyScottPlot.Refresh();
        }

        /// <summary>
        /// 查询传感器数据
        /// </summary>
        private void InquireSensorData(DateTime? startTime, DateTime? endTime, SensorRealTimeMonitorDataParameter showMonitorDatas)
        {
            try
            {
                // 读取数据
                if (startTime == null || endTime == null)
                {
                    MaxwellControl.Controls.MessageBox.Show("时间段选择异常，请检查后再试!");
                    return;
                }
                if (startTime > endTime)
                {
                    DateTime? Temp = startTime;
                    startTime = endTime;
                    endTime = Temp;
                }
                if (_isLoadData)
                {
                    MaxwellControl.Controls.MessageBox.Show("数据正在加载中...请勿重复查询!");
                    return;
                }

                _isLoadData = true;

                historyScottPlot.Plot.Clear();

                foreach (var item in showMonitorDatas.Item.Items)
                {
                    if (!item.SelectedTitle.Equals("None"))
                    {
                        ScatterPlotListDouble<double> plot = new ScatterPlotListDouble<double>();
                        var sqlData = this._visualDataServicer.ReadSelecteData(item.SelectedTitle, startTime, endTime).OrderBy(i => i.Item1).ToList();
                        foreach (var data in sqlData)
                        {
                            if (data.Item1 != null)
                            {
                                plot.Add(((DateTime)data.Item1).ToOADate(), data.Item2);
                            }
                        }
                        plot.Color = ColorTranslator.FromHtml(item.RepresentBrush);
                        historyScottPlot.Plot.Add(plot);

                    }
                }

                historyScottPlot.Plot.XAxis.DateTimeFormat(true);
                historyScottPlot.Plot.AxisAuto();
                historyScottPlot.Refresh();

                _isLoadData = false;
            }
            catch (Exception ex)
            {
                LogService.LogInfoException(ex);
            }
        }
    }

    public class ShowHistoryChartEventArgs : HandleEventArgs
    {
        /// <summary>
        /// 开始时间
        /// </summary>
        public DateTime? StartTime { get; set; }

        /// <summary>
        /// 结束时间
        /// </summary>
        public DateTime? EndTime { get; set; }

        public SensorRealTimeMonitorDataParameter ShowMonitorDatas { get; set; }

        public ShowHistoryChartEventArgs(DateTime? startTime, DateTime? endTime, SensorRealTimeMonitorDataParameter showMonitorDatas)
        {
            StartTime = startTime;
            EndTime = endTime;
            ShowMonitorDatas = showMonitorDatas;
        }
    }

    public class ScatterPlotListDouble<T> : ScatterPlotList<T>
    {
        public new List<T> GetXs()
        {
            return Xs;
        }

        public new List<T> GetYs()
        {
            return Ys;
        }
    }
}
