using System.Collections.Generic;

namespace MaxWellData
{
   public class SDC_CMD_Struct_Block : BaseOrmonData
   {
            bool _start;      
            /// <summary>
            /// 启动
            /// </summary>
            public bool Start
            {
                get
                {
                    return _start;
                }
                set
                {
                    if(_start != value)
                    {  
                        _start = value;
                        OnPropertyChanged("Start");
                    }
                }
            }

            bool _manual;      
            /// <summary>
            /// 手动模式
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
            /// 自动模式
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
            /// 停止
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

            bool _home;      
            /// <summary>
            /// 原点复归
            /// </summary>
            public bool Home
            {
                get
                {
                    return _home;
                }
                set
                {
                    if(_home != value)
                    {  
                        _home = value;
                        OnPropertyChanged("Home");
                    }
                }
            }

            bool _reset;      
            /// <summary>
            /// 复位
            /// </summary>
            public bool Reset
            {
                get
                {
                    return _reset;
                }
                set
                {
                    if(_reset != value)
                    {  
                        _reset = value;
                        OnPropertyChanged("Reset");
                    }
                }
            }

            bool _parapause;      
            /// <summary>
            /// 暂停取料
            /// </summary>
            public bool ParaPause
            {
                get
                {
                    return _parapause;
                }
                set
                {
                    if(_parapause != value)
                    {  
                        _parapause = value;
                        OnPropertyChanged("ParaPause");
                    }
                }
            }

            bool _pause;      
            /// <summary>
            /// 暂停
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

            bool _cutstart;      
            /// <summary>
            /// 开始切割
            /// </summary>
            public bool CutStart
            {
                get
                {
                    return _cutstart;
                }
                set
                {
                    if(_cutstart != value)
                    {  
                        _cutstart = value;
                        OnPropertyChanged("CutStart");
                    }
                }
            }

            bool _cutpause;      
            /// <summary>
            /// 切割暂停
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
            /// 取消切割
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

            bool _cut;      
            /// <summary>
            /// 允许切割
            /// </summary>
            public bool Cut
            {
                get
                {
                    return _cut;
                }
                set
                {
                    if(_cut != value)
                    {  
                        _cut = value;
                        OnPropertyChanged("Cut");
                    }
                }
            }

            bool _clean;      
            /// <summary>
            /// 允许清洗
            /// </summary>
            public bool Clean
            {
                get
                {
                    return _clean;
                }
                set
                {
                    if(_clean != value)
                    {  
                        _clean = value;
                        OnPropertyChanged("Clean");
                    }
                }
            }

            bool _zemgup;      
            /// <summary>
            /// Z轴急停抬起
            /// </summary>
            public bool ZEMGUP
            {
                get
                {
                    return _zemgup;
                }
                set
                {
                    if(_zemgup != value)
                    {  
                        _zemgup = value;
                        OnPropertyChanged("ZEMGUP");
                    }
                }
            }

            bool _zlock;      
            /// <summary>
            /// 切割时锁Z轴
            /// </summary>
            public bool ZLock
            {
                get
                {
                    return _zlock;
                }
                set
                {
                    if(_zlock != value)
                    {  
                        _zlock = value;
                        OnPropertyChanged("ZLock");
                    }
                }
            }

            bool _dataclear;      
            /// <summary>
            /// 清除切割数据
            /// </summary>
            public bool DataClear
            {
                get
                {
                    return _dataclear;
                }
                set
                {
                    if(_dataclear != value)
                    {  
                        _dataclear = value;
                        OnPropertyChanged("DataClear");
                    }
                }
            }

            bool _linkage;      
            /// <summary>
            /// 切割时联动
            /// </summary>
            public bool Linkage
            {
                get
                {
                    return _linkage;
                }
                set
                {
                    if(_linkage != value)
                    {  
                        _linkage = value;
                        OnPropertyChanged("Linkage");
                    }
                }
            }

            bool _trunktoload;      
            /// <summary>
            /// 载台到上下料位
            /// </summary>
            public bool TrunkToLoad
            {
                get
                {
                    return _trunktoload;
                }
                set
                {
                    if(_trunktoload != value)
                    {  
                        _trunktoload = value;
                        OnPropertyChanged("TrunkToLoad");
                    }
                }
            }

            bool _cutting;      
            /// <summary>
            /// 载台切割中
            /// </summary>
            public bool Cutting
            {
                get
                {
                    return _cutting;
                }
                set
                {
                    if(_cutting != value)
                    {  
                        _cutting = value;
                        OnPropertyChanged("Cutting");
                    }
                }
            }

            bool _softwareready;      
            /// <summary>
            /// 软件准备好
            /// </summary>
            public bool SoftwareReady
            {
                get
                {
                    return _softwareready;
                }
                set
                {
                    if(_softwareready != value)
                    {  
                        _softwareready = value;
                        OnPropertyChanged("SoftwareReady");
                    }
                }
            }

