using System.Collections.Generic;

namespace MaxWellData
{
   public class SDC_STATUS_Struct_Block : BaseOrmonData
   {
            bool _running;      
            /// <summary>
            /// 运转中标识
            /// </summary>
            public bool Running
            {
                get
                {
                    return _running;
                }
                set
                {
                    if(_running != value)
                    {  
                        _running = value;
                        OnPropertyChanged("Running");
                    }
                }
            }

            bool _manual;      
            /// <summary>
            /// 手动模式标识
            /// </summary>
            public bool Manual
            {
                get
                {
                    return _manual;
                }
                set
                {
                    if(_manual != value)
                    {  
                        _manual = value;
                        OnPropertyChanged("Manual");
                    }
                }
            }

            bool _auto;      
            /// <summary>
            /// 自动模式标识
            /// </summary>
            public bool Auto
            {
                get
                {
                    return _auto;
                }
                set
                {
                    if(_auto != value)
                    {  
                        _auto = value;
                        OnPropertyChanged("Auto");
                    }
                }
            }

            bool _stop;      
            /// <summary>
            /// 停止中标识
            /// </summary>
            public bool Stop
            {
                get
                {
                    return _stop;
                }
                set
                {
                    if(_stop != value)
                    {  
                        _stop = value;
                        OnPropertyChanged("Stop");
                    }
                }
            }

            bool _pause;      
            /// <summary>
            /// 暂停中标志
            /// </summary>
            public bool Pause
            {
                get
                {
                    return _pause;
                }
                set
                {
                    if(_pause != value)
                    {  
                        _pause = value;
                        OnPropertyChanged("Pause");
                    }
                }
            }

            bool _homing;      
            /// <summary>
            /// 原点回归中
            /// </summary>
            public bool Homing
            {
                get
                {
                    return _homing;
                }
                set
                {
                    if(_homing != value)
                    {  
                        _homing = value;
                        OnPropertyChanged("Homing");
                    }
                }
            }

            bool _homed;      
            /// <summary>
            /// 原点完成标识
            /// </summary>
            public bool Homed
            {
                get
                {
                    return _homed;
                }
                set
                {
                    if(_homed != value)
                    {  
                        _homed = value;
                        OnPropertyChanged("Homed");
                    }
                }
            }

            bool _warning;      
            /// <summary>
            /// 警告标识
            /// </summary>
            public bool Warning
            {
                get
                {
                    return _warning;
                }
                set
                {
                    if(_warning != value)
                    {  
                        _warning = value;
                        OnPropertyChanged("Warning");
                    }
                }
            }

            bool _alarm;      
            /// <summary>
            /// Alarm标识
            /// </summary>
            public bool Alarm
            {
                get
                {
                    return _alarm;
                }
                set
                {
                    if(_alarm != value)
                    {  
                        _alarm = value;
                        OnPropertyChanged("Alarm");
                    }
                }
            }

            bool _cutpause;      
            /// <summary>
            /// CutPause状态
            /// </summary>
            public bool CutPause
            {
                get
                {
                    return _cutpause;
                }
                set
                {
                    if(_cutpause != value)
                    {  
                        _cutpause = value;
                        OnPropertyChanged("CutPause");
                    }
                }
            }

            bool _cutstop;      
            /// <summary>
            /// CutStop状态
            /// </summary>
            public bool CutStop
            {
                get
                {
                    return _cutstop;
                }
                set
                {
                    if(_cutstop != value)
                    {  
                        _cutstop = value;
                        OnPropertyChanged("CutStop");
                    }
                }
            }

            bool _cutdone;      
            /// <summary>
            /// 切割完成
            /// </summary>
            public bool CutDone
            {
                get
                {
                    return _cutdone;
                }
                set
                {
                    if(_cutdone != value)
                    {  
                        _cutdone = value;
                        OnPropertyChanged("CutDone");
                    }
                }
            }

            bool _ncs1done;      
            /// <summary>
            /// NCS1测高完成
            /// </summary>
            public bool NCS1Done
            {
                get
                {
                    return _ncs1done;
                }
                set
                {
                    if(_ncs1done != value)
                    {  
                        _ncs1done = value;
                        OnPropertyChanged("NCS1Done");
                    }
                }
            }

            bool _ncs2done;      
            /// <summary>
            /// NCS2测高完成
            /// </summary>
            public bool NCS2Done
            {
                get
                {
                    return _ncs2done;
                }
                set
                {
                    if(_ncs2done != value)
                    {  
                        _ncs2done = value;
                        OnPropertyChanged("NCS2Done");
                    }
                }
            }

            bool _cs1done;      
            /// <summary>
            /// 主轴1接触式测高完成
            /// </summary>
            public bool CS1Done
            {
                get
                {
                    return _cs1done;
                }
                set
                {
                    if(_cs1done != value)
                    {  
                        _cs1done = value;
                        OnPropertyChanged("CS1Done");
                    }
                }
            }

