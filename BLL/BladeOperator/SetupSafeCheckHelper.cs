using MaxWellData;
using MaxwellFramework.Core.Attributes;
using MwFramework.Controls.ProductCalib.Tools;
using MwFramework.Device.Model;
using MwFramework.ManagerService;
using MXSDC2023.BLL.DeviceOperator;
using MXSDC2023.BLL.ParameterOperator;
using MXSDC2023.Common;
using MXSDC2023.Models.EnumType;
using MXSDC2023.Models.Parameter;
using SemiconductorVisionAlgorithm.SemiconductorSDC;
using SemiconductorVisionAlgorithm.SemiParams;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace MXSDC2023.BLL.BladeOperator
{
    /// <summary>
    /// 测高前工作台尺寸检查
    /// </summary>
    [Singleton]
    public class SetupSafeCheckHelper
    {
        #region Fields
        /// <summary>
        /// 硬件
        /// </summary>
        private DeviceManager _deviceManager = null;

        /// <summary>
        /// 算法对象
        /// </summary>
        private SemiSDCAlgorithm _wheelCut;

        /// <summary>
        /// 参数
        /// </summary>
        private SDCParameter _sdcParameter = null;
        #endregion

        #region Propretys

        #endregion

        #region Initialize Function

        /// <summary>
        /// 构造函数
        /// </summary>
        public SetupSafeCheckHelper()
        {
            _wheelCut = new SemiSDCAlgorithm();
            _deviceManager = DeviceManager.Instance;
            _sdcParameter = ParameterManager.Instance.Parameter;
        }
        #endregion

        #region Public Function

        /// <summary>
        /// 是否为12寸台盘
        /// </summary>
        /// <returns>
        /// true : 是
        /// <br/>
        /// false: 否
        /// </returns>
        [MethodImpl(MethodImplOptions.Synchronized)]
        public bool IsTable12Inch()
        {
            CameraData imgData = null;

            try
            {
                if (!_sdcParameter.ExtendFunctionParameter.SetupSafeItem.SetupCheckEnable || !_sdcParameter.ProcessSettingParameter.Item.NeedTableTypeCheck)
                {
                    return true;
                }

                if (!this.ConditionCheck())
                {
                    return false;
                }

                //移动到 12 寸识别位置
                _deviceManager.AxisMotion.SafeAbsoluteMove(_deviceManager.GetAxisByName(AxisName.Axis_Z_1), 2, true);
                _deviceManager.AxisMotion.SafeAbsoluteMove(_deviceManager.GetAxisByName(AxisName.Axis_Z_1), _sdcParameter.ExtendFunctionParameter.SetupSafeItem.SetupChekcPos_Z, false);
                _deviceManager.AxisMotion.SafeAbsoluteMove(_deviceManager.GetAxisByName(AxisName.Axis_X), _sdcParameter.ExtendFunctionParameter.SetupSafeItem.SetupChekcPos_X, false);
                _deviceManager.AxisMotion.SafeAbsoluteMove(_deviceManager.GetAxisByName(AxisName.Axis_Y_1), _sdcParameter.ExtendFunctionParameter.SetupSafeItem.SetupChekcPos_Y, false);
                _deviceManager.AxisMotion.SafeAbsoluteMove(_deviceManager.GetAxisByName(AxisName.Axis_Theta), _sdcParameter.ExtendFunctionParameter.SetupSafeItem.SetupChekcPos_Theta, false);

                //设定光源和曝光
                _deviceManager.SetGain(this._deviceManager.Camera_Low.Camera, 1);
                _deviceManager.SetExposureTime(this._deviceManager.Camera_Low.Camera, 800);
                for (int i = 0; i < _deviceManager.GroupService.LowCameraLights.Count; i++)
                {
                    if (i == 0)
                    {
                        _deviceManager.SetLightIntensity(_deviceManager.GroupService.LowCameraLights[i], 200);
                    }
                    else
                    {
                        _deviceManager.SetLightIntensity(_deviceManager.GroupService.LowCameraLights[i], 100);
                   }
                }

                //等待轴到位
                _deviceManager.GetAxisByName(AxisName.Axis_Z_1).WaitPosition(60 * 1000);
                _deviceManager.GetAxisByName(AxisName.Axis_X).WaitPosition(60 * 1000);
                _deviceManager.GetAxisByName(AxisName.Axis_Y_1).WaitPosition(60 * 1000);
                _deviceManager.GetAxisByName(AxisName.Axis_Theta).WaitPosition(60 * 1000);
                if (!_deviceManager.Camera_Low.Camera.IsGrabbing)
                {
                    _deviceManager.Camera_Low.Camera.StartGrabbing();
                    Thread.Sleep(100);
                }

                //开始拍照
                imgData = _deviceManager.Camera_Low.Camera.SnapImage();
                if (imgData is null)
                {
                    Thread.Sleep(100);
                    imgData = _deviceManager.Camera_Low.Camera.SnapImage();
                    if (imgData is null)
                    {
                        this._deviceManager.LowCameraReConnect();
                        Thread.Sleep(100);
                        imgData = this._deviceManager.Camera_Low.Camera.SnapImage();
                    }
                }

                if (imgData is null)
                {
                    throw new Exception("高倍相机图像采失败，请检查相机！");
                }

                //保存图片
                if (_sdcParameter.EquipmentParameter.AlignOtherItem.IsKerfCheckSaveImage)
                {
                    SaveImage(imgData);
                }

                //算法识别
                var checkRes = this.TableCheck(this.ConvertToImg(imgData));
                if (string.IsNullOrEmpty(_sdcParameter.SDCSizeChangeParameter.CurrentFrame.FrameName))
                {
                    throw new Exception("请先选择有效的料盒尺寸！");
                }

                EWaferSize currentSize = _sdcParameter.SDCSizeChangeParameter.CurrentFrame.WaferSize;
                var isOK = checkRes == (currentSize == EWaferSize.Inch_12);
                string sizeName = AttributeHelper.GetAttributeFromObj<DescriptionAttribute>(currentSize).Description;
                LogService.LogInfoProcess($"CTC,{(isOK ? "OK" : "NG")},{sizeName},{_sdcParameter.ExtendFunctionParameter.SetupSafeItem.SetupChekcPos_X:f5}," +
                $"{_sdcParameter.ExtendFunctionParameter.SetupSafeItem.SetupChekcPos_Y:f5},{_sdcParameter.ExtendFunctionParameter.SetupSafeItem.SetupChekcPos_Theta:f5},{_sdcParameter.ExtendFunctionParameter.SetupSafeItem.SetupChekcPos_Z:f5}");

                if (isOK)
                {
                    _sdcParameter.ProcessSettingParameter.Item.NeedTableTypeCheck = false;
                    _sdcParameter.ProcessSettingParameter.Write();
                    return true;
                }
                else
                {
                    LogService.LogShowString($"台盘尺寸,与检测到尺寸不匹配，请检查台盘类型和安全检测位置！");
                    return false;
                }
            }
            catch (Exception e)
            {
                LogService.LogInfoException(e);
                return false;
            }
            finally
            {
                imgData?.Dispose();
            }
        }

        #endregion

        #region Private Function

        /// <summary>
        /// CameraData 转 Camera
        /// </summary>
        /// <param name="cameraData">图像源数据</param>
        /// <returns>视觉定义类型数据</returns>
        private Camera ConvertToImg(CameraData cameraData)
        {
            Camera camera = new Camera();
            camera.Ptr = cameraData.GetCameraDataPtr();
            camera.Height = (int)cameraData.Height;
            camera.Width = (int)cameraData.Width;
            camera.Type = "byte";
            return camera;
        }

        /// <summary>
        /// 执行条件检查
        /// </summary>
        /// <returns>true</returns>
        private bool ConditionCheck()
        {
            _deviceManager.AxisCheck(AxisName.Axis_X, AxisName.Axis_Y_1, AxisName.Axis_Z_1);
            _deviceManager.StartGarbbing(true, true);
            return true;
        }

        /// <summary>
        /// 检查当前位置是否是台盘
        /// </summary>
        /// <param name="image">图像</param>
        /// <returns>true：检测到台盘；false：未检测到台盘</returns>
        private bool TableCheck(Camera image)
        {
            return _wheelCut.PlatformSizeCheck(image);
        }

        /// <summary>
        /// 保存图像
        /// </summary>
        private void SaveImage(CameraData imgData)
        {
            string dateTime = DateTime.Now.ToString("yyyy-MM-dd");
            string directory = "D:\\TableCamera\\" + dateTime;
            if (!Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }

            string nowtime = DateTime.Now.ToString("HHmmss");
            string path = directory + "\\" + nowtime + ".bmp";
            imgData.SaveImage(path);
        }
        #endregion

        #region Destruct Function

        #endregion
    }

    /// <summary>
    /// 子磨刀台测高辅助
    /// </summary>
    [Singleton]
    public class SubCTSetupHelper
    {
        /// <summary>
        /// 参数
        /// </summary>
        private SDCParameter _parameter = null;

        /// <summary>
        /// 构造函数
        /// </summary>
        public SubCTSetupHelper()
        {
            _parameter = ParameterManager.Instance.Parameter;
        }

        /// <summary>
        /// 生成磨刀板测高位置
        /// </summary>
        /// <param name="isZ1">是否为Z1</param>
        public void GenerateSubCTSetupPos(bool isZ1)
        {
            try
            {
                var subCTSetupItem = _parameter.ExtendFunctionParameter.SubCTSetupItem;
                double x_Pos, y_Pos;
                if (isZ1)
                {
                    x_Pos = subCTSetupItem.XSubCTSetupPos;
                    y_Pos = subCTSetupItem.YSubCTSetupPos;
                    LogService.LogDebugInfo($"Z1磨刀板测高位置写入：X：{x_Pos.ToString("0.00000")}，Y：{y_Pos.ToString("0.00000")}");
                    OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.Recipe_113 = (float)y_Pos;
                }
                else
                {
                    x_Pos = subCTSetupItem.X2SubCTSetupPos;
                    y_Pos = subCTSetupItem.Y2SubCTSetupPos;
                    LogService.LogDebugInfo($"Z2磨刀板测高位置写入：X：{x_Pos.ToString("0.00000")}，Y：{y_Pos.ToString("0.00000")}");
                    OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.Recipe_114 = (float)y_Pos;
                }

                OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.Recipe_112 = (float)x_Pos;
                OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.OnDataChanged();
                Thread.Sleep(100);
                if (!OrmonDataManager.SyncWriteOrmonDataWithReadCheck(OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block))
                {
                    throw new Exception("写入磨刀台测高参数失败！");
                }
            }
            catch (Exception e)
            {
                LogService.LogInfoException(e);
            }
        }

        /// <summary>
        /// 记录下一次磨刀板测高Index
        /// </summary>
        /// <param name="isz1">z是否为Z1</param>
        public void RecordLastIndex(bool isz1)
        {
            try
            {
                var subCTSetupItem = _parameter.ExtendFunctionParameter.SubCTSetupItem;
                double x_LastPos, y_LastPos;
                if (isz1)
                {
                    x_LastPos = subCTSetupItem.XSubCTSetupPos + subCTSetupItem.Step_X;
                    y_LastPos = subCTSetupItem.YSubCTSetupPos + subCTSetupItem.Step_Y;
                    if (subCTSetupItem.Z1SubCTSetupEndPos_X >= x_LastPos)
                    {
                        subCTSetupItem.XSubCTSetupPos += subCTSetupItem.Step_X;
                    }
                    else
                    {
                        if (subCTSetupItem.Z1SubCTSetupEndPos_Y >= y_LastPos)
                        {
                            subCTSetupItem.YSubCTSetupPos += subCTSetupItem.Step_Y;
                            subCTSetupItem.XSubCTSetupPos = subCTSetupItem.Z1SubCTSetupStartPos_X;
                        }
                        else
                        {
                            subCTSetupItem.XSubCTSetupPos = subCTSetupItem.Z1SubCTSetupStartPos_X;
                            subCTSetupItem.YSubCTSetupPos = subCTSetupItem.Z1SubCTSetupStartPos_Y;
                        }
                    }
                }
                else
                {
                    x_LastPos = subCTSetupItem.X2SubCTSetupPos + subCTSetupItem.Step_X;
                    y_LastPos = subCTSetupItem.Y2SubCTSetupPos + subCTSetupItem.Step_Y;
                    if (subCTSetupItem.Z2SubCTSetupEndPos_X >= x_LastPos)
                    {
                        subCTSetupItem.X2SubCTSetupPos += subCTSetupItem.Step_X;
                    }
                    else
                    {
                        if (subCTSetupItem.Z2SubCTSetupEndPos_Y >= y_LastPos)
                        {
                            subCTSetupItem.Y2SubCTSetupPos += subCTSetupItem.Step_Y;
                            subCTSetupItem.X2SubCTSetupPos = subCTSetupItem.Z2SubCTSetupStartPos_X;
                        }
                        else
                        {
                            subCTSetupItem.X2SubCTSetupPos = subCTSetupItem.Z2SubCTSetupStartPos_X;
                            subCTSetupItem.Y2SubCTSetupPos = subCTSetupItem.Z2SubCTSetupStartPos_Y;
                        }
                    }
                }

                ParameterManager.Instance.UpdateSystemParamter(_parameter.ExtendFunctionParameter);
            }
            catch (Exception e)
            {
                LogService.LogInfoException(e);
            }
        }
    }

}
