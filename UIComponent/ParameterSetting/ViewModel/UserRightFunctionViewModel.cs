using MaxwellFramework.Core.Attach;
using MaxwellFramework.Core.Common;
using MaxwellFramework.Core.Events;
using MaxwellFramework.Core.Interfaces;
using MXSDC2023.BLL;
using MXSDC2023.Common;
using MXSDC2023.Models.EnumType;
using Stylet;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace MXSDC2023.UIComponent.ParameterSetting.ViewModel
{
    /// <summary>
    /// 用户权限界面-目录权限
    /// </summary>
    public class UserRightFunctionViewModel : Screen, IPage
    {

        #region Fields

        private SDCManager _sdcManager = null;

        private IUserManager _userManager = null;

        private List<string> _userRightIds = new List<string>()
        {
            "HairLineAdjustRightId","CutPosAdjustRightId","CutHighChangeRightId","CutSpeedChangeRightId","KerfAndTargetAlarmSkipId"
        };
        private List<string> _pages = new List<string>()
        {
           "基准线校准","切割位置调整","切割高度变更","切割速度变更","刀痕检测报警跳过"      
        };


        #endregion

        #region Porpertys

        /// <summary>
        /// 名称
        /// </summary>
        public string Name { get; set; } = "UserRightFunction";


        private ObservableCollection<UserRightItem> _userRightList = new ObservableCollection<UserRightItem>();

        public ObservableCollection<UserRightItem> UserRightList
        {
            get => _userRightList;
            set
            {
                if (_userRightList != value)
                {
                    _userRightList = value;
                    OnPropertyChanged(nameof(UserRightList));
                }
            }
        }

     
        #endregion

        #region Initialize Function

        /// <summary>
        /// initialize function
        /// </summary>
        public UserRightFunctionViewModel()
        {
          
            _sdcManager = SDCManager.Instance;
            _userManager = IoC.Get<IUserManager>();
            InitUserRightList();
        }

        #endregion

        #region Public Function

        /// <summary>
        /// 页面加载
        /// </summary>
        protected override void OnViewLoaded()
        {
            GetUserRight();
            RouterHelper.FootVM.ShowDirect();
            base.OnViewLoaded();
        }

        /// <summary>
        /// 保存修改
        /// </summary>
        /// <param name="sender">UI</param>
        /// <param name="e">参数</param>
        public void SaveData(object sender, RoutedEventArgs e)
        {
            SetUserRight();
        }

        /// <summary>
        /// 返回
        /// </summary>
        /// <param name="sender">ui对象</param>
        /// <param name="e">参数</param>
        public void BtnGoBack(object sender, RoutedEventArgs e)
        {
            RouterHelper.Jump(RouterHelper.UserRight);

        }

        #endregion

        #region Private Function

        private void InitUserRightList()
        {
            ObservableCollection<UserRightItem> userRightList = new ObservableCollection<UserRightItem>();
            for (int i = 0; i < _userRightIds.Count; i++)
            {
                UserRightItem item = new UserRightItem();
                item.Name = _pages[i];
                item.UserRightId = _userRightIds[i];
                userRightList.Add(item);
            }

            UserRightList = userRightList;
        }

        private void GetUserRight()
        {
            if (_userManager.CurrentRoleId != null)
            {
                if (_userManager.CurrentRoleId.Value <= (int)UserRoleType.Engineer)
                {
                    foreach (UserRightItem item in UserRightList)
                    {
                        item.IsEngineerEnable = true;
                        item.IsTechnicianEnable = true;
                    }
                }
                else if (_userManager.CurrentRoleId.Value == (int)UserRoleType.Technician)
                {
                    foreach (UserRightItem item in UserRightList)
                    {
                        item.IsEngineerEnable = false;
                        item.IsTechnicianEnable = true;

                    }
                }
                else
                {
                    foreach (UserRightItem item in UserRightList)
                    {
                        item.IsEngineerEnable = false;
                        item.IsTechnicianEnable = false;

                    }
                }


            }


            Dictionary<string, Tuple<bool?, bool?>> controlRightListEngineer = _userManager.GetRightsByRoleId((int)UserRoleType.Engineer);
            Dictionary<string, Tuple<bool?, bool?>> controlRightListOperator = _userManager.GetRightsByRoleId((int)UserRoleType.Operator);
            Dictionary<string, Tuple<bool?, bool?>> controlRightListTechnician = _userManager.GetRightsByRoleId((int)UserRoleType.Technician);
            foreach (UserRightItem item in UserRightList)
            {

                if (controlRightListEngineer.ContainsKey(item.UserRightId))
                {
                    bool enable = controlRightListEngineer[item.UserRightId].Item1 == null ? true : (bool)controlRightListEngineer[item.UserRightId].Item1;
                    item.EngineerUserRightType = enable ? UserRightType.ENABLE : UserRightType.UNABLE;
                }
                else
                {
                    bool enable = item.EngineerUserRightType == UserRightType.ENABLE ? true : false;
                    _userManager.SetControlIsEnabled(item.UserRightId, (int)UserRoleType.Engineer, enable);
                }

                if (controlRightListOperator.ContainsKey(item.UserRightId))
                {
                    bool enable = controlRightListOperator[item.UserRightId].Item1 == null ? true : (bool)controlRightListOperator[item.UserRightId].Item1;
                    item.OperatorUserRightType = enable ? UserRightType.ENABLE : UserRightType.UNABLE;
                }
                else
                {
                    bool enable = item.OperatorUserRightType == UserRightType.ENABLE ? true : false;
                    _userManager.SetControlIsEnabled(item.UserRightId, (int)UserRoleType.Operator, enable);
                }

                if (controlRightListTechnician.ContainsKey(item.UserRightId))
                {
                    bool enable = controlRightListTechnician[item.UserRightId].Item1 == null ? true : (bool)controlRightListTechnician[item.UserRightId].Item1;
                    item.TechnicianUserRightType = enable ? UserRightType.ENABLE : UserRightType.UNABLE;
                }
                else
                {
                    bool enable = item.TechnicianUserRightType == UserRightType.ENABLE ? true : false;
                    _userManager.SetControlIsEnabled(item.UserRightId, (int)UserRoleType.Technician, enable);
                }


            }
        }

        private void SetUserRight()
        {
            foreach (UserRightItem item in UserRightList)
            {

                bool enable = item.EngineerUserRightType == UserRightType.ENABLE ? true : false;
                _userManager.SetControlIsEnabled(item.UserRightId, (int)UserRoleType.Engineer, enable);

                enable = item.OperatorUserRightType == UserRightType.ENABLE ? true : false;
                _userManager.SetControlIsEnabled(item.UserRightId, (int)UserRoleType.Operator, enable);

                enable = item.TechnicianUserRightType == UserRightType.ENABLE ? true : false;
                _userManager.SetControlIsEnabled(item.UserRightId, (int)UserRoleType.Technician, enable);
            }

            UserRightHelper.UpdateRightList();
        }

        /// <summary>
        /// 根据控件获得控件ID
        /// </summary>
        /// <param name="obj"></param>
        /// <returns></returns>
        private static string GenerateFullId(UIElement obj)
        {
            var fullid = UserRightAttach.GetFullId(obj);
            if (!string.IsNullOrEmpty(fullid))
            {
                return fullid;
            }

            var orginId = UserRightAttach.GetId(obj);

            var pageName = GetPageName(obj);

            fullid = string.IsNullOrEmpty(pageName) ? orginId : string.Join(",", pageName, orginId);

            UserRightAttach.SetFullId(obj, fullid);

            return fullid;
        }

        /// <summary>
        /// 获得页面名称
        /// </summary>
        /// <param name="obj"></param>
        /// <returns></returns>
        private static string GetPageName(DependencyObject obj)
        {
            if (obj == null) return null;
            if (obj is UserControl uc)
            {
                var page = uc.DataContext;
                if (page != null)
                {
                    var p = page.GetType().GetProperty("Name");
                    if (p != null)
                    {
                        return p.GetValue(page).ToString();
                    }
                    return String.Empty;
                }
            }
            var parent = VisualTreeHelper.GetParent(obj);
            return GetPageName(parent);
        }

     


        #endregion

        #region Destruct Function

        #endregion
    }
}
