using Maxwell.SemiFramework.Controls.Models;
using Maxwell.SemiFramework.Data.SemiTermDef;
using MaxwellFramework.Core.Events;
using MwFramework.ManagerService;
using MXSDC2023.BLL;
using MXSDC2023.BLL.Process.Cutting;
using MXSDC2023.BLL.Process.Events;
using MXSDC2023.Common;
using MXSDC2023.Models.EnumType;
using MXSDC2023.Models.Parameter;
using MXSDC2023.Models.ProcessData;
using MXSDC2023.Models.PublishEvent;
using MXSDC2023.UIComponent.AutoOperation.View;
using Stylet;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;

namespace MXSDC2023.UIComponent.ManualOperation.Controls
{
    public class CuttingLineViewModel : Screen, IHandle<WaferCutLineEventArgs>, IHandle<WaferLineInfoUpdateEventArgs>, IHandle<CutOrderRefresh>, IHandle<CutProgressRefresh>, IHandle<LoginStatusChanged>, IHandle<InitCuttingLineCartoonEvent>
    {
        private SDCParameter _sdcParameter;
        private List<WaferLine> _waferLineList = new List<WaferLine>();
        private string _cutLineOrder = "1234";
        private List<double> _currentCutProgress = new List<double>() { 0, 0, 0, 0 };
        private bool _isUseZ1 = false;
        private bool _isUseZ2 = false;
        private bool _isInitialLoad = false;
        private IEventAggregator _eventAggregator;
        private ProcessTempData _temporaryValidData; //临时生效数据
        private Guid Id;

        /// <summary>
        /// 临时生效数据
        /// </summary>
        public ProcessTempData ProcessTempData
        {
            get => _temporaryValidData;
            set
            {
                if (_temporaryValidData != value)
                {
                    _temporaryValidData = value;
                    OnPropertyChanged(nameof(ProcessTempData));
                }
            }
        }

        /// <summary>
        /// 界面显示切割道数据集合
        /// </summary>
        public List<WaferLine> WaferLineList
        {
            get => _waferLineList;
            set
            {
                _waferLineList = value;
                OnPropertyChanged(nameof(WaferLineList));
            }
        }

        /// <summary>
        /// 切割道顺序
        /// </summary>
        public string CutLineOrder
        {
            get => _cutLineOrder;
            set
            {
                _cutLineOrder = value;
                OnPropertyChanged(nameof(CutLineOrder));
            }
        }

        /// <summary>
        /// 切割进度
        /// </summary>
        public List<double> CurrentCutProgress
        {
            get => _currentCutProgress;
            set
            {
                _currentCutProgress = value;
                OnPropertyChanged(nameof(CurrentCutProgress));
            }
        }

        /// <summary>
        /// Z1启用
        /// </summary>
        public bool IsUseZ1
        {
            get => _isUseZ1;
            set
            {
                _isUseZ1 = value;
                OnPropertyChanged(nameof(IsUseZ1));
            }
        }

        /// <summary>
        /// Z2启用
        /// </summary>
        public bool IsUseZ2
        {
            get => _isUseZ2;
            set
            {
                _isUseZ2 = value;
                OnPropertyChanged(nameof(IsUseZ2));
            }
        }

        private bool _isCutByAscending = true;

        /// <summary>
        /// 切割动画显示是否升序
        /// </summary>
        public bool IsCutByAscending
        {
            get => _isCutByAscending;
            set
            {
                _isCutByAscending = value;
                OnPropertyChanged(nameof(IsCutByAscending));
            }
        }

        private bool _isSemiCut = false;

        /// <summary>
        /// 是否是半自动切割
        /// </summary>
        public bool IsSemiCut
        {
            get => _isSemiCut;
            set
            {
                _isSemiCut = value;
                OnPropertyChanged(nameof(IsSemiCut));
            }
        }

        private List<CutLineItem> _semiCutFullRoundData = new List<CutLineItem>();

        /// <summary>
        /// 半自动切割数据提取前生成的所有切割道组成的圆数据
        /// </summary>
        public List<CutLineItem> SemiCutFullRoundData
        {
            get => _semiCutFullRoundData;
            set
            {
                _semiCutFullRoundData = value;
                OnPropertyChanged(nameof(SemiCutFullRoundData));
            }
        }

        public CuttingLineViewModel(ProcessTempData temporaryValidData, IEventAggregator eventAggregator)
        {
            Id = Guid.NewGuid();
            //LogService.LogDebugInfo($"CuttingLineViewModel 构造 Id: {Id}");
            _sdcParameter = SDCManager.Instance.ParamterManager.Parameter;
            _temporaryValidData = temporaryValidData;

            _eventAggregator = eventAggregator;

            //在此界面生命周期内保持对事件的监控刷新
            _eventAggregator.Unsubscribe(this);
            _eventAggregator.Subscribe(this);
        }

