using Maxwell.SemiFramework.Models.Helper;
using MaxwellFramework;
using MaxwellFramework.Core.Interfaces;
using MwFramework.Controls.UIControl.ViewModel;
using MwFramework.ManagerService;
using MXSDC2023.BLL;
using MXSDC2023.BLL.Alarm;
using MXSDC2023.BLL.MwFrameworkExtension;
using MXSDC2023.BLL.Process.Cutting;
using MXSDC2023.BLL.SemiFramework;
using MXSDC2023.Common;
using MXSDC2023.LongRunningTask;
using MXSDC2023.Models.Parameter;
using MXSDC2023.Models.ProcessData;
using StyletIoC;
using System;
using System.Configuration;
using System.Diagnostics;
using System.Threading;
using System.Windows;
using System.Windows.Threading;

namespace MXSDC2023.ProgramEntry
{
    /// <summary>
    /// 程序入口点
    /// </summary>
    public class StartBootstrapper : Bootstrapper
    {
        /// <summary>
        /// 异常退出标识
        /// </summary>
        private bool _isExceptionExit = false;

        /// <summary>
        /// 启动入口方法
        /// </summary>
        protected override void OnStart()
        {

            // 获得语言类型
            string lang = ConfigurationManager.AppSettings["Lang"];

            // 添加平台语言包
            ResourceDictionary mwLang = new ResourceDictionary() { Source = new Uri("pack://siteoforigin:,,,/../Language/MaxwellFramework_" + lang.ToString() + ".xaml", UriKind.RelativeOrAbsolute) };
            Application.Current.Resources.MergedDictionaries.Add(mwLang);

            // 添加行业平台语言包
            ResourceDictionary semiLang = new ResourceDictionary() { Source = new Uri("pack://siteoforigin:,,,/../Language/SemiFramework_" + lang.ToString() + ".xaml", UriKind.RelativeOrAbsolute) };
            Application.Current.Resources.MergedDictionaries.Add(semiLang);

            // 添加项目语言包
            ResourceDictionary mxLang = new ResourceDictionary() { Source = new Uri("pack://siteoforigin:,,,/../Language/MXSDC2023_" + lang.ToString() + ".xaml", UriKind.RelativeOrAbsolute) };
            Application.Current.Resources.MergedDictionaries.Add(mxLang);

            //设定线程,预分配线程池工作线程数与进入队列最大工作线程数
            int minWorkThreads = 0, minIOThreads = 0, maxWorkThreads = 0, maxIOThreads = 0;
            ThreadPool.GetMinThreads(out minWorkThreads, out minIOThreads);
            ThreadPool.SetMinThreads(100, minIOThreads);
            ThreadPool.GetMaxThreads(out maxWorkThreads, out maxIOThreads);
            ThreadPool.SetMaxThreads(350, maxIOThreads);

            base.OnStart();
        }

        /// <summary>
        /// IOC配置
        /// </summary>
        /// <param name="builder">构造体</param>
        protected override void ConfigureIoC(IStyletIoCBuilder builder)
        {
            builder.Bind<SDCParameter>().ToSelf().InSingletonScope();

            builder.Bind<IGroupService>().ToAllImplementations(true).InSingletonScope();

            builder.Bind<IRecipeService>().To<RecipeFileService>().InSingletonScope();
            builder.Bind<IMwSafeMotorMotion>().To<MwSafeMotorMotion>().InSingletonScope();
            //平台硬件
            builder.Bind<IGroupService>().ToAllImplementations(true).InSingletonScope();

            base.ConfigureIoC(builder);
        }

        /// <summary>
        /// 配置
        /// </summary>
        protected override void Configure()
        {
            base.Configure();
        }

        /// <summary>
        /// 登录
        /// </summary>
        protected override void OnLaunch()
        {
            base.OnLaunch();
        }

        /// <summary>
        /// 预加载初始化
        /// </summary>
        /// <param name="projectManager">平台工程管控对象</param>
        protected override void PrepareForInit(IProjectManager projectManager)
        {
            SDCManager.Instance.InitializeTask();
        }

        /// <summary>
        /// 进程退出
        /// </summary>
        /// <param name="e">事件参数</param>
        protected override void OnExit(ExitEventArgs e)
        {
            IoC.Get<CutHelper>().CutPosData.Write();

            SDCManager.Instance.DeviceManager.PLCControler.StopPCHeartbeatCheck();
            IoC.Get<ErrorRecoveryMonitor>().DetachFullAlarmMonitor();
            LongRunningTaskCollection.Instance.Dispose();

            IoC.Get<IDeviceManager>().Close();           

            //保存部分运行时参数
            SDCManager.Instance.ParamterManager.Parameter.Unload();

            IoC.Get<CycleBackMaintanceService>().Unload();

            LogService.LogInfoProcess("POFF");

            //增加异常退出延时以保证异常退出日志可以正确写入
            if (_isExceptionExit)
            {
                Thread.Sleep(5000);
            }
            else
            {
                Thread.Sleep(2000);
            }

            base.OnExit(e);

            Process[] sdcProcesses = Process.GetProcessesByName("MXSDC2023");
            if (sdcProcesses.Length > 0)
            {
                sdcProcesses[0].Kill();
            }
        }

        /// <summary>
        /// 进程未处理异常捕获
        /// </summary>
        /// <param name="e">进程异常参数</param>
        protected override void OnUnhandledException(DispatcherUnhandledExceptionEventArgs e)
        {
            _isExceptionExit = true;

            LogService.LogInfoException(e.Exception);
            base.OnUnhandledException(e);
        }
    }
}
