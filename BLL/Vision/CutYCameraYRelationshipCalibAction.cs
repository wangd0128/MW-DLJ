using MwFramework.AlarmManager.Extends;
using MwFramework.ManagerService;
using MXSDC2023.BLL.DeviceOperator;
using MXSDC2023.Common;
using MXSDC2023.Models.ProcessData;
using SDCAccuracyVerification;
using Stylet;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace MXSDC2023.BLL.Vision
{
    /// <summary>
    /// 切割刀轮Y轴与相机Y轴关系标定
    /// </summary>
    public class CutYCameraYRelationshipCalibAction : DelegateBase
    {
        #region Fields

        private SDCManager _sdcManager = null;
        private AccuracyVerification _accuracyVerification;
        private CutYCameraYRelationshipCalibItem _inputData;
        private IEventAggregator _eventAggregator = null;
        private ProcessTempData _processTempData;

        #endregion

        #region Porpertys


        #endregion

        #region Initialize Function

        /// <summary>
        /// 构造函数
        /// </summary>
        public CutYCameraYRelationshipCalibAction()
        {
            _sdcManager = SDCManager.Instance;
            _eventAggregator = IoC.Get<IEventAggregator>();
            _accuracyVerification = new AccuracyVerification();
            _processTempData = IoC.Get<ProcessTempData>();
        }

        #endregion

        #region Public Function

        /// <summary>
        /// 开始前检查
        /// </summary>
        /// <param name="state">输入参数</param>
        /// <returns>是否通过检查</returns>
        public override bool Check(object state)
        {
            _inputData = state as CutYCameraYRelationshipCalibItem;
            return true;
        }

        /// <summary>
        /// 开始
        /// </summary>
        /// <param name="state">输入参数</param>
        public override void Do(object state)
        {
            try
            {
                // 保存点集
                if(!FileHelper.WriteXML(_inputData, "D:\\AccuracyVerification\\BladeCameraCalibResult.xml"))
                {
                    LogService.LogShowString("存储数据失败！");
                }

                // Y1 101 Y2 10
                ModifyInterferometerData(_inputData);
            }
            catch(Exception ex)
            {
                LogService.LogInfoException(ex);
            }
        }

        #endregion

        #region Private Function

        /// <summary>
        /// 修改干涉仪文件数据
        /// </summary>
        /// <param name="data">数据</param>
        private void ModifyInterferometerData(CutYCameraYRelationshipCalibItem data)
        {
            try
            {
                List<string> axisPositions = new List<string>();
                // 读取干涉仪参数
                string path = "";
                if (data.SelectedAxis == AxisName.Axis_Y_1)
                {
                    path = AppDomain.CurrentDomain.BaseDirectory + @"Configuration\Card\Calib\Omron\Axis101Correction.txt";
                }
                else
                {
                    path = AppDomain.CurrentDomain.BaseDirectory + @"Configuration\Card\Calib\Omron\Axis10Correction.txt";
                }

                string[] linesText;
                using (StreamReader sr = new StreamReader(path, Encoding.Default))
                {
                    string allText = sr.ReadToEnd();
                    linesText = allText.Split('\n');
                    if (linesText == null || linesText.Length == 0)
                    {
                        LogService.LogShowString("激光干涉仪数据补偿文件数据异常");
                        return;
                    }

                    int startIndex = 0;
                    for (int i = 0; i < linesText.Length; i++)
                    {
                        string txt = linesText[i];
                        if (txt.Trim() == "[AXIS_POSITOIN]")
                        {
                            startIndex = i + 1;
                        }
                    }
                    // 遍历[AXIS_POSITOIN]数据
                    for (int i = startIndex; i < linesText.Length; i++)
                    {
                        string txt = linesText[i].Trim();
                        if (txt == "")
                        {
                            continue;
                        }
                        string[] txtArray = txt.Split('=');
                        if (txtArray.Length > 1 && txtArray[0].Contains("X["))
                        {
                            string[] txtArray1 = txtArray[1].Split('#');
                            if (txtArray1.Length > 1)
                            {
                                if (double.TryParse(txtArray1[0], out double position) && double.TryParse(txtArray1[1], out double value))
                                {
                                    var offsetList = data.DataList.Select(s => new { s.Index, Data = Math.Abs(s.SensorPos - position) }).ToList();
                                    var minOffset = offsetList.Min(t => t.Data);
                                    var minData = offsetList.FirstOrDefault(s => s.Data == minOffset);
                                    var temp = data.DataList.FirstOrDefault(s => s.Index == minData.Index);
                                    if (minData != null && minOffset < data.AxisDistanceThreshold)
                                    {
                                        if (Math.Abs(temp.Diff) >= data.ValueThreshold && Math.Abs(temp.Diff) <= data.ValueThresholdMax)
                                        {
                                            value += temp.Diff;
                                        }
                                        else if(Math.Abs(temp.Diff) > data.ValueThresholdMax)
                                        {
                                            LogService.LogShowString($"偏差{temp.Diff}超出阈值上限[{data.ValueThreshold}, {data.ValueThresholdMax}]");
                                            return;
                                        }
                                    }
                                    axisPositions.Add(string.Format("{0}#{1}", txtArray1[0], value.ToString("0.000000")));
                                }
                            }
                            else
                            {
                                LogService.LogShowString("激光干涉仪数据补偿文件数据异常");
                                return;
                            }
                        }
                        else
                        {
                            LogService.LogShowString("激光干涉仪数据补偿文件数据异常");
                            return;
                        }
                    }
                }

                //保存数据
                string newAllText = "";
                for (int i = 0; i < linesText.Length; i++)
                {
                    string txt = linesText[i];
                    newAllText += txt + "\n";
                    if (txt.Trim() == "[AXIS_POSITOIN]")
                    {
                        break;
                    }
                }
                for (int i = 0; i < axisPositions.Count; i++)
                {
                    newAllText += string.Format("X[{0}]={1}\r\n", i, axisPositions[i]);
                }

                string newPath = "";
                if (data.SelectedAxis == AxisName.Axis_Y_1)
                {
                    newPath = AppDomain.CurrentDomain.BaseDirectory + @"Configuration\Card\Calib\Omron\Axis101CorrectionNew.txt";
                }
                else
                {
                    newPath = AppDomain.CurrentDomain.BaseDirectory + @"Configuration\Card\Calib\Omron\Axis10CorrectionNew.txt";
                }

                FileHelper.WriteTXT(newAllText, newPath);
                LogService.LogShowString("标定完成, 激光干涉仪数据补偿文件写入成功!");
            }
            catch (Exception ex)
            {
                LogService.LogInfoException(ex);
            }
        }

        #endregion

        #region Destruct Function

        #endregion

    }

    /// <summary>
    /// 切割刀轮Y轴与相机Y轴关系标定参数
    /// </summary>
    public class CutYCameraYRelationshipCalibItem : PropertyChangedBase, IParameterItem
    {
        private AxisName _selectedAxis = AxisName.Axis_Y_1;
        /// <summary>
        /// 选择的轴
        /// </summary>
        public AxisName SelectedAxis
        {
            get => _selectedAxis;
            set
            {
                _selectedAxis = value;
                OnPropertyChanged(nameof(SelectedAxis));
            }
        }

        private double _firstBladePos = 0;
        /// <summary>
        /// 首刀位置
        /// </summary>
        public double FirstBladePos
        {
            get => _firstBladePos;
            set
            {
                _firstBladePos = value;
                OnPropertyChanged(nameof(FirstBladePos));
            }
        }

        private ObservableCollectionExtension<BladeCameraCalibItem> _dataList = new ObservableCollectionExtension<BladeCameraCalibItem>();
        /// <summary>
        /// 结果集合
        /// </summary>
        public ObservableCollectionExtension<BladeCameraCalibItem> DataList
        {
            get => _dataList;
            set
            {
                _dataList = value;
                OnPropertyChanged(nameof(DataList));
            }
        }

        private double _axisDistanceThreshold = 6;
        /// <summary>
        /// 轴距离阈值
        /// </summary>
        public double AxisDistanceThreshold
        {
            get => _axisDistanceThreshold;
            set
            {
                _axisDistanceThreshold = value;
                OnPropertyChanged(nameof(AxisDistanceThreshold));
            }
        }

        private double _valueThreshold = 0.0008;

        private double _valueThresholdMax = 0.002;
        /// <summary>
        /// 偏差阈值
        /// </summary>
        public double ValueThreshold
        {
            get => _valueThreshold;
            set
            {
                _valueThreshold = value;
                OnPropertyChanged(nameof(ValueThreshold));
            }
        }

        /// <summary>
        /// 偏差阈值
        /// </summary>
        public double ValueThresholdMax
        {
            get => _valueThresholdMax;
            set
            {
                _valueThresholdMax = value;
                OnPropertyChanged(nameof(ValueThresholdMax));
            }
        }

        public IParameterItem Clone()
        {
            return this.MemberwiseClone() as CutYCameraYRelationshipCalibItem;
        }
    }

    /// <summary>
    /// 结果数据类型
    /// </summary>
    public class BladeCameraCalibItem
    {
        /// <summary>
        /// 序号
        /// </summary>
        public int Index { get; set; }

        /// <summary>
        /// 实际位置
        /// </summary>
        public double CameraPos { get; set; }

        /// <summary>
        /// 理论位置
        /// </summary>
        public double SensorPos { get; set; }

        /// <summary>
        /// 差值
        /// </summary>
        public double Diff { get; set; }

        public BladeCameraCalibItem()
        {
            
        }

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="index">序号</param>
        /// <param name="cameraPos">实际位置</param>
        /// <param name="sensorPos">理论位置</param>
        /// <param name="diff">差值</param>
        public BladeCameraCalibItem(int index, double cameraPos, double sensorPos, double diff)
        {
            Index = index;
            CameraPos = cameraPos;
            SensorPos = sensorPos;
            Diff = diff;
        }
    }
}
