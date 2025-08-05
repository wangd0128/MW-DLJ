using Maxwell.SemiFramework.Data.SemiTermDef;

using Maxwell.SemiFramework.SecsGem;
using MXSDC2023.BLL.Cim;
using MXSDC2023.Common;
using MXSDC2023.Models.EnumType;
using MXSDC2023.Models.Parameter.Recipe;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows;
using System.Xml.Serialization;

namespace MXSDC2023.Models.ProcessData
{
    /// <summary>
    /// cut process use data
    /// </summary>
    //[CimInclude]
    public class CutProcessData
    {
        #region Properties

        /// <summary>
        /// 读写安全锁
        /// </summary>
        private static object _safeLock = new object();
        private RoundData _cutShape = new RoundData();

        /// <summary>
        /// shape
        /// </summary>
        public RoundData CutShape { get => _cutShape; set { _cutShape = value; } }

        #region state

        /// <summary>
        /// 指示当前片是否对位完成 todo:真空破后清除此标志
        /// </summary>
        public bool IsWaferAlignOk { get; set; }

        /// <summary>
        /// 当前加工第几片产品
        /// </summary>
        public int CurrentProductId { get; set; } = 1;

        /// <summary>
        /// 整个设备从进行加工计数开始累计加工了多少片产品（用于处理部分工艺频率检测需求）
        /// </summary>
        public int TotalProductCount { get; set; } = 0;

        /// <summary>
        /// 上一次切割
        /// </summary>
        public EChannelType? LastChannel { get; set; } = null;
        #endregion

        private List<CHCutlineData> _channelDataLst = new List<CHCutlineData>();

        /// <summary>
        ///  channel data
        /// </summary>
        public List<CHCutlineData> ChannelDataDicLst
        {
            get => _channelDataLst;
            set { _channelDataLst = value; }
        }

        private List<CHAlignData> _channelAlignDataList = new List<CHAlignData>();

        /// <summary>
        /// channel align data(新增此数据结构解决全自动流程未生成切割道首刀切割位置被覆盖的问题)
        /// </summary>
        public List<CHAlignData> ChannelAlignDataList
        {
            get => _channelAlignDataList;
            set { _channelAlignDataList = value; }
        }

        /// <summary>
        /// 获取切割通道数据
        /// </summary>
        /// <param name="eChannelType">通道类型</param>
        /// <returns>对应通道数据</returns>
        public CHCutlineData GetCHCutlineData(EChannelType eChannelType)
        {
            var cutLine = ChannelDataDicLst.Find(i => i.ChannelType.Equals(eChannelType));
            return cutLine == null
                ? throw new Exception($"未找到CH:{eChannelType}的通道数据,当前集合:{string.Join(",", ChannelDataDicLst.Select(i => i.ChannelType))}.")
                : cutLine;
        }

        /// <summary>
        /// 清除切割数据(重新开始切割的时候)
        /// </summary>
        public void ClearCHCutlineData()
        {
            ChannelDataDicLst.Clear();
        }

        /// <summary>
        /// 更新切割通道数据
        /// </summary>
        /// <param name="cutOrSharpen">切割/磨刀</param>
        /// <param name="cHCutlineData">通道数据</param>
        public void UpdateCHCutlineData(bool cutOrSharpen, CHCutlineData cHCutlineData)
        {
            var cutLine = ChannelDataDicLst.Find(i => i.ChannelType.Equals(cHCutlineData.ChannelType));
            LogService.LogDebugInfo($"cutOrSharpen:{cutOrSharpen},cutLineIsNull:{cutLine == null},CH:{cHCutlineData.ChannelType},数据已更新!");

            if (cutOrSharpen || cutLine is null)
            {
                if (cutLine != null)
                {
                    ChannelDataDicLst.Remove(cutLine);
                }

                ChannelDataDicLst.Add(cHCutlineData);
            }
            else
            {
                cutLine.ChannelType = cHCutlineData.ChannelType;
                cutLine.SharpenData = cHCutlineData.SharpenData;
            }
        }

        /// <summary>
        /// 更新对位首刀切割位置数据
        /// </summary>
        /// <param name="channelType">晶圆编号</param>
        /// <param name="firstCutlinePt">首刀切割位置</param>
        public void UpdateCHAlignData(EChannelType channelType, Point firstCutlinePt)
        {
            var channelAlignData = ChannelAlignDataList.Find(w => w.ChannelType == channelType);

            if (channelAlignData == null)
            {
                ChannelAlignDataList.Add(new CHAlignData()
                { 
                    ChannelType = channelType,
                    FirstCutlineX = firstCutlinePt.X,
                    FirstCutlineY = firstCutlinePt.Y,
                });
            }
            else
            {
                channelAlignData.FirstCutlineX = firstCutlinePt.X;
                channelAlignData.FirstCutlineY = firstCutlinePt.Y;
            }
        }

