using System.Collections.Generic;

namespace MaxWellData
{
   public class AxisCMDStruct : BaseOrmonData
   {
            float _homeoffsetpos;      
            /// <summary>
            /// 原点复归补偿值
            /// </summary>
            public float HomeOffsetPos
            {
                get
                {
                    return _homeoffsetpos;
                }
                set
                {
                    if(_homeoffsetpos != value)
                    {  
                        _homeoffsetpos = value;
                        OnPropertyChanged("HomeOffsetPos");
                    }
                }
            }

            float _incpos;      
            /// <summary>
            /// 相对移动位置
            /// </summary>
            public float IncPos
            {
                get
                {
                    return _incpos;
                }
                set
                {
                    if(_incpos != value)
                    {  
                        _incpos = value;
                        OnPropertyChanged("IncPos");
                    }
                }
            }

            float _abspos;      
            /// <summary>
            /// 绝对移动位置
            /// </summary>
            public float AbsPos
            {
                get
                {
                    return _abspos;
                }
                set
                {
                    if(_abspos != value)
                    {  
                        _abspos = value;
                        OnPropertyChanged("AbsPos");
                    }
                }
            }

            float _vel;      
            /// <summary>
            /// 移动速度
            /// </summary>
            public float Vel
            {
                get
                {
                    return _vel;
                }
                set
                {
                    if(_vel != value)
                    {  
                        _vel = value;
                        OnPropertyChanged("Vel");
                    }
                }
            }

            float _acc;      
            /// <summary>
            /// 加速度
            /// </summary>
            public float Acc
            {
                get
                {
                    return _acc;
                }
                set
                {
                    if(_acc != value)
                    {  
                        _acc = value;
                        OnPropertyChanged("Acc");
                    }
                }
            }

            float _dec;      
            /// <summary>
            /// 减速度
            /// </summary>
            public float Dec
            {
                get
                {
                    return _dec;
                }
                set
                {
                    if(_dec != value)
                    {  
                        _dec = value;
                        OnPropertyChanged("Dec");
                    }
                }
            }

            float _jerk;      
            /// <summary>
            /// 加加速度
            /// </summary>
            public float Jerk
            {
                get
                {
                    return _jerk;
                }
                set
                {
                    if(_jerk != value)
                    {  
                        _jerk = value;
                        OnPropertyChanged("Jerk");
                    }
                }
            }

            float _jogvel;      
            /// <summary>
            /// Jog速度
            /// </summary>
            public float JogVel
            {
                get
                {
                    return _jogvel;
                }
                set
                {
                    if(_jogvel != value)
                    {  
                        _jogvel = value;
                        OnPropertyChanged("JogVel");
                    }
                }
            }

            float _jogaccdec;      
            /// <summary>
            /// Jog加减速
            /// </summary>
            public float JogAccDec
            {
                get
                {
                    return _jogaccdec;
                }
                set
                {
                    if(_jogaccdec != value)
                    {  
                        _jogaccdec = value;
                        OnPropertyChanged("JogAccDec");
                    }
                }
            }

            float _shuttlepos;      
            /// <summary>
            /// 往返运动位置
            /// </summary>
            public float ShuttlePos
            {
                get
                {
                    return _shuttlepos;
                }
                set
                {
                    if(_shuttlepos != value)
                    {  
                        _shuttlepos = value;
                        OnPropertyChanged("ShuttlePos");
                    }
                }
            }

            float _softlimfwd;      
            /// <summary>
            /// 正软限位
            /// </summary>
            public float SoftLimFwd
            {
                get
                {
                    return _softlimfwd;
                }
                set
                {
                    if(_softlimfwd != value)
                    {  
                        _softlimfwd = value;
                        OnPropertyChanged("SoftLimFwd");
                    }
                }
            }

            float _softlimbwd;      
            /// <summary>
            /// 负软限位
            /// </summary>
            public float SoftLimBwd
            {
                get
                {
                    return _softlimbwd;
                }
                set
                {
                    if(_softlimbwd != value)
                    {  
                        _softlimbwd = value;
                        OnPropertyChanged("SoftLimBwd");
                    }
                }
            }

