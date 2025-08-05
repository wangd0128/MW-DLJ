using System.Collections.Generic;

namespace MaxWellData
{
   public class AxisStatusStruct : BaseOrmonData
   {
            float _actpos;      
            /// <summary>
            /// 当前位置
            /// </summary>
            public float ActPos
            {
                get
                {
                    return _actpos;
                }
                set
                {
                    if(_actpos != value)
                    {  
                        _actpos = value;
                        OnPropertyChanged("ActPos");
                    }
                }
            }

            float _actvel;      
            /// <summary>
            /// 当前速度
            /// </summary>
            public float ActVel
            {
                get
                {
                    return _actvel;
                }
                set
                {
                    if(_actvel != value)
                    {  
                        _actvel = value;
                        OnPropertyChanged("ActVel");
                    }
                }
            }

            float _acttrq;      
            /// <summary>
            /// 当前扭力
            /// </summary>
            public float ActTrq
            {
                get
                {
                    return _acttrq;
                }
                set
                {
                    if(_acttrq != value)
                    {  
                        _acttrq = value;
                        OnPropertyChanged("ActTrq");
                    }
                }
            }

            short _errcode;      
            /// <summary>
            /// 错误代码
            /// </summary>
            public short ErrCode
            {
                get
                {
                    return _errcode;
                }
                set
                {
                    if(_errcode != value)
                    {  
                        _errcode = value;
                        OnPropertyChanged("ErrCode");
                    }
                }
            }

            bool _inposflag_0;      
            /// <summary>
            /// 到位标志_0
            /// </summary>
            public bool InPosFlag_0
            {
                get
                {
                    return _inposflag_0;
                }
                set
                {
                    if(_inposflag_0 != value)
                    {  
                        _inposflag_0 = value;
                        OnPropertyChanged("InPosFlag_0");
                    }
                }
            }

            bool _inposflag_1;      
            /// <summary>
            /// 到位标志_1
            /// </summary>
            public bool InPosFlag_1
            {
                get
                {
                    return _inposflag_1;
                }
                set
                {
                    if(_inposflag_1 != value)
                    {  
                        _inposflag_1 = value;
                        OnPropertyChanged("InPosFlag_1");
                    }
                }
            }

            bool _inposflag_2;      
            /// <summary>
            /// 到位标志_2
            /// </summary>
            public bool InPosFlag_2
            {
                get
                {
                    return _inposflag_2;
                }
                set
                {
                    if(_inposflag_2 != value)
                    {  
                        _inposflag_2 = value;
                        OnPropertyChanged("InPosFlag_2");
                    }
                }
            }

            bool _inposflag_3;      
            /// <summary>
            /// 到位标志_3
            /// </summary>
            public bool InPosFlag_3
            {
                get
                {
                    return _inposflag_3;
                }
                set
                {
                    if(_inposflag_3 != value)
                    {  
                        _inposflag_3 = value;
                        OnPropertyChanged("InPosFlag_3");
                    }
                }
            }

            bool _inposflag_4;      
            /// <summary>
            /// 到位标志_4
            /// </summary>
            public bool InPosFlag_4
            {
                get
                {
                    return _inposflag_4;
                }
                set
                {
                    if(_inposflag_4 != value)
                    {  
                        _inposflag_4 = value;
                        OnPropertyChanged("InPosFlag_4");
                    }
                }
            }

            bool _inposflag_5;      
            /// <summary>
            /// 到位标志_5
            /// </summary>
            public bool InPosFlag_5
            {
                get
                {
                    return _inposflag_5;
                }
                set
                {
                    if(_inposflag_5 != value)
                    {  
                        _inposflag_5 = value;
                        OnPropertyChanged("InPosFlag_5");
                    }
                }
            }

            bool _inposflag_6;      
            /// <summary>
            /// 到位标志_6
            /// </summary>
            public bool InPosFlag_6
            {
                get
                {
                    return _inposflag_6;
                }
                set
                {
                    if(_inposflag_6 != value)
                    {  
                        _inposflag_6 = value;
                        OnPropertyChanged("InPosFlag_6");
                    }
                }
            }

            bool _inposflag_7;      
            /// <summary>
            /// 到位标志_7
            /// </summary>
            public bool InPosFlag_7
            {
                get
                {
                    return _inposflag_7;
                }
                set
                {
                    if(_inposflag_7 != value)
                    {  
                        _inposflag_7 = value;
                        OnPropertyChanged("InPosFlag_7");
                    }
                }
            }

