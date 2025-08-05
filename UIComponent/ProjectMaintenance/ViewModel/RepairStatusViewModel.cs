using MaxwellControl.Language;
using MaxWellData;
using MaxwellFramework.Core.Common;
using MaxwellFramework.Core.Interfaces;
using MXSDC2023.BLL;
using MXSDC2023.Common;
using MXSDC2023.Device.BBD;
using MXSDC2023.Models.Parameter;
using MXSDC2023.Models.Parameter.System;
using Stylet;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;

namespace MXSDC2023.UIComponent.ProjectMaintenance.ViewModel
{
    /// <summary>
    /// 修整状态VM
    /// </summary>
    public class RepairStatusViewModel : Screen, IPage
    {
        #region Private Fields

        private SDCParameter _sdcParameter;
        private string _selectIndex;
        private EndFaceDressingParameterItem _endFaceDressingParam;
        private double _currentNumber = 0;
        private Visibility _startVisibility = Visibility.Hidden;
        private Visibility _stopVisibility = Visibility.Visible;
        private bool _isInRepair = false;
        private bool _isClickStop = false;
        private bool _isExitEnable = false;
        private bool isModeChanging = false;
        private bool _pageEnable = true;

        #endregion

        #region Public Properties

        /// <summary>
        /// 页面名称
        /// </summary>
        public string Name { get; set; } = "RepairStatus";

        /// <summary>
        /// 选中Index
        /// </summary>
        public string SelectIndex
        {
            get => _selectIndex;
            set
            {
                _selectIndex = value;
                OnPropertyChanged(nameof(SelectIndex));
            }
        }

        /// <summary>
        /// 参数缓存
        /// </summary>
        public EndFaceDressingParameterItem EndFaceDressingParam
        {
            get => _endFaceDressingParam;
            set
            {
                _endFaceDressingParam = value;
                OnPropertyChanged(nameof(EndFaceDressingParam));
            }
        }

        /// <summary>
        /// 当前数
        /// </summary>
        public double CurrentNumber
        {
            get => _currentNumber;
            set
            {
                _currentNumber = value;
                OnPropertyChanged(nameof(CurrentNumber));
            }
        }

        /// <summary>
        /// 开始按钮可见属性
        /// </summary>
        public Visibility StartVisibility
        {
            get => _startVisibility;
            set
            {
                _startVisibility = value;
                OnPropertyChanged(nameof(StartVisibility));
            }
        }

        /// <summary>
        /// 停止按钮可见属性
        /// </summary>
        public Visibility StopVisibility
        {
            get => _stopVisibility;
            set
            {
                _stopVisibility = value;
                OnPropertyChanged(nameof(StopVisibility));
            }
        }

        /// <summary>
        /// 端面修整中信号
        /// </summary>
        public bool IsInRepair
        {
            get => _isInRepair;
            set
            {
                _isInRepair = value;
                IsExitEnable = !_isInRepair;
                OnPropertyChanged(nameof(IsInRepair));
            }
        }

        /// <summary>
        /// 退出按钮可用信号
        /// </summary>
        public bool IsExitEnable
        {
            get => _isExitEnable;
            set
            {
                _isExitEnable = value;
                OnPropertyChanged(nameof(IsExitEnable));
            }
        }

        /// <summary>
        /// 页面使能
        /// </summary>
        public bool PageEnable
        {
            get => _pageEnable;
            set
            {
                _pageEnable = value;
                NotifyOfPropertyChange(nameof(PageEnable));
            }
        }

        public Sodron_BBDDevice BBDDevice { get { return SDCManager.Instance.DeviceManager.BBDControler; } }

        #endregion

        #region Initialize Function

        /// <summary>
        /// 构造函数
        /// </summary>
        public RepairStatusViewModel()
        {
            _sdcParameter = SDCManager.Instance.ParamterManager.Parameter;
        }

        #endregion

        #region Public Methods

        /// <summary>
        /// 页面加载
        /// </summary>
        protected override void OnViewLoaded()
        {
            EndFaceDressingParam = _sdcParameter.EndFaceDressingParameter.Item.Items.FirstOrDefault(s => s.ID == SelectIndex);
            this.CurrentNumber = OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.Data_76;
            IsInRepair = OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_192;
            _isClickStop = false;
            OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.PropertyChanged -= SDC_DATA_Struct_Block_PropertyChanged;
            OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.PropertyChanged += SDC_DATA_Struct_Block_PropertyChanged;
            StartVisibility = Visibility.Hidden;
            StopVisibility = Visibility.Visible;
            SwitchMode(WorkModel.Enable);

            base.OnViewLoaded();
        }

        /// <summary>
        /// 界面注销
        /// </summary>
        public void ViewUnload()
        {
            OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.PropertyChanged -= SDC_DATA_Struct_Block_PropertyChanged;
        }

        /// <summary>
        /// 页面导航触发事件
        /// </summary>
        /// <param name="args">参数</param>
        public void BeforePush(params object[] args)
        {
            try
            {
                SelectIndex = args[0].ToString();
            }
            catch (Exception ex)
            {
                LogService.LogInfoException(ex);
            }
        }

