using System;

namespace MaxWellData
{
   public delegate void WriteDataHandler(BaseOrmonData baseOrmonData);
   public static class OrmonDataManager
   {
            public static Func<string,object,bool> WriteVariable;
            public static Func<BaseOrmonData,bool> SyncWriteOrmonDataWithReadCheck;
            public static Action<string> ConnectEvent;
            public static Func<string,object> ReadVariable;
            public static Action<string> DisConnectEvent;
            public static bool IsIntialTriger=true;
        
            private static SDC_AXIS_STATUS _sdc_axis_status = new SDC_AXIS_STATUS();
            /// <summary>newest data of SDC_AXIS_STATUS </summary>
            public static SDC_AXIS_STATUS SDC_AXIS_STATUS
            {
                get
                {
                    return _sdc_axis_status;
                }
                set
                {
                    _sdc_axis_status = value;
                }
            }
        
            private static SDC_CMD _sdc_cmd = new SDC_CMD();
            /// <summary>newest data of SDC_CMD </summary>
            public static SDC_CMD SDC_CMD
            {
                get
                {
                    return _sdc_cmd;
                }
                set
                {
                    _sdc_cmd = value;
                }
            }
        
            private static SDC_DATA _sdc_data = new SDC_DATA();
            /// <summary>newest data of SDC_DATA </summary>
            public static SDC_DATA SDC_DATA
            {
                get
                {
                    return _sdc_data;
                }
                set
                {
                    _sdc_data = value;
                }
            }
        
            private static SDC_AXIS_CMD _sdc_axis_cmd = new SDC_AXIS_CMD();
            /// <summary>newest data of SDC_AXIS_CMD </summary>
            public static SDC_AXIS_CMD SDC_AXIS_CMD
            {
                get
                {
                    return _sdc_axis_cmd;
                }
                set
                {
                    _sdc_axis_cmd = value;
                }
            }
        
            private static SDC_PARA _sdc_para = new SDC_PARA();
            /// <summary>newest data of SDC_PARA </summary>
            public static SDC_PARA SDC_PARA
            {
                get
                {
                    return _sdc_para;
                }
                set
                {
                    _sdc_para = value;
                }
            }
        
            private static SDC_STATUS _sdc_status = new SDC_STATUS();
            /// <summary>newest data of SDC_STATUS </summary>
            public static SDC_STATUS SDC_STATUS
            {
                get
                {
                    return _sdc_status;
                }
                set
                {
                    _sdc_status = value;
                }
            }
        
            private static SDC_AXIS_MotionPAR _sdc_axis_motionpar = new SDC_AXIS_MotionPAR();
            /// <summary>newest data of SDC_AXIS_MotionPAR </summary>
            public static SDC_AXIS_MotionPAR SDC_AXIS_MotionPAR
            {
                get
                {
                    return _sdc_axis_motionpar;
                }
                set
                {
                    _sdc_axis_motionpar = value;
                }
            }

            /// <summary>Update Each Tag Data By Tag Name
            /// </summary>
            public static void UpdateOrmonPLCData(string tagName,string className,string propertyName,object value)
            {
                
                    if("SDC_AXIS_STATUS"==tagName)
                    {
                        SDC_AXIS_STATUS.UpdateOrmonPLCData(className,propertyName,value);
                    }

                    if("SDC_CMD"==tagName)
                    {
                        SDC_CMD.UpdateOrmonPLCData(className,propertyName,value);
                    }

                    if("SDC_DATA"==tagName)
                    {
                        SDC_DATA.UpdateOrmonPLCData(className,propertyName,value);
                    }

                    if("SDC_AXIS_CMD"==tagName)
                    {
                        SDC_AXIS_CMD.UpdateOrmonPLCData(className,propertyName,value);
                    }

                    if("SDC_PARA"==tagName)
                    {
                        SDC_PARA.UpdateOrmonPLCData(className,propertyName,value);
                    }

                    if("SDC_STATUS"==tagName)
                    {
                        SDC_STATUS.UpdateOrmonPLCData(className,propertyName,value);
                    }

                    if("SDC_AXIS_MotionPAR"==tagName)
                    {
                        SDC_AXIS_MotionPAR.UpdateOrmonPLCData(className,propertyName,value);
                    }

            }
            
            /// <summary>Initial Each Tag Data By Tag Name
            /// </summary>
            public static void Initial(string tagName,string className,string trxName,WriteDataHandler handler)
            {
                
                    if("SDC_AXIS_STATUS"==tagName)
                    {
                        SDC_AXIS_STATUS.Initial(className,trxName,handler);
                    }

                    if("SDC_CMD"==tagName)
                    {
                        SDC_CMD.Initial(className,trxName,handler);
                    }

                    if("SDC_DATA"==tagName)
                    {
                        SDC_DATA.Initial(className,trxName,handler);
                    }

                    if("SDC_AXIS_CMD"==tagName)
                    {
                        SDC_AXIS_CMD.Initial(className,trxName,handler);
                    }

                    if("SDC_PARA"==tagName)
                    {
                        SDC_PARA.Initial(className,trxName,handler);
                    }

                    if("SDC_STATUS"==tagName)
                    {
                        SDC_STATUS.Initial(className,trxName,handler);
                    }

                    if("SDC_AXIS_MotionPAR"==tagName)
                    {
                        SDC_AXIS_MotionPAR.Initial(className,trxName,handler);
                    }

            }
            
            /// <summary>Get Base Class By Tag Name And Class Name
            /// </summary>
            public static BaseOrmonData GetBaseClass(string tagName,string className)
            {
                
                    if("SDC_AXIS_STATUS"==tagName)
                    {
                        return SDC_AXIS_STATUS.GetBaseClass(className);
                    }

                    if("SDC_CMD"==tagName)
                    {
                        return SDC_CMD.GetBaseClass(className);
                    }

                    if("SDC_DATA"==tagName)
                    {
                        return SDC_DATA.GetBaseClass(className);
                    }

                    if("SDC_AXIS_CMD"==tagName)
                    {
                        return SDC_AXIS_CMD.GetBaseClass(className);
                    }

                    if("SDC_PARA"==tagName)
                    {
                        return SDC_PARA.GetBaseClass(className);
                    }

                    if("SDC_STATUS"==tagName)
                    {
                        return SDC_STATUS.GetBaseClass(className);
                    }

                    if("SDC_AXIS_MotionPAR"==tagName)
                    {
                        return SDC_AXIS_MotionPAR.GetBaseClass(className);
                    }

                    return null;
            }
            
   }
}