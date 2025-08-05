using Maxwell.CIM.JsonSocketData;
using MwFramework.ManagerService;
using MXSDC2023.BLL.DeviceOperator;
using MXSDC2023.Common;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MXSDC2023.BLL.Cim
{
    public class CimSVIDReportCollection
    {
        //private Dictionary<string, string> result;
        public List<CimTargetPropertyMap> setProperties { get; set; } = new List<CimTargetPropertyMap>();

        public void InitCollection()
        {
            if (SDCManager.Instance?.ParamterManager != null && !setProperties.Any())
            {
                Target(() => SDCManager.Instance.ParamterManager.Parameter.RecipeInfoItem)
                .Add("DEV-ID", "RecipeName") // 4200
                .Add("Z1-SPNDL-REV", "SpindleRevZ1") // 4204
                .Add("Z2-SPNDL-REV", "SpindleRevZ2") // 4205
                .Add("CUT-TYPE", "CutMethod") // 4220
                .Add("WORK-SIZER", "ODiameter") // 4231
                .Add("WORK-THICK", "WorkThickness") // 4234
                .Add("TAPE-THICK", "TapeThickness") // 4235
                .Add("INDEX-CH1", "Ch1Index") // 4236
                .Add("INDEX-CH2", "Ch2Index") // 4237
                .Add("SP1-HEIGHT", "DownLengthZ1") // 4240
                .Add("SP2-HEIGHT", "DownLengthZ2") // 5752
                .Add("CH1-SPD", "CutSpeed"); // 4280

                // 刀痕管控
                Target(() => SDCManager.Instance.ParamterManager.Parameter.KerfCheckItem)
                .Add("KerfcenterZ1", "KerfCenterOffset_Z1") // 1400
                .Add("KerfcenterZ2", "KerfCenterOffset_Z2") // 1401
                .Add("KerfchipZ1", "KerfSizeChipping_Z1") // 1404
                .Add("KerfchipZ2", "KerfSizeChipping_Z2") // 1405
                .Add("KerfhalfZ1", "KerfCenterChipping_Z1") // 1406
                .Add("KerfhalfZ2", "KerfCenterChipping_Z2") // 1407
                .Add("KerfmaxZ1", "KerfWidthChipping_Z1") // 1408
                .Add("KerfmaxZ2", "KerfWidthChipping_Z2") // 1409
                .Add("KerfwidthZ1", "KerfMaxWidth_Z1") // 1412
                .Add("KerfwidthZ2", "KerfMaxWidth_Z2"); // 1413

                // 测高
                Target(() => SDCManager.Instance.ParamterManager.Parameter.BladeInfoParameter.Item.Z1BladeInfoItem)
                .Add("SP1-BLADE-EDGE", "BladeOutNow") // 1302
                .Add("BladewasterZ1", "WearAmountTotal") // 1304                                                                              
                .Add("CutdisZ1", "CumulativeCutLength"); // 1308

                Target(() => SDCManager.Instance.ParamterManager.Parameter.BladeInfoParameter.Item.Z2BladeInfoItem)
                .Add("SP2-BLADE-EDGE", "BladeOutNow") // 1303
                .Add("BladewasterZ2", "WearAmountTotal") // 1305                                                                               
                .Add("CutdisZ2", "CumulativeCutLength"); // 1309

                // 测高管控
                Target(() => SDCManager.Instance.ParamterManager.Parameter.BladeSetupParameter.SetupParameter)
                .Add("Setup-LIM-L", "Z1ExcessiveWear") // 4952
                .Add("Setup-LI2-L", "Z2ExcessiveWear") // 4953
                .Add("Setup-LIM-G", "Z1InsufficientWear") // 4954
                .Add("Setup-LI2-G", "Z2InsufficientWear"); // 4955

                // BBD
                Target(() => DeviceManager.Instance.BBDControler.Sensor1State)
                .Add("SP1BBD", "SensorValue"); // 1761
                Target(() => DeviceManager.Instance.BBDControler.Sensor2State)
                .Add("SP2BBD", "SensorValue"); // 1762

                // 水流量
                Target(() => SDCManager.Instance.ParamterManager.Parameter.CleaningRecipeItem.CutWaterRecipeItem)
                //SDCManager.Instance.ParamterManager.Parameter.WashSetting.Item.CutWaterSetUpItem)
                .Add("Z1Bladecooler", "WaterFlowBladeZ1") // 6601
                .Add("Z1shower", "WaterFlowShowerZ1") // 6603
                .Add("Z1spray", "WaterFlowSprayZ1") // 6604
                .Add("Z2Bladecooler", "WaterFlowBladeZ2") // 6605
                .Add("Z2shower", "WaterFlowShowerZ2") // 6607
                .Add("Z2spray", "WaterFlowSprayZ2"); // 6608

                // 切割面次
                Target(() => SDCManager.Instance.ProcessData)
                .Add("CHANNEL", "CurrentChannel"); // 6608
                Target(() => SDCManager.Instance.CutHelper.CutPosData)
                .Add("frameID", "BarcodeString"); // 4432
            }
        }

        private CimKeyPropertyMap Target(Func<object> targetFunc, bool isAllProperty = false)
        {
            var _targetmap = setProperties.FirstOrDefault(p => p.TargetFunc() == targetFunc());
            if (_targetmap == null)
            {
                var map = new CimKeyPropertyMap();
                foreach (var property in targetFunc().GetType().GetProperties())
                {
                    if (isAllProperty)
                    {
                        map.Add(property.Name, property.GetValue(targetFunc(), null)?.ToString());
                    }
                }
                _targetmap = new CimTargetPropertyMap(targetFunc);
                setProperties.Add(_targetmap);
            }
            return _targetmap.map;
        }

        public CimSVIDReportCollection AttachResult(Dictionary<string, string> result, object target, string targetProperty = null)
        {
            if (target != null)
            {
                var cimTargetMaps = setProperties.Where(p => p.Key == target.GetType());
                //if (!cimTargetMaps.Any())
                //{
                //    cimTargetMaps = setProperties.Where(p => p.Key == target.GetType());
                //}

                if (cimTargetMaps.Any())
                {
                    if (targetProperty != null)
                    {
                        foreach (var cimTargetMap in cimTargetMaps)
                        {
                            var targetObj = cimTargetMaps.Count() == 1 ? target : cimTargetMap.TargetFunc();
                            var cimKeyPropertyMap = cimTargetMap.map;
                            if (cimKeyPropertyMap.ContainsKey(targetProperty))
                            {
                                var cimKey = cimKeyPropertyMap[targetProperty];
                                var _value = targetObj.GetType().GetProperty(targetProperty).GetValue(targetObj, null);
                                result.Add(cimKey, _value?.ToString());
                            }
                        }
                    }
                    else
                    {
                        foreach (var cimTargetMap in cimTargetMaps)
                        {
                            var targetObj = cimTargetMaps.Count() == 1 ? target : cimTargetMap.TargetFunc();
                            var cimKeyPropertyMap = cimTargetMap.map;
                            foreach (string _property in cimKeyPropertyMap)
                            {
                                var cimKey = cimKeyPropertyMap[_property];
                                var _value = targetObj.GetType().GetProperty(_property).GetValue(targetObj, null);
                                result.Add(cimKey, _value?.ToString());
                            }
                        }
                    }
                }
                //if(targetProperty != null && setProperties.ContainsKey(target))
                //{
                //    var cimKeyPropertyMap = setProperties[target];
                //    if (cimKeyPropertyMap.ContainsKey(targetProperty))
                //    {
                //        var cimKey = cimKeyPropertyMap[targetProperty];
                //        var _value = target.GetType().GetProperty(targetProperty).GetValue(target, null);
                //        result.Add(cimKey, _value?.ToString());
                //    }
                //}
                //else if(targetProperty == null)
                //{
                //    if (setProperties.Any(p => p.Key.GetType() == target.GetType()))
                //    {
                //        var cimKeyPropertyMap = setProperties.Where(p => p.Key.GetType() == target.GetType()).FirstOrDefault().Value;
                //        if (cimKeyPropertyMap != null)
                //        {
                //            foreach (string _property in cimKeyPropertyMap)
                //            {
                //                var cimKey = cimKeyPropertyMap[_property];
                //                var _value = target.GetType().GetProperty(_property).GetValue(target, null);
                //                result.Add(cimKey, _value?.ToString());
                //            }
                //        }
                //    }
                //}
            }
            return this;
        }

   
    }

    public class CimTargetPropertyMap
    {
        public Type Key { get; set; }

        public Func<Object> TargetFunc { get; set; }

        public CimKeyPropertyMap map { get; set; }
        public CimTargetPropertyMap(Func<Object> TargetFunc)
        {
            this.TargetFunc = TargetFunc;
            this.Key = TargetFunc().GetType();
            this.map = new CimKeyPropertyMap();
        }
    }

    public class CimKeyPropertyMap : IEnumerable
    {

        public Dictionary<string, string> collection = new Dictionary<string, string>();

        public CimKeyPropertyMap Add(string CimKey, string TargetProperty)
        {
            collection.Add(TargetProperty, CimKey);
            return this;
        }

        public bool ContainsKey(string CimKey)
        {
            return collection.ContainsKey(CimKey);
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            foreach (var key in collection.Keys)
            {
                yield return key;
            }
        }

        public string this[string CimKey]
        {
            get
            {
                return collection[CimKey];
            }
        }
    }
}