            bool _loadrequest;      
            /// <summary>
            /// 请求上料
            /// </summary>
            public bool LoadRequest
            {
                get
                {
                    return _loadrequest;
                }
                set
                {
                    if(_loadrequest != value)
                    {  
                        _loadrequest = value;
                        OnPropertyChanged("LoadRequest");
                    }
                }
            }

            bool _unloadrequest;      
            /// <summary>
            /// 请求下料
            /// </summary>
            public bool UnloadRequest
            {
                get
                {
                    return _unloadrequest;
                }
                set
                {
                    if(_unloadrequest != value)
                    {  
                        _unloadrequest = value;
                        OnPropertyChanged("UnloadRequest");
                    }
                }
            }

            bool _ncs1;      
            /// <summary>
            /// 主轴1非接触式测高
            /// </summary>
            public bool NCS1
            {
                get
                {
                    return _ncs1;
                }
                set
                {
                    if(_ncs1 != value)
                    {  
                        _ncs1 = value;
                        OnPropertyChanged("NCS1");
                    }
                }
            }

            bool _ncs2;      
            /// <summary>
            /// 主轴2非接触式测高
            /// </summary>
            public bool NCS2
            {
                get
                {
                    return _ncs2;
                }
                set
                {
                    if(_ncs2 != value)
                    {  
                        _ncs2 = value;
                        OnPropertyChanged("NCS2");
                    }
                }
            }

            bool _cs1;      
            /// <summary>
            /// 主轴1接触式测高
            /// </summary>
            public bool CS1
            {
                get
                {
                    return _cs1;
                }
                set
                {
                    if(_cs1 != value)
                    {  
                        _cs1 = value;
                        OnPropertyChanged("CS1");
                    }
                }
            }

            bool _cs2;      
            /// <summary>
            /// 主轴2接触式测高
            /// </summary>
            public bool CS2
            {
                get
                {
                    return _cs2;
                }
                set
                {
                    if(_cs2 != value)
                    {  
                        _cs2 = value;
                        OnPropertyChanged("CS2");
                    }
                }
            }

            bool _sharpen1;      
            /// <summary>
            /// 主轴1磨刀板测高指令
            /// </summary>
            public bool Sharpen1
            {
                get
                {
                    return _sharpen1;
                }
                set
                {
                    if(_sharpen1 != value)
                    {  
                        _sharpen1 = value;
                        OnPropertyChanged("Sharpen1");
                    }
                }
            }

            bool _sharpen2;      
            /// <summary>
            /// 主轴2磨刀板测高指令
            /// </summary>
            public bool Sharpen2
            {
                get
                {
                    return _sharpen2;
                }
                set
                {
                    if(_sharpen2 != value)
                    {  
                        _sharpen2 = value;
                        OnPropertyChanged("Sharpen2");
                    }
                }
            }

            short _cutpara_0;      
            /// <summary>
            /// 切割模式及参数_0
            /// </summary>
            public short CutPara_0
            {
                get
                {
                    return _cutpara_0;
                }
                set
                {
                    if(_cutpara_0 != value)
                    {  
                        _cutpara_0 = value;
                        OnPropertyChanged("CutPara_0");
                    }
                }
            }

            short _cutpara_1;      
            /// <summary>
            /// 切割模式及参数_1
            /// </summary>
            public short CutPara_1
            {
                get
                {
                    return _cutpara_1;
                }
                set
                {
                    if(_cutpara_1 != value)
                    {  
                        _cutpara_1 = value;
                        OnPropertyChanged("CutPara_1");
                    }
                }
            }

            short _cutpara_2;      
            /// <summary>
            /// 切割模式及参数_2
            /// </summary>
            public short CutPara_2
            {
                get
                {
                    return _cutpara_2;
                }
                set
                {
                    if(_cutpara_2 != value)
                    {  
                        _cutpara_2 = value;
                        OnPropertyChanged("CutPara_2");
                    }
                }
            }

            short _cutpara_3;      
            /// <summary>
            /// 切割模式及参数_3
            /// </summary>
            public short CutPara_3
            {
                get
                {
                    return _cutpara_3;
                }
                set
                {
                    if(_cutpara_3 != value)
                    {  
                        _cutpara_3 = value;
                        OnPropertyChanged("CutPara_3");
                    }
                }
            }

            short _cutpara_4;      
            /// <summary>
            /// 切割模式及参数_4
            /// </summary>
            public short CutPara_4
            {
                get
                {
                    return _cutpara_4;
                }
                set
                {
                    if(_cutpara_4 != value)
                    {  
                        _cutpara_4 = value;
                        OnPropertyChanged("CutPara_4");
                    }
                }
            }

