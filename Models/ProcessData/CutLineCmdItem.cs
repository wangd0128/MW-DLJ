using Maxwell.SemiFramework.SecsGem;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace MXSDC2023.Models.ProcessData
{
    /// <summary>
    /// 切割指令数据
    /// </summary>
    public class CutLineCmdItem : ICloneable
    {
        /// <summary>
        /// 是否需要切割暂停进行检测
        /// (执行Kerf或 Target 或 Ncs 或磨刀)
        /// </summary>
        public bool IsNeedCheck
        {
            get
            {
                return this.Z1Info.Enable &&
                    (this.Z1Info.KerfCheckEnable || this.Z1Info.TargetCheckEnable || this.Z1Info.NCSEnable || this.Z1Info.SharpenEnable) ||
                       this.Z2Info.Enable &&
                    (this.Z2Info.KerfCheckEnable || this.Z2Info.TargetCheckEnable || this.Z2Info.NCSEnable || this.Z2Info.SharpenEnable) ||
                        IndexCheck;
            }
        }

        /// <summary>
        /// 是否需要切割暂停进行Kerf/Target检测
        /// (执行Kerf或 Target)
        /// </summary>
        public bool IsNeedKerfCheck
        {
            get
            {
                return this.Z1Info.Enable &&
                    (this.Z1Info.KerfCheckEnable || this.Z1Info.TargetCheckEnable) ||
                       this.Z2Info.Enable &&
                    (this.Z2Info.KerfCheckEnable || this.Z2Info.TargetCheckEnable);
            }
        }

        /// <summary>
        /// 是否需要切割暂停进行视觉相关检测
        /// </summary>
        public bool IsNeedVisionCheck
        {
            get
            {
                return this.Z1Info.Enable &&
                    (this.Z1Info.KerfCheckEnable || this.Z1Info.TargetCheckEnable) ||
                       this.Z2Info.Enable &&
                    (this.Z2Info.KerfCheckEnable || this.Z2Info.TargetCheckEnable) ||
                        IndexCheck;
            }
        }

        /// <summary>
        /// 需要执行数据清除
        /// </summary>
        public bool IsNeedClearData { get; set; } = false;

        /// <summary>
        /// Z1刀加工信息
        /// </summary>
        public CutLineBladeData Z1Info { get; set; } = new CutLineBladeData();

        /// <summary>
        /// Z2刀加工信息
        /// </summary>
        public CutLineBladeData Z2Info { get; set; } = new CutLineBladeData();

        /// <summary>
        /// 短切完成标识
        /// </summary>
        public bool IsKerfZ2Finished { get; set; } = false;


        /// <summary>
        /// 标识当前指令是否是短切指令
        /// 若短切时开启预切割，仍然按照短切的速度执行
        /// </summary>
        public bool IsShortCutCmd { get; set; } = false;

        /// <summary>
        /// 是否是基准线校准
        /// </summary>
        public bool IsBaseLineCalib { get; set; } = false;

        #region 位置信息

        private float speed = 0.0f;
        /// <summary>
        /// 设定切割速度
        /// </summary>
        public float Speed { get { return this.speed; } set { this.speed = value; } }

        private float defaultSpeed = 0.0f;
        /// <summary>
        /// 设定切割速度（防止预切割设置速度后，关闭预切割后速度无法恢复）
        /// </summary>
        public float DefaultSpeed { get { return this.defaultSpeed; } set { this.defaultSpeed = value; } }

        #endregion

        #region 状态

        /// <summary>
        /// 人工强制设定Kerf
        /// </summary>
        [XmlIgnore]
        [CimIgnore]
        public bool ForceKerf { get; set; } = false;

        /// <summary>
        /// 是否已经发送
        /// </summary>
        public bool IsSend { get; set; } = false;

        /// <summary>
        /// 重复下发切割数据
        /// </summary>
        public bool ReSend { get; set; } = false;

        /// <summary>
        /// 重新更新切割速度（与重新下发切割数据相区分，主要用于处理重新下发数据导致预切割执行速度段数量异常）
        /// </summary>
        public bool ReSendSpeed { get; set; } = false;

        /// <summary>
        /// 当前指令内容是否正在执行
        /// </summary>
        public bool IsExecuting
        {
            get
            {
                if (this.Z1Info.Enable || this.Z2Info.Enable)
                {
                    if (!this.Z1Info.Enable)
                    {
                        return this.Z2Info.IsExecuting;
                    }
                    else if (!this.Z2Info.Enable)
                    {
                        return this.Z1Info.IsExecuting;
                    }
                    else
                    {
                        return this.Z1Info.IsExecuting && this.Z2Info.IsExecuting;
                    }
                }
                else
                {
                    return false;
                }


            }
        }

        /// <summary>
        /// 是否执行完成
        /// </summary>
        public bool IsFinished
        {
            get
            {
                if (this.Z1Info.Enable || this.Z2Info.Enable)
                {
                    if (!this.Z1Info.Enable)
                    {
                        return this.Z2Info.IsFinished;
                    }
                    else if (!this.Z2Info.Enable)
                    {
                        return this.Z1Info.IsFinished;
                    }
                    else
                    {
                        return this.Z1Info.IsFinished && this.Z2Info.IsFinished;
                    }
                }
                else
                {
                    return false;
                }
            }

        }

        /// <summary>
        /// 是否执行Index检测
        /// </summary>
        public bool IndexCheck { get; internal set; } = false;

        /// <summary>
        /// 磨刀后是否需要进行首刀检测
        /// </summary>
        public bool IsNeedCheckAfterSharpen { get; set; } = false;

        /// <summary>
        /// 用于标识当前切割指令为当前切割道最后一刀切割指令
        /// </summary>
        public bool IsLastCmd { get; set; } = false;

        /// <summary>
        /// 更新切割速度
        /// </summary>
        public bool IsNeedUpdateSpeed { get; set; } = false;

        /// <summary>
        /// 更新刀高
        /// </summary>
        public bool IsNeedUpdateZ1Height { get; set; } = false;

        /// <summary>
        /// 更新刀高
        /// </summary>
        public bool IsNeedUpdateZ2Height { get; set; } = false;

        /// <summary>
        /// SubIndex多段切割时 段Id
        /// </summary>
        public int PhaseIndex { get; set; } = -1;

        #endregion

        /// <summary>
        /// 克隆对象
        /// </summary>
        /// <returns>复制的对象</returns>
        public object Clone()
        {
            var clone = this.MemberwiseClone() as CutLineCmdItem;
            clone.Z1Info = this.Z1Info.Clone() as CutLineBladeData;
            clone.Z2Info = this.Z2Info.Clone() as CutLineBladeData;
            return clone;
        }
    }

    /// <summary>
    /// 刀的指令
    /// </summary>
    public class CutLineBladeData : ICloneable
    {
        /// <summary>
        /// 切割位置id
        /// </summary>
        public int Id { get; set; } = -1;

        /// <summary>
        /// 切割Index，标识当前为第几刀（用于SubIndex模式下的单步进重复切割判断）
        /// </summary>
        public int CutIndex { get; set; } = -1;

        /// <summary>
        /// 用来存放半自动切割生成切割数据后Id重置之前的旧Id，以便在切割动画更新时找到对应的切割道index
        /// </summary>
        public int OldId { get; set; } = -1;

        /// <summary>
        /// 是否实切
        /// </summary>
        public bool Enable { get; set; } = false;

        /// <summary>
        /// 是否需要发送PLC
        /// </summary>
        public bool IsNeedSend { get; set; } = false;

        /// <summary>
        /// 是否执行中
        /// </summary>
        public bool IsExecuting { get; set; } = false;

        /// <summary>
        /// 是否执行完成
        /// </summary>
        public bool IsFinished { get; set; } = false;

        private bool _kerfCheck = false;

        /// <summary>
        /// 刀切完后是否需要视觉检测
        /// </summary>
        public bool KerfCheckEnable { get { return this._kerfCheck; } set { this._kerfCheck = value; } }

        private bool _ncsEnable = false;

        /// <summary>
        /// 当前刀是否执行非接触式测高
        /// </summary>
        public bool NCSEnable { get { return this._ncsEnable; } set { this._ncsEnable = value; } }

        private bool sharpenEnable = false;

        /// <summary>
        /// 是否需要磨刀
        /// </summary>
        public bool SharpenEnable { get { return this.sharpenEnable; } set { this.sharpenEnable = value; } }

        private bool _targetCheckEnable = false;

        /// <summary>
        /// 刀是否执行目标位置修正
        /// </summary>
        public bool TargetCheckEnable { get { return this._targetCheckEnable; } set { this._targetCheckEnable = value; } }

        private float _moveStartX = 0.0f;

        /// <summary>
        /// 开始移动位置X
        /// </summary>
        public float MoveStartX { get { return this._moveStartX; } set { this._moveStartX = value; } }

        private float _moveStopX = 0.0f;

        /// <summary>
        /// 结束移动位置X
        /// </summary>
        public float MoveStopX { get { return this._moveStopX; } set { this._moveStopX = value; } }

        private float _cuttingStartX = 0.0f;

        /// <summary>
        /// 切割开始位置X
        /// </summary>
        public float CuttingStartX { get { return this._cuttingStartX; } set { this._cuttingStartX = value; } }

        private float _cuttingStopX = 0.0f;

        /// <summary>
        /// 切割结束位置X
        /// </summary>
        public float CuttingStopX { get { return this._cuttingStopX; } set { this._cuttingStopX = value; } }

        private float _angle = 0;

        /// <summary>
        /// 切割角度
        /// </summary>
        public float Angle { get => this._angle; set { this._angle = value; } }

        private float y = 0.0f;

        /// <summary>
        /// 当前刀的y轴坐标
        /// </summary>
        public float Y { get { return this.y; } set { this.y = value; } }

        private float z = 3.0f;

        /// <summary>
        /// 当前刀的z轴坐标
        /// </summary>
        public float Z { get { return this.z; } set { this.z = value; } }

        /// <summary>
        /// 设定切割高度
        /// (记录显示使用)
        /// </summary>
        public double Z_PV { get; set; } = 0;

        /// <summary>
        /// 切割道位置补偿值(注意不是切割位置)
        /// </summary>
        public double TargetOffset { get; set; } = 0;

        /// <summary>
        /// 切痕检测位置补偿
        /// </summary>
        public double KerfOffset { get; set; } = 0;

        /// <summary>
        /// 切割位置手动调整标识
        /// </summary>
        public bool IsTargetManualAdjust { get; set; } = false;

        /// <summary>
        /// 基准线手动调整标识
        /// </summary>
        public bool IsKerfManualAdjust { get; set; } = false;

        /// <summary>
        /// 需要执行预切割
        /// </summary>
        public bool IsNeedRePreCut { get; set; } = false;

        /// <summary>
        /// 需要重新执行预切割 Item1:开启预切割 Item2:关闭预切割
        /// </summary>        
        public Tuple<bool, bool> IsNeedControlPreCut { get; set; } = new Tuple<bool, bool>(false, false);

        /// <summary>
        /// 需要执行短切切痕检测（针对Z1 Z2检测模式设置不同时区分）
        /// </summary>
        public bool IsTwiceKerfCheck { get; set; } = false;

        /// <summary>
        /// 当前切割指令为当前切割道最后一道
        /// </summary>
        public bool IsLastCmd { get; set; } = false;

        /// <summary>
        /// 克隆
        /// </summary>
        /// <returns>副本实例</returns>
        public object Clone()
        {
            return this.MemberwiseClone();
        }
    }
}
