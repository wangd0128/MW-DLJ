using Maxwell.SemiFramework.Data.Recipes;
using Maxwell.SemiFramework.Data.SemiTermDef;
using Maxwell.SemiFramework.UIComponent.Components.ViewModel;
using MXSDC2023.BLL;
using MXSDC2023.Common;
using Stylet;
using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MXSDC2023.UIComponent.UIHelper
{
    /// <summary>
    /// 非配方内基准线调整辅助
    /// </summary>
    [Export(typeof(BaseLineUIHelper))]
    public class BaseLineUIHelper : PropertyChangedBase
    {
        public double BaseLineWidth
        {
            get => _baseLineWidth;
            set
            {
                if (_baseLineWidth != value)
                {
                    _baseLineWidth = value;
                    OnPropertyChanged(nameof(BaseLineWidth));
                }
            }
        }

        private CameraVisionViewModel _cameraVisionViewModel;

        private double _baseLineWidth;

        /// <summary>
        /// 初始化
        /// </summary>
        /// <param name="cameraVisionViewModel">相机显示对象</param>
        /// <param name="isNeedRefreshBaseLine">是否需要重新刷新基准线显示 true:需要 false:不需要</param>
        public void Initial(CameraVisionViewModel cameraVisionViewModel, bool isNeedRefreshBaseLine = true)
        {
            try
            {
                _cameraVisionViewModel = cameraVisionViewModel;

                _cameraVisionViewModel.GetCurrentCHEvent -= CameraVisionViewModel_GetCurrentCH;
                _cameraVisionViewModel.GetCurrentCHEvent += CameraVisionViewModel_GetCurrentCH;

                _cameraVisionViewModel.GetBaseLineWidthEvent -= CameraVisionViewModel_GetBaseLineWidthEvent;
                _cameraVisionViewModel.GetBaseLineWidthEvent += CameraVisionViewModel_GetBaseLineWidthEvent;

                _cameraVisionViewModel.SetBaseLineWidthEvent -= CameraVisionViewModel_SetBaseLineWidthEvent;
                _cameraVisionViewModel.SetBaseLineWidthEvent += CameraVisionViewModel_SetBaseLineWidthEvent;

                //获取基准线宽度
            if (isNeedRefreshBaseLine)
            {
                AlignInfoRecipe alignInfoRecipe = SDCManager.Instance.ParamterManager.Parameter.AlignInfoItem;
                HighAngleCHInfoItem highAngleCHInfoItem = alignInfoRecipe.HighAngleAlignInfoItem.HighAngleCHInfoItemCollection.Find(w => w.CurrentCH == SDCManager.Instance.ProcessData.UIShowChannel);

                BaseLineWidth = highAngleCHInfoItem.CutBaseLineWidth;
            }
            }
            catch(Exception ex)
            {
                LogService.LogInfoException(ex);
            }
        }

        /// <summary>
        /// 拆离事件监控
        /// </summary>
        public void ReleaseMonitor()
        {
            _cameraVisionViewModel.GetCurrentCHEvent -= CameraVisionViewModel_GetCurrentCH;

            _cameraVisionViewModel.GetBaseLineWidthEvent -= CameraVisionViewModel_GetBaseLineWidthEvent;
        }


        /// <summary>
        /// 获取当前CH编号
        /// </summary>
        /// <returns>当前CH编号</returns>
        private EChannelType CameraVisionViewModel_GetCurrentCH()
        {
            return SDCManager.Instance.ProcessData.UIShowChannel;
        }

        /// <summary>
        /// 获取基准线宽度
        /// </summary>
        /// <returns>宽度</returns>
        private double CameraVisionViewModel_GetBaseLineWidthEvent()
        {
            return _baseLineWidth;
        }

        /// <summary>
        /// 设置基准线宽度
        /// </summary>
        /// <param name="obj">宽度</param>
        private void CameraVisionViewModel_SetBaseLineWidthEvent(double obj)
        {
            BaseLineWidth = obj;
        }

        /// <summary>
        /// Destruct function
        /// </summary>
        ~BaseLineUIHelper()
        {
            ReleaseMonitor();
        }
    }
}
