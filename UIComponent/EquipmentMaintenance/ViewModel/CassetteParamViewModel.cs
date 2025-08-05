using MaxwellControl.Language;
using MaxWellData;
using MaxwellFramework.Core.Common;
using MaxwellFramework.Core.Interfaces;
using MwFramework.Device;
using MwFramework.Device.Model;
using MwFramework.ManagerService;
using MXSDC2023.BLL;
using MXSDC2023.BLL.DeviceOperator;
using MXSDC2023.BLL.ParameterOperator;
using MXSDC2023.Common;
using MXSDC2023.Models.Parameter;
using MXSDC2023.Models.Parameter.System;
using MXSDC2023.UIComponent.EquipmentMaintenance.View;
using Stylet;
using StyletIoC;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace MXSDC2023.UIComponent.EquipmentMaintenance.ViewModel
{
    /// <summary>
    /// 料盒设置VM
    /// </summary>
    public class CassetteParamViewModel : Screen, IPage, IInjectionAware
    {
        #region Fields

        private ParameterManager _parameterManager;
        private SDCParameter _sdcParameter;
        private DeviceManager _deviceManager;
        private IPage _currentContent;
        private int _index = -1;
        private FrameSizeItem _selectedParam;
        private string _copyName;
        private SDCSizeChangeParameter _sdcSizeChangeParameter = new SDCSizeChangeParameter();
        private AxisMoveParamItem _cassetteAxisParam;
        private Visibility _isCopyPage;

        #endregion

        #region Porpertys

        /// <summary>
        /// 页面名称
        /// </summary>
        public string Name { get; set; } = "CassetteParam";

        [Inject]
        private CassetteParamUCViewModel CassetteParamUCVM { get; set; }

        [Inject]
        private CassetteParamCopyUCViewModel CassetteParamCopyUCVM { get; set; }

        /// <summary>
        /// 料盒索引
        /// </summary>
        public int Index
        {
            get => _index;
            set
            {
                _index = value;
                OnPropertyChanged(nameof(Index));
            }
        }

        public FrameSizeItem SelectedParam
        {
            get => _selectedParam;
            set
            {
                _selectedParam = value;
                OnPropertyChanged(nameof(SelectedParam));
            }
        }

        public string CopyName
        {
            get => _copyName;
            set
            {
                _copyName = value;
                OnPropertyChanged(nameof(CopyName));
            }
        }

        public SDCSizeChangeParameter SDCSizeChangeParameter
        {
            get => _sdcSizeChangeParameter;
            set
            {
                _sdcSizeChangeParameter = value;
                OnPropertyChanged(nameof(SDCSizeChangeParameter));
            }
        }

        public IPage CurrentContent
        {
            get => _currentContent;
            set
            {
                _currentContent = value;
                OnPropertyChanged(nameof(CurrentContent));
            }
        }

        /// <summary>
        /// 料盒升降轴参数
        /// </summary>
        public AxisMoveParamItem CassetteAxisParam
        {
            get => _cassetteAxisParam;
            set
            {
                _cassetteAxisParam = value;
                OnPropertyChanged(nameof(CassetteAxisParam));
            }
        }

        /// <summary>
        /// 页面显示绑定属性，拷贝页面时，隐藏拷贝和删除按钮
        /// </summary>
        public Visibility IsCopyPage
        {
            get => _isCopyPage;
            set
            {
                _isCopyPage = value;
                OnPropertyChanged(nameof(IsCopyPage));
            }
        }

        #endregion

        #region Initialize Function

        /// <summary>
        /// 构造函数
        /// </summary>
        public CassetteParamViewModel()
        {
            _parameterManager = SDCManager.Instance.ParamterManager;
            _sdcParameter = SDCManager.Instance.ParamterManager.Parameter;
            _deviceManager = DeviceManager.Instance;
        }

        #endregion

        #region Public Function

        public void ParametersInjected()
        {
            CurrentContent = CassetteParamUCVM;
            IsCopyPage = Visibility.Collapsed;
        }

        /// <summary>
        /// 页面加载
        /// </summary>
        protected override void OnViewLoaded()
        {
            SDCSizeChangeParameter.Copy(_sdcParameter.SDCSizeChangeParameter);
            var temp = SDCSizeChangeParameter.FrameSizeItems.FirstOrDefault(s => s.FrameName == SDCSizeChangeParameter.CurrentFrame.FrameName);
            Index = SDCSizeChangeParameter.FrameSizeItems.IndexOf(temp);
            SelectedParam = temp;

            MotionMoveParameter motionParam = (IoC.Get<IParameterManager>() as IParamList).GetParameter<MotionMoveParameter>();
            IAxis axis = _deviceManager.GroupService.GetAxisId((int)AxisName.Axis_Cassette);
            CassetteAxisParam = axis?.GetAxisMoveParamItem(motionParam);

            IsCopyPage = Visibility.Collapsed;
            RouterHelper.FootVM.NoShowToolBox();
            base.OnViewLoaded();
        }

        /// <summary>
        /// 数据保存
        /// </summary>
        /// <param name="sender">UI</param>
        /// <param name="e">参数</param>
        public void SaveData(object sender, RoutedEventArgs e)
        {
            try
            {
                // 拷贝
                if (CurrentContent is CassetteParamCopyUCViewModel)
                {
                    if (string.IsNullOrEmpty(CopyName.Trim()))
                    {
                        LogService.LogShowString("程式名不能为空！");
                        return;
                    }

                    if (SDCSizeChangeParameter.FrameSizeItems.ToList().Exists(w => w.FrameName.ToLower() == CopyName.ToLower()))
                    {
                        LogService.LogShowString("存在相同程式名！");
                        return;
                    }

                    FrameSizeItem item = new FrameSizeItem();
                    item = (FrameSizeItem)SelectedParam.Clone();
                    item.FrameName = CopyName.Trim();
                    SDCSizeChangeParameter.FrameSizeItems.Add(item);
                    _sdcParameter.SDCSizeChangeParameter.Copy(SDCSizeChangeParameter);
                    _sdcParameter.SDCSizeChangeParameter.Write();
                    CurrentContent = CassetteParamUCVM;
                    IsCopyPage = Visibility.Collapsed;
                }// 保存
                else
                {
                    foreach (var item in _sdcParameter.SDCSizeChangeParameter.FrameSizeItems)
                    {
                        foreach(var realTimeItem in SDCSizeChangeParameter.FrameSizeItems)
                        {
                            if(item.FrameName == realTimeItem.FrameName)
                            {
                                item.UpdatePartParameter(realTimeItem);
                            }
                        }
                    }

                    _sdcParameter.SDCSizeChangeParameter.Copy(SDCSizeChangeParameter);
                    _sdcParameter.SDCSizeChangeParameter.Write();

                    LogService.LogInfoProcess($"DMW,料盒设置,OK");

                    if (SelectedParam.FrameName == _sdcParameter.SDCSizeChangeParameter.CurrentFrame.FrameName)
                    {
                        SDCManager.Instance.DeviceManager.PLCControler.WriteBoxParmeterSettingToPLC(SelectedParam);
                    }
                    SDCManager.Instance.ParamterManager.ProductBoxInitialize();
                }
            }
            catch (Exception ex)
            {
                LogService.LogInfoException(ex);
            }
        }

        /// <summary>
        /// 数据拷贝
        /// </summary>
        /// <param name="sender">UI</param>
        /// <param name="e">参数</param>
        public void CopyCassette(object sender, RoutedEventArgs e)
        {
            CurrentContent = CassetteParamCopyUCVM;
            CopyName = string.Empty;
            IsCopyPage = Visibility.Visible;
        }

        /// <summary>
        /// 数据删除
        /// </summary>
        /// <param name="sender">UI</param>
        /// <param name="e">参数</param>
        public void DeleteCassette(object sender, RoutedEventArgs e)
        {
            try
            {
                if (SDCSizeChangeParameter.FrameSizeItems[Index].FrameName == SDCSizeChangeParameter.CurrentFrame.FrameName)
                {
                    LogService.LogShowString("应用的料盒框架无法删除！");
                    return;
                }

                if (SDCSizeChangeParameter.FrameSizeItems.Count == 1)
                {
                    LogService.LogShowString("最后一个料盒框架无法删除");
                    return;
                }

                SDCSizeChangeParameter.FrameSizeItems.RemoveAt(Index);
                Index = 0;
            }
            catch (Exception ex)
            {
                LogService.LogInfoException(ex);
            }
        }

        #region 页面跳转

        /// <summary>
        /// 返回设备维护主页
        /// </summary>
        /// <param name="sender">UI</param>
        /// <param name="e">参数</param>
        public void GoBack(object sender, RoutedEventArgs e)
        {
            if (CurrentContent is CassetteParamCopyUCViewModel)
            {
                CurrentContent = CassetteParamUCVM;
                IsCopyPage = Visibility.Collapsed;
            }
            else
            {
                RouterHelper.Jump(RouterHelper.EQPMaintHome);
            }
        }

        #endregion
        #endregion

        #region Private Function

        #endregion

        #region Destruct Function

        #endregion

    }
}