            bool _inposflag_8;      
            /// <summary>
            /// 到位标志_8
            /// </summary>
            public bool InPosFlag_8
            {
                get
                {
                    return _inposflag_8;
                }
                set
                {
                    if(_inposflag_8 != value)
                    {  
                        _inposflag_8 = value;
                        OnPropertyChanged("InPosFlag_8");
                    }
                }
            }

            bool _inposflag_9;      
            /// <summary>
            /// 到位标志_9
            /// </summary>
            public bool InPosFlag_9
            {
                get
                {
                    return _inposflag_9;
                }
                set
                {
                    if(_inposflag_9 != value)
                    {  
                        _inposflag_9 = value;
                        OnPropertyChanged("InPosFlag_9");
                    }
                }
            }

            bool _inposflag_10;      
            /// <summary>
            /// 到位标志_10
            /// </summary>
            public bool InPosFlag_10
            {
                get
                {
                    return _inposflag_10;
                }
                set
                {
                    if(_inposflag_10 != value)
                    {  
                        _inposflag_10 = value;
                        OnPropertyChanged("InPosFlag_10");
                    }
                }
            }

            bool _posmoveinterlock_0;      
            /// <summary>
            /// 动作互锁_0
            /// </summary>
            public bool PosMoveInterLock_0
            {
                get
                {
                    return _posmoveinterlock_0;
                }
                set
                {
                    if(_posmoveinterlock_0 != value)
                    {  
                        _posmoveinterlock_0 = value;
                        OnPropertyChanged("PosMoveInterLock_0");
                    }
                }
            }

            bool _posmoveinterlock_1;      
            /// <summary>
            /// 动作互锁_1
            /// </summary>
            public bool PosMoveInterLock_1
            {
                get
                {
                    return _posmoveinterlock_1;
                }
                set
                {
                    if(_posmoveinterlock_1 != value)
                    {  
                        _posmoveinterlock_1 = value;
                        OnPropertyChanged("PosMoveInterLock_1");
                    }
                }
            }

            bool _posmoveinterlock_2;      
            /// <summary>
            /// 动作互锁_2
            /// </summary>
            public bool PosMoveInterLock_2
            {
                get
                {
                    return _posmoveinterlock_2;
                }
                set
                {
                    if(_posmoveinterlock_2 != value)
                    {  
                        _posmoveinterlock_2 = value;
                        OnPropertyChanged("PosMoveInterLock_2");
                    }
                }
            }

            bool _posmoveinterlock_3;      
            /// <summary>
            /// 动作互锁_3
            /// </summary>
            public bool PosMoveInterLock_3
            {
                get
                {
                    return _posmoveinterlock_3;
                }
                set
                {
                    if(_posmoveinterlock_3 != value)
                    {  
                        _posmoveinterlock_3 = value;
                        OnPropertyChanged("PosMoveInterLock_3");
                    }
                }
            }

            bool _posmoveinterlock_4;      
            /// <summary>
            /// 动作互锁_4
            /// </summary>
            public bool PosMoveInterLock_4
            {
                get
                {
                    return _posmoveinterlock_4;
                }
                set
                {
                    if(_posmoveinterlock_4 != value)
                    {  
                        _posmoveinterlock_4 = value;
                        OnPropertyChanged("PosMoveInterLock_4");
                    }
                }
            }

            bool _posmoveinterlock_5;      
            /// <summary>
            /// 动作互锁_5
            /// </summary>
            public bool PosMoveInterLock_5
            {
                get
                {
                    return _posmoveinterlock_5;
                }
                set
                {
                    if(_posmoveinterlock_5 != value)
                    {  
                        _posmoveinterlock_5 = value;
                        OnPropertyChanged("PosMoveInterLock_5");
                    }
                }
            }

            bool _posmoveinterlock_6;      
            /// <summary>
            /// 动作互锁_6
            /// </summary>
            public bool PosMoveInterLock_6
            {
                get
                {
                    return _posmoveinterlock_6;
                }
                set
                {
                    if(_posmoveinterlock_6 != value)
                    {  
                        _posmoveinterlock_6 = value;
                        OnPropertyChanged("PosMoveInterLock_6");
                    }
                }
            }

            bool _posmoveinterlock_7;      
            /// <summary>
            /// 动作互锁_7
            /// </summary>
            public bool PosMoveInterLock_7
            {
                get
                {
                    return _posmoveinterlock_7;
                }
                set
                {
                    if(_posmoveinterlock_7 != value)
                    {  
                        _posmoveinterlock_7 = value;
                        OnPropertyChanged("PosMoveInterLock_7");
                    }
                }
            }

