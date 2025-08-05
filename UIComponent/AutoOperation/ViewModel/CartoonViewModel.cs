using Maxwell.SemiFramework.Controls.Control;
using Maxwell.SemiFramework.Controls.Models;
using MXSDC2023.BLL;
using MXSDC2023.BLL.Process.Events;
using MXSDC2023.Common;
using MXSDC2023.Device.PLC;
using MXSDC2023.Models.ProcessData;
using MXSDC2023.UIComponent.AutoOperation.View;
using Stylet;
using StyletIoC;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media;

namespace MXSDC2023.UIComponent.AutoOperation.ViewModel
{
    /// <summary>
    /// 全自动切割动画显示（晶圆示意图+料盒状态监控）
    /// </summary>
    public class CartoonViewModel : Screen, IHandle<WaferLineInfoUpdateEventArgs>
    {
        #region Fields

        private List<LayerItem> _cassetteLayerItemList = new List<LayerItem>();
        private bool _isUseZ1;
        private bool _isUseZ2;
        private List<WaferLine> _waferLineList = new List<WaferLine>();

        private CassetteControl _cassetteControl;
        private IEventAggregator _eventAggregator;

        private bool _isCassetteLayerOnRender = false; //防止料盒层状态显示重入

        #endregion

        #region Properties

        /// <summary>
        /// 加工状态
        /// </summary>
        [Inject]
        public ProcessStatus ProcessStatus { get; private set; }

        /// <summary>
        /// 料盒内晶圆状态更新
        /// </summary>
        public List<LayerItem> CassetteLayerItemList
        {
            get => _cassetteLayerItemList;
            set
            {
                _cassetteLayerItemList = value;
                OnPropertyChanged(nameof(CassetteLayerItemList));
            }
        }

        /// <summary>
        /// Z1启用
        /// </summary>
        public bool IsUseZ1
        {
            get => _isUseZ1;
            set
            {
                _isUseZ1 = value;
                OnPropertyChanged(nameof(IsUseZ1));
            }
        }

        /// <summary>
        /// Z2启用
        /// </summary>
        public bool IsUseZ2
        {
            get => _isUseZ2;
            set
            {
                _isUseZ2 = value;
                OnPropertyChanged(nameof(IsUseZ2));
            }
        }

        /// <summary>
        /// 界面显示切割道数据集合
        /// </summary>
        public List<WaferLine> WaferLineList
        {
            get => _waferLineList;
            set
            {
                _waferLineList = value;
                OnPropertyChanged(nameof(WaferLineList));
            }
        }

        #endregion

        #region InitializeFunction

        /// <summary>
        /// 切割动画构造函数
        /// </summary>
        /// <param name="eventAggregator">事件聚合器</param>
        /// <param name="cassetteControl">料盒相关控件</param>
        public CartoonViewModel(IEventAggregator eventAggregator)
        {
            _cassetteLayerItemList = new List<LayerItem>();
            _cassetteControl = SDCManager.Instance.DeviceManager.CassetteControl;
            _eventAggregator = eventAggregator;
        }
        #endregion

        /// <summary>
        /// 页面加载（后台线程触发）
        /// </summary>
        protected override void OnViewLoaded()
        {
            _eventAggregator.Subscribe(this);

            _cassetteControl.RefreshLayerNums -= CassetteControl_RefreshLayerNums;
            _cassetteControl.RefreshLayerNums += CassetteControl_RefreshLayerNums;

            _cassetteControl.RefreshCassetteFloorStatus -= CassetteControl_RefreshCassetteFloorStatus;
            _cassetteControl.RefreshCassetteFloorStatus += CassetteControl_RefreshCassetteFloorStatus;

            //界面进入时强制刷新
            if (View.IsVisible)
            {
                RefreshCassetteNum(_cassetteControl.CassetteLayerCount);
                RefreshCassetteFloorStatus();
            }

            base.OnViewLoaded();
        }

        /// <summary>
        /// 界面Unload事件
        /// </summary>
        /// <param name="sender">ui</param>
        /// <param name="e">参数</param>
        public void CartoonView_Unloaded(object sender, RoutedEventArgs e)
        {
            _eventAggregator.Unsubscribe(this);

            _cassetteControl.RefreshLayerNums -= CassetteControl_RefreshLayerNums;

            _cassetteControl.RefreshCassetteFloorStatus -= CassetteControl_RefreshCassetteFloorStatus;
        }

        /// <summary>
        /// 料盒层状态刷新事件Handle
        /// </summary>
        private void CassetteControl_RefreshCassetteFloorStatus()
        {
            if (_isCassetteLayerOnRender)
            {
                return;
            }

            _isCassetteLayerOnRender = true;

            Application.Current.Dispatcher.Invoke(() =>
            {
                try
                {
                    RefreshCassetteFloorStatus();
                }
                catch (Exception ex)
                {
                    LogService.LogInfoException(ex);
                }
                finally
                {
                    _isCassetteLayerOnRender = false;
                }
            });
        }

