using MaxwellControl.Language;
using MaxWellData;
using MaxwellFramework.Core.Common;
using MaxwellFramework.Core.Interfaces;
using MaxWellGeneralLog.Extension;
using MXSDC2023.BLL;
using MXSDC2023.BLL.DeviceOperator;
using MXSDC2023.Common;
using MXSDC2023.Device.BBD;
using Stylet;
using StyletIoC;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using MessageBox = MaxwellControl.Controls.MessageBox;

namespace MXSDC2023.UIComponent.ManufacturerMaintenance.ViewModel
{
    /// <summary>
    /// BBD测试VM
    /// </summary>
    public class BBDTestViewModel : Screen, IPage
    {
        #region Fields

        private bool isSwitchOutputModel = false;
        private double z1Value = 0;
        private double z2Value = 0;
        private bool isFristLoad = true;
        private bool isResetContorller = false;
        private bool isModeChanging = false;
        private bool isWrite = false;
        private DeviceManager deviceManager;
        private SDCManager sDCManager;

        #endregion

        #region Porpertys

        /// <summary>
        /// 页面名称
        /// </summary>
        public string Name { get; set; } = "BBDTest";

        /// <summary>
        /// BBD控制器
        /// </summary>
        public Sodron_BBDDevice BBDDevice { get => SDCManager.Instance.DeviceManager.BBDControler; }

        /// <summary>
        /// 
        /// </summary>
        public double Z1Value
        {
            get => this.z1Value;
            set
            {
                this.z1Value = value;
                this.OnPropertyChanged(nameof(Z1Value));
            }
        }

        /// <summary>
        /// 
        /// </summary>
        public double Z2Value
        {
            get => this.z2Value;
            set
            {
                this.z2Value = value;
                this.OnPropertyChanged(nameof(Z2Value));
            }
        }

        private double bBDZ1Offset;
        private double bBDZ2Offset;

        /// <summary>
        /// Z1开水前补偿
        /// </summary>
        public double BBDZ1Offset
        {
            get
            {
                return bBDZ1Offset;
            }

            set
            {
                bBDZ1Offset = value;
                NotifyOfPropertyChange(nameof(BBDZ1Offset));
            }
        }

        /// <summary>
        /// Z2开水前补偿
        /// </summary>
        public double BBDZ2Offset
        {
            get
            {
                return bBDZ2Offset;
            }

            set
            {
                bBDZ2Offset = value;
                NotifyOfPropertyChange(nameof(BBDZ2Offset));
            }
        }

        #endregion

        #region Initialize Function

        /// <summary>
        /// 构造函数
        /// </summary>
        public BBDTestViewModel()
        {
            deviceManager = DeviceManager.Instance;
            sDCManager = SDCManager.Instance;
        }

        #endregion

        #region Public Function

        /// <summary>
        /// 界面加载
        /// </summary>
        protected override void OnViewLoaded()
        {
            BBDZ1Offset = sDCManager.ParamterManager.Parameter.BBDManualTestParameter.Z1Offset;
            BBDZ2Offset = sDCManager.ParamterManager.Parameter.BBDManualTestParameter.Z2Offset;

            if (deviceManager.PLCControler.IsCutWaterOpen())
            {
                Z1Value = BBDDevice.Sensor1State.SensorValue;
                Z2Value = BBDDevice.Sensor1State.SensorValue;
            }
            else
            {
                Z1Value = BBDDevice.Sensor1State.SensorValue + BBDZ1Offset;
                Z2Value = BBDDevice.Sensor1State.SensorValue + BBDZ2Offset;
            }
            Register();

            this.SwitchMode(WorkModel.Debug);

            RouterHelper.FootVM.NoShowToolBox();
            base.OnViewLoaded();
        }

        /// <summary>
        /// 界面注销
        /// </summary>
        public void ViewUnload()
        {
           Disregister();
           this.SwitchMode(WorkModel.Enable);
        }

        /// <summary>
        /// 重启控制器
        /// </summary>
        /// <param name="sender">UI</param>
        /// <param name="e">参数</param>
        public void BtnResetConnectedClick(object sender, RoutedEventArgs e)
        {
            try
            {
                if (this.BBDDevice.Connected)
                {
                    LogService.LogShowString("请先关闭连接！");
                    return;
                }

                if (MessageBox.Show("确认是否要重启控制器通讯！", button: MessageBoxButton.OKCancel) != MessageBoxResult.OK)
                {
                    return;
                }

                this.RunExe(Path.Combine(Environment.CurrentDirectory, "reboot.exe"), string.Empty, 60 * 1000);
            }
            catch (Exception ex)
            {
                LogService.LogShowString(ex.Message);
            }
        }

        /// <summary>
        /// 切换调试模式
        /// </summary>
        /// <param name="sender">UI</param>
        /// <param name="e">参数</param>
        public void BtnDebugModelClick(object sender, RoutedEventArgs e)
        {
            this.SwitchMode(WorkModel.Debug);
        }