            bool _posmoveinterlock_8;      
            /// <summary>
            /// 动作互锁_8
            /// </summary>
            public bool PosMoveInterLock_8
            {
                get
                {
                    return _posmoveinterlock_8;
                }
                set
                {
                    if(_posmoveinterlock_8 != value)
                    {  
                        _posmoveinterlock_8 = value;
                        OnPropertyChanged("PosMoveInterLock_8");
                    }
                }
            }

            bool _posmoveinterlock_9;      
            /// <summary>
            /// 动作互锁_9
            /// </summary>
            public bool PosMoveInterLock_9
            {
                get
                {
                    return _posmoveinterlock_9;
                }
                set
                {
                    if(_posmoveinterlock_9 != value)
                    {  
                        _posmoveinterlock_9 = value;
                        OnPropertyChanged("PosMoveInterLock_9");
                    }
                }
            }

            bool _posmoveinterlock_10;      
            /// <summary>
            /// 动作互锁_10
            /// </summary>
            public bool PosMoveInterLock_10
            {
                get
                {
                    return _posmoveinterlock_10;
                }
                set
                {
                    if(_posmoveinterlock_10 != value)
                    {  
                        _posmoveinterlock_10 = value;
                        OnPropertyChanged("PosMoveInterLock_10");
                    }
                }
            }

            bool _moveable;      
            /// <summary>
            /// 可动作
            /// </summary>
            public bool MoveAble
            {
                get
                {
                    return _moveable;
                }
                set
                {
                    if(_moveable != value)
                    {  
                        _moveable = value;
                        OnPropertyChanged("MoveAble");
                    }
                }
            }

            bool _homed;      
            /// <summary>
            /// 原点完成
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

            bool _servoon;      
            /// <summary>
            /// 伺服ON
            /// </summary>
            public bool ServoOn
            {
                get
                {
                    return _servoon;
                }
                set
                {
                    if(_servoon != value)
                    {  
                        _servoon = value;
                        OnPropertyChanged("ServoOn");
                    }
                }
            }

            bool _servofault;      
            /// <summary>
            /// 伺服故障
            /// </summary>
            public bool ServoFault
            {
                get
                {
                    return _servofault;
                }
                set
                {
                    if(_servofault != value)
                    {  
                        _servofault = value;
                        OnPropertyChanged("ServoFault");
                    }
                }
            }

            bool _pls;      
            /// <summary>
            /// 正极限
            /// </summary>
            public bool PLS
            {
                get
                {
                    return _pls;
                }
                set
                {
                    if(_pls != value)
                    {  
                        _pls = value;
                        OnPropertyChanged("PLS");
                    }
                }
            }

            bool _nls;      
            /// <summary>
            /// 负极限
            /// </summary>
            public bool NLS
            {
                get
                {
                    return _nls;
                }
                set
                {
                    if(_nls != value)
                    {  
                        _nls = value;
                        OnPropertyChanged("NLS");
                    }
                }
            }

            bool _homing;      
            /// <summary>
            /// 回零中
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

            bool _moving;      
            /// <summary>
            /// 运动中
            /// </summary>
            public bool Moving
            {
                get
                {
                    return _moving;
                }
                set
                {
                    if(_moving != value)
                    {  
                        _moving = value;
                        OnPropertyChanged("Moving");
                    }
                }
            }

            bool _movedoneflag;      
            /// <summary>
            /// 运动完成标志
            /// </summary>
            public bool MoveDoneFlag
            {
                get
                {
                    return _movedoneflag;
                }
                set
                {
                    if(_movedoneflag != value)
                    {  
                        _movedoneflag = value;
                        OnPropertyChanged("MoveDoneFlag");
                    }
                }
            }

            bool _velocitymatchflag;      
            /// <summary>
            /// 速度到达标志
            /// </summary>
            public bool VelocityMatchFlag
            {
                get
                {
                    return _velocitymatchflag;
                }
                set
                {
                    if(_velocitymatchflag != value)
                    {  
                        _velocitymatchflag = value;
                        OnPropertyChanged("VelocityMatchFlag");
                    }
                }
            }


            public AxisStatusStruct()
            {
                
            }

