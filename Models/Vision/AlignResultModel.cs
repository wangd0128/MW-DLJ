#region 《 版 本 注 释 》
/*----------------------------------------------------------------
 * CLR版本：4.0.30319.42000
 * 命名空间：MXSDC2023.Models.Vision
 * 唯一标识：5f83f51e-3a63-48dc-9f52-b42ad7a09ebe
 * 文件名：AlignResultModel
 * 当前用户域：MW-NB-04709
 * 
 * 创建者：xieleilei
 * 创建时间：2025/6/17 9:28:16
 * 版本：V1.0.0
 * 描述：
 *
 * ----------------------------------------------------------------
 * 修改人：
 * 时间：
 * 修改说明：
 *
 * 版本：V1.0.1
 *----------------------------------------------------------------*/
#endregion
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace MXSDC2023.Models.Vision
{
    /// <summary>
    /// 类 名 称 : AlignResultModel
    /// 描    述 : 
    /// </summary>
    public class AlignResultModel : INotifyPropertyChanged
    {

        #region 《属性》
        /// <summary>
        /// 前景色
        /// </summary>
        public Brush FillColor
        {
            get => fillColor;
            set
            {
                fillColor = value;
                PropertyChanged?.Invoke(this , new PropertyChangedEventArgs(nameof(FillColor)));
            }
        }

        /// <summary>
        /// 图像数据
        /// </summary>
        public WriteableBitmap Image
        {
            get => image;
            set
            {
                image = value;
                PropertyChanged?.Invoke(this , new PropertyChangedEventArgs(nameof(Image)));
            }
        }

        /// <summary>
        /// 显示的形状数据
        /// </summary>
        public ObservableCollection<object> DisplayItems
        {
            get => displayItems;
            set
            {
                displayItems = value;
                PropertyChanged?.Invoke(this , new PropertyChangedEventArgs(nameof(DisplayItems)));
            }
        }
        #endregion

        #region 《字段》

        private Brush fillColor = new SolidColorBrush(Color.FromRgb(79 , 200 , 67));
        private WriteableBitmap image;
        private ObservableCollection<object> displayItems = new ObservableCollection<object>();


        public event PropertyChangedEventHandler PropertyChanged;
        #endregion

        #region 《构造和析构》
        #endregion

        #region 《公共方法》
        #endregion

        #region 《私有方法》
        #endregion

        #region 《重写、实现、覆盖方法》
        #endregion
    }
}