            bool _posmove_sw_0;      
            /// <summary>
            /// 手动移动开关_0
            /// </summary>
            public bool PosMove_sw_0
            {
                get
                {
                    return _posmove_sw_0;
                }
                set
                {
                    if(_posmove_sw_0 != value)
                    {  
                        _posmove_sw_0 = value;
                        OnPropertyChanged("PosMove_sw_0");
                    }
                }
            }

            bool _posmove_sw_1;      
            /// <summary>
            /// 手动移动开关_1
            /// </summary>
            public bool PosMove_sw_1
            {
                get
                {
                    return _posmove_sw_1;
                }
                set
                {
                    if(_posmove_sw_1 != value)
                    {  
                        _posmove_sw_1 = value;
                        OnPropertyChanged("PosMove_sw_1");
                    }
                }
            }

            bool _posmove_sw_2;      
            /// <summary>
            /// 手动移动开关_2
            /// </summary>
            public bool PosMove_sw_2
            {
                get
                {
                    return _posmove_sw_2;
                }
                set
                {
                    if(_posmove_sw_2 != value)
                    {  
                        _posmove_sw_2 = value;
                        OnPropertyChanged("PosMove_sw_2");
                    }
                }
            }

            bool _posmove_sw_3;      
            /// <summary>
            /// 手动移动开关_3
            /// </summary>
            public bool PosMove_sw_3
            {
                get
                {
                    return _posmove_sw_3;
                }
                set
                {
                    if(_posmove_sw_3 != value)
                    {  
                        _posmove_sw_3 = value;
                        OnPropertyChanged("PosMove_sw_3");
                    }
                }
            }

            bool _posmove_sw_4;      
            /// <summary>
            /// 手动移动开关_4
            /// </summary>
            public bool PosMove_sw_4
            {
                get
                {
                    return _posmove_sw_4;
                }
                set
                {
                    if(_posmove_sw_4 != value)
                    {  
                        _posmove_sw_4 = value;
                        OnPropertyChanged("PosMove_sw_4");
                    }
                }
            }

            bool _posmove_sw_5;      
            /// <summary>
            /// 手动移动开关_5
            /// </summary>
            public bool PosMove_sw_5
            {
                get
                {
                    return _posmove_sw_5;
                }
                set
                {
                    if(_posmove_sw_5 != value)
                    {  
                        _posmove_sw_5 = value;
                        OnPropertyChanged("PosMove_sw_5");
                    }
                }
            }

            bool _posmove_sw_6;      
            /// <summary>
            /// 手动移动开关_6
            /// </summary>
            public bool PosMove_sw_6
            {
                get
                {
                    return _posmove_sw_6;
                }
                set
                {
                    if(_posmove_sw_6 != value)
                    {  
                        _posmove_sw_6 = value;
                        OnPropertyChanged("PosMove_sw_6");
                    }
                }
            }

            bool _posmove_sw_7;      
            /// <summary>
            /// 手动移动开关_7
            /// </summary>
            public bool PosMove_sw_7
            {
                get
                {
                    return _posmove_sw_7;
                }
                set
                {
                    if(_posmove_sw_7 != value)
                    {  
                        _posmove_sw_7 = value;
                        OnPropertyChanged("PosMove_sw_7");
                    }
                }
            }

            bool _posmove_sw_8;      
            /// <summary>
            /// 手动移动开关_8
            /// </summary>
            public bool PosMove_sw_8
            {
                get
                {
                    return _posmove_sw_8;
                }
                set
                {
                    if(_posmove_sw_8 != value)
                    {  
                        _posmove_sw_8 = value;
                        OnPropertyChanged("PosMove_sw_8");
                    }
                }
            }

            bool _posmove_sw_9;      
            /// <summary>
            /// 手动移动开关_9
            /// </summary>
            public bool PosMove_sw_9
            {
                get
                {
                    return _posmove_sw_9;
                }
                set
                {
                    if(_posmove_sw_9 != value)
                    {  
                        _posmove_sw_9 = value;
                        OnPropertyChanged("PosMove_sw_9");
                    }
                }
            }

            bool _posmove_sw_10;      
            /// <summary>
            /// 手动移动开关_10
            /// </summary>
            public bool PosMove_sw_10
            {
                get
                {
                    return _posmove_sw_10;
                }
                set
                {
                    if(_posmove_sw_10 != value)
                    {  
                        _posmove_sw_10 = value;
                        OnPropertyChanged("PosMove_sw_10");
                    }
                }
            }