            /// <summary>Set PropertyValue By PropertyName
            /// </summary>
            public override void SetProperty(string PropertyName,object Value)
            {
                
                    if("ActPos"==PropertyName)
                    {
                        this.ActPos=(float)Value;
                    }
                    

                    if("ActVel"==PropertyName)
                    {
                        this.ActVel=(float)Value;
                    }
                    

                    if("ActTrq"==PropertyName)
                    {
                        this.ActTrq=(float)Value;
                    }
                    

                    if("ErrCode"==PropertyName)
                    {
                        this.ErrCode=(short)Value;
                    }
                    

                    if("InPosFlag_0"==PropertyName)
                    {
                        this.InPosFlag_0=(bool)Value;
                    }
                    

                    if("InPosFlag_1"==PropertyName)
                    {
                        this.InPosFlag_1=(bool)Value;
                    }
                    

                    if("InPosFlag_2"==PropertyName)
                    {
                        this.InPosFlag_2=(bool)Value;
                    }
                    

                    if("InPosFlag_3"==PropertyName)
                    {
                        this.InPosFlag_3=(bool)Value;
                    }
                    

                    if("InPosFlag_4"==PropertyName)
                    {
                        this.InPosFlag_4=(bool)Value;
                    }
                    

                    if("InPosFlag_5"==PropertyName)
                    {
                        this.InPosFlag_5=(bool)Value;
                    }
                    

                    if("InPosFlag_6"==PropertyName)
                    {
                        this.InPosFlag_6=(bool)Value;
                    }
                    

                    if("InPosFlag_7"==PropertyName)
                    {
                        this.InPosFlag_7=(bool)Value;
                    }
                    

                    if("InPosFlag_8"==PropertyName)
                    {
                        this.InPosFlag_8=(bool)Value;
                    }
                    

                    if("InPosFlag_9"==PropertyName)
                    {
                        this.InPosFlag_9=(bool)Value;
                    }
                    

                    if("InPosFlag_10"==PropertyName)
                    {
                        this.InPosFlag_10=(bool)Value;
                    }
                    

                    if("PosMoveInterLock_0"==PropertyName)
                    {
                        this.PosMoveInterLock_0=(bool)Value;
                    }
                    

                    if("PosMoveInterLock_1"==PropertyName)
                    {
                        this.PosMoveInterLock_1=(bool)Value;
                    }
                    

                    if("PosMoveInterLock_2"==PropertyName)
                    {
                        this.PosMoveInterLock_2=(bool)Value;
                    }
                    

                    if("PosMoveInterLock_3"==PropertyName)
                    {
                        this.PosMoveInterLock_3=(bool)Value;
                    }
                    

                    if("PosMoveInterLock_4"==PropertyName)
                    {
                        this.PosMoveInterLock_4=(bool)Value;
                    }
                    

                    if("PosMoveInterLock_5"==PropertyName)
                    {
                        this.PosMoveInterLock_5=(bool)Value;
                    }
                    

                    if("PosMoveInterLock_6"==PropertyName)
                    {
                        this.PosMoveInterLock_6=(bool)Value;
                    }
                    

                    if("PosMoveInterLock_7"==PropertyName)
                    {
                        this.PosMoveInterLock_7=(bool)Value;
                    }
                    

                    if("PosMoveInterLock_8"==PropertyName)
                    {
                        this.PosMoveInterLock_8=(bool)Value;
                    }
                    

                    if("PosMoveInterLock_9"==PropertyName)
                    {
                        this.PosMoveInterLock_9=(bool)Value;
                    }
                    

                    if("PosMoveInterLock_10"==PropertyName)
                    {
                        this.PosMoveInterLock_10=(bool)Value;
                    }
                    

                    if("MoveAble"==PropertyName)
                    {
                        this.MoveAble=(bool)Value;
                    }
                    

                    if("Homed"==PropertyName)
                    {
                        this.Homed=(bool)Value;
                    }
                    

                    if("ServoOn"==PropertyName)
                    {
                        this.ServoOn=(bool)Value;
                    }
                    

                    if("ServoFault"==PropertyName)
                    {
                        this.ServoFault=(bool)Value;
                    }
                    

                    if("PLS"==PropertyName)
                    {
                        this.PLS=(bool)Value;
                    }
                    

                    if("NLS"==PropertyName)
                    {
                        this.NLS=(bool)Value;
                    }
                    

                    if("Homing"==PropertyName)
                    {
                        this.Homing=(bool)Value;
                    }
                    

                    if("Moving"==PropertyName)
                    {
                        this.Moving=(bool)Value;
                    }
                    

                    if("MoveDoneFlag"==PropertyName)
                    {
                        this.MoveDoneFlag=(bool)Value;
                    }
                    

                    if("VelocityMatchFlag"==PropertyName)
                    {
                        this.VelocityMatchFlag=(bool)Value;
                    }
                    

            }
            

