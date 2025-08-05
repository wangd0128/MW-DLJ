using System.ComponentModel;

using System.Threading.Tasks;

using System;

namespace MaxWellData
{
   public abstract class BaseOrmonData : INotifyPropertyChanged
   {
            public event PropertyChangedEventHandler PropertyChanged;
            public abstract void SetProperty(string PropertyName,object Value);
            public abstract object GetProperty(string PropertyName);
            public string TrxName{get;private set;}
            public bool IsSturctListItem{get;set;}
            public bool IsItem{get;set;}
            public string ItemName{get;set;}
            public string ListStructItemName{get;set;}
            private event WriteDataHandler WriteDataEvent;
            
      		public void WritePropertyByName(string PropertyName,object data)
			{
				this.WriteProperty.Invoke(this,PropertyName,data);
			}
            
            public void SetWritePropertyEvent(Action<BaseOrmonData,string, object> WriteProperty)
			{
				this.WriteProperty=WriteProperty;
			}
            Action<BaseOrmonData,string, object> WriteProperty;
            
      		public object ReadPropertyByName(string PropertyName)
			{
                try
                {
                    return this.ReadProperty.Invoke(this,PropertyName);
                }
                catch(Exception ex)
                {
                    throw ex;
                }
				return null;
			}
            
            public void SetReadPropertyEvent(Func<BaseOrmonData,string, object> ReadProperty)
			{
				this.ReadProperty=ReadProperty;
			}
            Func<BaseOrmonData,string, object> ReadProperty;
            
      		public void MonitorPropertyByName(string PropertyName,bool Open)
			{
				this.MonitorProperty.Invoke(this,PropertyName,Open);
			}
            
            public void SetMonitorPropertyEvent(Action<BaseOrmonData,string,bool> MonitorProperty)
			{
				this.MonitorProperty=MonitorProperty;
			}
            Action<BaseOrmonData,string,bool> MonitorProperty;

            public void OnDataChanged()
            {
                if (WriteDataEvent != null)
                {
                    WriteDataEvent(this);
                }
            }
            internal void Initial(string trxName,WriteDataHandler handler)
            {         
                this.TrxName = trxName;
			    WriteDataEvent += handler;
               
            }

            protected void OnPropertyChanged(string Property)
            {
               if( PropertyChanged != null)
               {
                   Task.Run(()=> {PropertyChanged.Invoke(this,new PropertyChangedEventArgs(Property)); });
               }
            }
   }
}