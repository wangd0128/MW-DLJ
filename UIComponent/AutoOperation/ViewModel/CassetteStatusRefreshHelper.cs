using Maxwell.SemiFramework.Controls.Models;
using MXSDC2023.BLL;
using MXSDC2023.Common;
using MXSDC2023.Device.PLC;
using Stylet;
using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media;

namespace MXSDC2023.UIComponent.AutoOperation.ViewModel
{
    /// <summary>
    /// 料盒UI状态刷新辅助类
    /// </summary>
    [Export(typeof(CassetteStatusRefreshHelper))]
    public class CassetteStatusRefreshHelper : PropertyChangedBase
    {
        /// <summary>
        /// 防止料盒层状态显示重入
        /// </summary>
        private bool _isCassetteLayerOnRender = false;

        private List<LayerItem> _cassetteLayerItemList = new List<LayerItem>();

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
        /// 料盒状态控制
        /// </summary>
        private CassetteControl _cassetteControl;

        /// <summary>
        /// initialize function
        /// </summary>
        public CassetteStatusRefreshHelper()
        {
            _cassetteControl = SDCManager.Instance.DeviceManager.CassetteControl;
        }

        /// <summary>
        /// 监视料盒状态变化
        /// </summary>
        public void AttachStatusMonitor()
        {
            _cassetteControl.RefreshLayerNums -= CassetteControl_RefreshLayerNums;
            _cassetteControl.RefreshLayerNums += CassetteControl_RefreshLayerNums;

            _cassetteControl.RefreshCassetteFloorStatus -= CassetteControl_RefreshCassetteFloorStatus;
            _cassetteControl.RefreshCassetteFloorStatus += CassetteControl_RefreshCassetteFloorStatus;

            RefreshCassetteNumOnLoad(_cassetteControl.CassetteLayerCount);
            RefreshCassetteFloorStatus();
        }

        /// <summary>
        /// 拆离料盒状态变化
        /// </summary>
        public void DetachStatusMonitor()
        {
            _cassetteControl.RefreshLayerNums -= CassetteControl_RefreshLayerNums;

            _cassetteControl.RefreshCassetteFloorStatus -= CassetteControl_RefreshCassetteFloorStatus;
        }

        /// <summary>
        /// 刷新界面料盒层数
        /// </summary>
        /// <param name="obj">料盒层数</param>
        private void CassetteControl_RefreshLayerNums(int obj)
        {
            RefreshCassetteNum(obj);
        }

        /// <summary>
        /// 刷新界面料盒状态
        /// </summary>
        private void CassetteControl_RefreshCassetteFloorStatus(int layerIndex, Device.PLC.FloorStatus floorStatus)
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
        /// 更新料盒层数
        /// </summary>
        private void RefreshCassetteNum(int layerCount)
        {
            if (CassetteLayerItemList != null)
            {
                if (CassetteLayerItemList.Count == layerCount)
                {
                    return;
                }
            }

            if (layerCount == 0 || layerCount > 25)
            {
                layerCount = 13;
            }

            List<LayerItem> layers = new List<LayerItem>();

            for (int i = 0; i < layerCount; i++)
            {
                Layer layer = new Layer(i + 1);
                layers.Add(layer);
            }

            LogService.LogDebugInfo(layerCount.ToString());

            CassetteLayerItemList = layers;
        }

        /// <summary>
        /// 更新料盒层数(Loade事件中调用）
        /// </summary>
        private void RefreshCassetteNumOnLoad(int layerCount)
        {        
            if (layerCount == 0 || layerCount > 25)
            {
                layerCount = 13;
            }

            List<LayerItem> layers = new List<LayerItem>();

            for (int i = 0; i < layerCount; i++)
            {
                Layer layer = new Layer(i + 1);
                layers.Add(layer);
            }

            LogService.LogDebugInfo(layerCount.ToString());

            CassetteLayerItemList = layers;
        }

        /// <summary>
        /// 更新料盒内晶圆状态
        /// </summary>
        private void RefreshCassetteFloorStatus()
        {
            //if (_cassetteControl.CassetteFloorStatusCollection.Count < CassetteLayerItemList.Count)
            //{
            //    List<LayerItem> layers = new List<LayerItem>();

            //    for (int i = 0; i < _cassetteControl.CassetteFloorStatusCollection.Count; i++)
            //    {
            //        Layer layer = new Layer(i + 1);
            //        layers.Add(layer);
            //    }

            //    LogService.LogDebugInfo(layers.Count.ToString());

            //    CassetteLayerItemList = layers;
            //}

            if (CassetteLayerItemList == null)
            {
                RefreshCassetteNum(_cassetteControl.CassetteLayerCount);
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

                CassetteLayerItemList[i].Status = floorStatus.ToString();

                if (floorStatus <= 0 && floorStatus != Device.PLC.FloorStatus.待扫描)
                {
                    CassetteLayerItemList[i].Status = Device.PLC.FloorStatus.未选择.ToString();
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
                    case Device.PLC.FloorStatus.待扫描:
                    default:
                        CassetteLayerItemList[i].BackgroundColor = new SolidColorBrush(Color.FromRgb(234, 237, 242));
                        break;
                }

            }
        }
    }

    /// <summary>
    /// 料盒每层状态
    /// </summary>
    public class Layer : LayerItem
    {
        public Layer(int index) 
            : base()
        {
            _index = index;
        }

        public override void ResetCheck()
        {

        }

        public override void ResetExit()
        {

        }

        public override void SetCheck()
        {

        }

        public override void SetExit()
        {

        }
    }
}
