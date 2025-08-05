using Microsoft.Win32;
using MXSDC2023.Common;
using MXSDC2023.Models.Parameter.System;
using MXSDC2023.UIComponent.HomePage.ViewModel;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace MXSDC2023.UIComponent.HomePage.Graph
{
    /// <summary>
    /// ExportToUSBView.xaml 的交互逻辑
    /// </summary>
    public partial class ExportToUSBView : Window, INotifyPropertyChanged
    {
        #region Fields

        private bool _exportText = true;
        private bool _exportPicture = false;
        private DateTime? _startDateTime;
        private DateTime? _endDateTime;
        private Dictionary<IMonitorTempData, List<Tuple<DateTime?, double>>> _dataDic;
        private SensorRealTimeMonitorDataParameter _showMonitorDatas;
        private ObservableCollection<IMonitorTempData> _monitorTempDatas;

        private bool _isManualClosed = false;

        #endregion

        #region Porpertys

        #region 属性更改通知

        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        #endregion

        /// <summary>
        /// 是否导出为文本格式
        /// </summary>
        public bool ExportText
        {
            get => _exportText;
            set
            {
                _exportText = value;
                OnPropertyChanged(nameof(ExportText));
            }
        }

        /// <summary>
        /// 是否选中导出为图片格式
        /// </summary>
        public bool ExportPicture
        {
            get => _exportPicture;
            set
            {
                _exportPicture = value;
                OnPropertyChanged(nameof(ExportPicture));
            }
        }

        #endregion

        #region Initialize Function

        public ExportToUSBView()
        {
            InitializeComponent();
        }

        public ExportToUSBView(DateTime? startTime, DateTime? endTime, SensorRealTimeMonitorDataParameter showMonitorDatas, ObservableCollection<IMonitorTempData> monitorTempDatas)
        {
            InitializeComponent();
            _startDateTime = startTime;
            _endDateTime = endTime;
            _showMonitorDatas = showMonitorDatas;
            _monitorTempDatas = monitorTempDatas;

            this.Closing -= ExportToUSBView_Closing;
            this.Closing += ExportToUSBView_Closing;
        }

        #endregion

        #region Public Function

        #endregion

        #region Private Function

        protected override void OnClosed(EventArgs e)
        {
            this.Closing -= ExportToUSBView_Closing;

            base.OnClosed(e);
        }

        private void ExportToUSBView_Closing(object sender, CancelEventArgs e)
        {
            if (!_isManualClosed)
            {
                e.Cancel = true;
            }
        }

        /// <summary>
        /// 关闭按钮事件
        /// </summary>
        /// <param name="sender">UI</param>
        /// <param name="e">参数</param>
        private void CloseAction(object sender, RoutedEventArgs e)
        {
            _isManualClosed = true;

            this.Close();
        }

        /// <summary>
        /// 保存导出按钮事件
        /// </summary>
        /// <param name="sender">UI</param>
        /// <param name="e">参数</param>
        private async void ExportAction(object sender, RoutedEventArgs e)
        {
            try
            {
                if (!CheckDateTime())
                    return;

                SaveFileDialog saveFileDialog = new SaveFileDialog();
                saveFileDialog.FileName = "Document";
                saveFileDialog.DefaultExt = ".csv";
                saveFileDialog.Filter = "CSV documents (.csv)|*.csv";

                if (saveFileDialog.ShowDialog() == true)
                {
                    await Task.Run(() =>
                    {
                        try
                        {
                            Application.Current.Dispatcher.Invoke(() =>
                            {
                                closeButton.IsEnabled = false;
                                exportButton.IsEnabled = false;
                            });

                            var selectData = new ObservableCollection<IMonitorTempData>();

                            StringBuilder strBuilder = new StringBuilder();

                            //添加Header
                            strBuilder.Append("日期,");

                            //获取数据项对应的单位
                            foreach (var item in _showMonitorDatas.Item.Items)
                            {
                                if (item.SelectedTitle != "None")
                                {
                                    var data = _monitorTempDatas.FirstOrDefault(s => s.Title == item.SelectedTitle);

                                    strBuilder.Append($"{data.Title}({data.Unit}),");
                                }
                            }

                            strBuilder.Append("\n");

                            List<List<Tuple<DateTime?, double>>> dataCollection = new List<List<Tuple<DateTime?, double>>>();

                            foreach (var item in _showMonitorDatas.Item.Items)
                            {
                                if (item.SelectedTitle != "None")
                                {
                                    var data = _monitorTempDatas.FirstOrDefault(s => s.Title == item.SelectedTitle);

                                    if (data != null)
                                    {
                                        var list = VisualDataServicer.Instance.ConvertSelectDataList(data.Title, _startDateTime, _endDateTime);

                                        dataCollection.Add(list);
                                    }
                                }
                            }

                            if (dataCollection.Count > 0)
                            {
                                for (int i = 0; i < dataCollection[0].Count; i++)
                                {
                                    strBuilder.Append(dataCollection[0][i].Item1.Value.ToString("yyyy/MM/dd HH:mm:ss"));

                                    for (int j = 0; j < dataCollection.Count; j++)
                                    {
                                        strBuilder.Append("," + dataCollection[j][i].Item2.ToString());
                                    }

                                    strBuilder.Append(",\n");
                                }
                            }

                            FileHelper.WriteDataCSV(saveFileDialog.FileName, new List<string>() { strBuilder.ToString() });

                            LogService.LogShowString("数据导出完成！");
                        }
                        catch(Exception ex)
                        {
                            LogService.LogInfoException(ex);
                        }
                        finally
                        {
                            Application.Current.Dispatcher.Invoke(() =>
                            {
                                closeButton.IsEnabled = true;
                                exportButton.IsEnabled = true;
                            });
                        }
                    });

                    _isManualClosed = true;

                    this.Close();
                }
            }
            catch (Exception ex)
            {
                LogService.LogInfoOperation(ex.Message);
            }
        }

        /// <summary>
        /// 检查时间是否正确
        /// </summary>
        /// <returns>是否正确</returns>
        private bool CheckDateTime()
        {
            if (_startDateTime == null || _endDateTime == null)
            {
                MaxwellControl.Controls.MessageBox.Show("时间段选择异常，请检查后再试!");
                return false;
            }
            if (_startDateTime > _endDateTime)
            {
                DateTime? Temp = _startDateTime;
                _startDateTime = _endDateTime;
                _endDateTime = Temp;
            }
            if (_startDateTime > DateTime.Now && _endDateTime < DateTime.Now)
            {
                _startDateTime = _endDateTime;
                _endDateTime = DateTime.Now;
            }
            if (_startDateTime > DateTime.Now && _endDateTime > DateTime.Now)
            {
                _startDateTime = DateTime.Now;
                _endDateTime = DateTime.Now;
            }
            if (_startDateTime < DateTime.Now && _endDateTime > DateTime.Now)
            {
                _endDateTime = DateTime.Now;
            }
            return true;
        }

        /// <summary>
        /// 获取保存数据
        /// </summary>
        /// <returns>数据字符串</returns>
        private List<string> GetWriteData()
        {
            List<string> res = new List<string>();
            try
            {
                List<string> temp = new List<string>();
                string data = string.Empty;

                StringBuilder stringBuilder = new StringBuilder();

                stringBuilder.Append("日期,");

                foreach (var key in _dataDic.Keys)
                {
                    stringBuilder.Append($"{key.Title}({key.Unit}),");
                }

                stringBuilder.Append("\n");

                var timeList = _dataDic[_dataDic.Keys.FirstOrDefault()].Select(s => s.Item1);

                foreach (var time in timeList)
                {
                    stringBuilder.Append(time?.ToString("yyyy/MM/dd HH:mm:ss"));

                    foreach (var value in _dataDic.Values)
                    {
                        var tuple = value.FirstOrDefault(s => s.Item1 == time);

                        if (tuple == null)
                        {
                            stringBuilder.Append(",None");
                        }
                        else
                        {
                            stringBuilder.Append("," + tuple.Item2.ToString());
                        }
                    }

                    stringBuilder.Append(",\n");
                }

                res.Add(stringBuilder.ToString());

                return res;
            }
            catch (Exception ex)
            {
                LogService.LogInfoException(ex);
                return null;
            }
        }

        #endregion

        #region Destruct Function

        #endregion

    }
}
