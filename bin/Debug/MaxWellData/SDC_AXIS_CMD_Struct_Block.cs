using System.Collections.Generic;

namespace MaxWellData
{
   public class SDC_AXIS_CMD_Struct_Block : BaseOrmonData
   {
            List<AxisCMDStruct> _listofaxiscmdstruct = new List<AxisCMDStruct>();      
            /// <summary>
            /// 轴
            /// </summary>
            public List<AxisCMDStruct> ListOfAxisCMDStruct
            {
                get
                {
                    return _listofaxiscmdstruct;
                }
                set
                {
                    if(_listofaxiscmdstruct != value)
                    {  
                        _listofaxiscmdstruct = value;
                        OnPropertyChanged("ListOfAxisCMDStruct");
                    }
                }
            }


            public SDC_AXIS_CMD_Struct_Block()
            {
                
                for (int i = 0; i < 16; i++)
                {
                    AxisCMDStruct item = new AxisCMDStruct();
                    ListOfAxisCMDStruct.Add(item);
                }

            }

            /// <summary>Set PropertyValue By PropertyName
            /// </summary>
            public override void SetProperty(string PropertyName,object Value)
            {
                
                    if("ListOfAxisCMDStruct"==PropertyName)
                    {
                        this.ListOfAxisCMDStruct=(List<AxisCMDStruct>)Value;
                    }
                    

            }
            

            /// <summary>Get PropertyValue By PropertyName
            /// </summary>
            public override object GetProperty(string PropertyName)
            {
                
                    if("ListOfAxisCMDStruct"==PropertyName)
                    {
                        List<BaseOrmonData> list=new List<BaseOrmonData>();
                        foreach(var baseOrmonData in ListOfAxisCMDStruct)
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
                         _listofaxiscmdstruct[i].Initial(trxName,handler);
                    }
                }


   }
}