        /// <summary>
        /// 切换为工作模式
        /// </summary>
        /// <param name="sender">UI</param>
        /// <param name="e">参数</param>
        public void BtnWorkModelClick(object sender, RoutedEventArgs e)
        {
            this.SwitchMode(WorkModel.Enable);
        }

        /// <summary>
        /// 切换为低功耗模式
        /// </summary>
        /// <param name="sender">UI</param>
        /// <param name="e">参数</param>
        public void BtnLowPModelClick(object sender, RoutedEventArgs e)
        {
            this.SwitchMode(WorkModel.Low_Power);
        }

        /// <summary>
        /// 切换输出模式
        /// </summary>
        /// <param name="sender">UI</param>
        /// <param name="e">参数</param>
        public void BtnSwitchOutputModel(object sender, RoutedEventArgs e)
        {
            try
            {
                if (this.isSwitchOutputModel)
                {
                    LogService.LogShowString("正在切换输出模式，请勿重复点击！");
                    return;
                }

                SwitchOutputModelAsync();
            }
            catch (Exception ex)
            {
                LogService.LogShowString(ex.Message);
            }
        }

        /// <summary>
        /// 写入传感器磨损阈值
        /// </summary>
        /// <param name="sender">UI</param>
        /// <param name="e">参数</param>
        public void BtnWriteParaClick(object sender, RoutedEventArgs e)
        {
            if (this.isWrite)
            {
                LogService.LogShowString("正在写入，请稍等！");
                return;
            }

            TaskHelper.TaskRunWithoutToken("WearThreshold",() =>
            {
                this.isWrite = true;
                try
                {
                    this.BBDDevice.WearThreshold();
                }
                catch (Exception ex)
                {
                    LogService.LogShowString(ex.Message);
                }
                finally
                {
                    this.isWrite = false;
                }
            });
        }

        /// <summary>
        /// 读取传感器阈值
        /// </summary>
        /// <param name="sender">UI</param>
        /// <param name="e">参数</param>
        public void BtnReadParaClick(object sender, RoutedEventArgs e)
        {
            if (this.isWrite)
            {
                LogService.LogShowString("正在读取，请稍等！");
                return;
            }

            TaskHelper.TaskRunWithoutToken("ReadWearThreshold",() =>
            {
                this.isWrite = true;
                try
                {
                    this.BBDDevice.ReadWearThreshold();
                }
                catch (Exception ex)
                {
                    LogService.LogShowString(ex.Message);
                }
                finally
                {
                    this.isWrite = false;
                }
            });
        }

        /// <summary>
        /// Z1自动示教
        /// </summary>
        /// <param name="sender">UI</param>
        /// <param name="e">参数</param>
        public void BtnZ1AutoCalibClick(object sender, RoutedEventArgs e)
        {
            try
            {
                if (!deviceManager.PLCControler.IsZ1KnifeOpen())
                {
                    LogService.LogShowString("请先打开Z1刀架！");
                    return;
                }

                TaskHelper.TaskRunWithoutToken("Z1AutoCalib",() => { this.BBDDevice.AutoTeach(true); });
            }
            catch (Exception ex)
            {
                LogService.LogShowString(ex.Message);
            }
        }

        /// <summary>
        /// Z2自动示教
        /// </summary>
        /// <param name="sender">UI</param>
        /// <param name="e">参数</param>
        public void BtnZ2AutoCalibClick(object sender, RoutedEventArgs e)
        {
            try
            {
                if (!deviceManager.PLCControler.IsZ2KnifeOpen())
                {
                    LogService.LogShowString("请先打开Z2刀架！");
                    return;
                }

                TaskHelper.TaskRunWithoutToken("Z2AutoCalib", () => { this.BBDDevice.AutoTeach(false); });
            }
            catch (Exception ex)
            {
                LogService.LogShowString(ex.Message);
            }
        }

        /// <summary>
        /// 自锁模式复位报警
        /// </summary>
        /// <param name="sender">UI</param>
        /// <param name="e">参数</param>
        public void BtnAutoLockResetClick(object sender, RoutedEventArgs e)
        {
            try
            {
                //this.BBDDevice.AlarmReset(true);
                //this.BBDDevice.AlarmReset(false);
                this.BBDDevice.AlarmReset();
            }
            catch (Exception ex)
            {
                LogService.LogShowString(ex.Message);
            }
        }

        /// <summary>
        /// 保存修改
        /// </summary>
        /// <param name="sender">UI</param>
        /// <param name="e">参数</param>
        public void BtnSave(object sender, RoutedEventArgs e)
        {
            try
            {
                sDCManager.ParamterManager.Parameter.BBDManualTestParameter.Z1Offset = BBDZ1Offset;
                sDCManager.ParamterManager.Parameter.BBDManualTestParameter.Z2Offset = BBDZ2Offset;
                sDCManager.ParamterManager.Parameter.BBDManualTestParameter.Write();
            }
            catch (Exception ex)
            {
                LogService.LogInfoException(ex);
            }
        }