        private List<Point> _edgePixelPoints = new List<Point>();

        /// <summary>
        /// edge calibration result(extend property)
        /// </summary>
        public List<Point> EdgePixelPoints
        {
            get => _edgePixelPoints;
            set { if (_edgePixelPoints != value) { _edgePixelPoints = value; } }
        }

        private double _z1Height = 0;

        /// <summary>
        /// Z1 sharpen height
        /// </summary>
        public double Z1Height { get => _z1Height; set { _z1Height = value; } }

        private double _z2Height = 0;

        /// <summary>
        /// Z2 sharpen height
        /// </summary>
        public double Z2Height { get => _z2Height; set { _z2Height = value; } }

        private double _cutSpeed = 0;

        /// <summary>
        /// cut speed value
        /// </summary>
        public double CutSpeed { get => _cutSpeed; set { _cutSpeed = value; } }

        /// <summary>
        /// 应用的切割方式
        /// </summary>
        public CutMethod CutMethod { get; set; } = CutMethod.Z1;

        /// <summary>
        /// 应用切割模式
        /// </summary>
        public CutMode CutMode { get; set; } = CutMode.Sub_Index;

        /// <summary>
        /// 应用切割方向
        /// </summary>
        public CutDirection CutDirection { get; set; } = CutDirection.Front;
      
        public RecipeInfoItem LastRecipeInfoItem { get; set; } = null;

        /// <summary>
        /// 应用切割通道顺序
        /// </summary>
        public List<EChannelType> CutOrderChList { get; set; }

        /// <summary>
        /// 当前切割使用的加工模式
        /// </summary>
        public ProcessOpType ProcessOpType { get; set; } = ProcessOpType.AutoCut;

        /// <summary>
        /// 当前Sub_IndexItem参数
        /// </summary>
        public Sub_IndexItem Sub_IndexItem { get; set; } = null;

        /// <summary>
        /// 指示当前片是否切割完成
        /// </summary>
        [XmlIgnore]
        public bool IsCurrentWaferCutFinish
        {
            get
            {
                return !ChannelDataDicLst.Exists(r => !r.CutFinished);
            }
            private set { } //新增Set方法防止CopyValue时程序异常
        }

        /// <summary>
        /// 当前片切割完成的cH
        /// </summary>
        [XmlIgnore]
        public List<EChannelType> CutFinishChList
        {
            get => ChannelDataDicLst.Where(r => r.CutFinished).Select(r => r.ChannelType).ToList();
            private set { } //新增Set方法防止CopyValue时程序异常
        }

        /// <summary>
        /// 下料检查
        /// 切割中发生破刀并跳过当前刀，加工结束需要检查产品
        /// </summary>
        [XmlIgnore]
        [CimIgnore]
        public bool UnloadCheck { get; internal set; } = false;

        /// <summary>
        /// 之前使用配方名
        /// </summary>
        public string RecipeName { get; set; } = string.Empty;

        /// <summary>
        /// 全自动开始加工时间
        /// </summary>
        public DateTime ProcessStartTime { get; set; } = DateTime.Now;

        /// <summary>
        /// 低倍角度调整中心偏移量
        /// </summary>
        public Point LowAngleCalibOffset { get; set; } = new Point(0, 0);


        private string barcodeString = string.Empty;
        /// <summary>
        /// 扫码结果持久化数据
        /// </summary>
        //[CimInclude("frameID")]
        public string BarcodeString { 
            get { return barcodeString; } 
            set {
                if (barcodeString != value)
                {
                    barcodeString = value;
                    CimReport.Instance.SVIDPropertyReport(this, nameof(BarcodeString));
                }
            } 
        } 

        /// <summary>
        /// 用于标识是否为软件闪退/
        /// </summary>
        public bool IsNormalExit { get; set; }

        #endregion

        /// <summary>
        /// 写入切割数据
        /// </summary>
        public void Write()
        {
            lock (_safeLock)
            {
                string path = System.IO.Path.Combine(Environment.CurrentDirectory, "WaferCutData");
                if (!Directory.Exists(path))
                {
                    Directory.CreateDirectory(path);
                }

                path = System.IO.Path.Combine(path, "CutProcessData.xml");
                FileHelper.WriteXML(this, path);
            }
        }

