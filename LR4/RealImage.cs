using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
using System.Windows.Media.Imaging;

namespace Lab4_PIAPS
{
    public class RealImage : BaseImage
    {
        private string FileName;
        private double _width;
        private double _height;

        public RealImage(string fileName)
        {
            FileName = fileName;
            SetImageSize();
        }

        private void SetImageSize()
        {
            using (Stream imageStream = File.OpenRead(FileName))
            {
                var bitmapDecoder = new BitmapImage();
                bitmapDecoder.BeginInit();
                bitmapDecoder.StreamSource = imageStream;
                bitmapDecoder.CacheOption = BitmapCacheOption.OnLoad;
                bitmapDecoder.EndInit();
                _width = bitmapDecoder.PixelWidth;
                _height = bitmapDecoder.PixelHeight;
            }
        }

         public Image LoadImage()
        {
            Image image = new Image
            {
                Source = new BitmapImage(new Uri(@"C:\Users\Сергей\OneDrive\Документы\1VUZ\sem6\arch\LR4\bin\Debug\net5.0-windows\" + FileName)),
                Width = GetImageWidth(),
                Height = GetImageHeight()
            };

            return image;
        }

        public double GetImageWidth()
        {
            return _width;
        }

        public double GetImageHeight()
        {
            return _height;
        }
    }
}