            short _cutpara_5;      
            /// <summary>
            /// 切割模式及参数_5
            /// </summary>
            public short CutPara_5
            {
                get
                {
                    return _cutpara_5;
                }
                set
                {
                    if(_cutpara_5 != value)
                    {  
                        _cutpara_5 = value;
                        OnPropertyChanged("CutPara_5");
                    }
                }
            }

            short _cutpara_6;      
            /// <summary>
            /// 切割模式及参数_6
            /// </summary>
            public short CutPara_6
            {
                get
                {
                    return _cutpara_6;
                }
                set
                {
                    if(_cutpara_6 != value)
                    {  
                        _cutpara_6 = value;
                        OnPropertyChanged("CutPara_6");
                    }
                }
            }

            short _cutpara_7;      
            /// <summary>
            /// 切割模式及参数_7
            /// </summary>
            public short CutPara_7
            {
                get
                {
                    return _cutpara_7;
                }
                set
                {
                    if(_cutpara_7 != value)
                    {  
                        _cutpara_7 = value;
                        OnPropertyChanged("CutPara_7");
                    }
                }
            }

            short _cutpara_8;      
            /// <summary>
            /// 切割模式及参数_8
            /// </summary>
            public short CutPara_8
            {
                get
                {
                    return _cutpara_8;
                }
                set
                {
                    if(_cutpara_8 != value)
                    {  
                        _cutpara_8 = value;
                        OnPropertyChanged("CutPara_8");
                    }
                }
            }

            short _cutpara_9;      
            /// <summary>
            /// 切割模式及参数_9
            /// </summary>
            public short CutPara_9
            {
                get
                {
                    return _cutpara_9;
                }
                set
                {
                    if(_cutpara_9 != value)
                    {  
                        _cutpara_9 = value;
                        OnPropertyChanged("CutPara_9");
                    }
                }
            }

            bool _cutwritedone_a1;      
            /// <summary>
            /// 
            /// </summary>
            public bool CutWriteDone_A1
            {
                get
                {
                    return _cutwritedone_a1;
                }
                set
                {
                    if(_cutwritedone_a1 != value)
                    {  
                        _cutwritedone_a1 = value;
                        OnPropertyChanged("CutWriteDone_A1");
                    }
                }
            }

            short _cutidz1_a1;      
            /// <summary>
            /// Z1切割道序号_A1
            /// </summary>
            public short CutIDZ1_A1
            {
                get
                {
                    return _cutidz1_a1;
                }
                set
                {
                    if(_cutidz1_a1 != value)
                    {  
                        _cutidz1_a1 = value;
                        OnPropertyChanged("CutIDZ1_A1");
                    }
                }
            }

            short _cutidz2_a1;      
            /// <summary>
            /// Z2切割道序号_A1
            /// </summary>
            public short CutIDZ2_A1
            {
                get
                {
                    return _cutidz2_a1;
                }
                set
                {
                    if(_cutidz2_a1 != value)
                    {  
                        _cutidz2_a1 = value;
                        OnPropertyChanged("CutIDZ2_A1");
                    }
                }
            }

            float _xvelocity_a1;      
            /// <summary>
            /// X轴切割速度_A1
            /// </summary>
            public float XVelocity_A1
            {
                get
                {
                    return _xvelocity_a1;
                }
                set
                {
                    if(_xvelocity_a1 != value)
                    {  
                        _xvelocity_a1 = value;
                        OnPropertyChanged("XVelocity_A1");
                    }
                }
            }

            float _xstartposition_a1;      
            /// <summary>
            /// X轴运动起点_A1
            /// </summary>
            public float XStartPosition_A1
            {
                get
                {
                    return _xstartposition_a1;
                }
                set
                {
                    if(_xstartposition_a1 != value)
                    {  
                        _xstartposition_a1 = value;
                        OnPropertyChanged("XStartPosition_A1");
                    }
                }
            }

            float _xendposition_a1;      
            /// <summary>
            /// X轴运动终点_A1
            /// </summary>
            public float XEndPosition_A1
            {
                get
                {
                    return _xendposition_a1;
                }
                set
                {
                    if(_xendposition_a1 != value)
                    {  
                        _xendposition_a1 = value;
                        OnPropertyChanged("XEndPosition_A1");
                    }
                }
            }

            float _xcutonposition_a1_0;      
            /// <summary>
            /// X轴切割起点_A1_0
            /// </summary>
            public float XCutONPosition_A1_0
            {
                get
                {
                    return _xcutonposition_a1_0;
                }
                set
                {
                    if(_xcutonposition_a1_0 != value)
                    {  
                        _xcutonposition_a1_0 = value;
                        OnPropertyChanged("XCutONPosition_A1_0");
                    }
                }
            }