        #region 页面跳转

        /// <summary>
        /// 跳转到扭力设定页面
        /// </summary>
        /// <param name="sender">UI</param>
        /// <param name="e">参数</param>
        public void TorqueSettingCmd(object sender, RoutedEventArgs e)
        {
            RouterHelper.Jump(RouterHelper.TorqueSet);
        }

        /// <summary>
        /// 跳转到功能选配页面
        /// </summary>
        /// <param name="sender">UI</param>
        /// <param name="e">参数</param>
        public void OptionalFunctionCmd(object sender, RoutedEventArgs e)
        {
            RouterHelper.Jump(RouterHelper.MFRMaintOptionalFunction);
        }

        /// <summary>
        /// 返回制造商维护首页
        /// </summary>
        /// <param name="sender">UI</param>
        /// <param name="e">参数</param>
        public void GoBack(object sender, RoutedEventArgs e)
        {
            RouterHelper.Jump(RouterHelper.MFRMaintHome);
        }

        #endregion

        #endregion

        #region Private Function

        /// <summary>
        /// 事件注册
        /// </summary>
        private void Register()
        {
            BBDDevice.LightValueChange -= BBDLightChange;
            BBDDevice.LightValueChange += BBDLightChange;
        }

        /// <summary>
        /// 事件注销
        /// </summary>
        private void Disregister()
        {
            BBDDevice.LightValueChange -= BBDLightChange;
        }

        /// <summary>
        /// 光量变化
        /// </summary>
        /// <param name="isz1">true:Z1 false:Z2</param>
        /// <param name="value">设置值</param>
        private void BBDLightChange(bool isz1, int value)
        {
            if (isz1)
            {
                Z1Value = value / 100.0;
            }
            else
            {
                Z2Value = value / 100.0;
            }
        }

        /// <summary>
        /// 启动exe
        /// </summary>
        /// <param name="filePath">程序路径</param>
        /// <param name="argument">参数</param>
        /// <param name="waitTime">等待时间，毫秒计</param>
        private async void RunExe(string filePath, string argument, int waitTime = 0)
        {
            if (this.isResetContorller)
            {
                return;
            }

            this.isResetContorller = true;
            if (string.IsNullOrEmpty(filePath))
            {
                LogService.LogShowString("filePath is empty");
                return;
            }

            if (!File.Exists(filePath))
            {
                LogService.LogShowString(filePath + " is not exist");
                return;
            }

            string directory = Path.GetDirectoryName(filePath);

            try
            {
                await TaskHelper.TaskRunWithoutToken("RunEXE",() =>
                {
                    Process p = new Process();
                    p.StartInfo.FileName = filePath;
                    p.StartInfo.WorkingDirectory = directory;

                    //p.StartInfo.Arguments = argument;
                    //p.StartInfo.ErrorDialog = false;
                    //p.StartInfo.UseShellExecute = false;
                    //p.StartInfo.CreateNoWindow = true;
                    //p.StartInfo.WindowStyle = System.Diagnostics.ProcessWindowStyle.Normal;//与CreateNoWindow联合使用可以隐藏进程运行的窗体
                    //p.StartInfo.RedirectStandardOutput = true;
                    //p.StartInfo.RedirectStandardInput = true;
                    //p.StartInfo.RedirectStandardError = true;
                    //p.EnableRaisingEvents = true;                      // 启用Exited事件
                    p.StartInfo.UseShellExecute = false;
                    p.Start();
                    if (waitTime > 0)
                    {
                        p.WaitForExit(waitTime);
                    }
                    //正常退出
                    if (p.ExitCode == 0) 
                    {
                        //TODO记录日志
                    }
                });
            }
            catch (Exception ex)
            {
                LogService.LogInfoException(ex);
            }
            finally
            {
                this.isResetContorller = false;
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

            this.isModeChanging = true;
            try
            {
                await TaskHelper.TaskRunWithoutToken("SwitchMode",() =>
                {
                    this.BBDDevice.SwitchModel(modelIndex);
                });
            }
            catch (Exception ex)
            {
                LogService.LogShowString(ex.Message);
            }
            finally
            {
                this.isModeChanging = false;
            }
        }

        /// <summary>
        /// 选择输出模式
        /// </summary>
        private async void SwitchOutputModelAsync()
        {
            try
            {
                this.isSwitchOutputModel = true;
                await TaskHelper.TaskRunWithoutToken("SwitchOutputModelAsync",() =>
                {
                    if (this.BBDDevice.ResetModel == OutputModel.ManualReset)
                    {
                        this.BBDDevice.SwitchOutputModel(true);
                    }
                    else
                    {
                        this.BBDDevice.SwitchOutputModel(false);
                    }

                    this.BBDDevice.ReadOutputModel();
                });
            }
            catch (Exception e)
            {
                LogService.LogShowString(e.Message);
            }
            finally
            {
                isSwitchOutputModel = false;
            }
        }

        #endregion

        #region Destruct Function

        #endregion
    }
}
