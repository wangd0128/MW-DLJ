using MaxwellControl.Language;
using MaxWellData;
using MaxwellFramework.Core.Common;
using MaxwellFramework.Core.Interfaces;
using MXSDC2023.BLL;
using MXSDC2023.Models.Parameter;
using MXSDC2023.Models.Parameter.System;
using Stylet;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using MaxwellFramework.Core.Common.Command;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using MessageBox = MaxwellControl.Controls.MessageBox;
using System.Windows.Input;
using MaxwellControl.Tools;
using MXSDC2023.Common;
using MwFramework.ManagerService;

namespace MXSDC2023.UIComponent.ManufacturerMaintenance.ViewModel
{
    /// <summary>
    /// 气缸示教
    /// </summary>
    public class CylinderTeachingViewModel : Screen, IPage, INotifyPropertyChanged
    {
        #region Fields

        /// <summary>
        /// 页面名称
        /// </summary>
        public string Name { get; set; } = "CylinderTeaching";

        public new event PropertyChangedEventHandler PropertyChanged;

        private SDCParameter _sdcParameter;
        private bool isOn = false;
        private bool isOff = false;
        private ObservableCollection<CylinderParameterItem> _cylinderParameterItemList;
        private CylinderParameter cylinderParameter = new CylinderParameter();
        private CylinderParameterItem _selectedItem;

        #endregion

        #region Propertys

        /// <summary>
        /// 气缸开启命令
        /// </summary>
        public ICommand BtnOnCommand { get; set; }

        /// <summary>
        /// 气缸关闭命令
        /// </summary>
        public ICommand BtnOffCommand { get; set; }

        /// <summary>
        /// 参数辅助
        /// </summary>
        private ParameterHelper ParameterHelper { get; set; } = new ParameterHelper();