            float _xcutonposition_a1_1;      
            /// <summary>
            /// X轴切割起点_A1_1
            /// </summary>
            public float XCutONPosition_A1_1
            {
                get
                {
                    return _xcutonposition_a1_1;
                }
                set
                {
                    if(_xcutonposition_a1_1 != value)
                    {  
                        _xcutonposition_a1_1 = value;
                        OnPropertyChanged("XCutONPosition_A1_1");
                    }
                }
            }

            float _xcutoffposition_a1_0;      
            /// <summary>
            /// X轴切割终点_A1_0
            /// </summary>
            public float XCutOFFPosition_A1_0
            {
                get
                {
                    return _xcutoffposition_a1_0;
                }
                set
                {
                    if(_xcutoffposition_a1_0 != value)
                    {  
                        _xcutoffposition_a1_0 = value;
                        OnPropertyChanged("XCutOFFPosition_A1_0");
                    }
                }
            }

            float _xcutoffposition_a1_1;      
            /// <summary>
            /// X轴切割终点_A1_1
            /// </summary>
            public float XCutOFFPosition_A1_1
            {
                get
                {
                    return _xcutoffposition_a1_1;
                }
                set
                {
                    if(_xcutoffposition_a1_1 != value)
                    {  
                        _xcutoffposition_a1_1 = value;
                        OnPropertyChanged("XCutOFFPosition_A1_1");
                    }
                }
            }

            float _y1position_a1;      
            /// <summary>
            /// 主轴1Y轴切割位置_A1
            /// </summary>
            public float Y1Position_A1
            {
                get
                {
                    return _y1position_a1;
                }
                set
                {
                    if(_y1position_a1 != value)
                    {  
                        _y1position_a1 = value;
                        OnPropertyChanged("Y1Position_A1");
                    }
                }
            }

            float _y2position_a1;      
            /// <summary>
            /// 主轴2Y轴切割位置_A1
            /// </summary>
            public float Y2Position_A1
            {
                get
                {
                    return _y2position_a1;
                }
                set
                {
                    if(_y2position_a1 != value)
                    {  
                        _y2position_a1 = value;
                        OnPropertyChanged("Y2Position_A1");
                    }
                }
            }

            float _z1position_a1;      
            /// <summary>
            /// 主轴1Z轴切割位置_A1
            /// </summary>
            public float Z1Position_A1
            {
                get
                {
                    return _z1position_a1;
                }
                set
                {
                    if(_z1position_a1 != value)
                    {  
                        _z1position_a1 = value;
                        OnPropertyChanged("Z1Position_A1");
                    }
                }
            }

            float _z2position_a1;      
            /// <summary>
            /// 主轴2Z轴切割位置_A1
            /// </summary>
            public float Z2Position_A1
            {
                get
                {
                    return _z2position_a1;
                }
                set
                {
                    if(_z2position_a1 != value)
                    {  
                        _z2position_a1 = value;
                        OnPropertyChanged("Z2Position_A1");
                    }
                }
            }

            bool _cutwritedone_a2;      
            /// <summary>
            /// 
            /// </summary>
            public bool CutWriteDone_A2
            {
                get
                {
                    return _cutwritedone_a2;
                }
                set
                {
                    if(_cutwritedone_a2 != value)
                    {  
                        _cutwritedone_a2 = value;
                        OnPropertyChanged("CutWriteDone_A2");
                    }
                }
            }

            short _cutidz1_a2;      
            /// <summary>
            /// Z1切割道序号_A2
            /// </summary>
            public short CutIDZ1_A2
            {
                get
                {
                    return _cutidz1_a2;
                }
                set
                {
                    if(_cutidz1_a2 != value)
                    {  
                        _cutidz1_a2 = value;
                        OnPropertyChanged("CutIDZ1_A2");
                    }
                }
            }

            short _cutidz2_a2;      
            /// <summary>
            /// Z2切割道序号_A2
            /// </summary>
            public short CutIDZ2_A2
            {
                get
                {
                    return _cutidz2_a2;
                }
                set
                {
                    if(_cutidz2_a2 != value)
                    {  
                        _cutidz2_a2 = value;
                        OnPropertyChanged("CutIDZ2_A2");
                    }
                }
            }

            float _xvelocity_a2;      
            /// <summary>
            /// X轴切割速度_A1
            /// </summary>
            public float XVelocity_A2
            {
                get
                {
                    return _xvelocity_a2;
                }
                set
                {
                    if(_xvelocity_a2 != value)
                    {  
                        _xvelocity_a2 = value;
                        OnPropertyChanged("XVelocity_A2");
                    }
                }
            }

            float _xstartposition_a2;      
            /// <summary>
            /// X轴运动起点_A2
            /// </summary>
            public float XStartPosition_A2
            {
                get
                {
                    return _xstartposition_a2;
                }
                set
                {
                    if(_xstartposition_a2 != value)
                    {  
                        _xstartposition_a2 = value;
                        OnPropertyChanged("XStartPosition_A2");
                    }
                }
            }