            bool _cs2done;      
            /// <summary>
            /// 主轴2接触式测高完成
            /// </summary>
            public bool CS2Done
            {
                get
                {
                    return _cs2done;
                }
                set
                {
                    if(_cs2done != value)
                    {  
                        _cs2done = value;
                        OnPropertyChanged("CS2Done");
                    }
                }
            }

            bool _sharpen1done;      
            /// <summary>
            /// 主轴1磨刀板测高完成
            /// </summary>
            public bool Sharpen1Done
            {
                get
                {
                    return _sharpen1done;
                }
                set
                {
                    if(_sharpen1done != value)
                    {  
                        _sharpen1done = value;
                        OnPropertyChanged("Sharpen1Done");
                    }
                }
            }

            bool _sharpen2done;      
            /// <summary>
            /// 主轴2磨刀板测高完成
            /// </summary>
            public bool Sharpen2Done
            {
                get
                {
                    return _sharpen2done;
                }
                set
                {
                    if(_sharpen2done != value)
                    {  
                        _sharpen2done = value;
                        OnPropertyChanged("Sharpen2Done");
                    }
                }
            }

            bool _cleandone;      
            /// <summary>
            /// 清洗完成
            /// </summary>
            public bool CleanDone
            {
                get
                {
                    return _cleandone;
                }
                set
                {
                    if(_cleandone != value)
                    {  
                        _cleandone = value;
                        OnPropertyChanged("CleanDone");
                    }
                }
            }

            bool _loaddone;      
            /// <summary>
            /// 上料已完成
            /// </summary>
            public bool LoadDone
            {
                get
                {
                    return _loaddone;
                }
                set
                {
                    if(_loaddone != value)
                    {  
                        _loaddone = value;
                        OnPropertyChanged("LoadDone");
                    }
                }
            }

            bool _unloaddone;      
            /// <summary>
            /// 下料已完成
            /// </summary>
            public bool UnloadDone
            {
                get
                {
                    return _unloaddone;
                }
                set
                {
                    if(_unloaddone != value)
                    {  
                        _unloaddone = value;
                        OnPropertyChanged("UnloadDone");
                    }
                }
            }

            bool _xmotionconsent;      
            /// <summary>
            /// 载台X轴运动许可
            /// </summary>
            public bool XMotionConsent
            {
                get
                {
                    return _xmotionconsent;
                }
                set
                {
                    if(_xmotionconsent != value)
                    {  
                        _xmotionconsent = value;
                        OnPropertyChanged("XMotionConsent");
                    }
                }
            }

            bool _y1motionconsent;      
            /// <summary>
            /// Y1轴运动许可
            /// </summary>
            public bool Y1MotionConsent
            {
                get
                {
                    return _y1motionconsent;
                }
                set
                {
                    if(_y1motionconsent != value)
                    {  
                        _y1motionconsent = value;
                        OnPropertyChanged("Y1MotionConsent");
                    }
                }
            }

            bool _y2motionconsent;      
            /// <summary>
            /// Y2轴运动许可
            /// </summary>
            public bool Y2MotionConsent
            {
                get
                {
                    return _y2motionconsent;
                }
                set
                {
                    if(_y2motionconsent != value)
                    {  
                        _y2motionconsent = value;
                        OnPropertyChanged("Y2MotionConsent");
                    }
                }
            }

            bool _z1motionconsent;      
            /// <summary>
            /// Z1轴运动许可
            /// </summary>
            public bool Z1MotionConsent
            {
                get
                {
                    return _z1motionconsent;
                }
                set
                {
                    if(_z1motionconsent != value)
                    {  
                        _z1motionconsent = value;
                        OnPropertyChanged("Z1MotionConsent");
                    }
                }
            }

            bool _z2motionconsent;      
            /// <summary>
            /// Z2轴运动许可
            /// </summary>
            public bool Z2MotionConsent
            {
                get
                {
                    return _z2motionconsent;
                }
                set
                {
                    if(_z2motionconsent != value)
                    {  
                        _z2motionconsent = value;
                        OnPropertyChanged("Z2MotionConsent");
                    }
                }
            }

            short _z1cutgoingid;      
            /// <summary>
            /// Z1切割中ID
            /// </summary>
            public short Z1CutGoingID
            {
                get
                {
                    return _z1cutgoingid;
                }
                set
                {
                    if(_z1cutgoingid != value)
                    {  
                        _z1cutgoingid = value;
                        OnPropertyChanged("Z1CutGoingID");
                    }
                }
            }

