using Maxwell.SemiFramework.Data.SemiTermDef;
using Maxwell.SemiFramework.Data.Vision;
using Maxwell.SemiFramework.Models.Helper;
using Maxwell.SemiFramework.UIComponent.Components.ViewModel;
using MwFramework.Controls.PatternTemplate.View;
using MwFramework.Device;
using MwFramework.Device.Model;
using MwFramework.ManagerService;
using MXSDC2023.BLL.DeviceOperator;
using MXSDC2023.Common;
using MXSDC2023.Models.EnumType;
using MXSDC2023.Models.Parameter.System;
using MXSDC2023.Models.ProcessData;
using MXSDC2023.UIComponent.ManufacturerMaintenance.ViewModel;
using Newtonsoft.Json.Linq;
using SDCAccuracyVerification;
using Stylet;
using StyletIoC;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Markup;
using static ScottPlot.Plottable.PopulationPlot;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;
using Point = MwAlgorithmParam.MwBaseParam.Point;

namespace MXSDC2023.BLL.Vision
{
    /// <summary>
    /// Y轴定位精度补偿标定
    /// </summary>
    public class YPosAccuracyCompensateCalibAction : DelegateBase
    {
        #region Fields

        private SDCManager _sdcManager = null;
        private IEventAggregator _eventAggregator = null;
        private ProcessTempData _processTempData;
        private AccuracyVerification _accuracyVerification;
        private YPosAccuracyCompensateCalibItem _inputData;

        #endregion

        #region Porpertys


        #endregion

        #region Initialize Function

        /// <summary>
        /// 构造函数
        /// </summary>
        public YPosAccuracyCompensateCalibAction()
        {
            _sdcManager = SDCManager.Instance;
            _eventAggregator = IoC.Get<IEventAggregator>();
            _processTempData = IoC.Get<ProcessTempData>();
            _accuracyVerification = new AccuracyVerification();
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
            _inputData = state as YPosAccuracyCompensateCalibItem;

            return true;
        }

        /// <summary>
        /// 开始
        /// </summary>
        /// <param name="state">输入参数</param>
        public override void Do(object state)
        {
            List<double> realPoints = new List<double>();
            var axisY = _sdcManager.DeviceManager.GetAxisByName(AxisName.Axis_Y_1);

            // 逼近开始位置特征点
            if (!InspectPoint(out Point startPoint))
            {
                LogService.LogShowString("起始点识别异常，请重新设置晶圆直径");
                return;
            }

            // 获取步进
            double step = 0;
            if (_processTempData.UIShowChannel == EChannelType.CH1)
            {
                step = _sdcManager.ParamterManager.Parameter.RecipeInfoItem.Ch1Index;
            }
            else
            {
                step = _sdcManager.ParamterManager.Parameter.RecipeInfoItem.Ch2Index;
            }

            // 通过die间距获得最小值点
            List<double> yPoints = new List<double>();
            var rotateCenter = Algorithm.Instance.GetPlateRotateCenterRealPos();
            var radius = _sdcManager.ParamterManager.Parameter.RecipeInfoItem.ODiameter / 2;
            double startY = rotateCenter.Y - radius;
            double endY = rotateCenter.Y + radius;
            var y = startPoint.Y;
            while (y > startY)
            {
                y -= step;
            }

            // 移动到最小Y理论值位置
            _sdcManager.DeviceManager.AxisMotion.SafeAbsoluteMove(axisY, y, false);
            axisY.WaitPosition(60 * 1000);

            // 逼近最小Y值附近特征点
            // 逼近开始位置特征点
            if (!InspectPoint(out Point firstPos))
            {
                LogService.LogShowString("结束点识别异常，请重新设置晶圆直径");
                return;
            }

            // 根据获得的最小特征点，生成其他特征点
            for (double i = firstPos.Y; i < endY; i += step)
            {
                yPoints.Add(i);
            }

            Application.Current.Dispatcher.Invoke(() =>
            {
                _inputData.DiffList.Clear();
            });

            bool flag = false;
            foreach (var point in yPoints)
            {
                CheckCancel();

                _sdcManager.DeviceManager.AxisMotion.SafeAbsoluteMove(axisY, point, false);
                axisY.WaitPosition(60 * 1000);

                // 逼近推导点，中途存在模版识别失败则退出
                // （会出现晶圆直径设置过大，一开始识别不到特征点就直接退出的情况
                if (!InspectPoint(out Point realPoint))
                {
                    MaxwellControl.Controls.MessageBox.Show("模板点识别异常!");
                    flag = true;
                    break;
                }

                // 将实际逼近的特征点与理论点间的差值记录
                Application.Current.Dispatcher.Invoke(() =>
                {
                    _inputData.DiffList.Add(realPoint.Y - point);
                });
            }

            if (flag)
            {
                LogService.LogShowString("存在模版识别失败，退出流程！");
                Cancel();
            }
            else
            {
    //            var temp = data.DiffList[offsetList.IndexOf(offsetList.Min())];
    //            if (offsetList.Min() < data.AxisDistanceThreshold && Math.Abs(temp) >= data.ValueThreshold && Math.Abs(temp) <= data.ValueThresholdMax)
    //            {
    //e
    //            {
    //                LogService.LogShowString($"激光干涉仪超出轴距离阈值{data.AxisDistanceThreshold}或 偏差超出阈值区间[{data.ValueThreshold}, {data.ValueThresholdMax}]");
    //                return;
    //            }
                // 记录理论点
                FileHelper.WriteDataCSV("D:\\AccuracyVerification", "YPosAccuracyCalibPoints.csv", GetWriteData(new ObservableCollection<double>(yPoints)));
                // 修改相机干涉仪文件 09
                ModifyInterferometerData(yPoints, _inputData);
                // 记录实际逼近的特征点与理论点间的差值
                FileHelper.WriteDataCSV("D:\\AccuracyVerification", "YPosAccuracyCalibDiff.csv", GetWriteData(_inputData.DiffList));
            }
        }