            float _xendposition_a2;      
            /// <summary>
            /// X轴运动终点_A2
            /// </summary>
            public float XEndPosition_A2
            {
                get
                {
                    return _xendposition_a2;
                }
                set
                {
                    if(_xendposition_a2 != value)
                    {  
                        _xendposition_a2 = value;
                        OnPropertyChanged("XEndPosition_A2");
                    }
                }
            }

            float _xcutonposition_a2_0;      
            /// <summary>
            /// X轴切割起点_A2_0
            /// </summary>
            public float XCutONPosition_A2_0
            {
                get
                {
                    return _xcutonposition_a2_0;
                }
                set
                {
                    if(_xcutonposition_a2_0 != value)
                    {  
                        _xcutonposition_a2_0 = value;
                        OnPropertyChanged("XCutONPosition_A2_0");
                    }
                }
            }

            float _xcutonposition_a2_1;      
            /// <summary>
            /// X轴切割起点_A2_1
            /// </summary>
            public float XCutONPosition_A2_1
            {
                get
                {
                    return _xcutonposition_a2_1;
                }
                set
                {
                    if(_xcutonposition_a2_1 != value)
                    {  
                        _xcutonposition_a2_1 = value;
                        OnPropertyChanged("XCutONPosition_A2_1");
                    }
                }
            }

            float _xcutoffposition_a2_0;      
            /// <summary>
            /// X轴切割终点_A2_0
            /// </summary>
            public float XCutOFFPosition_A2_0
            {
                get
                {
                    return _xcutoffposition_a2_0;
                }
                set
                {
                    if(_xcutoffposition_a2_0 != value)
                    {  
                        _xcutoffposition_a2_0 = value;
                        OnPropertyChanged("XCutOFFPosition_A2_0");
                    }
                }
            }

            float _xcutoffposition_a2_1;      
            /// <summary>
            /// X轴切割终点_A2_1
            /// </summary>
            public float XCutOFFPosition_A2_1
            {
                get
                {
                    return _xcutoffposition_a2_1;
                }
                set
                {
                    if(_xcutoffposition_a2_1 != value)
                    {  
                        _xcutoffposition_a2_1 = value;
                        OnPropertyChanged("XCutOFFPosition_A2_1");
                    }
                }
            }

            float _y1position_a2;      
            /// <summary>
            /// 主轴1Y轴切割位置_A2
            /// </summary>
            public float Y1Position_A2
            {
                get
                {
                    return _y1position_a2;
                }
                set
                {
                    if(_y1position_a2 != value)
                    {  
                        _y1position_a2 = value;
                        OnPropertyChanged("Y1Position_A2");
                    }
                }
            }

            float _y2position_a2;      
            /// <summary>
            /// 主轴2Y轴切割位置_A2
            /// </summary>
            public float Y2Position_A2
            {
                get
                {
                    return _y2position_a2;
                }
                set
                {
                    if(_y2position_a2 != value)
                    {  
                        _y2position_a2 = value;
                        OnPropertyChanged("Y2Position_A2");
                    }
                }
            }

            float _z1position_a2;      
            /// <summary>
            /// 主轴1Z轴切割位置_A2
            /// </summary>
            public float Z1Position_A2
            {
                get
                {
                    return _z1position_a2;
                }
                set
                {
                    if(_z1position_a2 != value)
                    {  
                        _z1position_a2 = value;
                        OnPropertyChanged("Z1Position_A2");
                    }
                }
            }

            float _z2position_a2;      
            /// <summary>
            /// 主轴2Z轴切割位置_A2
            /// </summary>
            public float Z2Position_A2
            {
                get
                {
                    return _z2position_a2;
                }
                set
                {
                    if(_z2position_a2 != value)
                    {  
                        _z2position_a2 = value;
                        OnPropertyChanged("Z2Position_A2");
                    }
                }
            }


            public SDC_CMD_Struct_Block()
            {
                
            }