            bool _servoonoff_sw;      
            /// <summary>
            /// 伺服使能开关
            /// </summary>
            public bool ServoOnOff_sw
            {
                get
                {
                    return _servoonoff_sw;
                }
                set
                {
                    if(_servoonoff_sw != value)
                    {  
                        _servoonoff_sw = value;
                        OnPropertyChanged("ServoOnOff_sw");
                    }
                }
            }

            bool _home_sw;      
            /// <summary>
            /// 手动原点开关
            /// </summary>
            public bool Home_sw
            {
                get
                {
                    return _home_sw;
                }
                set
                {
                    if(_home_sw != value)
                    {  
                        _home_sw = value;
                        OnPropertyChanged("Home_sw");
                    }
                }
            }

            bool _jogfwd_sw;      
            /// <summary>
            /// Jog+开关
            /// </summary>
            public bool JogFwd_sw
            {
                get
                {
                    return _jogfwd_sw;
                }
                set
                {
                    if(_jogfwd_sw != value)
                    {  
                        _jogfwd_sw = value;
                        OnPropertyChanged("JogFwd_sw");
                    }
                }
            }

            bool _jogbwd_sw;      
            /// <summary>
            /// Jog-开关
            /// </summary>
            public bool JogBwd_sw
            {
                get
                {
                    return _jogbwd_sw;
                }
                set
                {
                    if(_jogbwd_sw != value)
                    {  
                        _jogbwd_sw = value;
                        OnPropertyChanged("JogBwd_sw");
                    }
                }
            }

            bool _incmove_sw;      
            /// <summary>
            /// 相对移动开关
            /// </summary>
            public bool IncMove_sw
            {
                get
                {
                    return _incmove_sw;
                }
                set
                {
                    if(_incmove_sw != value)
                    {  
                        _incmove_sw = value;
                        OnPropertyChanged("IncMove_sw");
                    }
                }
            }

            bool _absmove_sw;      
            /// <summary>
            /// 绝对移动开关
            /// </summary>
            public bool AbsMove_sw
            {
                get
                {
                    return _absmove_sw;
                }
                set
                {
                    if(_absmove_sw != value)
                    {  
                        _absmove_sw = value;
                        OnPropertyChanged("AbsMove_sw");
                    }
                }
            }

            bool _shuttle_sw;      
            /// <summary>
            /// 往返移动开关
            /// </summary>
            public bool Shuttle_sw
            {
                get
                {
                    return _shuttle_sw;
                }
                set
                {
                    if(_shuttle_sw != value)
                    {  
                        _shuttle_sw = value;
                        OnPropertyChanged("Shuttle_sw");
                    }
                }
            }

            bool _stop_sw;      
            /// <summary>
            /// 停止开关
            /// </summary>
            public bool Stop_sw
            {
                get
                {
                    return _stop_sw;
                }
                set
                {
                    if(_stop_sw != value)
                    {  
                        _stop_sw = value;
                        OnPropertyChanged("Stop_sw");
                    }
                }
            }

            bool _reset_sw;      
            /// <summary>
            /// 复位
            /// </summary>
            public bool Reset_sw
            {
                get
                {
                    return _reset_sw;
                }
                set
                {
                    if(_reset_sw != value)
                    {  
                        _reset_sw = value;
                        OnPropertyChanged("Reset_sw");
                    }
                }
            }

            bool _movedone;      
            /// <summary>
            /// 运动完成置位信号
            /// </summary>
            public bool MoveDone
            {
                get
                {
                    return _movedone;
                }
                set
                {
                    if(_movedone != value)
                    {  
                        _movedone = value;
                        OnPropertyChanged("MoveDone");
                    }
                }
            }

            bool _velmove_sw;      
            /// <summary>
            /// 定速移动信号
            /// </summary>
            public bool VelMove_sw
            {
                get
                {
                    return _velmove_sw;
                }
                set
                {
                    if(_velmove_sw != value)
                    {  
                        _velmove_sw = value;
                        OnPropertyChanged("VelMove_sw");
                    }
                }
            }


            public AxisCMDStruct()
            {
                
            }