        #endregion

        #region Private Function

        /// <summary>
        /// 获取保存数据
        /// </summary>
        /// <returns>数据字符串</returns>
        private List<string> GetWriteData(ObservableCollection<double> list)
        {
            List<string> res = new List<string>();
            try
            {
                var keysStr = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss");
                foreach (var data in list)
                {
                    keysStr += $",{data}\n";
                }
                res.Add(keysStr);

                return res;
            }
            catch (Exception ex)
            {
                LogService.LogInfoException(ex);
                return null;
            }
        }

        /// <summary>
        /// 逼近特征点
        /// </summary>
        /// <param name="point">逼近后点位置</param>
        /// <returns>是否逼近成功</returns>
        private bool InspectPoint(out Point point)
        {
            point = new Point();

            var axisX = _sdcManager.DeviceManager.GetAxisByName(AxisName.Axis_X);
            var axisY = _sdcManager.DeviceManager.GetAxisByName(AxisName.Axis_Y_1);

            //寻找第一个点的坐标
            int retryCount = 3;
            int time = 10;

            while (time > 0)
            {
                CheckCancel();

                Thread.Sleep(500);

                System.Windows.Point center = new System.Windows.Point();
                Point currentPoint = new Point(axisX.GetPositionImmediate(), axisY.GetPositionImmediate());

                if (Pattern(out ImageIdentificationResult result))
                {
                    retryCount = 3;
                    center = result.RulerCenter;

                    double dx = center.X - currentPoint.X;
                    double dy = center.Y - currentPoint.Y;

                    // 0.5像素比
                    var limit = 0.5 * 0.00046;
                    if (Math.Abs(dx) > limit || Math.Abs(dy) > limit)
                    {
                        if (Math.Abs(dx) > limit)
                        {
                            _sdcManager.DeviceManager.AxisMotion.SafeAbsoluteMove(axisX, center.X, false);
                        }

                        if (Math.Abs(dy) > limit)
                        {
                            _sdcManager.DeviceManager.AxisMotion.SafeAbsoluteMove(axisY, center.Y, false);
                        }

                        if (Math.Abs(dx) > limit)
                        {
                            axisX.WaitPosition(60 * 1000);
                        }

                        if (Math.Abs(dy) > limit)
                        {
                            axisY.WaitPosition(60 * 1000);
                        }
                    }
                    else
                    {
                        point.X = center.X;
                        point.Y = center.Y;
                        break;
                    }

                    time--;
                }
                else
                {
                    if (retryCount > 0)
                    {
                        time--;
                        retryCount--;
                    }
                    else
                    {
                        if (result == null)
                        {
                            LogService.LogShowString("识别失败");
                            return false;
                        }
                        else
                        {
                            LogService.LogDebugInfo(result.ErrString);
                            return false;
                        }
                    }
                }
            }

            if (time <= 0)
            {
                LogService.LogShowString("寻找第一个点位置超过十次，请检查模板");
                return false;
            }

            return true;
        }

