using Maxwell.SemiFramework.Controls.Models;
using MaxWellData;
//using MwFramework.DeviceShared.Log;
using MXSDC2023.Common;
using MXSDC2023.Models.Parameter;
using MXSDC2023.Models.ProcessData;
using Stylet;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;

namespace MXSDC2023.Device.PLC
{
    /// <summary>
    /// 料盒相关控制 料盒状态等PLC信号监控
    /// </summary>
    [Export(typeof(CassetteControl))]
    public class CassetteControl : PropertyChangedBase
    {
        /// <summary>
        /// 晶圆状态PLC结构体内偏移
        /// </summary>
        private const int DATASTRUCTOFFSET = 1;

        /// <summary>
        /// 刷新料盒内晶圆状态事件
        /// </summary>
        public event Action<int, FloorStatus> RefreshCassetteFloorStatus;

        /// <summary>
        /// 刷新料盒层数事件
        /// </summary>
        public event Action<int> RefreshLayerNums;

        private bool _isCassetteUpdated;

        /// <summary>
        /// 料盒更新状态
        /// </summary>
        public bool IsCassetteUpdated
        {
            get => _isCassetteUpdated;
            set
            {
                if (_isCassetteUpdated != value)
                {
                    _isCassetteUpdated = value;
                    OnPropertyChanged(nameof(IsCassetteUpdated));
                }
            }
        }

        /// <summary>
        /// 料盒内各层晶圆状态
        /// </summary>
        public List<FloorStatus> CassetteFloorStatusCollection { get; private set; }

        private int _layerCount;

        /// <summary>
        /// 料盒层数
        /// </summary>
        public int CassetteLayerCount => _layerCount;

        /// <summary>
        /// 当前处于上料状态的晶圆层号归属
        /// </summary>
        public int LoadIndex { get; private set; }

        //正则表达式筛选PLC变量
        private string _cassetteInfoPropertyStr = string.Empty;
        private string _cassetteInfoPattern = @"^(?<structName>\w+)_(?<index>\d+)?";

        private ProcessTempData _processTempData;

        /// <summary>
        /// intialize function
        /// </summary>
        public CassetteControl()
        {
            _processTempData = IoC.Get<ProcessTempData>();

            CassetteFloorStatusCollection = new List<FloorStatus>();

            //构造函数中增加状态初始化
            IsCassetteUpdated = OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_0;
            _layerCount = (int)OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.Recipe_5;

            Match cassetteAPatternInfo = Regex.Match(nameof(OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.Data_0), _cassetteInfoPattern);
            _cassetteInfoPropertyStr = cassetteAPatternInfo.Result("${structName}");
        }

        /// <summary>
        /// 初始化料盒状态
        /// </summary>
        public void Initialize()
        {
            IsCassetteUpdated = OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_0;
            _layerCount = (int)OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.Recipe_5;

            //初始化料盒状态显示
            CassetteFloorStatusCollection.Clear();

            if (_layerCount == 0 || _layerCount > 25)
            {
                _layerCount = 13;
            }

            for (int i = 0; i < _layerCount; i++)
            {
                string propertyName = string.Format("Data_{0}", i + 1);
                float propertyValue = (float)OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.GetProperty(propertyName);
                FloorStatus floorStatus = (FloorStatus)propertyValue;
                CassetteFloorStatusCollection.Add(floorStatus);
            }
        }

        /// <summary>
        /// 挂接对于PLC信号的状态监控
        /// </summary>
        public void AttachStatusMonitor()
        {
            OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.PropertyChanged -= SDC_DATA_Struct_Block_PropertyChanged;
            OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.PropertyChanged += SDC_DATA_Struct_Block_PropertyChanged;

            OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.PropertyChanged -= SDC_PARA_Struct_Block_PropertyChanged;
            OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.PropertyChanged += SDC_PARA_Struct_Block_PropertyChanged;
        }

        /// <summary>
        /// 拆离对于PLC信号的状态监控
        /// </summary>
        public void DetachStatusMonitor()
        {
            OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.PropertyChanged -= SDC_DATA_Struct_Block_PropertyChanged;
            OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.PropertyChanged -= SDC_PARA_Struct_Block_PropertyChanged;
        }

