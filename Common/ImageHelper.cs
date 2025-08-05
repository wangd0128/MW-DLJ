using Maxwell.SemiFramework.Data.Vision;
using MwFramework.Device.Model;
using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Runtime.InteropServices;

namespace MXSDC2023.Common
{
    public static class ImageHelper
    {
        /// <summary>
        /// 保存结果图片文件
        /// </summary>
        /// <param name="camera">图像数据</param>
        /// <param name="result">识别结果</param>
        /// <param name="dir">文件目录</param>
        /// <param name="id">文件ID</param>
        public static void SaveResultImage(this CameraData camera, ImageIdentificationResult result, string dir, int? id = null)
        {
            if (!Directory.Exists(dir)) Directory.CreateDirectory(dir);
            if (camera == null) return;
            if (camera.BufferData == null) return;

            Bitmap bitmap = camera.GetBitmap();
            Bitmap bmp = new Bitmap(bitmap.Width, bitmap.Height, PixelFormat.Format32bppArgb);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.HighQuality;
                g.CompositingQuality = System.Drawing.Drawing2D.CompositingQuality.HighQuality;
                g.DrawImage(bitmap, 0, 0);
                //#4Fc843
                if (result == null)
                {
                    g.FillRectangle(Brushes.Red, new System.Drawing.Rectangle(0, 0, 100, 100));
                }
                else
                {
                    g.FillRectangle(Brushes.Green, new System.Drawing.Rectangle(0, 0, 100, 100));
                    FontFamily fontFamily = new FontFamily("Arial");
                    Font font = new Font(
                       fontFamily,
                       16,
                       System.Drawing.FontStyle.Bold,
                       GraphicsUnit.Pixel);
                    g.DrawString($"Score:{result.Score:f2}", font, Brushes.Green, 20, 150);
                    g.DrawString($"Angle:{result.Angle:f4}", font, Brushes.Green, 20, 170);
                    g.DrawString($"X:{result.Cross.X:f4} Y:{result.Cross.Y:f4}", font, Brushes.Green, 20, 190);
                    g.DrawRectangle(new Pen(Brushes.Green, 3), new System.Drawing.Rectangle((int)result.Rectangle.StartPoint.X, (int)result.Rectangle.StartPoint.Y, (int)(result.Rectangle.EndPoint.X - result.Rectangle.StartPoint.X), (int)(result.Rectangle.EndPoint.Y - result.Rectangle.StartPoint.Y)));
                    g.DrawLine(new Pen(Brushes.Red, 3), (int)result.Cross.X - 10, (int)result.Cross.Y, (int)result.Cross.X + 10, (int)result.Cross.Y);
                    g.DrawLine(new Pen(Brushes.Red, 3), (int)result.Cross.X, (int)result.Cross.Y - 10, (int)result.Cross.X, (int)result.Cross.Y + 10);
                }
            }

            string path = $"{dir}\\{(id.HasValue ? $"{id.Value}_" : string.Empty)}{DateTime.Now:HHmmssfff}.png";
            bmp.Save(path, ImageFormat.Jpeg);
        }

        /// <summary>
        /// 自定义图像类型转BitMap
        /// </summary>
        /// <param name="cameraData">图像数据类型</param>
        /// <returns>Bitmap数据</returns>
        public static Bitmap GetBitmap(this CameraData cameraData)
        {
            Bitmap bitmap;
            int width = (int)cameraData.Width;
            int height = (int)cameraData.Height;

            int bit = cameraData.Bit;
            switch (bit)
            {
                case 1:
                    bitmap = new Bitmap((int)width, (int)height, PixelFormat.Format8bppIndexed);
                    ColorPalette colorPalette = bitmap.Palette;
                    for (int i = 0; i < 256; i++)
                    {
                        colorPalette.Entries[i] = Color.FromArgb(i, i, i);
                    }

                    bitmap.Palette = colorPalette;
                    break;
                case 3:
                    bitmap = new Bitmap((int)width, (int)height, PixelFormat.Format24bppRgb);
                    break;
                default:
                    bitmap = new Bitmap((int)width, (int)height, PixelFormat.Format32bppRgb);
                    break;
            }

            BitmapData bmpData = bitmap.LockBits(new System.Drawing.Rectangle(0, 0, bitmap.Width, bitmap.Height), ImageLockMode.ReadWrite, bitmap.PixelFormat);
            Marshal.Copy(cameraData.BufferData, 0, bmpData.Scan0, cameraData.BufferData.Length);
            bitmap.UnlockBits(bmpData);
            return bitmap;
        }

        /// <summary>
        /// 获取图像数据指针
        /// </summary>
        /// <param name="cameraData">图像对象</param>
        /// <returns>当前图像数组的指针</returns>
        public static IntPtr GetCameraDataPtr(this CameraData cameraData)
        {
            return Marshal.UnsafeAddrOfPinnedArrayElement(cameraData.BufferData, 0);
        }
    }
}