        /// <summary>
        /// 模版匹配
        /// </summary>
        /// <param name="result">结果</param>
        /// <returns>是否匹配成功</returns>
        private bool Pattern(out ImageIdentificationResult result)
        {
            CameraData image = null;
            result = null;

            try
            {
                image = _sdcManager.DeviceManager.Camera_Hight.Camera.SnapImage();

                if (image == null)
                {
                    //相机自动重连
                    if (!CamReConnect())
                    {
                        LogService.LogShowString(_sdcManager.DeviceManager.Camera_Hight.Name + " 重连异常");
                        return false;
                    }

                    image = _sdcManager.DeviceManager.Camera_Hight.Camera.SnapImage();
                }

                System.Windows.Point currentPos = new System.Windows.Point(_sdcManager.DeviceManager.GetAxisByName(AxisName.Axis_X).GetPositionImmediate(), _sdcManager.DeviceManager.GetAxisByName(AxisName.Axis_Y_1).GetPositionImmediate());

                IRecipeService recipeService = IoC.Get<IRecipeService>();
                var _highAngleCHInfoItem = _sdcManager.ParamterManager.Parameter.AlignInfoItem.HighAngleAlignInfoItem.HighAngleCHInfoItemCollection.Find(w => w.CurrentCH == _processTempData.UIShowChannel);
                string modelPath = recipeService.CurApplyRecipePath + _highAngleCHInfoItem.ModelFileName;

                //调用算法接口识别图像
                if (!Algorithm.Instance.PatternModel(image, _sdcManager.DeviceManager.Camera_Hight.Id, modelPath, currentPos, out result))
                {
                    LogService.LogShowString("高倍角度模板识别异常");
                    return false;
                }

                //将图片刷新至界面
                _eventAggregator?.Publish(new RefreshAccuracyPatternResultEventArgs(result));
                return true;
            }
            catch (Exception ex)
            {
                LogService.LogInfoException(ex);
                return false;
            }
            finally
            {
                image?.Dispose();
            }
        }

        /// <summary>
        /// 相机重连
        /// </summary>
        private bool CamReConnect()
        {
            try
            {
                DriverLibResult res = DriverLibResult.DriverLibNoError;
                var highCamera = _sdcManager.DeviceManager.Camera_Hight.Camera.Camera;
                if (highCamera.IsOpen)
                {
                    res = highCamera.Close();

                    if (res != DriverLibResult.DriverLibNoError)
                    {
                        LogService.LogShowString(highCamera.CameraInfo.CameraName + " Close 异常，ErrorCode:" + res.ToString());
                        return false;
                    }

                    Thread.Sleep(200);
                }
                res = highCamera.ReOpen();

                if (res != DriverLibResult.DriverLibNoError)
                {
                    LogService.LogShowString(highCamera.CameraInfo.CameraName + " ReOpen 异常，ErrorCode:" + res.ToString());
                    return false;
                }
                else
                {
                    LogService.LogShowString(highCamera.CameraInfo.CameraName + " 初始化成功");
                }

                return true;
            }
            catch (Exception ex)
            {
                LogService.LogInfoException(ex);
                return false;
            }
        }

        /// <summary>
        /// 保存干涉仪数据
        /// </summary>
        /// <param name="posList">点位集合</param>
        /// <param name="data">参数</param>
        private void ModifyInterferometerData(List<double> posList, YPosAccuracyCompensateCalibItem data)
        {
            try
            {
                List<string> axisPositions = new List<string>();
                // 读取干涉仪参数
                string path = AppDomain.CurrentDomain.BaseDirectory + @"Configuration\Card\Calib\Omron\Axis09Correction.txt";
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
                                double.TryParse(txtArray1[0], out double position);
                                double.TryParse(txtArray1[1], out double value);
                                var offsetList = posList.Select(s => s = Math.Abs(s - position)).ToList();
                                var temp = data.DiffList[offsetList.IndexOf(offsetList.Min())];
                                if (offsetList.Min() < data.AxisDistanceThreshold)
                                {
                                    if (Math.Abs(temp) >= data.ValueThreshold && Math.Abs(temp) <= data.ValueThresholdMax)
                                    {
                                        value += temp;
                                    }
                                    else if (Math.Abs(temp) > data.ValueThresholdMax)
                                    {
                                        LogService.LogShowString($"偏差{temp}超出阈值上限[{data.ValueThreshold}, {data.ValueThresholdMax}]");
                                        return;
                                    }
                                }
                                axisPositions.Add(string.Format("{0}#{1}", txtArray1[0], value.ToString("0.000000")));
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

                string newPath = AppDomain.CurrentDomain.BaseDirectory + @"Configuration\Card\Calib\Omron\Axis09CorrectionNew.txt";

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
    /// Y轴定位精度补偿标定参数
    /// </summary>
    public class YPosAccuracyCompensateCalibItem : PropertyChangedBase, IParameterItem
    {
        private ObservableCollection<double> _diffList = new ObservableCollection<double>();
        /// <summary>
        /// 差值集合
        /// </summary>
        public ObservableCollection<double> DiffList
        {
            get => _diffList;
            set
            {
                _diffList = value;
                OnPropertyChanged(nameof(DiffList));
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

        public YPosAccuracyCompensateCalibItem()
        {

        }

        public IParameterItem Clone()
        {
            return this.MemberwiseClone() as YPosAccuracyCompensateCalibItem;
        }
    }
}
