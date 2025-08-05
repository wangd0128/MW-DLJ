using Maxwell.SemiFramework.Data.SemiTermDef;
using Maxwell.SemiFramework.Data.Vision;
using Maxwell.SemiFramework.Models.Helper;
using MwFramework.AlarmManager.Extends;
using MwFramework.Device;
using MwFramework.Device.Model;
using MwFramework.ManagerService;
using MXSDC2023.BLL.DeviceOperator;
using MXSDC2023.Common;
using MXSDC2023.Models.ProcessData;
using MXSDC2023.UIComponent.ManufacturerMaintenance.ViewModel;
using SDCAccuracyVerification;
using Stylet;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Windows;
using Point = MwAlgorithmParam.MwBaseParam.Point;

namespace MXSDC2023.BLL.Vision
{
    /// <summary>
    /// X轴直线度验证
    /// </summary>
    public class XStraightnessVerifyAction : DelegateBase
    {
        #region Fields

        private SDCManager _sdcManager = null;
        private IEventAggregator _eventAggregator = null;
        private ProcessTempData _processTempData;
        private AccuracyVerification _accuracyVerification;
        private XStraightnessVerifyItem _inputData = null;

        #endregion

        #region Porpertys


        #endregion

        #region Initialize Function

        /// <summary>
        /// 构造函数
        /// </summary>
        public XStraightnessVerifyAction()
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
            _inputData = state as XStraightnessVerifyItem;

            return true;
        }

        /// <summary>
        /// 开始
        /// </summary>
        /// <param name="state">输入参数</param>
        public override void Do(object state)
        {
            double xDeg;
            List<double> error;

            // 获取步进
            double index = 0;
            if (_processTempData.UIShowChannel == EChannelType.CH1)
            {
                index = _sdcManager.ParamterManager.Parameter.RecipeInfoItem.Ch2Index;
            }
            else
            {
                index = _sdcManager.ParamterManager.Parameter.RecipeInfoItem.Ch1Index;
            }
            // 范围采集特征点坐标
            List<Point> points = new List<Point>();
            var axisX = _sdcManager.DeviceManager.GetAxisByName(AxisName.Axis_X);

            Application.Current.Dispatcher.Invoke(() =>
            {
                _inputData.Points.Clear();
                _inputData.Error.Clear();
            });

            var times = Math.Floor(_inputData.MoveDistance / index);
            for (int i = 0; i < times; i++)
            {
                if (InspectPoint(out Point targetPoint))
                {
                    points.Add(targetPoint);

                    Application.Current.Dispatcher.Invoke(() =>
                    {
                        _inputData.Points.Add(new PointItem() { Index = points.Count(), Position = string.Format($"({targetPoint.X},{targetPoint.Y})") });
                    });
                }

                // 移动一个步进
                _sdcManager.DeviceManager.AxisMotion.SafeRelativeMove(axisX, index, false);
                axisX.WaitPosition(60 * 1000);
            }

            // 对点集进行分析
            _accuracyVerification.CalAxisStraightnessAndDeg(points, out xDeg, out error);
            _inputData.XDeg = xDeg;
            _inputData.Error = error.Select(s => s).ToList();

            // 保存点集
            FileHelper.WriteDataCSV("D:\\AccuracyVerification", "XStraightnessVerify.csv", this.GetWriteData());

            LogService.LogShowString("验证完成！");
        }

        #endregion

        #region Private Function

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

                var keysStr = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss");
                foreach (var error in _inputData.Error)
                {
                    keysStr += $",{error}\n";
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
        /// <param name="point">返回逼近后的点位置</param>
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

                    //_eventAggregator?.Publish(new HighAngleResultEventArgs(result, EHighAnglePatternStep.Default, PatternLevel.Normal, 0, 0));

                    double dx = center.X - currentPoint.X;
                    double dy = center.Y - currentPoint.Y;

                    if (Math.Abs(dx) > 0.001 || Math.Abs(dy) > 0.001)
                    {
                        if (Math.Abs(dx) > 0.001)
                        {
                            _sdcManager.DeviceManager.AxisMotion.SafeAbsoluteMove(axisX, center.X, false);
                        }

                        if (Math.Abs(dy) > 0.001)
                        {
                            _sdcManager.DeviceManager.AxisMotion.SafeAbsoluteMove(axisY, center.Y, false);
                        }

                        if (Math.Abs(dx) > 0.001)
                        {
                            axisX.WaitPosition(60 * 1000);
                        }

                        if (Math.Abs(dy) > 0.001)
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
        /// 识别模版
        /// </summary>
        /// <param name="result">结果</param>
        /// <returns>是否识别成功</returns>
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

        #endregion

        #region Destruct Function

        #endregion

    }

    /// <summary>
    /// X轴直线度验证参数
    /// </summary>
    public class XStraightnessVerifyItem : PropertyChangedBase, IParameterItem
    {
        private double _moveDistance = 100;

        /// <summary>
        /// 移动距离
        /// </summary>
        public double MoveDistance
        {
            get => _moveDistance;
            set
            {
                _moveDistance = value;
                OnPropertyChanged(nameof(MoveDistance));
            }
        }

        private ObservableCollectionExtension<PointItem> _points = new ObservableCollectionExtension<PointItem>();

        /// <summary>
        /// 页面显示点
        /// </summary>
        public ObservableCollectionExtension<PointItem> Points
        {
            get => _points;
            set
            {
                _points = value;
                OnPropertyChanged(nameof(Points));
            }
        }

        private double _xDeg;

        /// <summary>
        /// 角度
        /// </summary>
        public double XDeg
        {
            get => _xDeg;
            set
            {
                _xDeg = value;
                OnPropertyChanged(nameof(XDeg));
            }
        }

        private List<double> _error = new List<double>();

        /// <summary>
        /// 计算结果集合
        /// </summary>
        public List<double> Error
        {
            get => _error;
            set
            {
                _error = value;
                OnPropertyChanged(nameof(Error));
            }
        }

        public IParameterItem Clone()
        {
            XStraightnessVerifyItem clone = new XStraightnessVerifyItem();
            clone.MoveDistance = MoveDistance;
            clone.XDeg = XDeg;
            foreach (var item in Points)
            {
                clone.Points.Add(item.Clone() as PointItem);
            }
            return clone;
        }
    }

    /// <summary>
    /// 页面显示结构
    /// </summary>
    public class PointItem : PropertyChangedBase, IParameterItem
    {
        private int _index = 0;

        /// <summary>
        /// 序号
        /// </summary>
        public int Index
        {
            get => _index;
            set
            {
                _index = value;
                OnPropertyChanged(nameof(Index));
            }
        }

        private string _position;

        /// <summary>
        /// 点位置
        /// </summary>
        public string Position
        {
            get => _position;
            set
            {
                _position = value;
                OnPropertyChanged(nameof(Position));
            }
        }

        /// <summary>
        /// 无参构造器
        /// </summary>
        public PointItem()
        {

        }

        public PointItem(int index, string position)
        {
            Index = index;
            Position = position;
        }

        /// <summary>
        /// 克隆
        /// </summary>
        /// <returns>副本</returns>
        public IParameterItem Clone()
        {
            return this.MemberwiseClone() as PointItem;
        }
    }
}
