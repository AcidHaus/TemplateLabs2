using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace Lab4_PIAPS
{
    public class ProxyImage : BaseImage
    {
        private RealImage _realImage;

        public ProxyImage(string fileName)
        {
            FileName = fileName;
        }
    
        public string GetImageFileName()
        {
            if (_realImage == null)
            {
                _realImage = new RealImage(FileName);
            }
            return FileName;
        }
    
        public double GetImageWidth()
        {
            if (_realImage == null)
            {
                _realImage = new RealImage(FileName);
            }
            return _realImage.GetImageWidth();
        }
    
        public double GetImageHeight()
        {
            if (_realImage == null)
            {
                _realImage = new RealImage(FileName);
            }
            return _realImage.GetImageHeight();
        }

        public Image GetRealImage()
        {
            return _realImage.LoadImage();
        }
    }
}