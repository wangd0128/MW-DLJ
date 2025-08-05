using MaxwellControl.Language;
using MaxwellFramework.Core.Common;
using MaxwellFramework.Core.Interfaces;
using MaxwellFramework.Core.Tools;
using MwFramework.Controls.PatternTemplate.View;
using MwFramework.Controls.UIControl.Axis;
using MwFramework.Device.Model;
using MwFramework.ManagerService;
using MXSDC2023.BLL;
using MXSDC2023.Common;
using MXSDC2023.Models.Parameter;
using Stylet;
using StyletIoC;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MXSDC2023.UIComponent.ManufacturerMaintenance.ViewModel
{
    public class AxisParamSettingViewModel : Screen, IPage
    {
        private bool isFristLoad = true;

        /// <summary>
        /// 页面名称
        /// </summary>
        public string Name { get; set; } = "AxisParamSetting";

        [Inject]
        public AxisParameterSettingViewModel AxisParameterSettingViewModel { get; set; }

        public AxisParamSettingViewModel()
        {
        }

        protected override void OnViewLoaded()
        {
            try
            {
                if (isFristLoad)
                {
                    AxisMoveDataInitial();
                    isFristLoad = false;
                }

                RouterHelper.FootVM.NoShowToolBox();
                base.OnViewLoaded();
            }
            catch (Exception ex)
            {
                LogService.LogInfoException(ex);
            }
        }

        /// <summary>
        /// 保存参数
        /// </summary>
        public void SaveData()
        {
            AxisParameterSettingViewModel.WriteToParameter();
        }

        /// <summary>
        /// 返回设备制造商维护界面
        /// </summary>
        public void Goback()
        {
            RouterHelper.Jump(RouterHelper.MFRMaintHome);
        }

        /// <summary>
        /// 当MotionMoveParameter.xml文件被删除后,需要赋值初始值,初始值在提交的bug的截图中,由产品给出
        /// </summary>
        private void AxisMoveDataInitial()
        {
            IParamList paramList = IoC.Get<IParameterManager>() as IParamList;
            var movePara = paramList.GetParameter<MotionMoveParameter>();
            if (movePara == null || movePara.MoveParameterList == null || movePara.MoveParameterList.Count == 0)
            {
                for (int i = 0; i < AxisParameterSettingViewModel.AxisListModel.Count; i++)
                {
                    SetMoveParaByAxisName(AxisParameterSettingViewModel.AxisListModel[i]);
                }
            }
        }

        /// <summary>
        /// 通过轴名称赋值初始值
        /// </summary>
        /// <param name="axisMoveParamItem">轴参数</param>
        private void SetMoveParaByAxisName(AxisMoveParamItem axisMoveParamItem)
        {
            if (axisMoveParamItem.AxisName.Equals("X"))
            {
                axisMoveParamItem.MaxVelocity = 600;
                axisMoveParamItem.MaxAccelerate = 5000;
                axisMoveParamItem.MaxDecelerate = 5000;
                axisMoveParamItem.MaxJerk = 20000;
                axisMoveParamItem.MaxPosition = 600;
            }
            else if (axisMoveParamItem.AxisName.Equals("Y1"))
            {
                axisMoveParamItem.MaxVelocity = 300;
                axisMoveParamItem.MaxAccelerate = 2000;
                axisMoveParamItem.MaxDecelerate = 2000;
                axisMoveParamItem.MaxJerk = 10000;
                axisMoveParamItem.MaxPosition = 450;
                axisMoveParamItem.MinPosition = -50;
            }
            else if (axisMoveParamItem.AxisName.Equals("Z1"))
            {
                axisMoveParamItem.MaxVelocity = 10;
                axisMoveParamItem.MaxAccelerate = 200;
                axisMoveParamItem.MaxDecelerate = 200;
                axisMoveParamItem.MaxJerk = 1000;
                axisMoveParamItem.MaxPosition = 35;
            }
            else if (axisMoveParamItem.AxisName.Equals("Z2"))
            {
                axisMoveParamItem.MaxVelocity = 10;
                axisMoveParamItem.MaxAccelerate = 200;
                axisMoveParamItem.MaxDecelerate = 200;
                axisMoveParamItem.MaxJerk = 1000;
                axisMoveParamItem.MaxPosition = 35;
            }
            else if (axisMoveParamItem.AxisName.Equals("Y2"))
            {
                axisMoveParamItem.MaxVelocity = 300;
                axisMoveParamItem.MaxAccelerate = 2000;
                axisMoveParamItem.MaxDecelerate = 2000;
                axisMoveParamItem.MaxJerk = 10000;
                axisMoveParamItem.MaxPosition = 450;
                axisMoveParamItem.MinPosition = -50;
            }
            else if (axisMoveParamItem.AxisName.Equals("Theta"))
            {
                axisMoveParamItem.MaxVelocity = 360;
                axisMoveParamItem.MaxAccelerate = 500;
                axisMoveParamItem.MaxDecelerate = 500;
                axisMoveParamItem.MaxJerk = 5000;
                axisMoveParamItem.MaxPosition = 280;
                axisMoveParamItem.MinPosition = -100;
            }
            else if (axisMoveParamItem.AxisName.Equals("规整轴"))
            {
                axisMoveParamItem.MaxVelocity = 50;
                axisMoveParamItem.MaxAccelerate = 250;
                axisMoveParamItem.MaxDecelerate = 250;
                axisMoveParamItem.MaxJerk = 2500;
                axisMoveParamItem.MaxPosition = 100;
            }
            else if (axisMoveParamItem.AxisName.Equals("上手臂Z"))
            {
                axisMoveParamItem.MaxVelocity = 200;
                axisMoveParamItem.MaxAccelerate = 100;
                axisMoveParamItem.MaxDecelerate = 100;
                axisMoveParamItem.MaxJerk = 10000;
                axisMoveParamItem.MaxPosition = 200;
            }
            else if (axisMoveParamItem.AxisName.Equals("下手臂X"))
            {
                axisMoveParamItem.MaxVelocity = 200;
                axisMoveParamItem.MaxAccelerate = 100;
                axisMoveParamItem.MaxDecelerate = 100;
                axisMoveParamItem.MaxJerk = 600;
                axisMoveParamItem.MaxPosition = 600;
            }
            else if (axisMoveParamItem.AxisName.Equals("下手臂Z"))
            {
                axisMoveParamItem.MaxVelocity = 200;
                axisMoveParamItem.MaxAccelerate = 100;
                axisMoveParamItem.MaxDecelerate = 100;
                axisMoveParamItem.MaxJerk = 2500;
                axisMoveParamItem.MaxPosition = 150;
            }
            else if (axisMoveParamItem.AxisName.Equals("料盒升降轴"))
            {
                axisMoveParamItem.MaxVelocity = 100;
                axisMoveParamItem.MaxAccelerate = 3000;
                axisMoveParamItem.MaxDecelerate = 3000;
                axisMoveParamItem.MaxJerk = 2500;
                axisMoveParamItem.MaxPosition = 300;
            }
            else if (axisMoveParamItem.AxisName.Equals("清洗摆臂轴"))
            {
                axisMoveParamItem.MaxVelocity = 50;
                axisMoveParamItem.MaxAccelerate = 500;
                axisMoveParamItem.MaxDecelerate = 500;
                axisMoveParamItem.MaxJerk = 2000;
                axisMoveParamItem.MaxPosition = 120;
            }
            else if (axisMoveParamItem.AxisName.Equals("清洗Theta"))
            {
                axisMoveParamItem.MaxVelocity = 2200;
                axisMoveParamItem.MaxAccelerate = 2000;
                axisMoveParamItem.MaxDecelerate = 2000;
                axisMoveParamItem.MaxJerk = 10000;
                axisMoveParamItem.MaxPosition = 999;
            }
            else if (axisMoveParamItem.AxisName.Equals("主轴1"))
            {
                axisMoveParamItem.MaxVelocity = 60000;
                axisMoveParamItem.MinVelocity = 6000;
                axisMoveParamItem.MaxPosition = 60000;
                axisMoveParamItem.MinPosition = 6000;
            }
            else if (axisMoveParamItem.AxisName.Equals("主轴2"))
            {
                axisMoveParamItem.MaxVelocity = 60000;
                axisMoveParamItem.MinVelocity = 6000;
                axisMoveParamItem.MaxPosition = 60000;
                axisMoveParamItem.MinPosition = 6000;
            }
            else if (axisMoveParamItem.AxisName.Equals("取料手臂轴"))
            {
                axisMoveParamItem.MaxVelocity = 200;
                axisMoveParamItem.MaxAccelerate = 100;
                axisMoveParamItem.MaxDecelerate = 100;
                axisMoveParamItem.MaxJerk = 600;
                axisMoveParamItem.MaxPosition = 600;
            }
        }
    }
}