        /// <summary>
        /// 开始
        /// </summary>
        /// <param name="sender">UI</param>
        /// <param name="e">参数</param>
        public void StartCmd(object sender, RoutedEventArgs e)
        {
            // TODO:开始端面修整
            try
            {
                TaskHelper.TaskRunWithoutToken("StartEndFaceDressing",
                    () =>
                    {
                        StartEndFaceDressing();
                    });
            }
            catch (Exception ex)
            {
                LogService.LogShowString(ex.Message);
            }

        }

        /// <summary>
        /// 停止
        /// </summary>
        /// <param name="sender">UI</param>
        /// <param name="e">参数</param>
        public void StopCmd(object sender, RoutedEventArgs e)
        {
            // TODO:开始端面修整
            try
            {
                TaskHelper.TaskRunWithoutToken("StopEndFaceDressing",
                    () =>
                    {
                        StopEndFaceDressing();
                    });
            }
            catch (Exception ex)
            {
                LogService.LogShowString(ex.Message);
            }

        }

        /// <summary>
        /// 返回端面修整详情页面
        /// </summary>
        /// <param name="sender">UI</param>
        /// <param name="e">参数</param>
        public void GoBack(object sender, RoutedEventArgs e)
        {
            RouterHelper.Jump(RouterHelper.EndFace);
        }

        #endregion

        #region Private Methods

        private void SDC_DATA_Struct_Block_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.Data_76))
            {
                this.CurrentNumber = OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.Data_76;
            }
            else if (e.PropertyName == nameof(OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_192))
            {
                if (OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_192)
                {
                    IsInRepair = true;
                }
                else
                {
                    if (IsInRepair)
                    {
                        IsInRepair = false;
                        //端面修整完成，返回界面
                        RouterHelper.Jump(RouterHelper.EndFace);


                        //if (!_isClickStop) //如果不是主动点击的停止，完成修整后自动返回上一个界面
                        //{
                        //    //端面修整完成，返回界面
                        //    RouterHelper.Jump(RouterHelper.EndFace);
                        //}
                        //else
                        //{

                        //    Application.Current.Dispatcher.Invoke(() =>
                        //    {
                        //        StartVisibility = Visibility.Visible;
                        //        StopVisibility = Visibility.Hidden;
                        //    });

                        //}

                    }
                }
            }

        }

        private void StartEndFaceDressing()
        {
            try
            {
                EndFaceDressingParam = _sdcParameter.EndFaceDressingParameter.Item.Items.FirstOrDefault(s => s.ID == SelectIndex);

                if (EndFaceDressingParam.FeedSpeed <= 0)
                {
                    MessageBox.Show("给进速度应大于0");
                    return;
                }
                if (EndFaceDressingParam.Dwell <= 0)
                {
                    MessageBox.Show("修整次数应大于0");
                    return;
                }
                if (!SDCManager.Instance.DeviceManager.PLCControler.IsStageLockOn())
                {
                    LogService.LogShowString("BASE盘未吸真空");
                    return;
                }
                if (!SDCManager.Instance.DeviceManager.PLCControler.IsCutSafeState(true))
                {
                    LogService.LogShowString("切割安全门打开，请关闭后重试!");
                    return;
                }

                _isClickStop = false;

                if (!OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_192)
                {
                    OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("TP_193", false);
                    Thread.Sleep(100);
                    OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("TP_192", true);
                    OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.OnDataChanged();
                    Thread.Sleep(300);
                    OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("TP_192", false);
                    OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.OnDataChanged();

                    Application.Current.Dispatcher.Invoke(() =>
                    {
                        StartVisibility = Visibility.Hidden;
                        StopVisibility = Visibility.Visible;
                    });

                }

            }
            catch (Exception ex)
            {
                LogService.LogInfoException(ex);
            }
        }

        private void StopEndFaceDressing()
        {
            try
            {

                if (OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_192)
                {
                    _isClickStop = true;
                    OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("TP_192", false);
                    Thread.Sleep(100);
                    OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("TP_193", true);
                    OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.OnDataChanged();
                    Thread.Sleep(300);

                    OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("TP_193", false);
                    OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.OnDataChanged();

                }
            }
            catch (Exception ex)
            {
                LogService.LogInfoException(ex);
            }
        }

        /// <summary>
        /// 切换模式
        /// </summary>
        /// <param name="modelIndex">模式</param>
        private async void SwitchMode(WorkModel modelIndex)
        {
            if (this.isModeChanging)
            {
                return;
            }

            try
            {
                await TaskHelper.TaskRunWithoutToken("SwitchMode", () =>
                {
                    PageEnable = false;
                    this.isModeChanging = true;
                    this.BBDDevice.SwitchModel(modelIndex, 10);
                },
                () =>
                {
                    this.isModeChanging = false;
                    PageEnable = true;
                });
            }
            catch (Exception ex)
            {
                LogService.LogShowString(ex.Message);
            }
        }

        #endregion

    }
}