        /// <summary>
        /// 读取切割数据
        /// </summary>
        public void Read()
        {
            lock (_safeLock)
            {
                string path = System.IO.Path.Combine(Environment.CurrentDirectory, "WaferCutData", "CutProcessData.xml");
                if (File.Exists(path))
                {
                    this.CopyValue(FileHelper.ReadXML<CutProcessData>(path));
                }
            }
        }
    }

    /// <summary>
    /// cut line data in CH
    /// </summary>
    [Serializable]
    public class CHCutlineData
    {
        private EChannelType _channelType = EChannelType.CH1;

        /// <summary>
        /// channel type
        /// </summary>
        public EChannelType ChannelType { get => _channelType; set { _channelType = value; } }

        private double _firstLineY = 0;

        /// <summary>
        /// first cut line y
        /// </summary>
        public double FirstLineY { get => _firstLineY; set { _firstLineY = value; } }

        private double _firstLineX = 0;

        /// <summary>
        /// first cut line x
        /// </summary>
        public double FirstLineX { get => _firstLineX; set { _firstLineX = value; } }

        #region state

        /// <summary>
        /// 当前切割刀第几条切割指令
        /// </summary>
        public int CutLineIndex { get; set; } = 0;

        /// <summary>
        /// 是否已经开始切割
        /// </summary>
        public bool CutStart { get; set; } = false;

        private bool _cutFinished = false;

        /// <summary>
        /// current CH cut finished
        /// </summary>
        public bool CutFinished { get => _cutFinished; set { _cutFinished = value; } }

        /// <summary>
        /// 已经进行过切割指令转换
        /// </summary>
        public bool IsCutDataConvertered { get; set; } = false;

        #endregion

        private List<CutLineItem> _cutlines = new List<CutLineItem>();

        /// <summary>
        /// selecte ch cut data
        /// </summary>
        public List<CutLineItem> Cutlines
        {
            get { return _cutlines; }
            set { if (_cutlines != value) { _cutlines = value; } }
        }


        private List<CutLineItem> _fullData = new List<CutLineItem>();

        /// <summary>
        /// selecte ch cut data
        /// </summary>
        public List<CutLineItem> FullData
        {
            get { return _fullData; }
            set { if (_fullData != value) { _fullData = value; } }
        }

        /// <summary>
        /// 磨刀数据(临时)
        /// </summary>
        [XmlIgnore]
        [CimIgnore]
        public List<CutLineItem> SharpenData { get; set; } = new List<CutLineItem>();
    }

    /// <summary>
    /// one line data
    /// </summary>
    public class CutLineItem : ICloneable
    {
        #region extend state

        /// <summary>
        /// 切割道上特征点位置
        /// </summary>
        [XmlIgnore]
        [CimIgnore]
        public CutLineMarkPoint MarkPoint { get; set; } = new CutLineMarkPoint();

        /// <summary>
        /// execute target or kerf
        /// </summary>
        public bool IsNeedTargetOrKerf
        {
            get => _needTargetOrKerf;
            set { _needTargetOrKerf = value; }
        }

        private bool _z1CutFinished = false;
        /// <summary>
        /// z1 cut finished
        /// </summary>
        public bool Z1CutFinished
        {
            get => _z1CutFinished;
            set { _z1CutFinished = value; }
        }

        private bool _z2CutFinished = false;
        /// <summary>
        /// z2 cut finished
        /// </summary>
        public bool Z2CutFinished
        {
            get => _z2CutFinished;
            set { _z2CutFinished = value; }
        }

        private bool _z1CutExcuting = false;
        /// <summary>
        /// Z1切割触发中
        /// </summary>
        public bool Z1CutExcuting
        {
            get => _z1CutExcuting;
            set { _z1CutExcuting = value; }
        }

        private bool _z2CutExcuting = false;

        /// <summary>
        /// Z2切割触发中
        /// </summary>
        public bool Z2CutExcuting
        {
            get => _z2CutExcuting;
            set { _z2CutExcuting = value; }
        }
        #endregion

        private int _id = 0;

        /// <summary>
        /// data index
        /// </summary>
        public int Id
        {
            get => _id;
            set { _id = value; }
        }

        private int _oldId = 0;

        /// <summary>
        /// 用来存放半自动切割生成切割数据后Id重置之前的旧Id，以便在切割动画更新时找到对应的切割道index
        /// </summary>
        public int OldId
        {
            get => _oldId;
            set { _oldId = value; }
        }