            short _z2cutgoingid;      
            /// <summary>
            /// Z2切割中ID
            /// </summary>
            public short Z2CutGoingID
            {
                get
                {
                    return _z2cutgoingid;
                }
                set
                {
                    if(_z2cutgoingid != value)
                    {  
                        _z2cutgoingid = value;
                        OnPropertyChanged("Z2CutGoingID");
                    }
                }
            }

            short _z1cutfinishid;      
            /// <summary>
            /// Z1切割完成ID
            /// </summary>
            public short Z1CutFinishID
            {
                get
                {
                    return _z1cutfinishid;
                }
                set
                {
                    if(_z1cutfinishid != value)
                    {  
                        _z1cutfinishid = value;
                        OnPropertyChanged("Z1CutFinishID");
                    }
                }
            }

            short _z2cutfinishid;      
            /// <summary>
            /// Z2切割完成ID
            /// </summary>
            public short Z2CutFinishID
            {
                get
                {
                    return _z2cutfinishid;
                }
                set
                {
                    if(_z2cutfinishid != value)
                    {  
                        _z2cutfinishid = value;
                        OnPropertyChanged("Z2CutFinishID");
                    }
                }
            }

            bool _cutdatarequesta1;      
            /// <summary>
            /// A1切割数据请求
            /// </summary>
            public bool CutDataRequestA1
            {
                get
                {
                    return _cutdatarequesta1;
                }
                set
                {
                    if(_cutdatarequesta1 != value)
                    {  
                        _cutdatarequesta1 = value;
                        OnPropertyChanged("CutDataRequestA1");
                    }
                }
            }

            bool _cutdatarequesta2;      
            /// <summary>
            /// A2切割数据请求
            /// </summary>
            public bool CutDataRequestA2
            {
                get
                {
                    return _cutdatarequesta2;
                }
                set
                {
                    if(_cutdatarequesta2 != value)
                    {  
                        _cutdatarequesta2 = value;
                        OnPropertyChanged("CutDataRequestA2");
                    }
                }
            }


            public SDC_STATUS_Struct_Block()
            {
                
            }

            /// <summary>Set PropertyValue By PropertyName
            /// </summary>
            public override void SetProperty(string PropertyName,object Value)
            {
                
                    if("Running"==PropertyName)
                    {
                        this.Running=(bool)Value;
                    }
                    

                    if("Manual"==PropertyName)
                    {
                        this.Manual=(bool)Value;
                    }
                    

                    if("Auto"==PropertyName)
                    {
                        this.Auto=(bool)Value;
                    }
                    

                    if("Stop"==PropertyName)
                    {
                        this.Stop=(bool)Value;
                    }
                    

                    if("Pause"==PropertyName)
                    {
                        this.Pause=(bool)Value;
                    }
                    

                    if("Homing"==PropertyName)
                    {
                        this.Homing=(bool)Value;
                    }
                    

                    if("Homed"==PropertyName)
                    {
                        this.Homed=(bool)Value;
                    }
                    

                    if("Warning"==PropertyName)
                    {
                        this.Warning=(bool)Value;
                    }
                    

                    if("Alarm"==PropertyName)
                    {
                        this.Alarm=(bool)Value;
                    }
                    

                    if("CutPause"==PropertyName)
                    {
                        this.CutPause=(bool)Value;
                    }
                    

                    if("CutStop"==PropertyName)
                    {
                        this.CutStop=(bool)Value;
                    }
                    

                    if("CutDone"==PropertyName)
                    {
                        this.CutDone=(bool)Value;
                    }
                    

                    if("NCS1Done"==PropertyName)
                    {
                        this.NCS1Done=(bool)Value;
                    }
                    

                    if("NCS2Done"==PropertyName)
                    {
                        this.NCS2Done=(bool)Value;
                    }
                    

                    if("CS1Done"==PropertyName)
                    {
                        this.CS1Done=(bool)Value;
                    }
                    

                    if("CS2Done"==PropertyName)
                    {
                        this.CS2Done=(bool)Value;
                    }
                    

                    if("Sharpen1Done"==PropertyName)
                    {
                        this.Sharpen1Done=(bool)Value;
                    }
                    

                    if("Sharpen2Done"==PropertyName)
                    {
                        this.Sharpen2Done=(bool)Value;
                    }
                    

                    if("CleanDone"==PropertyName)
                    {
                        this.CleanDone=(bool)Value;
                    }
                    

                    if("LoadDone"==PropertyName)
                    {
                        this.LoadDone=(bool)Value;
                    }
                    

                    if("UnloadDone"==PropertyName)
                    {
                        this.UnloadDone=(bool)Value;
                    }
                    

                    if("XMotionConsent"==PropertyName)
                    {
                        this.XMotionConsent=(bool)Value;
                    }
                    

                    if("Y1MotionConsent"==PropertyName)
                    {
                        this.Y1MotionConsent=(bool)Value;
                    }
                    

                    if("Y2MotionConsent"==PropertyName)
                    {
                        this.Y2MotionConsent=(bool)Value;
                    }
                    

                    if("Z1MotionConsent"==PropertyName)
                    {
                        this.Z1MotionConsent=(bool)Value;
                    }
                    

                    if("Z2MotionConsent"==PropertyName)
                    {
                        this.Z2MotionConsent=(bool)Value;
                    }
                    

                    if("Z1CutGoingID"==PropertyName)
                    {
                        this.Z1CutGoingID=(short)Value;
                    }
                    

                    if("Z2CutGoingID"==PropertyName)
                    {
                        this.Z2CutGoingID=(short)Value;
                    }
                    

                    if("Z1CutFinishID"==PropertyName)
                    {
                        this.Z1CutFinishID=(short)Value;
                    }
                    

                    if("Z2CutFinishID"==PropertyName)
                    {
                        this.Z2CutFinishID=(short)Value;
                    }
                    

                    if("CutDataRequestA1"==PropertyName)
                    {
                        this.CutDataRequestA1=(bool)Value;
                    }
                    

                    if("CutDataRequestA2"==PropertyName)
                    {
                        this.CutDataRequestA2=(bool)Value;
                    }
                    

            }
            