            /// <summary>Set PropertyValue By PropertyName
            /// </summary>
            public override void SetProperty(string PropertyName,object Value)
            {
                
                    if("HomeOffsetPos"==PropertyName)
                    {
                        this.HomeOffsetPos=(float)Value;
                    }
                    

                    if("IncPos"==PropertyName)
                    {
                        this.IncPos=(float)Value;
                    }
                    

                    if("AbsPos"==PropertyName)
                    {
                        this.AbsPos=(float)Value;
                    }
                    

                    if("Vel"==PropertyName)
                    {
                        this.Vel=(float)Value;
                    }
                    

                    if("Acc"==PropertyName)
                    {
                        this.Acc=(float)Value;
                    }
                    

                    if("Dec"==PropertyName)
                    {
                        this.Dec=(float)Value;
                    }
                    

                    if("Jerk"==PropertyName)
                    {
                        this.Jerk=(float)Value;
                    }
                    

                    if("JogVel"==PropertyName)
                    {
                        this.JogVel=(float)Value;
                    }
                    

                    if("JogAccDec"==PropertyName)
                    {
                        this.JogAccDec=(float)Value;
                    }
                    

                    if("ShuttlePos"==PropertyName)
                    {
                        this.ShuttlePos=(float)Value;
                    }
                    

                    if("SoftLimFwd"==PropertyName)
                    {
                        this.SoftLimFwd=(float)Value;
                    }
                    

                    if("SoftLimBwd"==PropertyName)
                    {
                        this.SoftLimBwd=(float)Value;
                    }
                    

                    if("PosMove_sw_0"==PropertyName)
                    {
                        this.PosMove_sw_0=(bool)Value;
                    }
                    

                    if("PosMove_sw_1"==PropertyName)
                    {
                        this.PosMove_sw_1=(bool)Value;
                    }
                    

                    if("PosMove_sw_2"==PropertyName)
                    {
                        this.PosMove_sw_2=(bool)Value;
                    }
                    

                    if("PosMove_sw_3"==PropertyName)
                    {
                        this.PosMove_sw_3=(bool)Value;
                    }
                    

                    if("PosMove_sw_4"==PropertyName)
                    {
                        this.PosMove_sw_4=(bool)Value;
                    }
                    

                    if("PosMove_sw_5"==PropertyName)
                    {
                        this.PosMove_sw_5=(bool)Value;
                    }
                    

                    if("PosMove_sw_6"==PropertyName)
                    {
                        this.PosMove_sw_6=(bool)Value;
                    }
                    

                    if("PosMove_sw_7"==PropertyName)
                    {
                        this.PosMove_sw_7=(bool)Value;
                    }
                    

                    if("PosMove_sw_8"==PropertyName)
                    {
                        this.PosMove_sw_8=(bool)Value;
                    }
                    

                    if("PosMove_sw_9"==PropertyName)
                    {
                        this.PosMove_sw_9=(bool)Value;
                    }
                    

                    if("PosMove_sw_10"==PropertyName)
                    {
                        this.PosMove_sw_10=(bool)Value;
                    }
                    

                    if("ServoOnOff_sw"==PropertyName)
                    {
                        this.ServoOnOff_sw=(bool)Value;
                    }
                    

                    if("Home_sw"==PropertyName)
                    {
                        this.Home_sw=(bool)Value;
                    }
                    

                    if("JogFwd_sw"==PropertyName)
                    {
                        this.JogFwd_sw=(bool)Value;
                    }
                    

                    if("JogBwd_sw"==PropertyName)
                    {
                        this.JogBwd_sw=(bool)Value;
                    }
                    

                    if("IncMove_sw"==PropertyName)
                    {
                        this.IncMove_sw=(bool)Value;
                    }
                    

                    if("AbsMove_sw"==PropertyName)
                    {
                        this.AbsMove_sw=(bool)Value;
                    }
                    

                    if("Shuttle_sw"==PropertyName)
                    {
                        this.Shuttle_sw=(bool)Value;
                    }
                    

                    if("Stop_sw"==PropertyName)
                    {
                        this.Stop_sw=(bool)Value;
                    }
                    

                    if("Reset_sw"==PropertyName)
                    {
                        this.Reset_sw=(bool)Value;
                    }
                    

                    if("MoveDone"==PropertyName)
                    {
                        this.MoveDone=(bool)Value;
                    }
                    

                    if("VelMove_sw"==PropertyName)
                    {
                        this.VelMove_sw=(bool)Value;
                    }
                    

            }
            