            /// <summary>Set PropertyValue By PropertyName
            /// </summary>
            public override void SetProperty(string PropertyName,object Value)
            {
                
                    if("Start"==PropertyName)
                    {
                        this.Start=(bool)Value;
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
                    

                    if("Home"==PropertyName)
                    {
                        this.Home=(bool)Value;
                    }
                    

                    if("Reset"==PropertyName)
                    {
                        this.Reset=(bool)Value;
                    }
                    

                    if("ParaPause"==PropertyName)
                    {
                        this.ParaPause=(bool)Value;
                    }
                    

                    if("Pause"==PropertyName)
                    {
                        this.Pause=(bool)Value;
                    }
                    

                    if("CutStart"==PropertyName)
                    {
                        this.CutStart=(bool)Value;
                    }
                    

                    if("CutPause"==PropertyName)
                    {
                        this.CutPause=(bool)Value;
                    }
                    

                    if("CutStop"==PropertyName)
                    {
                        this.CutStop=(bool)Value;
                    }
                    

                    if("Cut"==PropertyName)
                    {
                        this.Cut=(bool)Value;
                    }
                    

                    if("Clean"==PropertyName)
                    {
                        this.Clean=(bool)Value;
                    }
                    

                    if("ZEMGUP"==PropertyName)
                    {
                        this.ZEMGUP=(bool)Value;
                    }
                    

                    if("ZLock"==PropertyName)
                    {
                        this.ZLock=(bool)Value;
                    }
                    

                    if("DataClear"==PropertyName)
                    {
                        this.DataClear=(bool)Value;
                    }
                    

                    if("Linkage"==PropertyName)
                    {
                        this.Linkage=(bool)Value;
                    }
                    

                    if("TrunkToLoad"==PropertyName)
                    {
                        this.TrunkToLoad=(bool)Value;
                    }
                    

                    if("Cutting"==PropertyName)
                    {
                        this.Cutting=(bool)Value;
                    }
                    

                    if("SoftwareReady"==PropertyName)
                    {
                        this.SoftwareReady=(bool)Value;
                    }
                    

                    if("LoadRequest"==PropertyName)
                    {
                        this.LoadRequest=(bool)Value;
                    }
                    

                    if("UnloadRequest"==PropertyName)
                    {
                        this.UnloadRequest=(bool)Value;
                    }
                    

                    if("NCS1"==PropertyName)
                    {
                        this.NCS1=(bool)Value;
                    }
                    

                    if("NCS2"==PropertyName)
                    {
                        this.NCS2=(bool)Value;
                    }
                    

                    if("CS1"==PropertyName)
                    {
                        this.CS1=(bool)Value;
                    }
                    

                    if("CS2"==PropertyName)
                    {
                        this.CS2=(bool)Value;
                    }
                    

                    if("Sharpen1"==PropertyName)
                    {
                        this.Sharpen1=(bool)Value;
                    }
                    

                    if("Sharpen2"==PropertyName)
                    {
                        this.Sharpen2=(bool)Value;
                    }
                    

                    if("CutPara_0"==PropertyName)
                    {
                        this.CutPara_0=(short)Value;
                    }
                    

                    if("CutPara_1"==PropertyName)
                    {
                        this.CutPara_1=(short)Value;
                    }
                    

                    if("CutPara_2"==PropertyName)
                    {
                        this.CutPara_2=(short)Value;
                    }
                    

                    if("CutPara_3"==PropertyName)
                    {
                        this.CutPara_3=(short)Value;
                    }
                    

                    if("CutPara_4"==PropertyName)
                    {
                        this.CutPara_4=(short)Value;
                    }
                    

                    if("CutPara_5"==PropertyName)
                    {
                        this.CutPara_5=(short)Value;
                    }
                    

                    if("CutPara_6"==PropertyName)
                    {
                        this.CutPara_6=(short)Value;
                    }
                    

                    if("CutPara_7"==PropertyName)
                    {
                        this.CutPara_7=(short)Value;
                    }
                    

                    if("CutPara_8"==PropertyName)
                    {
                        this.CutPara_8=(short)Value;
                    }
                    

                    if("CutPara_9"==PropertyName)
                    {
                        this.CutPara_9=(short)Value;
                    }
                    

                    if("CutWriteDone_A1"==PropertyName)
                    {
                        this.CutWriteDone_A1=(bool)Value;
                    }
                    

                    if("CutIDZ1_A1"==PropertyName)
                    {
                        this.CutIDZ1_A1=(short)Value;
                    }
                    

                    if("CutIDZ2_A1"==PropertyName)
                    {
                        this.CutIDZ2_A1=(short)Value;
                    }
                    

                    if("XVelocity_A1"==PropertyName)
                    {
                        this.XVelocity_A1=(float)Value;
                    }
                    

                    if("XStartPosition_A1"==PropertyName)
                    {
                        this.XStartPosition_A1=(float)Value;
                    }
                    

                    if("XEndPosition_A1"==PropertyName)
                    {
                        this.XEndPosition_A1=(float)Value;
                    }
                    

                    if("XCutONPosition_A1_0"==PropertyName)
                    {
                        this.XCutONPosition_A1_0=(float)Value;
                    }
                    

                    if("XCutONPosition_A1_1"==PropertyName)
                    {
                        this.XCutONPosition_A1_1=(float)Value;
                    }
                    

                    if("XCutOFFPosition_A1_0"==PropertyName)
                    {
                        this.XCutOFFPosition_A1_0=(float)Value;
                    }
                    

                    if("XCutOFFPosition_A1_1"==PropertyName)
                    {
                        this.XCutOFFPosition_A1_1=(float)Value;
                    }
                    

                    if("Y1Position_A1"==PropertyName)
                    {
                        this.Y1Position_A1=(float)Value;
                    }
                    

                    if("Y2Position_A1"==PropertyName)
                    {
                        this.Y2Position_A1=(float)Value;
                    }
                    

                    if("Z1Position_A1"==PropertyName)
                    {
                        this.Z1Position_A1=(float)Value;
                    }
                    

                    if("Z2Position_A1"==PropertyName)
                    {
                        this.Z2Position_A1=(float)Value;
                    }
                    

                    if("CutWriteDone_A2"==PropertyName)
                    {
                        this.CutWriteDone_A2=(bool)Value;
                    }
                    

                    if("CutIDZ1_A2"==PropertyName)
                    {
                        this.CutIDZ1_A2=(short)Value;
                    }
                    

                    if("CutIDZ2_A2"==PropertyName)
                    {
                        this.CutIDZ2_A2=(short)Value;
                    }
                    

                    if("XVelocity_A2"==PropertyName)
                    {
                        this.XVelocity_A2=(float)Value;
                    }
                    

                    if("XStartPosition_A2"==PropertyName)
                    {
                        this.XStartPosition_A2=(float)Value;
                    }
                    

                    if("XEndPosition_A2"==PropertyName)
                    {
                        this.XEndPosition_A2=(float)Value;
                    }
                    

                    if("XCutONPosition_A2_0"==PropertyName)
                    {
                        this.XCutONPosition_A2_0=(float)Value;
                    }
                    

                    if("XCutONPosition_A2_1"==PropertyName)
                    {
                        this.XCutONPosition_A2_1=(float)Value;
                    }
                    

                    if("XCutOFFPosition_A2_0"==PropertyName)
                    {
                        this.XCutOFFPosition_A2_0=(float)Value;
                    }
                    

                    if("XCutOFFPosition_A2_1"==PropertyName)
                    {
                        this.XCutOFFPosition_A2_1=(float)Value;
                    }
                    

                    if("Y1Position_A2"==PropertyName)
                    {
                        this.Y1Position_A2=(float)Value;
                    }
                    

                    if("Y2Position_A2"==PropertyName)
                    {
                        this.Y2Position_A2=(float)Value;
                    }
                    

                    if("Z1Position_A2"==PropertyName)
                    {
                        this.Z1Position_A2=(float)Value;
                    }
                    

                    if("Z2Position_A2"==PropertyName)
                    {
                        this.Z2Position_A2=(float)Value;
                    }
                    

            }
            

            /// <summary>Get PropertyValue By PropertyName
            /// </summary>
            public override object GetProperty(string PropertyName)
            {
                
                    if("Start"==PropertyName)
                    {
                        return this.Start;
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
                    

                    if("Home"==PropertyName)
                    {
                        return this.Home;
                    }
                    

                    if("Reset"==PropertyName)
                    {
                        return this.Reset;
                    }
                    

                    if("ParaPause"==PropertyName)
                    {
                        return this.ParaPause;
                    }
                    

                    if("Pause"==PropertyName)
                    {
                        return this.Pause;
                    }
                    

                    if("CutStart"==PropertyName)
                    {
                        return this.CutStart;
                    }
                    

                    if("CutPause"==PropertyName)
                    {
                        return this.CutPause;
                    }
                    

                    if("CutStop"==PropertyName)
                    {
                        return this.CutStop;
                    }
                    

                    if("Cut"==PropertyName)
                    {
                        return this.Cut;
                    }
                    

                    if("Clean"==PropertyName)
                    {
                        return this.Clean;
                    }
                    

                    if("ZEMGUP"==PropertyName)
                    {
                        return this.ZEMGUP;
                    }
                    

                    if("ZLock"==PropertyName)
                    {
                        return this.ZLock;
                    }
                    

                    if("DataClear"==PropertyName)
                    {
                        return this.DataClear;
                    }
                    

                    if("Linkage"==PropertyName)
                    {
                        return this.Linkage;
                    }
                    

                    if("TrunkToLoad"==PropertyName)
                    {
                        return this.TrunkToLoad;
                    }
                    

                    if("Cutting"==PropertyName)
                    {
                        return this.Cutting;
                    }
                    

                    if("SoftwareReady"==PropertyName)
                    {
                        return this.SoftwareReady;
                    }
                    

                    if("LoadRequest"==PropertyName)
                    {
                        return this.LoadRequest;
                    }
                    

                    if("UnloadRequest"==PropertyName)
                    {
                        return this.UnloadRequest;
                    }
                    

                    if("NCS1"==PropertyName)
                    {
                        return this.NCS1;
                    }
                    

                    if("NCS2"==PropertyName)
                    {
                        return this.NCS2;
                    }
                    

                    if("CS1"==PropertyName)
                    {
                        return this.CS1;
                    }
                    

                    if("CS2"==PropertyName)
                    {
                        return this.CS2;
                    }
                    

                    if("Sharpen1"==PropertyName)
                    {
                        return this.Sharpen1;
                    }
                    

                    if("Sharpen2"==PropertyName)
                    {
                        return this.Sharpen2;
                    }
                    

                    if("CutPara_0"==PropertyName)
                    {
                        return this.CutPara_0;
                    }
                    

                    if("CutPara_1"==PropertyName)
                    {
                        return this.CutPara_1;
                    }
                    

                    if("CutPara_2"==PropertyName)
                    {
                        return this.CutPara_2;
                    }
                    

                    if("CutPara_3"==PropertyName)
                    {
                        return this.CutPara_3;
                    }
                    

                    if("CutPara_4"==PropertyName)
                    {
                        return this.CutPara_4;
                    }
                    

                    if("CutPara_5"==PropertyName)
                    {
                        return this.CutPara_5;
                    }
                    

                    if("CutPara_6"==PropertyName)
                    {
                        return this.CutPara_6;
                    }
                    

                    if("CutPara_7"==PropertyName)
                    {
                        return this.CutPara_7;
                    }
                    

                    if("CutPara_8"==PropertyName)
                    {
                        return this.CutPara_8;
                    }
                    

                    if("CutPara_9"==PropertyName)
                    {
                        return this.CutPara_9;
                    }
                    

                    if("CutWriteDone_A1"==PropertyName)
                    {
                        return this.CutWriteDone_A1;
                    }
                    

                    if("CutIDZ1_A1"==PropertyName)
                    {
                        return this.CutIDZ1_A1;
                    }
                    

                    if("CutIDZ2_A1"==PropertyName)
                    {
                        return this.CutIDZ2_A1;
                    }
                    

                    if("XVelocity_A1"==PropertyName)
                    {
                        return this.XVelocity_A1;
                    }
                    

                    if("XStartPosition_A1"==PropertyName)
                    {
                        return this.XStartPosition_A1;
                    }
                    

                    if("XEndPosition_A1"==PropertyName)
                    {
                        return this.XEndPosition_A1;
                    }
                    

                    if("XCutONPosition_A1_0"==PropertyName)
                    {
                        return this.XCutONPosition_A1_0;
                    }
                    

                    if("XCutONPosition_A1_1"==PropertyName)
                    {
                        return this.XCutONPosition_A1_1;
                    }
                    

                    if("XCutOFFPosition_A1_0"==PropertyName)
                    {
                        return this.XCutOFFPosition_A1_0;
                    }
                    

                    if("XCutOFFPosition_A1_1"==PropertyName)
                    {
                        return this.XCutOFFPosition_A1_1;
                    }
                    

                    if("Y1Position_A1"==PropertyName)
                    {
                        return this.Y1Position_A1;
                    }
                    

                    if("Y2Position_A1"==PropertyName)
                    {
                        return this.Y2Position_A1;
                    }
                    

                    if("Z1Position_A1"==PropertyName)
                    {
                        return this.Z1Position_A1;
                    }
                    

                    if("Z2Position_A1"==PropertyName)
                    {
                        return this.Z2Position_A1;
                    }
                    

                    if("CutWriteDone_A2"==PropertyName)
                    {
                        return this.CutWriteDone_A2;
                    }
                    

                    if("CutIDZ1_A2"==PropertyName)
                    {
                        return this.CutIDZ1_A2;
                    }
                    

                    if("CutIDZ2_A2"==PropertyName)
                    {
                        return this.CutIDZ2_A2;
                    }
                    

                    if("XVelocity_A2"==PropertyName)
                    {
                        return this.XVelocity_A2;
                    }
                    

                    if("XStartPosition_A2"==PropertyName)
                    {
                        return this.XStartPosition_A2;
                    }
                    

                    if("XEndPosition_A2"==PropertyName)
                    {
                        return this.XEndPosition_A2;
                    }
                    

                    if("XCutONPosition_A2_0"==PropertyName)
                    {
                        return this.XCutONPosition_A2_0;
                    }
                    

                    if("XCutONPosition_A2_1"==PropertyName)
                    {
                        return this.XCutONPosition_A2_1;
                    }
                    

                    if("XCutOFFPosition_A2_0"==PropertyName)
                    {
                        return this.XCutOFFPosition_A2_0;
                    }
                    

                    if("XCutOFFPosition_A2_1"==PropertyName)
                    {
                        return this.XCutOFFPosition_A2_1;
                    }
                    

                    if("Y1Position_A2"==PropertyName)
                    {
                        return this.Y1Position_A2;
                    }
                    

                    if("Y2Position_A2"==PropertyName)
                    {
                        return this.Y2Position_A2;
                    }
                    

                    if("Z1Position_A2"==PropertyName)
                    {
                        return this.Z1Position_A2;
                    }
                    

                    if("Z2Position_A2"==PropertyName)
                    {
                        return this.Z2Position_A2;
                    }
                    

                    return null;
            }
            


   }
}