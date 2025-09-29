using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Lab4_PIAPS
{
    public partial class MainWindow : Window
    {
        private string directoryPath = @"Images";
        private Point startPoint;

        private ProxyImage _proxyImage;

        private Point _rectStartPoint;

        public MainWindow()
        {
            InitializeComponent();
            LoadImageParams();
        }

        private string GetRandPicName()
        {
            List<string> files = new List<string>();

            if (Directory.Exists(directoryPath))
            {
                files = Directory.GetFiles(directoryPath).ToList();
            }
            else
                files.Add("DefaultPic.jpg");
            Random rnd = new Random();
            int picNum = rnd.Next(0, files.Count);

            return files[picNum];
        }

        private void LoadImageParams()
        {
            _proxyImage = new ProxyImage(GetRandPicName());
        }

        private void InsertImage(object sender, MouseButtonEventArgs e)
        {
            var image = _proxyImage.GetRealImage();

            // Устанавливаем позицию изображения на Canvas
            Canvas.SetLeft(image, _rectStartPoint.X);
            Canvas.SetTop(image, _rectStartPoint.Y);


            canvas.Children.Add(image);
        }

    private void CreateEmptyRect(object sender, MouseButtonEventArgs e)
        {
            startPoint = e.GetPosition(canvas);
            _rectStartPoint = startPoint;

            double width = _proxyImage.GetImageWidth();
            double height = _proxyImage.GetImageHeight();

            Rectangle rect = new Rectangle
            {
                Stroke = Brushes.Black,
                StrokeThickness = 2,
                Width = width,
                Height = height
            };

            Canvas.SetLeft(rect, startPoint.X);
            Canvas.SetTop(rect, startPoint.Y);

            canvas.Children.Add(rect);
        }


    }
}