            /// <summary>Get PropertyValue By PropertyName
            /// </summary>
            public override object GetProperty(string PropertyName)
            {
                
                    if("HomeOffsetPos"==PropertyName)
                    {
                        return this.HomeOffsetPos;
                    }
                    

                    if("IncPos"==PropertyName)
                    {
                        return this.IncPos;
                    }
                    

                    if("AbsPos"==PropertyName)
                    {
                        return this.AbsPos;
                    }
                    

                    if("Vel"==PropertyName)
                    {
                        return this.Vel;
                    }
                    

                    if("Acc"==PropertyName)
                    {
                        return this.Acc;
                    }
                    

                    if("Dec"==PropertyName)
                    {
                        return this.Dec;
                    }
                    

                    if("Jerk"==PropertyName)
                    {
                        return this.Jerk;
                    }
                    

                    if("JogVel"==PropertyName)
                    {
                        return this.JogVel;
                    }
                    

                    if("JogAccDec"==PropertyName)
                    {
                        return this.JogAccDec;
                    }
                    

                    if("ShuttlePos"==PropertyName)
                    {
                        return this.ShuttlePos;
                    }
                    

                    if("SoftLimFwd"==PropertyName)
                    {
                        return this.SoftLimFwd;
                    }
                    

                    if("SoftLimBwd"==PropertyName)
                    {
                        return this.SoftLimBwd;
                    }
                    

                    if("PosMove_sw_0"==PropertyName)
                    {
                        return this.PosMove_sw_0;
                    }
                    

                    if("PosMove_sw_1"==PropertyName)
                    {
                        return this.PosMove_sw_1;
                    }
                    

                    if("PosMove_sw_2"==PropertyName)
                    {
                        return this.PosMove_sw_2;
                    }
                    

                    if("PosMove_sw_3"==PropertyName)
                    {
                        return this.PosMove_sw_3;
                    }
                    

                    if("PosMove_sw_4"==PropertyName)
                    {
                        return this.PosMove_sw_4;
                    }
                    

                    if("PosMove_sw_5"==PropertyName)
                    {
                        return this.PosMove_sw_5;
                    }
                    

                    if("PosMove_sw_6"==PropertyName)
                    {
                        return this.PosMove_sw_6;
                    }
                    

                    if("PosMove_sw_7"==PropertyName)
                    {
                        return this.PosMove_sw_7;
                    }
                    

                    if("PosMove_sw_8"==PropertyName)
                    {
                        return this.PosMove_sw_8;
                    }
                    

                    if("PosMove_sw_9"==PropertyName)
                    {
                        return this.PosMove_sw_9;
                    }
                    

                    if("PosMove_sw_10"==PropertyName)
                    {
                        return this.PosMove_sw_10;
                    }
                    

                    if("ServoOnOff_sw"==PropertyName)
                    {
                        return this.ServoOnOff_sw;
                    }
                    

                    if("Home_sw"==PropertyName)
                    {
                        return this.Home_sw;
                    }
                    

                    if("JogFwd_sw"==PropertyName)
                    {
                        return this.JogFwd_sw;
                    }
                    

                    if("JogBwd_sw"==PropertyName)
                    {
                        return this.JogBwd_sw;
                    }
                    

                    if("IncMove_sw"==PropertyName)
                    {
                        return this.IncMove_sw;
                    }
                    

                    if("AbsMove_sw"==PropertyName)
                    {
                        return this.AbsMove_sw;
                    }
                    

                    if("Shuttle_sw"==PropertyName)
                    {
                        return this.Shuttle_sw;
                    }
                    

                    if("Stop_sw"==PropertyName)
                    {
                        return this.Stop_sw;
                    }
                    

                    if("Reset_sw"==PropertyName)
                    {
                        return this.Reset_sw;
                    }
                    

                    if("MoveDone"==PropertyName)
                    {
                        return this.MoveDone;
                    }
                    

                    if("VelMove_sw"==PropertyName)
                    {
                        return this.VelMove_sw;
                    }
                    

                    return null;
            }
            


   }
}