        /// <summary>
        /// 刷新切割道数据
        /// </summary>
        /// <param name="message">切割道数据信息</param>
        public void Handle(WaferCutLineEventArgs message)
        {
            try
            {
                if (message.IsClear)
                {
                    ClearCutLines();
                }
                else
                {
                    if (message.IsSemiCutFullData)
                    {
                        SemiCutFullRoundData = message.CutlineItemList;
                    }

                    IsSemiCut = message.IsSemiCut;

                    RefreshCutLines(message.CutMethod, message.CutlineItemList, message.IsRefresh);
                }
            }
            catch (Exception ex)
            {
                LogService.LogInfoException(ex);
            }
        }

        /// <summary>
        /// 更新切割行计数显示
        /// </summary>
        /// <param name="message">当前加工行数据更新显示</param>
        public void Handle(WaferLineInfoUpdateEventArgs message)
        {
            CuttingLineView cartoonView = View as CuttingLineView;

            Application.Current.Dispatcher.Invoke(() =>
            {
                try
                {
                    var index = message.CurrentCutlineIndex;
                    if (IsSemiCut)
                    {
                        index = message.CurrentCutLine.OldId;
                    }

                    //切割动画
                    if (message.IsStart)
                    {
                        LogService.LogDebugInfo($"动画测试 是否半自动:{IsSemiCut} 开始:{index} old:{message.CurrentCutLine.OldId}");
                        cartoonView?.SDCCutLinesControl.SetCutlineStartAnimation(index, message.RepeatCount - 1, message.IsZ1, message.Time);
                    }
                    else
                    {
                        LogService.LogDebugInfo($"动画测试 是否半自动:{IsSemiCut} 结束:{index} old:{message.CurrentCutLine.OldId}");
                        cartoonView?.SDCCutLinesControl.SetCutlineStop(index, message.RepeatCount - 1, message.IsZ1);
                    }
                }
                catch (Exception ex)
                {
                    LogService.LogInfoException(ex);
                }
            });
        }

        public void Handle(CutOrderRefresh message)
        {
            if (message != null)
            {
                var newCutOrder = message.CutOrder;
                if (!newCutOrder.Equals(CutLineOrder))
                {
                    CutLineOrder = newCutOrder;
                    var count = CutLineOrder.ToArray().Length;
                    _currentCutProgress = new List<double>();
                    for (int i = 0; i < count; i++)
                    {
                        _currentCutProgress.Add(0);
                    }
                }
            }
        }

        public void Handle(CutProgressRefresh message)
        {
            if (message != null)
            {
                if (message.IsClearProgress)
                {
                    var date = CurrentCutProgress.ToList();
                    for (int i = 0; i < date.Count; i++)
                    {
                        date[i] = 0;
                    }
                    CurrentCutProgress = date;
                }
                else
                {
                    var selectCH = ((int)message.EChannelType + 1).ToString();
                    if (CutLineOrder.Contains(selectCH))
                    {
                        var index = CutLineOrder.IndexOf(selectCH);
                        if (index >= 0 && index < CurrentCutProgress.Count)
                        {
                            var date = CurrentCutProgress.ToList();
                            date[index] = message.Value;
                            CurrentCutProgress = date;
                        }
                    }
                }
            }
        }



        /// <summary>
        /// 初始化动画
        /// </summary>
        public void InitialCartoon()
        {
            try
            {
                //LogService.LogDebugInfo($"CuttingLineViewModel Id: {Id}");
                if (_isInitialLoad)
                    return;

                CutMethod cutMethod = ProcessTempData.CutMethod;

                List<CutLineItem> cutLineItemList = IoC.Get<CutHelper>().CutPosData.GetCHCutlineData(_temporaryValidData.CurrentChannel).Cutlines;

                RefreshCutLines(cutMethod, cutLineItemList);

                _isInitialLoad = true;
            }
            catch (Exception ex)
            {
                LogService.LogInfoException(ex);
            }
        }

        public void Handle(LoginStatusChanged message)
        {
            CuttingLineView cartoonView = View as CuttingLineView;
            App.Current.Dispatcher.Invoke(() => {
                cartoonView?.SDCCutLinesControl.DrawLines(WaferLineList, true);
            });
        }