            /// <summary>Get PropertyValue By PropertyName
            /// </summary>
            public override object GetProperty(string PropertyName)
            {
                
                    if("Running"==PropertyName)
                    {
                        return this.Running;
                    }
                    

                    if("Manual"==PropertyName)
                    {
                        return this.Manual;
                    }
                    

                    if("Auto"==PropertyName)
                    {
                        return this.Auto;
                    }
                    

                    if("Stop"==PropertyName)
                    {
                        return this.Stop;
                    }
                    

                    if("Pause"==PropertyName)
                    {
                        return this.Pause;
                    }
                    

                    if("Homing"==PropertyName)
                    {
                        return this.Homing;
                    }
                    

                    if("Homed"==PropertyName)
                    {
                        return this.Homed;
                    }
                    

                    if("Warning"==PropertyName)
                    {
                        return this.Warning;
                    }
                    

                    if("Alarm"==PropertyName)
                    {
                        return this.Alarm;
                    }
                    

                    if("CutPause"==PropertyName)
                    {
                        return this.CutPause;
                    }
                    

                    if("CutStop"==PropertyName)
                    {
                        return this.CutStop;
                    }
                    

                    if("CutDone"==PropertyName)
                    {
                        return this.CutDone;
                    }
                    

                    if("NCS1Done"==PropertyName)
                    {
                        return this.NCS1Done;
                    }
                    

                    if("NCS2Done"==PropertyName)
                    {
                        return this.NCS2Done;
                    }
                    

                    if("CS1Done"==PropertyName)
                    {
                        return this.CS1Done;
                    }
                    

                    if("CS2Done"==PropertyName)
                    {
                        return this.CS2Done;
                    }
                    

                    if("Sharpen1Done"==PropertyName)
                    {
                        return this.Sharpen1Done;
                    }
                    

                    if("Sharpen2Done"==PropertyName)
                    {
                        return this.Sharpen2Done;
                    }
                    

                    if("CleanDone"==PropertyName)
                    {
                        return this.CleanDone;
                    }
                    

                    if("LoadDone"==PropertyName)
                    {
                        return this.LoadDone;
                    }
                    

                    if("UnloadDone"==PropertyName)
                    {
                        return this.UnloadDone;
                    }
                    

                    if("XMotionConsent"==PropertyName)
                    {
                        return this.XMotionConsent;
                    }
                    

                    if("Y1MotionConsent"==PropertyName)
                    {
                        return this.Y1MotionConsent;
                    }
                    

                    if("Y2MotionConsent"==PropertyName)
                    {
                        return this.Y2MotionConsent;
                    }
                    

                    if("Z1MotionConsent"==PropertyName)
                    {
                        return this.Z1MotionConsent;
                    }
                    

                    if("Z2MotionConsent"==PropertyName)
                    {
                        return this.Z2MotionConsent;
                    }
                    

                    if("Z1CutGoingID"==PropertyName)
                    {
                        return this.Z1CutGoingID;
                    }
                    

                    if("Z2CutGoingID"==PropertyName)
                    {
                        return this.Z2CutGoingID;
                    }
                    

                    if("Z1CutFinishID"==PropertyName)
                    {
                        return this.Z1CutFinishID;
                    }
                    

                    if("Z2CutFinishID"==PropertyName)
                    {
                        return this.Z2CutFinishID;
                    }
                    

                    if("CutDataRequestA1"==PropertyName)
                    {
                        return this.CutDataRequestA1;
                    }
                    

                    if("CutDataRequestA2"==PropertyName)
                    {
                        return this.CutDataRequestA2;
                    }
                    

                    return null;
            }
            


   }
}