        /// <summary>
        /// 气缸参数集
        /// </summary>
        public ObservableCollection<CylinderParameterItem> CylinderParameterItemList
        {
            get => _cylinderParameterItemList;
            set
            {
                _cylinderParameterItemList = value;
                this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(CylinderParameterItemList)));
            }
        }
        /// <summary>
        /// 气缸参数
        /// </summary>
        public CylinderParameter CylinderParameter
        {
            get => cylinderParameter;
            set
            {
                cylinderParameter = value;
                this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(CylinderParameter)));
            }
        }

        /// <summary>
        /// 选择的参数
        /// </summary>
        public CylinderParameterItem SelectedItem
        {
            get { return _selectedItem; }
            set { _selectedItem = value; this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(SelectedItem))); }
        }

        /// <summary>
        /// 是否打开
        /// </summary>
        public bool IsOn
        {
            get => isOn;
            set
            {
                isOn = value;
                this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(IsOn)));
            }
        }

        /// <summary>
        /// 是否关闭
        /// </summary>
        public bool IsOff
        {
            get => isOff;
            set
            {
                isOff = value;
                this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(IsOff)));
            }
        }

        #endregion

        #region Initialize Function

        /// <summary>
        /// 构造函数
        /// </summary>
        public CylinderTeachingViewModel()
        {
            _sdcParameter = SDCManager.Instance.ParamterManager.Parameter;

            BtnOnCommand = new DelegateCommand(OpenClick);
            BtnOffCommand = new DelegateCommand(CloseClick);
        }

        #endregion

        #region Public Function

        /// <summary>
        /// 页面加载
        /// </summary>
        protected override void OnViewLoaded()
        {
            try
            {
                CylinderParameter.Copy(_sdcParameter.CylinderParameter);

                if (CylinderParameter.Item.Items.Count == 0)
                {
                    CylinderParameter.Item.Items.Add(new CylinderParameterItem() { Name = "Z1刀架气缸", TPAddress = "TP_34", TLAddress = "TL_34", CloseTPAddress = "TP_35", CloseTLAddress = "TL_35", TimeAddress = "Data_80", CloseTimeAddress = "Data_81" });
                    CylinderParameter.Item.Items.Add(new CylinderParameterItem() { Name = "Z2刀架气缸", TPAddress = "TP_36", TLAddress = "TL_36", CloseTPAddress = "TP_37", CloseTLAddress = "TL_37", TimeAddress = "Data_82", CloseTimeAddress = "Data_83" });
                    CylinderParameter.Item.Items.Add(new CylinderParameterItem() { Name = "Z1NCS气缸", TPAddress = "TP_40", TLAddress = "TL_40", CloseTPAddress = "TP_41", CloseTLAddress = "TL_41", TimeAddress = "Data_84", CloseTimeAddress = "Data_85" });
                    CylinderParameter.Item.Items.Add(new CylinderParameterItem() { Name = "Z2NCS气缸", TPAddress = "TP_42", TLAddress = "TL_42", CloseTPAddress = "TP_43", CloseTLAddress = "TL_43", TimeAddress = "Data_86", CloseTimeAddress = "Data_87" });
                    CylinderParameter.Item.Items.Add(new CylinderParameterItem() { Name = "Z1切割门", TPAddress = "TP_46", TLAddress = "TL_46", CloseTPAddress = "TP_47", CloseTLAddress = "TL_47", TimeAddress = "Data_88", CloseTimeAddress = "Data_89" });
                    CylinderParameter.Item.Items.Add(new CylinderParameterItem() { Name = "Z2切割门", TPAddress = "TP_46", TLAddress = "TL_46", CloseTPAddress = "TP_47", CloseTLAddress = "TL_47", TimeAddress = "Data_90", CloseTimeAddress = "Data_91" });
                    CylinderParameter.Item.Items.Add(new CylinderParameterItem() { Name = "夹爪夹料气缸", TPAddress = "TP_32", TLAddress = "TL_32", CloseTPAddress = "TP_33", CloseTLAddress = "TL_33", TimeAddress = "Data_92", CloseTimeAddress = "Data_93" });
                    CylinderParameter.Item.Items.Add(new CylinderParameterItem() { Name = "上手臂平移气缸", TPAddress = "TP_78", TLAddress = "TL_78", CloseTPAddress = "TP_79", CloseTLAddress = "TL_79", TimeAddress = "Data_94", CloseTimeAddress = "Data_95" });
                    CylinderParameter.Item.Items.Add(new CylinderParameterItem() { Name = "清洗挡水帘气缸", TPAddress = "TP_44", TLAddress = "TL_44", CloseTPAddress = "TP_45", CloseTLAddress = "TL_45", TimeAddress = "Data_96", CloseTimeAddress = "Data_97" });
                }

                CylinderParameterItemList = CylinderParameter.Item.Items;

                foreach (var item in CylinderParameterItemList)
                {
                    var param = CylinderParameter.Item.Items.FirstOrDefault(s => s.Name == item.Name);
                    item.CurrentOnTime = double.Parse(OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.ReadPropertyByName(item.TimeAddress).ToString());
                    item.CurrentOffTime = double.Parse(OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.ReadPropertyByName(item.CloseTimeAddress).ToString());
                    item.CylinderOnLowLimit = param.CylinderOnLowLimit;
                    item.CylinderOnHighLimit = param.CylinderOnHighLimit;
                    item.CylinderOffLowLimit = param.CylinderOffLowLimit;
                    item.CylinderOffHighLimit = param.CylinderOffHighLimit;
                    item.CylinderIsOpen = (bool)OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.ReadPropertyByName(item.TLAddress);
                }

                RouterHelper.FootVM.NoShowToolBox();

                base.OnViewLoaded();
            }
            catch (Exception ex)
            {
                LogService.LogShowString(ex.Message);
            }
        }

        /// <summary>
        /// 气缸开启
        /// </summary>
        /// <param name="obj">UI</param>
        public void OpenClick(object obj)
        {
            OpenClickAsync(obj);
        }

        /// <summary>
        /// 气缸关闭
        /// </summary>
        /// <param name="obj">UI</param>
        public void CloseClick(object obj)
        {
            CloseClickAsync(obj);
        }

        /// <summary>
        /// 保存数据
        /// </summary>
        /// <param name="sender">UI</param>
        /// <param name="e">参数</param>
        public void SaveData(object sender, RoutedEventArgs e)
        {
            try
            {
                
                CylinderParameter.Write();
                _sdcParameter.UpdateParameter(CylinderParameter);

                ParameterHelper.RaiseValueAccept();

                LogService.LogInfoProcess("DMW,气缸示教,OK");
            }
            catch (Exception ex)
            {
                LogService.LogShowString(ex.Message);
            }
        }

        /// <summary>
        /// 切换到Z轴重复定位页面
        /// </summary>
        /// <param name="sender">UI</param>
        /// <param name="e">参数</param>
        public void ZAxisRepeatedPositionCmd(object sender, RoutedEventArgs e)
        {
            RouterHelper.Jump(RouterHelper.ZAxisRepeatPos);
        }

        /// <summary>
        /// 返回到制造商维护首页
        /// </summary>
        /// <param name="sender">UI</param>
        /// <param name="e">参数</param>
        public void GoBack(object sender, RoutedEventArgs e)
        {
            RouterHelper.Jump(RouterHelper.MFRMaintHome);
        }

        #endregion

        #region Private Function

        /// <summary>
        /// 异步开启
        /// </summary>
        /// <param name="obj">参数</param>
        private async void OpenClickAsync(object obj)
        {
            var data = obj as CylinderParameterItem;

            try
            {
                bool isComplete = false;

                await TaskHelper.TaskRunWithoutToken("OpenClick",() =>
                {
                    do
                    {
                        OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName(data.TPAddress, false);
                        Thread.Sleep(30);
                        OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName(data.TPAddress, true);
                        Thread.Sleep(30);
                        OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName(data.TPAddress, false);
                        isComplete = (bool)OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.ReadPropertyByName(data.TLAddress);
                    }
                    while (!isComplete);
                    data.CurrentOnTime = double.Parse(OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.ReadPropertyByName(data.TimeAddress).ToString());
                    if (data.CurrentOnTime < data.CylinderOnLowLimit)
                    {
                        LogService.LogShowString($"{data.Name}打开时间小于下限值");
                    }
                    else if (data.CurrentOnTime > data.CylinderOnHighLimit)
                    {
                        LogService.LogShowString($"{data.Name}打开时间大于上限值");
                    }
                    else
                    {
                        LogService.LogShowString($"{data.Name}打开");
                    }
                });
            }
            catch (Exception ex)
            {
                LogService.LogShowString(ex.Message);
            }
            finally
            {
                data.CylinderIsOpen = (bool)OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.ReadPropertyByName(data.TLAddress);
            }
        }

        /// <summary>
        /// 异步关闭
        /// </summary>
        /// <param name="obj">参数</param>
        private async void CloseClickAsync(object obj)
        {
            var data = obj as CylinderParameterItem;

            try
            {
                bool isComplete = false;
                await TaskHelper.TaskRunWithoutToken("CloseClick",() =>
                {
                    do
                    {
                        OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName(data.CloseTPAddress, false);
                        Thread.Sleep(30);
                        OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName(data.CloseTPAddress, true);
                        Thread.Sleep(30);
                        OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName(data.CloseTPAddress, false);
                        isComplete = (bool)OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.ReadPropertyByName(data.CloseTLAddress);
                    }
                    while (!isComplete);

                    data.CurrentOffTime = double.Parse(OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.ReadPropertyByName(data.CloseTimeAddress).ToString());
                    if (data.CurrentOffTime < data.CylinderOffLowLimit)
                    {
                        LogService.LogShowString($"{data.Name}关闭时间小于下限值");
                    }
                    else if (data.CurrentOffTime > data.CylinderOffHighLimit)
                    {
                        LogService.LogShowString($"{data.Name}关闭时间大于上限值");
                    }
                    else
                    {
                        LogService.LogShowString($"{data.Name}关闭");
                    }
                });
            }
            catch (Exception ex)
            {
                LogService.LogShowString(ex.Message);
            }
            finally
            {
                data.CylinderIsOpen = (bool)OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.ReadPropertyByName(data.TLAddress);
            }
        }

        #endregion

        #region Destruct Function

        #endregion
    }
}
