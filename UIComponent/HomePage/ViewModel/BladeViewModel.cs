using System.Linq;
using MaxwellFramework.Core.Interfaces;
using MXSDC2023.BLL;
using MXSDC2023.BLL.Process.Cutting;
using MXSDC2023.Common;
using MXSDC2023.Models.Parameter.System;
using MXSDC2023.Models.ProcessData;
using Stylet;
using StyletIoC;

namespace MXSDC2023.UIComponent.HomePage.ViewModel
{
    /// <summary>
    /// 左侧工具箱-刀片预测VM
    /// </summary>
    [Inject(Key = "Blade")]
    public class BladeViewModel : Screen, IView, IHandle<GetNewCutLineDataEventArgs>
    {
        #region Fields

        private SDCManager _sdcManager;
        private int _z1CanProcessPieces;
        private int _z2CanProcessPieces;
        private CutHelper _cutHelper;
        private ProcessTempData _tempData;
        private IEventAggregator _eventAggregator;
        private BladeInfoParameter _bladeInfoParameter;

        #endregion

        #region Porpertys

        /// <summary>
        /// 名称
        /// </summary>
        public string Name { get; set; } = "Blade";

        /// <summary>
        /// 刀片信息参数
        /// </summary>
        public BladeInfoParameter BladeInfoParameter
        {
            get => _bladeInfoParameter;
            set
            {
                _bladeInfoParameter = value;
                OnPropertyChanged(nameof(BladeInfoParameter));
            }
        }

        /// <summary>
        /// Z1可加工片数
        /// </summary>
        public int Z1CanProcessPieces
        {
            get => this._z1CanProcessPieces;
            set
            {
                this._z1CanProcessPieces = value;
                OnPropertyChanged(nameof(Z1CanProcessPieces));
            }
        }

        /// <summary>
        /// Z2可加工片数
        /// </summary>
        public int Z2CanProcessPieces
        {
            get => this._z2CanProcessPieces;
            set
            {
                this._z2CanProcessPieces = value;
                OnPropertyChanged(nameof(Z2CanProcessPieces));
            }
        }

        #endregion

        #region Initialize Function

        /// <summary>
        /// 构造函数
        /// </summary>
        public BladeViewModel()
        {
            _sdcManager = SDCManager.Instance;
            _cutHelper = IoC.Get<CutHelper>();
            _tempData = IoC.Get<ProcessTempData>();
            _eventAggregator = IoC.Get<IEventAggregator>();

            _eventAggregator.Unsubscribe(this);
            _eventAggregator.Subscribe(this);
        }

        #endregion

        #region Public Function

        /// <summary>
        /// 页面加载
        /// </summary>
        protected override void OnViewLoaded()
        {
            BladeInfoParameter = this._sdcManager.ParamterManager.Parameter.BladeInfoParameter;
            UpdateResult(_cutHelper.CutPosData);

            base.OnViewLoaded();
        }

        public void Handle(GetNewCutLineDataEventArgs message)
        {
            UpdateResult(message.CutProcessData);
        }

        #endregion

        #region Private Function

        private void UpdateResult(CutProcessData data)
        {
            if (data.ChannelDataDicLst.Count != 0)
            {
                var cutLineCountPreWafer = 0;
                foreach (var item in data.ChannelDataDicLst)
                {
                    if (item.Cutlines.Count != 0)
                    {
                        cutLineCountPreWafer += item.Cutlines.Count();
                    }
                }
                if (cutLineCountPreWafer > 0)
                {
                    Z1CanProcessPieces = (int)( BladeInfoParameter.Item.Z1BladeInfoItem.CutNum / cutLineCountPreWafer );
                    Z2CanProcessPieces = (int)( BladeInfoParameter.Item.Z2BladeInfoItem.CutNum / cutLineCountPreWafer );
                }
            }
        }

        #endregion

        #region Destruct Function

        ~BladeViewModel()
        {
            _eventAggregator.Unsubscribe(this);
        }

        #endregion

    }

    /// <summary>
    /// 获取新切割数据事件
    /// </summary>
    public class GetNewCutLineDataEventArgs : HandleEventArgs
    {
        /// <summary>
        /// 是否是半自动切割
        /// </summary>
        public CutProcessData CutProcessData { get; private set; }

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="cutProcessData">新切割数据</param>
        public GetNewCutLineDataEventArgs(CutProcessData cutProcessData)
        {
            CutProcessData = cutProcessData;
        }
    }
}
