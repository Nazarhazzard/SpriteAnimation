using System;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;

namespace SpriteAnimation
{
    public partial class MainWindow : Window
    {
        DispatcherTimer timer = new DispatcherTimer();

        BitmapImage spriteSheet;

        int currentFrame = 0;

        int frameWidth = 215;
        int frameHeight = 248;

        int columns = 4;

        int totalFrames = 10;

        public MainWindow()
        {
            InitializeComponent();

            spriteSheet = new BitmapImage(
                new Uri("pack://application:,,,/sprite.png"));

            timer.Interval =
                TimeSpan.FromMilliseconds(150);

            timer.Tick += Timer_Tick;

            timer.Start();
        }

        private void Timer_Tick(object? sender, EventArgs e)
        {
            int row = currentFrame / columns;

            int column = currentFrame % columns;

            int x = column * frameWidth;

            int y = row * frameHeight;

            CroppedBitmap frame =
                new CroppedBitmap(
                    spriteSheet,
                    new Int32Rect(
                        x,
                        y,
                        frameWidth,
                        frameHeight));

            SpriteImage.Source = frame;

            currentFrame++;

            if (currentFrame >= totalFrames)
            {
                currentFrame = 0;
            }
        }
    }
}