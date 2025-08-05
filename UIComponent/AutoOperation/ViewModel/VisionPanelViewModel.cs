using Maxwell.SemiFramework.Data.Recipes;
using Maxwell.SemiFramework.Data.SemiTermDef;
using Maxwell.SemiFramework.Data.Vision;
using Maxwell.SemiFramework.Models.Events;
using Maxwell.SemiFramework.Models.Helper;
using MaxwellFramework.Core.Interfaces;
using MwFramework.Controls.ControlCanvas.DrawingControl;
using MwFramework.Device.Model;
using MwFramework.ManagerService;
using MXSDC2023.BLL;
using MXSDC2023.BLL.DeviceOperator;
using MXSDC2023.BLL.Process.Events;
using MXSDC2023.Common;
using MXSDC2023.Models.ProcessData;
using MXSDC2023.Models.Vision;
using MXSDC2023.UIComponent.AutoOperation.View;
using Stylet;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace MXSDC2023.UIComponent.AutoOperation.ViewModel
{
    /// <summary>
    /// 相机Panel VM
    /// </summary>
    public class VisionPanelViewModel : Screen, IHandle<WaferFineAdjustResultEventArgs>, IHandle<WaferAlignImageEventArgs>, IHandle<RefreshImageVisionEventArgs>, IHandle<RefreshPatternResultEventArgs>, IHandle<RefreshContinousImageEventArgs>
    {
        #region Properties

        public bool IsClear { get; set; } = true;

        #region 图片
        public WriteableBitmap ContinousImage
        {
            get { return _continousImage; }
            set
            {
                _continousImage = value;
                OnPropertyChanged(nameof(ContinousImage));
            }
        }

        /// <summary>
        /// Z2 Target Image
        /// </summary>
        public WriteableBitmap Z2TResultImage
        {
            get { return this._z2TResultImage; }
            set
            {
                _z2TResultImage = value;
                OnPropertyChanged(nameof(Z2TResultImage));
            }
        }

        /// <summary>
        /// Z1Target Image
        /// </summary>
        public WriteableBitmap Z1TResultImage
        {
            get { return this._z1TResultImage; }
            set
            {
                _z1TResultImage = value;
                OnPropertyChanged(nameof(Z1TResultImage));
            }
        }

        /// <summary>
        /// CH1标定结果图像
        /// </summary>
        public WriteableBitmap CH1MarkResultImage
        {
            get { return _ch1MarkResultImage; }
            set
            {
                _ch1MarkResultImage = value;
                OnPropertyChanged(nameof(CH1MarkResultImage));
            }
        }

        /// <summary>
        /// CH2标定结果图像
        /// </summary>
        public WriteableBitmap CH2MarkResultImage
        {
            get { return this._ch2MarkResultImage; }
            set
            {
                this._ch2MarkResultImage = value;
                OnPropertyChanged(nameof(CH2MarkResultImage));
            }
        }

        /// <summary>
        /// 自动流程中 低精度相机定位结果
        /// </summary>
        public AlignResultModel CCD_L_LocationRes
        {
            get { return this._cCD_L_LocationRes; }
            set
            {
                this._cCD_L_LocationRes = value;
                OnPropertyChanged(nameof(this.CCD_L_LocationRes));
            }
        }

        /// <summary>
        /// Ch2精校准第第一个点
        /// </summary>
        public AlignResultModel CH2AngleFineAdjustResult1
        {
            get { return _ch2AngleFineAdjustResult1; }
            set
            {
                this._ch2AngleFineAdjustResult1 = value;
                OnPropertyChanged(nameof(CH2AngleFineAdjustResult1));
            }
        }

        /// <summary>
        /// Ch2精校准第第二个点
        /// </summary>
        public AlignResultModel CH2AngleFineAdjustResult2
        {
            get { return _ch2AngleFineAdjustResult2; }
            set
            {
                this._ch2AngleFineAdjustResult2 = value;
                OnPropertyChanged(nameof(CH2AngleFineAdjustResult2));
            }
        }

        /// <summary>
        /// 自动流程CH1高精度角度校准第一个点结果图像
        /// </summary>
        public AlignResultModel CH1AngleFineAdjustResult1
        {
            get { return _ch1AngleFineAdjustResult1; }
            set
            {
                _ch1AngleFineAdjustResult1 = value;
                OnPropertyChanged(nameof(CH1AngleFineAdjustResult1));
            }
        }

        /// <summary>
        /// 自动流程CH1高精度角度校准第二个点结果图
        /// </summary>
        public AlignResultModel CH1AngleFineAdjustResult2
        {
            get { return _ch1AngleFineAdjustResult2; }
            set
            {
                _ch1AngleFineAdjustResult2 = value;
                OnPropertyChanged(nameof(CH1AngleFineAdjustResult2));
            }
        }

        #endregion

        #region 识别结果

        /// <summary>
        /// Z1Target result
        /// </summary>
        public ObservableCollection<object> Z1TResultItems
        {
            get { return _z1TResultItems; }
            set
            {
                _z1TResultItems = value;
                OnPropertyChanged(nameof(Z1TResultItems));
            }
        }

        /// <summary>
        /// Z2Target result
        /// </summary>
        public ObservableCollection<object> Z2TResultItems
        {
            get { return _z2TResultItems; }
            set
            {
                _z2TResultItems = value;
                OnPropertyChanged(nameof(Z2TResultItems));
            }
        }

        /// <summary>
        /// CH1Mark定位结果
        /// </summary>
        public ObservableCollection<object> CH1MarkResultItems
        {
            get { return _ch1MarkResultItems; }
            set
            {
                _ch1MarkResultItems = value;
                OnPropertyChanged(nameof(CH1MarkResultItems));
            }
        }

        /// <summary>
        /// CH2Mark定位结果
        /// </summary>
        public ObservableCollection<object> CH2MarkResultItems
        {
            get { return this._ch2MarkResultItems; }
            set
            {
                this._ch2MarkResultItems = value;
                OnPropertyChanged(nameof(CH2MarkResultItems));
            }
        }

        #endregion

        /// <summary>
        /// Z2Target检测显示
        /// </summary>
        public Visibility Z2CheckVisible
        {
            get { return this._z2CheckVisible; }
            set
            {
                this._z2CheckVisible = value;
                OnPropertyChanged(nameof(Z2CheckVisible));
            }
        }

        /// <summary>
        /// 显示基准线
        /// </summary>
        public Visibility CH1VirtualPixVisibility
        {
            get { return this._ch1VirtualPixVisibility; }
            set
            {
                this._ch1VirtualPixVisibility = value;
                OnPropertyChanged(nameof(CH1VirtualPixVisibility));
            }
        }

        /// <summary>
        /// 显示基准线
        /// </summary>
        public Visibility CH2VirtualPixVisibility
        {
            get { return this._ch2VirtualPixVisibility; }
            set
            {
                this._ch2VirtualPixVisibility = value;
                OnPropertyChanged(nameof(CH2VirtualPixVisibility));
            }
        }

        /// <summary>
        /// 基准线宽度
        /// </summary>
        public double CutBaseLineWidthFix
        {
            get { return this._cutBaseLineWidthFix; }
            set
            {
                this._cutBaseLineWidthFix = value;
                OnPropertyChanged(nameof(CutBaseLineWidthFix));
            }
        }

        #endregion

        #region Fields

        private static readonly object _lock = new object(); //增加线程锁防止事件聚合器的多线程异常

        private AlignResultModel _cCD_L_LocationRes = new AlignResultModel();
        private WriteableBitmap _continousImage;
        private WriteableBitmap _z2TResultImage;
        private WriteableBitmap _z1TResultImage;
        private WriteableBitmap _ch1MarkResultImage;
        private WriteableBitmap _ch2MarkResultImage;
        private AlignResultModel _ch2AngleFineAdjustResult1 = new AlignResultModel();
        private AlignResultModel _ch2AngleFineAdjustResult2= new AlignResultModel();
        private AlignResultModel _ch1AngleFineAdjustResult1= new AlignResultModel();
        private AlignResultModel _ch1AngleFineAdjustResult2= new AlignResultModel();

        private ObservableCollection<object> _z1TResultItems = new ObservableCollection<object>();
        private ObservableCollection<object> _z2TResultItems = new ObservableCollection<object>();
        private ObservableCollection<object> _ch1MarkResultItems = new ObservableCollection<object>();
        private ObservableCollection<object> _ch2MarkResultItems = new ObservableCollection<object>();

        private Visibility _z2CheckVisible = Visibility.Hidden;
        private Visibility _ch1VirtualPixVisibility = Visibility.Hidden;
        private Visibility _ch2VirtualPixVisibility = Visibility.Hidden;
        private double _cutBaseLineWidthFix = 0;

        private IGroupService _groupService;
        private IEventAggregator _eventAggregator;

        private CameraData _displayImage; //显示图片缓存
        private MwCameraExtend _currentCamera; //当前相机硬件

        private ProcessTempData _processTempData;

        private WriteableBitmap _darkImage;

        private AlignInfoRecipe _alignInfoRecipe;
        private IParamList _paramList;
        #endregion

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="eventAggregator">事件聚合器</param>
        /// <param name="groupService">硬件集合服务</param>
        /// <param name="parameterManager">参数管理器</param>
        public VisionPanelViewModel(IEventAggregator eventAggregator, IGroupService groupService,IParameterManager parameterManager)
        {
            _eventAggregator = eventAggregator;
            _groupService = groupService;
            _processTempData = IoC.Get<ProcessTempData>();
            _paramList = parameterManager as IParamList;
            _darkImage = GenerateBitmap(new byte[16], 4, 4, 1);

        }

        /// <summary>
        /// Loaded
        /// </summary>
        protected override void OnViewLoaded()
        {
            //构造时加载事件监控
            _eventAggregator.Unsubscribe(this);
            _eventAggregator.Subscribe(this);

            SDCManager.Instance.PatterResultNotifyEvent -= Instance_PatterResultNotifyEvent;
            SDCManager.Instance.PatterResultNotifyEvent += Instance_PatterResultNotifyEvent;
            _alignInfoRecipe = _paramList.GetRecipeOpenParameter<AlignInfoRecipe>()?.Parameter as AlignInfoRecipe;
            base.OnViewLoaded();
        }

        /// <summary>
        /// 界面Unload时触发事件
        /// </summary>
        /// <param name="sender">ui对象</param>
        /// <param name="e">参数</param>
        public void VisionPanelView_Unloaded(object sender, RoutedEventArgs e)
        {

            //_eventAggregator.Unsubscribe(this);
            //SDCManager.Instance.PatterResultNotifyEvent -= Instance_PatterResultNotifyEvent;

        }

        /// <summary>
        /// 处理高倍角度调整处理结果更新
        /// </summary>
        /// <param name="message">图像处理结果</param>
        public void Handle(WaferFineAdjustResultEventArgs message)
        {
            Application.Current.Dispatcher.Invoke(() =>
            {
                if (message.PosIndex == 0)
                {
                    this.SetResultItem(message.CurrentChannel == EChannelType.CH1 ? this.CH1AngleFineAdjustResult1.DisplayItems : this.CH2AngleFineAdjustResult1.DisplayItems, message.ImageIdentificationResult);
                }
                else if (message.PosIndex == 1)
                {
                    this.SetResultItem(message.CurrentChannel == EChannelType.CH1 ? this.CH1AngleFineAdjustResult2.DisplayItems : this.CH2AngleFineAdjustResult2.DisplayItems , message.ImageIdentificationResult);
                }
                //MarkResult
                else if (message.PosIndex == 2)
                {
                    this.SetResultItem(message.CurrentChannel == EChannelType.CH1 ? this.CH1MarkResultItems : this.CH2MarkResultItems, message.ImageIdentificationResult);
                }
            });
        }

        /// <summary>
        /// 处理全自动过程中的图像处理流程的图片显示
        /// </summary>
        /// <param name="message">显示的图片及其信息</param>
        public void Handle(WaferAlignImageEventArgs message)
        {
            lock (_lock)
            {
                Application.Current.Dispatcher.Invoke(() =>
                {
                    try
                    {
                        _displayImage?.Dispose();

                        _displayImage = message.Image;

                        if (message.Image == null || message.Image.BufferData == null)
                            return;

                        WriteableBitmap displayBitmap = GenerateBitmap(_displayImage.BufferData, (int)_displayImage.Width, (int)_displayImage.Height, _displayImage.Bit);

                        //根据处理流程的不同 在不同的位置刷新图片
                        switch (message.ImageType)
                        {
                            case AlignWaferImageType.CCDLAngleAdjust:
                                Z2CheckVisible = Visibility.Hidden;
                                CCD_L_LocationRes.Image = displayBitmap;
                                break;
                            case AlignWaferImageType.CCDHAngleAdjustFirstPoint:
                                if (message.CurrentChannel == EChannelType.CH1)
                                {
                                    Z2CheckVisible = Visibility.Hidden;
                                    CH1AngleFineAdjustResult1.Image = displayBitmap;
                                }
                                else
                                {
                                    Z2CheckVisible = Visibility.Hidden;
                                    CH2AngleFineAdjustResult1.Image = displayBitmap;
                                }
                                break;
                            case AlignWaferImageType.CCDHAngleAdjustSecondPoint:
                                if (message.CurrentChannel == EChannelType.CH1)
                                {
                                    CH1AngleFineAdjustResult2.Image = displayBitmap;
                                }
                                else
                                {
                                    CH2AngleFineAdjustResult2.Image = displayBitmap;
                                }
                                break;
                            case AlignWaferImageType.TargetCheck_Z1:
                                Z1TResultImage = displayBitmap;
                                break;
                            case AlignWaferImageType.TargetCheck_Z2:
                                Z2CheckVisible = Visibility.Visible;
                                Z2TResultImage = displayBitmap;
                                break;
                            case AlignWaferImageType.KerfCheck_Z1:
                                Z1TResultImage = displayBitmap;
                                break;
                            case AlignWaferImageType.KerfCheck_Z2:
                                Z2CheckVisible = Visibility.Visible;
                                Z2TResultImage = displayBitmap;
                                break;
                            case AlignWaferImageType.MarkPoint:
                                if (message.CurrentChannel == EChannelType.CH1)
                                {
                                    this.CH1MarkResultImage = displayBitmap;
                                }
                                else
                                {
                                    this.CH2MarkResultImage = displayBitmap;
                                }
                                break;
                            default:
                                break;
                        }
                    }
                    catch(Exception ex)
                    {
                        LogService.LogInfoException(ex);
                    }
                });
            }
        }

        /// <summary>
        /// 刷新界面图像显示
        /// </summary>
        /// <param name="message">显示图片相关信息</param>
        public void Handle(RefreshImageVisionEventArgs message)
        {
            lock (_lock)
            {
                Application.Current.Dispatcher.Invoke(() =>
                {
                    try
                    {
                        _displayImage?.Dispose();

                        _displayImage = message.Image;

                        if (message.Image == null)
                        {
                            return;
                        }

                        WriteableBitmap displayBitmap = GenerateBitmap(_displayImage.BufferData, (int)_displayImage.Width, (int)_displayImage.Height, _displayImage.Bit);

                        switch (message.ImageAlignType)
                        {
                            case EImageAlignType.LowAnglePattern:
                                Z2CheckVisible = Visibility.Hidden;
                                CCD_L_LocationRes.Image = displayBitmap;
                                break;
                            case EImageAlignType.HighAnglePattern:
                                if (message.Index == 1)
                                {
                                    if (message.ChannelType == EChannelType.CH1)
                                    {
                                        Z2CheckVisible = Visibility.Hidden;
                                        CH1AngleFineAdjustResult1.Image = displayBitmap;
                                    }
                                    else
                                    {
                                        Z2CheckVisible = Visibility.Hidden;
                                        CH2AngleFineAdjustResult1.Image = displayBitmap;
                                    }
                                }
                                else if (message.Index == 2)
                                {
                                    if (message.ChannelType == EChannelType.CH1)
                                    {
                                        CH1AngleFineAdjustResult2.Image = displayBitmap;
                                    }
                                    else
                                    {
                                        CH2AngleFineAdjustResult2.Image = displayBitmap;
                                    }
                                }
                                break;
                            case EImageAlignType.StepConfirm:
                                if (message.ChannelType == EChannelType.CH1)
                                {
                                    CH1VirtualPixVisibility = Visibility.Hidden;

                                    CH1MarkResultImage = displayBitmap;
                                }
                                else
                                {
                                    CH2VirtualPixVisibility = Visibility.Hidden;

                                    CH2MarkResultImage = displayBitmap;
                                }
                                break;
                            case EImageAlignType.FirstLineCheck:
                                if (message.ChannelType == EChannelType.CH1)
                                {
                                    CH1MarkResultItems.Clear();

                                    //获取高倍配方参数基准线宽度
                                    DeviceManager deviceManager = SDCManager.Instance.DeviceManager;
                                    Algorithm.Instance.GetCameraScale(deviceManager.Camera_Hight.Id, out double camXScale, out double camYScale);

                                    HighAngleCHInfoItem highAngleCHInfoItem = SDCManager.Instance.ParamterManager.Parameter.AlignInfoItem.HighAngleAlignInfoItem.HighAngleCHInfoItemCollection.Find(w => w.CurrentCH == EChannelType.CH1);

                                    if (highAngleCHInfoItem != null)
                                    {
                                        CutBaseLineWidthFix = highAngleCHInfoItem.CutBaseLineWidth / Math.Abs(camYScale);
                                    }

                                    CH1VirtualPixVisibility = Visibility.Visible;

                                    CH1MarkResultImage = displayBitmap;
                                }
                                else
                                {
                                    CH2MarkResultItems.Clear();

                                    //获取高倍配方参数基准线宽度
                                    DeviceManager deviceManager = SDCManager.Instance.DeviceManager;
                                    Algorithm.Instance.GetCameraScale(deviceManager.Camera_Hight.Id, out double camXScale, out double camYScale);

                                    HighAngleCHInfoItem highAngleCHInfoItem = SDCManager.Instance.ParamterManager.Parameter.AlignInfoItem.HighAngleAlignInfoItem.HighAngleCHInfoItemCollection.Find(w => w.CurrentCH == EChannelType.CH2);

                                    if (highAngleCHInfoItem != null)
                                    {
                                        CutBaseLineWidthFix = highAngleCHInfoItem.CutBaseLineWidth / Math.Abs(camYScale);
                                    }

                                    CH2VirtualPixVisibility = Visibility.Visible;

                                    CH2MarkResultImage = displayBitmap;
                                }
                                break;
                        }
                    }
                    catch (Exception ex)
                    {
                        LogService.LogInfoException(ex);
                    }
                });
            }
        }

        /// <summary>
        /// 处理对位流程图像匹配结果
        /// </summary>
        /// <param name="message">匹配结果相关信息</param>
        public void Handle(RefreshPatternResultEventArgs message)
        {
            Application.Current.Dispatcher.Invoke(() =>
            {
                if (message.ImageAlignType == EImageAlignType.LowAnglePattern)
                {
                    SetResultItem(CCD_L_LocationRes , message,_alignInfoRecipe.LowAngleAlignInfoItem.Score);
                }
                else if (message.ImageAlignType == EImageAlignType.HighAnglePattern)
                {
                    if (message.ChannelType == EChannelType.CH1)
                    {
                        if (message.Index == EPosIndex.PointA)
                        {
                            SetResultItem(CH1AngleFineAdjustResult1, message, _alignInfoRecipe.HighAngleAlignInfoItem.HighAngleCHInfoItemCollection.Find(h => h.CurrentCH == EChannelType.CH1).Score);
                        }
                        else if (message.Index == EPosIndex.PointB)
                        {
                            SetResultItem(CH1AngleFineAdjustResult2, message, _alignInfoRecipe.HighAngleAlignInfoItem.HighAngleCHInfoItemCollection.Find(h => h.CurrentCH == EChannelType.CH1).Score);
                        }
                    }
                    else if (message.ChannelType == EChannelType.CH2)
                    {
                        if (message.Index == EPosIndex.PointA)
                        {
                            SetResultItem(CH2AngleFineAdjustResult1, message, _alignInfoRecipe.HighAngleAlignInfoItem.HighAngleCHInfoItemCollection.Find(h => h.CurrentCH == EChannelType.CH2).Score);
                        }
                        else if (message.Index == EPosIndex.PointB)
                        {
                            SetResultItem(CH2AngleFineAdjustResult2, message, _alignInfoRecipe.HighAngleAlignInfoItem.HighAngleCHInfoItemCollection.Find(h => h.CurrentCH == EChannelType.CH2).Score);
                        }
                    }
                }
                else if (message.ImageAlignType == EImageAlignType.StepConfirm)
                {
                    if (message.ChannelType == EChannelType.CH1)
                    {
                        CH1VirtualPixVisibility = Visibility.Hidden;

                        SetResultItem(CH1MarkResultItems, message.Result);
                    }
                    else if (message.ChannelType == EChannelType.CH2)
                    {
                        CH2VirtualPixVisibility = Visibility.Hidden;

                        SetResultItem(CH2MarkResultItems, message.Result);
                    }
                }
                else if (message.ImageAlignType == EImageAlignType.FirstLineCheck)
                {
                    if (message.ChannelType == EChannelType.CH1)
                    {
                        CH1MarkResultItems.Clear();
                    }
                    else if (message.ChannelType == EChannelType.CH2)
                    {
                        CH2MarkResultItems.Clear();
                    }
                }
            });
        }

        /// <summary>
        /// 处理对位流程连续采集相机切换
        /// </summary>
        /// <param name="message">连续采集切换事件</param>
        public void Handle(RefreshContinousImageEventArgs message)
        {
            Application.Current.Dispatcher.Invoke(() =>
            {
                if (_currentCamera != null)
                {
                    _currentCamera.Camera.StopUIFrame();
                }

                if (message.CameraId == SDCManager.Instance.DeviceManager.Camera_Low.Id)
                {
                    _currentCamera = SDCManager.Instance.DeviceManager.Camera_Low;
                }
                else
                {
                    _currentCamera = SDCManager.Instance.DeviceManager.Camera_Hight;
                }

                if (_currentCamera != null)
                {
                    _currentCamera.Camera.StopUIFrame();
                    _currentCamera.Camera.StartUIFrame(UpdateBitmap);
                }
            });
        }

        /// <summary>
        /// 清空界面图像显示
        /// </summary>
        public void ClearImage()
        {
            if (!IsClear)
            {
                return;
            }

            Application.Current.Dispatcher.Invoke(() =>
            {
                try
                {
                    CH1AngleFineAdjustResult1.DisplayItems.Clear();
                    CH2AngleFineAdjustResult1.DisplayItems.Clear();
                    CH1AngleFineAdjustResult2.DisplayItems.Clear();
                    CH2AngleFineAdjustResult2.DisplayItems.Clear();
                    CH1MarkResultItems.Clear();
                    CH2MarkResultItems.Clear();

                    CCD_L_LocationRes.Image = _darkImage;
                    ContinousImage = _darkImage;
                    Z2TResultImage = _darkImage;
                    Z1TResultImage = _darkImage;
                    CH1MarkResultImage = _darkImage;
                    CH2MarkResultImage = _darkImage;
                    CH2AngleFineAdjustResult1.Image = _darkImage;
                    CH2AngleFineAdjustResult2.Image = _darkImage;
                    CH1AngleFineAdjustResult1.Image = _darkImage;
                    CH1AngleFineAdjustResult2.Image = _darkImage;
                }
                catch (Exception ex)
                {
                    LogService.LogInfoException(ex);
                }
                finally
                {
                    IsClear = false;
                }
            });
        }

        /// <summary>
        /// 相机连续采集刷新图片回调函数
        /// </summary>
        /// <param name="bitmap">数据源</param>
        private void UpdateBitmap(WriteableBitmap bitmap)
        {
            //if (View.Visibility != Visibility.Visible)
            //{
            //    return;
            //}

            Application.Current.Dispatcher.Invoke(() =>
            {
                ContinousImage = bitmap;
            });
        }

        /// <summary>
        /// 刷新图像处理结果
        /// </summary>
        /// <param name="resultItems"></param>
        /// <param name="imageResult"></param>
        private void SetResultItem(ObservableCollection<object> resultItems, ImageIdentificationResult imageResult)
        {
            resultItems.Clear();

            if (imageResult != null)
            {
                if (imageResult.Rectangle != null)
                {
                    resultItems.Add(new RectShapeDrawing()
                    {
                        X = imageResult.Rectangle.StartPoint.X,
                        Y = imageResult.Rectangle.StartPoint.Y,
                        X1 = imageResult.Rectangle.EndPoint.X,
                        Y1 = imageResult.Rectangle.EndPoint.Y,
                    });
                }
            }
        }

        private void SetResultItem(AlignResultModel alignResultModel , RefreshPatternResultEventArgs message ,double score)
        {
            alignResultModel.DisplayItems.Clear();
            if (message.Result?.Rectangle != null)
            {
                alignResultModel.DisplayItems.Add(new RectShapeDrawing()
                {
                    X = message.Result.Rectangle.StartPoint.X ,
                    Y = message.Result.Rectangle.StartPoint.Y ,
                    X1 = message.Result.Rectangle.EndPoint.X ,
                    Y1 = message.Result.Rectangle.EndPoint.Y ,
                });
                alignResultModel.DisplayItems.Add(new ShapeDrawing() { X = message.Result.Cross.X , Y = message.Result.Cross.Y });

                alignResultModel.DisplayItems.Add(new TextShapeDrawing()
                {
                    X = 10 ,
                    Y = 0 ,
                    Text = string.Format("X: {0}\r\nY：{1}\r\nQ：{2}" , message.OffsetX.ToString("#0.000"), message.OffsetY.ToString("#0.000"), message.Result.Score.ToString("#0.000")),
                });
            }
            alignResultModel.FillColor = new SolidColorBrush(message.Result.Score >= score? Color.FromRgb(117 , 200 , 67) : Color.FromRgb(179,15 , 15));
        }

        /// <summary>
        /// 根据图像数据生成WriteableBitmap对象显示
        /// </summary>
        /// <param name="byt">图像源数据数组</param>
        /// <param name="width">图像宽</param>
        /// <param name="height">图像高</param>
        /// <param name="bitCnt"></param>
        /// <returns>生成WriteableBitmap对象</returns>
        private WriteableBitmap GenerateBitmap(byte[] byt, int width, int height, int bitCnt)
        {
            WriteableBitmap displayBitmap = new WriteableBitmap(
            width,
            height,
            96,
            96,
            bitCnt == 1 ? System.Windows.Media.PixelFormats.Gray8 : (bitCnt == 3 ? System.Windows.Media.PixelFormats.Bgr24 : System.Windows.Media.PixelFormats.Bgra32),
            null);

            displayBitmap.Lock();
            System.Runtime.InteropServices.Marshal.Copy(byt, 0, displayBitmap.BackBuffer, byt.Length);
            displayBitmap.AddDirtyRect(new System.Windows.Int32Rect(0, 0, width, height));
            displayBitmap.Unlock();
            return displayBitmap;
        }

        private void Instance_PatterResultNotifyEvent(CameraData arg1, ImageIdentificationResult arg2, Models.EnumType.ImageCheckType arg3, Models.EnumType.MainAxis arg4)
        {
            if (arg4 == Models.EnumType.MainAxis.Z1)
            {
                Handle(new WaferAlignImageEventArgs(arg1, AlignWaferImageType.KerfCheck_Z1, _processTempData.CurrentChannel));
            }
            else if (arg4 == Models.EnumType.MainAxis.Z2)
            {
                Handle(new WaferAlignImageEventArgs(arg1, AlignWaferImageType.KerfCheck_Z2, _processTempData.CurrentChannel));
            }
        }

        /// <summary>
        /// 析构函数
        /// </summary>
        ~VisionPanelViewModel()
        {
            _eventAggregator?.Unsubscribe(this);
        }
    }
}
