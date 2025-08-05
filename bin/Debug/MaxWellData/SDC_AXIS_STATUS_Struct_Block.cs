using System.Collections.Generic;

namespace MaxWellData
{
   public class SDC_AXIS_STATUS_Struct_Block : BaseOrmonData
   {
            List<AxisStatusStruct> _listofaxisstatusstruct = new List<AxisStatusStruct>();      
            /// <summary>
            /// 轴
            /// </summary>
            public List<AxisStatusStruct> ListOfAxisStatusStruct
            {
                get
                {
                    return _listofaxisstatusstruct;
                }
                set
                {
                    if(_listofaxisstatusstruct != value)
                    {  
                        _listofaxisstatusstruct = value;
                        OnPropertyChanged("ListOfAxisStatusStruct");
                    }
                }
            }


            public SDC_AXIS_STATUS_Struct_Block()
            {
                
                for (int i = 0; i < 16; i++)
                {
                    AxisStatusStruct item = new AxisStatusStruct();
                    ListOfAxisStatusStruct.Add(item);
                }

            }

            /// <summary>Set PropertyValue By PropertyName
            /// </summary>
            public override void SetProperty(string PropertyName,object Value)
            {
                
                    if("ListOfAxisStatusStruct"==PropertyName)
                    {
                        this.ListOfAxisStatusStruct=(List<AxisStatusStruct>)Value;
                    }
                    

            }
            

            /// <summary>Get PropertyValue By PropertyName
            /// </summary>
            public override object GetProperty(string PropertyName)
            {
                
                    if("ListOfAxisStatusStruct"==PropertyName)
                    {
                        List<BaseOrmonData> list=new List<BaseOrmonData>();
                        foreach(var baseOrmonData in ListOfAxisStatusStruct)
                        {
                            list.Add(baseOrmonData);
                        }
                        return list;
                    }
                    

                    return null;
            }
            

                internal new void Initial(string trxName,WriteDataHandler handler)
                {   
                    base.Initial(trxName,handler);
                   for (int i = 0; i < 16; i++)
                    {
                         _listofaxisstatusstruct[i].Initial(trxName,handler);
                    }
                }


   }
}