        /// <summary>
        /// 刷新切割道动画
        /// </summary>
        /// <param name="cutMethod">切割方式</param>
        /// <param name="cutLineItemList">切割位置集合</param>
        private void RefreshCutLines(CutMethod cutMethod, List<CutLineItem> cutLineItemList, bool isRefresh = false)
        {
            LogService.LogDebugInfo($"SetCutlineStartAnimation WaferLineList 0");
            //判断刀启用状况
            if (cutMethod == CutMethod.Z1)
            {
                IsUseZ1 = true;
                IsUseZ2 = false;
            }
            else if (cutMethod == CutMethod.Z2)
            {
                IsUseZ1 = false;
                IsUseZ2 = true;
            }
            else
            {
                IsUseZ1 = true;
                IsUseZ2 = true;
            }

            //刷新切割道时判断当前切割方向
            
            IsCutByAscending = !(cutMethod == CutMethod.Step || ProcessTempData.CutDirection == CutDirection.Rear);
            if (cutMethod == CutMethod.Dual)
            {
                IsCutByAscending = true;
            }
            if (IsSemiCut)
            {
                if (IsCutByAscending)
                    cutLineItemList = SemiCutFullRoundData;
                else
                {
                    cutLineItemList = SemiCutFullRoundData.Clone() as List<CutLineItem>;
                    cutLineItemList.Reverse();
                }
            }

            if (cutLineItemList != null && cutLineItemList.Count != 0)
            {
                List<WaferLine> waferlineList = new List<WaferLine>();

                for (int i = 0; i < cutLineItemList.Count; i++)
                {
                    WaferLine line = new WaferLine();

                    //int index = IsCutByAscending ? i : cutLineItemList.Count - 1 - i;

                    line.IsNeedCheck = cutLineItemList[i].IsNeedTargetOrKerf;
                    line.Index = 0;

                    Point start = new Point(cutLineItemList[i].CutStartX, cutLineItemList[i].GetVisionY(IsUseZ1));
                    Point stop = new Point(cutLineItemList[i].CutEndX, cutLineItemList[i].GetVisionY(IsUseZ1));
                    line.StartPoint = start;
                    line.EndPoint = stop;

                    if (cutMethod == CutMethod.Step)
                    {
                        line.IsZ2Finished = cutLineItemList[i].Z2CutFinished;
                        line.IsFinished = cutLineItemList[i].Z1CutFinished && !cutLineItemList[i].Z2CutFinished;
                    }
                    else
                    {
                        line.IsFinished = cutLineItemList[i].Z1CutFinished;
                        line.IsZ2Finished = cutLineItemList[i].Z2CutFinished;
                    }

                    waferlineList.Add(line);
                }

                CuttingLineView cartoonView = View as CuttingLineView;
                if (isRefresh)
                {
                    Application.Current.Dispatcher.Invoke(() =>
                    {
                        for (int i = 0; i < WaferLineList.Count; i++)
                        {
                            if (i > waferlineList.Count - 1)
                            {
                                continue;
                            }

                            WaferLineList[i].IsNeedCheck = waferlineList[i].IsNeedCheck;
                            WaferLineList[i].Index = 0;
                            WaferLineList[i].StartPoint = new Point(waferlineList[i].StartPoint.X, waferlineList[i].StartPoint.Y);
                            WaferLineList[i].EndPoint = new Point(waferlineList[i].EndPoint.X, waferlineList[i].EndPoint.Y);
                            WaferLineList[i].IsFinished = waferlineList[i].IsFinished;
                            WaferLineList[i].IsZ2Finished = waferlineList[i].IsZ2Finished;
                        }

                        cartoonView?.SDCCutLinesControl.DrawLines(waferlineList, isRefresh);
                    });          
                }
                else
                {
                    Thread.Sleep(100);

                    Application.Current.Dispatcher.Invoke(() =>
                    {
                        LogService.LogDebugInfo($"SetCutlineStartAnimation WaferLineList START{waferlineList.Count}");
                        var _Log = string.Join(" ",
                            waferlineList.Select(P => $"{P.Index}, {P.IsNeedCheck}, {P.StartPoint.Y}"));
                        LogService.LogDebugInfo($"动画测试 是否半自动:{IsSemiCut} {_Log}");
                        WaferLineList = waferlineList;
                        LogService.LogDebugInfo($"SetCutlineStartAnimation WaferLineList END");
                    });
                }
            }
        }

        private void ClearCutLines()
        {
            LogService.LogDebugInfo($"ClearCutLines");
            Application.Current.Dispatcher.Invoke(() =>
            {
                WaferLineList = null;
            });
        }

        public void Handle(InitCuttingLineCartoonEvent message)
        {
            //InitialCartoon();
        }

        ~CuttingLineViewModel()
        {
            _eventAggregator?.Unsubscribe(this);
        }
    }
}