        private void SDC_PARA_Struct_Block_PropertyChanged(object sender, System.ComponentModel.PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.Recipe_5))
            {
                _layerCount = (int)OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.Recipe_5;

                RefreshLayerNums?.Invoke(_layerCount);
            }
        }

        private void SDC_DATA_Struct_Block_PropertyChanged(object sender, System.ComponentModel.PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_0))
            {
                IsCassetteUpdated = OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_0;
            }
            else if (e.PropertyName.Contains(_cassetteInfoPropertyStr))
            {
                Match m = Regex.Match(e.PropertyName, _cassetteInfoPattern);

                string indexStr = m.Result("${index}");

                if (int.TryParse(indexStr, out int result))
                {
                    if (result >= DATASTRUCTOFFSET && result < _layerCount + DATASTRUCTOFFSET)
                    {
                        if (JudgeWaferLoadStatus(result - 1))
                        {
                            LoadIndex = result;
                        }

                        if (CassetteFloorStatusCollection.Count >= _layerCount)
                        {
                            string propertyName = string.Format("Data_{0}", result);
                            float propertyValue = (float)OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.GetProperty(propertyName);
                            FloorStatus floorStatus = (FloorStatus)propertyValue;

                            CassetteFloorStatusCollection[result - 1] = floorStatus;

                            //更新各工站状态
                            RefreshStationStatus();

                            RefreshCassetteFloorStatus?.Invoke(result, floorStatus);
                        }
                    }
                }
            }
        }

        /// <summary>
        /// 判定此晶圆是否为上料状态
        /// </summary>
        /// <param name="index">此晶圆层号归属</param>
        /// <returns>true:当前晶圆处于上料状态 false:当前晶圆未处于上料状态</returns>
        private bool JudgeWaferLoadStatus(int index)
        {
            if (CassetteFloorStatusCollection.Count > index && index != -1)
            {
                FloorStatus lastStatus = CassetteFloorStatusCollection[index];

                string propertyName = string.Format("Data_{0}", index + 1);
                float propertyValue = (float)OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.GetProperty(propertyName);
                FloorStatus newStatus = (FloorStatus)propertyValue;

                if (lastStatus != FloorStatus.加工完成 && newStatus == FloorStatus.加工完成)
                {
                    LogService.LogInfoProcess($"Unload,{index + 1}");
                }

                if (lastStatus == FloorStatus.有料片 && newStatus == FloorStatus.拉料中)
                {
                    LogService.LogInfoProcess($"Load,{index + 1}");

                    return true;
                }


                return false;
            }

            return false;
        }

        /// <summary>
        /// 更新各工站状态
        /// </summary>
        private void RefreshStationStatus()
        {
            FloorStatus floorStatus = CassetteFloorStatusCollection.Find(w => w >= FloorStatus.拉料中 && w < FloorStatus.下料吸盘);

            if (floorStatus != FloorStatus.未选择)
            {
                _processTempData.TransportPartStatus = floorStatus.ToString();
            }

            floorStatus = CassetteFloorStatusCollection.Find(w => w >= FloorStatus.切割中 && w < FloorStatus.切割对位中);

            if (floorStatus != FloorStatus.未选择)
            {
                _processTempData.CuttingPartStatus = floorStatus.ToString();
            }

            floorStatus = CassetteFloorStatusCollection.Find(w => w >= FloorStatus.清洗中 && w <= FloorStatus.清洗完成);

            if (floorStatus != FloorStatus.未选择)
            {
                _processTempData.CleanPartStatus = floorStatus.ToString();
            }

            floorStatus = CassetteFloorStatusCollection.Find(w => w >= FloorStatus.回料中);

            if (floorStatus != FloorStatus.未选择)
            {
                _processTempData.TransportPartStatus = floorStatus.ToString();
            }


            if( CassetteFloorStatusCollection.All(w => w <= FloorStatus.未选择))
            {
                _processTempData.CuttingPartStatus = "待机中";
                _processTempData.CleanPartStatus = "待机中";
                _processTempData.TransportPartStatus = "待机中";
            }
        }

        public IEnumerable<bool> GetSlotMappingData()
        {
            var noStatusList = new List<FloorStatus>() {
                FloorStatus.未选择,
                FloorStatus.无料片,
                FloorStatus.错层,
                FloorStatus.叠片
            };
            return this.CassetteFloorStatusCollection.Select(p => !noStatusList.Contains(p));
        }
    }

    public enum FloorStatus
    {
        待扫描 = -1,
        未选择 = 0,
        有料片,
        无料片,
        错层,
        拉料中,
        导轨上,
        清洗等待,
        上料吸盘,
        下料吸盘,
        等待UV,
        切割中,
        切割完成,
        切割对位中,
        清洗中,
        清洗完成,
        回料中,
        检测盘,
        UV层,
        加工完成,
        异常料片,
        取消加工,
        叠片
    }
}
