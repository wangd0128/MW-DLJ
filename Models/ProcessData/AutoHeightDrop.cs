using MaxwellFramework.Core.Attributes;
using MXSDC2023.BLL.ParameterOperator;
using MXSDC2023.Common;
using MXSDC2023.Models.EnumType;
using MXSDC2023.Models.Parameter;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MXSDC2023.Models.ProcessData
{
    [Singleton]
    public class AutoHeightDrop
    {
        private SDCParameter _parameter;
        private object _safeLock = new object();
        private bool _isZ1Setup = false;
        private bool _isZ2Setup = false;
        public double Z1ToltalCutLength { get; set; }

        public double Z2ToltalCutLength { get; set; }

        public double Z1DropHeightOffset { get; set; }

        public double Z2DropHeightOffset { get; set; }

        public AutoHeightDrop()
        {
            _parameter = ParameterManager.Instance.Parameter;
        }

        public void AdjustHeight(int index, CutLineCmdItem cutLineCmd)
        {
            try
            {
                //_parameter.FunctionSelectParameter.Item.NCSIsWork
                if (cutLineCmd.Z1Info.Enable && CheckIsAutoDrop(true) && !_isZ1Setup)
                {
                    var _interval_length = _parameter.RecipeInfoItem.AutoDropInterval_LengthZ1 * 1000;
                    var _step = _parameter.RecipeInfoItem.AutoDrop_StepZ1;
                    Z1ToltalCutLength += Math.Abs(cutLineCmd.Z1Info.CuttingStartX - cutLineCmd.Z1Info.CuttingStopX);
                    if (Z1ToltalCutLength >= _interval_length)
                    {
                        Z1DropHeightOffset += _step;
                        IoC.Get<ProcessTempData>().IsNeedUpdateZ1CutHight = true;
                        LogService.LogDebugInfo($"index:{index} Z1 length:{Z1ToltalCutLength}>={_interval_length} drop:{_step} offset:{Z1DropHeightOffset}");
                        Z1ToltalCutLength = 0;
                        Write();
                    }
                }


                if (cutLineCmd.Z2Info.Enable && CheckIsAutoDrop(false) && !_isZ1Setup)
                {
                    var _interval_length = _parameter.RecipeInfoItem.AutoDropInterval_LengthZ2 * 1000;
                    var _step = _parameter.RecipeInfoItem.AutoDrop_StepZ2;
                    Z2ToltalCutLength += Math.Abs(cutLineCmd.Z2Info.CuttingStartX - cutLineCmd.Z2Info.CuttingStopX);
                    if (Z2ToltalCutLength >= _interval_length)
                    {
                        Z2DropHeightOffset += _step;
                        IoC.Get<ProcessTempData>().IsNeedUpdateZ2CutHight = true;
                        LogService.LogDebugInfo($"index:{index} Z2 length:{Z2ToltalCutLength}>={_interval_length} drop:{_step} offset:{Z2DropHeightOffset}");
                        Z2ToltalCutLength = 0;
                        Write();
                    }

                }
            }
            catch (Exception ex)
            {
                LogService.LogInfoException(ex);
            }
            finally
            {
                _isZ1Setup = false;
                _isZ2Setup = false;
            }
        }

        public bool CheckIsAutoDrop(bool isZ1)
        {
            if(IoC.Get<ProcessTempData>()?.OperationType == ProcessOpType.Sharpen)
            {
                return false;
            }
            var ncs = _parameter.FunctionSelectParameter.Item.NCSIsWork;
            if (ncs)
            {
                if (isZ1)
                {
                    if (_parameter.RecipeInfoItem.AutoSetupSimultaneously == AutoSetupSimultaneously.SimultaneouslyWithZ2)
                    {
                        if (_parameter.RecipeInfoItem.AutoSetupInterval_LinesZ2 > 0 || _parameter.RecipeInfoItem.AutoSetupInterval_LengthZ2 > 0)
                        {
                            return false;
                        }
                    }
                    else
                    {
                        if (_parameter.RecipeInfoItem.AutoSetupInterval_LinesZ1 > 0 || _parameter.RecipeInfoItem.AutoSetupInterval_LengthZ1 > 0)
                        {
                            return false;
                        }
                    }
                }
                else
                {
                    if (_parameter.RecipeInfoItem.AutoSetupSimultaneously == AutoSetupSimultaneously.SimultaneouslyWithZ1)
                    {
                        if (_parameter.RecipeInfoItem.AutoSetupInterval_LinesZ1 > 0 || _parameter.RecipeInfoItem.AutoSetupInterval_LengthZ1 > 0)
                        {
                            return false;
                        }
                    }
                    else
                    {
                        if (_parameter.RecipeInfoItem.AutoSetupInterval_LinesZ2 > 0 || _parameter.RecipeInfoItem.AutoSetupInterval_LengthZ2 > 0)
                        {
                            return false;
                        }
                    }
                }
            }
            if (isZ1 && _parameter.RecipeInfoItem.AutoDropInterval_LengthZ1 > 0 && _parameter.RecipeInfoItem.AutoDrop_StepZ1 > 0)
            {
                return true;
            }
            if (!isZ1 && _parameter.RecipeInfoItem.AutoDropInterval_LengthZ2 > 0 && _parameter.RecipeInfoItem.AutoDrop_StepZ2 > 0)
            {
                return true;
            }
            return false;
        }

        public double GetDropHeightOffset(bool IsZ1)
        {
            if (CheckIsAutoDrop(IsZ1))
            {
                return IsZ1 ? Z1DropHeightOffset: Z2DropHeightOffset;
            }
            return 0;
        }


        public void Clear(bool isZ1)
        {
            if (isZ1)
            {
                Z1DropHeightOffset = 0;
                Z1ToltalCutLength = 0;
                //IoC.Get<ProcessTempData>().IsNeedUpdateZ1CutHight = false;
                _isZ1Setup = true;
            }
            else
            {
                Z2DropHeightOffset = 0;
                Z2ToltalCutLength = 0;
                //IoC.Get<ProcessTempData>().IsNeedUpdateZ2CutHight = false;
                _isZ2Setup = true;
            }
        }



        /// <summary>
        /// 写入切割数据
        /// </summary>
        public void Write()
        {
            Stopwatch sw = Stopwatch.StartNew();
            lock (_safeLock)
            {
                string path = System.IO.Path.Combine(Environment.CurrentDirectory, "WaferCutData");
                if (!Directory.Exists(path))
                {
                    Directory.CreateDirectory(path);
                }

                path = System.IO.Path.Combine(path, "AutoHeightDrop.xml");
                FileHelper.WriteXML(this, path);
            }
            sw.Stop();
            LogService.LogDebugInfo($"AutoHeightDrop Write: {sw.Elapsed.TotalMilliseconds}");

        }

        /// <summary>
        /// 读取切割数据
        /// </summary>
        public void Read()
        {
            lock (_safeLock)
            {
                try
                {
                    string path = System.IO.Path.Combine(Environment.CurrentDirectory, "WaferCutData", "AutoHeightDrop.xml");
                    if (File.Exists(path))
                    {
                        this.CopyValue(FileHelper.ReadXML<AutoHeightDrop>(path));
                    }
                }
                catch (Exception ex)
                {
                    LogService.LogInfoException(ex);
                }
            }
            LogService.LogDebugInfo($"AutoHeightDrop Read");
        }
    }
}