        /// <summary>
        /// 料盒层数刷新事件Handle
        /// </summary>
        private void CassetteControl_RefreshLayerNums(int obj)
        {
            RefreshCassetteNum(obj);
        }

        /// <summary>
        /// 更新料盒层数
        /// </summary>
        private void RefreshCassetteNum(int layerCount)
        {
            if (layerCount == 0 || layerCount > 25)
            {
                layerCount = 13;
            }

            List<LayerItem> layers = new List<LayerItem>();

            for (int i = 0; i < layerCount; i++)
            {
                Layer layer = new Layer(i);
                layers.Add(layer);
            }

            CassetteLayerItemList = layers;
        }

        /// <summary>
        /// 更新料盒内晶圆状态
        /// </summary>
        private void RefreshCassetteFloorStatus()
        {
            if (_cassetteControl.CassetteFloorStatusCollection.Count != CassetteLayerItemList.Count)
            {
                List<LayerItem> layers = new List<LayerItem>();

                for (int i = 0; i < _cassetteControl.CassetteFloorStatusCollection.Count; i++)
                {
                    Layer layer = new Layer(i);
                    layers.Add(layer);
                }

                CassetteLayerItemList = layers;
            }

            for (int i = 0; i < CassetteLayerItemList.Count; i++)
            {
                Device.PLC.FloorStatus floorStatus = _cassetteControl.CassetteFloorStatusCollection[i];

                if (floorStatus == Device.PLC.FloorStatus.异常料片 || floorStatus == Device.PLC.FloorStatus.错层)
                {
                    CassetteLayerItemList[i].IsExit = false;
                }
                else
                {
                    CassetteLayerItemList[i].IsExit = true;
                }

                switch (floorStatus)
                {
                    case Device.PLC.FloorStatus.清洗等待:
                    case Device.PLC.FloorStatus.有料片:
                    case Device.PLC.FloorStatus.拉料中:
                    case Device.PLC.FloorStatus.导轨上:
                    case Device.PLC.FloorStatus.上料吸盘:
                    case Device.PLC.FloorStatus.切割中:
                    case Device.PLC.FloorStatus.切割完成:
                    case Device.PLC.FloorStatus.切割对位中:
                    case Device.PLC.FloorStatus.下料吸盘:
                    case Device.PLC.FloorStatus.清洗中:
                    case Device.PLC.FloorStatus.清洗完成:
                    case Device.PLC.FloorStatus.等待UV:
                    case Device.PLC.FloorStatus.UV层:
                    case Device.PLC.FloorStatus.回料中:
                    case Device.PLC.FloorStatus.检测盘:
                        CassetteLayerItemList[i].BackgroundColor = new SolidColorBrush(Color.FromRgb(251, 204, 129));
                        break;
                    case Device.PLC.FloorStatus.加工完成:
                        CassetteLayerItemList[i].BackgroundColor = new SolidColorBrush(Color.FromRgb(150, 210, 122));
                        break;
                    case Device.PLC.FloorStatus.错层:
                    case Device.PLC.FloorStatus.异常料片:
                    case Device.PLC.FloorStatus.叠片:
                        CassetteLayerItemList[i].BackgroundColor = new SolidColorBrush(Color.FromRgb(232, 86, 71));
                        break;
                    case Device.PLC.FloorStatus.未选择:
                    case Device.PLC.FloorStatus.无料片:
                    default:
                        CassetteLayerItemList[i].BackgroundColor = new SolidColorBrush(Color.FromRgb(205, 223, 235));
                        break;
                }
            }
        }

        /// <summary>
        /// 刷新界面切割动画显示
        /// </summary>
        /// <param name="message">切割道刷新信息</param>
        public void Handle(WaferLineInfoUpdateEventArgs message)
        {
            CartoonView cartoonView = View as CartoonView;

            Application.Current.Dispatcher.Invoke(() =>
            {
                try
                {
                    //切割动画
                    if (message.IsStart)
                    {
                        cartoonView?.SDCCutLinesControl.SetCutlineStartAnimation(message.CurrentCutlineIndex, message.RepeatCount, message.IsZ1, message.Time);
                    }
                    else
                    {
                        cartoonView?.SDCCutLinesControl.SetCutlineStop(message.CurrentCutlineIndex, message.RepeatCount, message.IsZ1);
                    }
                }
                catch (Exception ex)
                {
                    LogService.LogInfoException(ex);
                }
            });
        }
    }
}