            /// <summary>Get PropertyValue By PropertyName
            /// </summary>
            public override object GetProperty(string PropertyName)
            {
                
                    if("ActPos"==PropertyName)
                    {
                        return this.ActPos;
                    }
                    

                    if("ActVel"==PropertyName)
                    {
                        return this.ActVel;
                    }
                    

                    if("ActTrq"==PropertyName)
                    {
                        return this.ActTrq;
                    }
                    

                    if("ErrCode"==PropertyName)
                    {
                        return this.ErrCode;
                    }
                    

                    if("InPosFlag_0"==PropertyName)
                    {
                        return this.InPosFlag_0;
                    }
                    

                    if("InPosFlag_1"==PropertyName)
                    {
                        return this.InPosFlag_1;
                    }
                    

                    if("InPosFlag_2"==PropertyName)
                    {
                        return this.InPosFlag_2;
                    }
                    

                    if("InPosFlag_3"==PropertyName)
                    {
                        return this.InPosFlag_3;
                    }
                    

                    if("InPosFlag_4"==PropertyName)
                    {
                        return this.InPosFlag_4;
                    }
                    

                    if("InPosFlag_5"==PropertyName)
                    {
                        return this.InPosFlag_5;
                    }
                    

                    if("InPosFlag_6"==PropertyName)
                    {
                        return this.InPosFlag_6;
                    }
                    

                    if("InPosFlag_7"==PropertyName)
                    {
                        return this.InPosFlag_7;
                    }
                    

                    if("InPosFlag_8"==PropertyName)
                    {
                        return this.InPosFlag_8;
                    }
                    

                    if("InPosFlag_9"==PropertyName)
                    {
                        return this.InPosFlag_9;
                    }
                    

                    if("InPosFlag_10"==PropertyName)
                    {
                        return this.InPosFlag_10;
                    }
                    

                    if("PosMoveInterLock_0"==PropertyName)
                    {
                        return this.PosMoveInterLock_0;
                    }
                    

                    if("PosMoveInterLock_1"==PropertyName)
                    {
                        return this.PosMoveInterLock_1;
                    }
                    

                    if("PosMoveInterLock_2"==PropertyName)
                    {
                        return this.PosMoveInterLock_2;
                    }
                    

                    if("PosMoveInterLock_3"==PropertyName)
                    {
                        return this.PosMoveInterLock_3;
                    }
                    

                    if("PosMoveInterLock_4"==PropertyName)
                    {
                        return this.PosMoveInterLock_4;
                    }
                    

                    if("PosMoveInterLock_5"==PropertyName)
                    {
                        return this.PosMoveInterLock_5;
                    }
                    

                    if("PosMoveInterLock_6"==PropertyName)
                    {
                        return this.PosMoveInterLock_6;
                    }
                    

                    if("PosMoveInterLock_7"==PropertyName)
                    {
                        return this.PosMoveInterLock_7;
                    }
                    

                    if("PosMoveInterLock_8"==PropertyName)
                    {
                        return this.PosMoveInterLock_8;
                    }
                    

                    if("PosMoveInterLock_9"==PropertyName)
                    {
                        return this.PosMoveInterLock_9;
                    }
                    

                    if("PosMoveInterLock_10"==PropertyName)
                    {
                        return this.PosMoveInterLock_10;
                    }
                    

                    if("MoveAble"==PropertyName)
                    {
                        return this.MoveAble;
                    }
                    

                    if("Homed"==PropertyName)
                    {
                        return this.Homed;
                    }
                    

                    if("ServoOn"==PropertyName)
                    {
                        return this.ServoOn;
                    }
                    

                    if("ServoFault"==PropertyName)
                    {
                        return this.ServoFault;
                    }
                    

                    if("PLS"==PropertyName)
                    {
                        return this.PLS;
                    }
                    

                    if("NLS"==PropertyName)
                    {
                        return this.NLS;
                    }
                    

                    if("Homing"==PropertyName)
                    {
                        return this.Homing;
                    }
                    

                    if("Moving"==PropertyName)
                    {
                        return this.Moving;
                    }
                    

                    if("MoveDoneFlag"==PropertyName)
                    {
                        return this.MoveDoneFlag;
                    }
                    

                    if("VelocityMatchFlag"==PropertyName)
                    {
                        return this.VelocityMatchFlag;
                    }
                    

                    return null;
            }
            


   }
}