        private double _moveStartX = 0;

        /// <summary>
        /// move start position
        /// </summary>
        public double MoveStartX
        {
            get => _moveStartX; set { _moveStartX = value; }
        }

        private double _cutStartX = 0;

        /// <summary>
        /// cut start position
        /// </summary>
        public double CutStartX
        {
            get => _cutStartX;
            set { _cutStartX = value; }
        }

        private double _cutEndX = 0;

        /// <summary>
        /// cut end position
        /// </summary>
        public double CutEndX
        {
            get => _cutEndX;
            set { _cutEndX = value; }
        }

        private double _moveEndX = 0;

        /// <summary>
        /// move end position
        /// </summary>
        public double MoveEndX { get => _moveEndX; set { _moveEndX = value; } }

        private double _cutY = 0;

        /// <summary>
        ///  y position( high camera)
        /// </summary>
        public double VisionY
        {
            get => _cutY;
            set
            {
                _cutY = value;
            }
        }

        public double GetVisionY(bool isZ1 )
        {
            return this.VisionY + (isZ1 ? this.Z1TargetOffset : this.Z2TargetOffset);
        }

        //只有开启切割位置单独调整时候才会应用该补偿参数
        public double Z1TargetOffset { get; set; }
        //只有开启切割位置单独调整时候才会应用该补偿参数
        public double Z2TargetOffset { get; set; }

        private double _angle = 0;

        /// <summary>
        /// angle
        /// </summary>
        public double Angle { get { return this._angle; } set { this._angle = value; } }

        /// <summary>
        /// middle x position
        /// </summary>
        [XmlIgnore]
        public double MiddleX { get => (_cutStartX + _cutEndX) / 2.0; }

        private bool _needTargetOrKerf = false;

        private double _speed = 0;

        /// <summary>
        /// cut speed
        /// </summary>
        public double Speed
        {
            get => _speed;
            set { _speed = value; }
        }

        /// <summary>
        /// 子磨刀台扩展
        /// </summary>
        public double Z { get; set; } = 0;

        #region SubIndex扩展
        /// <summary>
        /// SubIndex模式缓存参数
        /// </summary>
        public List<SubIndexExtendData> SubIndexSegParas { get; set; }= new List<SubIndexExtendData>();

        #endregion

        public CutLineItem()
        {
        }

        /// <summary>
        /// initialize function
        /// </summary>
        /// <param name="id">cut line index from 0</param>
        public CutLineItem(int id) 
            : this()
        {
            this.Id = id;
        }

        /// <summary>
        /// 拷贝对象
        /// </summary>
        /// <returns>对象副本</returns>
        public object Clone()
        {
            var cloneData = this.MemberwiseClone() as CutLineItem;
            cloneData.MarkPoint = this.MarkPoint.Clone() as CutLineMarkPoint;
            cloneData.SubIndexSegParas = new List<SubIndexExtendData>(this.SubIndexSegParas.Select(r=>r).ToArray());
            return cloneData;
        }
    }

    /// <summary>
    /// SubIndex模式下切割道扩展数据
    /// </summary>
    public struct SubIndexExtendData
    {
        /// <summary>
        /// Z1高度
        /// </summary>
        public double Z1Hight { get; set; }

        /// <summary>
        /// Z2高度
        /// </summary>
        public double Z2Hight { get; set; }

        /// <summary>
        /// 切割速度
        /// </summary>
        public double Speed { get; set; }

        /// <summary>
        /// 切割数量
        /// </summary>
        public int Count { get; set; }
    }

    /// <summary>
    /// round shape
    /// </summary>
    public class RoundData
    {

        private Point _center = new Point();

        /// <summary>
        /// center point value
        /// </summary>
        public Point Center { get => _center; set { _center = value; } }

        private double _radius = 0;
        /// <summary>
        /// radius
        /// </summary>
        public double Radius { get => _radius; set { _radius = value; } }
    }

    /// <summary>
    /// 当前CH对位数据
    /// </summary>
    public class CHAlignData
    {
        /// <summary>
        /// 晶圆CH
        /// </summary>
        public EChannelType ChannelType { get; set; }

        /// <summary>
        /// 首刀切割位置X
        /// </summary>
        public double FirstCutlineX { get; set; }

        /// <summary>
        /// 首刀切割位置Y
        /// </summary>
        public double FirstCutlineY { get; set; }
    }
}
