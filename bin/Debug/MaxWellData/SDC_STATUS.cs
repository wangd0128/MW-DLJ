namespace MaxWellData
{
   public class SDC_STATUS
   {
        
            private SDC_STATUS_Struct_Block _sdc_status_struct_block = new SDC_STATUS_Struct_Block();
            /// <summary>newest data of SDC_STATUS_Struct_Block </summary>
            public SDC_STATUS_Struct_Block SDC_STATUS_Struct_Block
            {
                get
                {
                    return _sdc_status_struct_block;
                }
                set
                {
                    _sdc_status_struct_block = value;
                }
            }

            /// <summary>Update Each Data By Class Name
            /// </summary>
            internal void UpdateOrmonPLCData(string className,string propertyName,object value)
            {
                
                    if("SDC_STATUS_Struct_Block"==className)
                    {
                        this.SDC_STATUS_Struct_Block.SetProperty(propertyName,value);
                    }

            }
            
            /// <summary>Initial Each Data By Class Name
            /// </summary>
            internal void Initial(string className,string trxName,WriteDataHandler handler)
            {
                
                    if("SDC_STATUS_Struct_Block"==className)
                    {
                        this.SDC_STATUS_Struct_Block.Initial(trxName,handler);
                    }

            }
            
            /// <summary>Get Base Class By Class Name
            /// </summary>
            public BaseOrmonData GetBaseClass(string className)
            {
                
                    if("SDC_STATUS_Struct_Block"==className)
                    {
                        return this.SDC_STATUS_Struct_Block;
                    }

                    return null;
            }
            
   }
}