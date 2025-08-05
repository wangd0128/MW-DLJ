using System.Collections.Generic;

namespace MaxWellData
{
   public class SDC_AXIS_MotionPAR_Struct_Block : BaseOrmonData
   {
            List<AxisMotionPara> _listofaxismotionpara = new List<AxisMotionPara>();      
            /// <summary>
            /// Axis
            /// </summary>
            public List<AxisMotionPara> ListOfAxisMotionPara
            {
                get
                {
                    return _listofaxismotionpara;
                }
                set
                {
                    if(_listofaxismotionpara != value)
                    {  
                        _listofaxismotionpara = value;
                        OnPropertyChanged("ListOfAxisMotionPara");
                    }
                }
            }


            public SDC_AXIS_MotionPAR_Struct_Block()
            {
                
                for (int i = 0; i < 32; i++)
                {
                    AxisMotionPara item = new AxisMotionPara();
                    ListOfAxisMotionPara.Add(item);
                }

            }

            /// <summary>Set PropertyValue By PropertyName
            /// </summary>
            public override void SetProperty(string PropertyName,object Value)
            {
                
                    if("ListOfAxisMotionPara"==PropertyName)
                    {
                        this.ListOfAxisMotionPara=(List<AxisMotionPara>)Value;
                    }
                    

            }
            

            /// <summary>Get PropertyValue By PropertyName
            /// </summary>
            public override object GetProperty(string PropertyName)
            {
                
                    if("ListOfAxisMotionPara"==PropertyName)
                    {
                        List<BaseOrmonData> list=new List<BaseOrmonData>();
                        foreach(var baseOrmonData in ListOfAxisMotionPara)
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
                   for (int i = 0; i < 32; i++)
                    {
                         _listofaxismotionpara[i].Initial(trxName,handler);
                    }
                }


   }
}