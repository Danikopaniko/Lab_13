using System;
using System.Windows;
using System.Windows.Media.Imaging;
using System.Windows.Threading;

namespace Lab_13
{
    public partial class MainWindow : Window
    {
        private DispatcherTimer timer;
        private BitmapImage spriteSheet;

        private int currentFrame = 0;

        // 5 кадрів у рядку
        private const int Columns = 5;

        public MainWindow()
        {
            InitializeComponent();

            try
            {
                spriteSheet = new BitmapImage(
                    new Uri("pack://application:,,,/Sprite.jpg"));

                timer = new DispatcherTimer();
                timer.Interval = TimeSpan.FromMilliseconds(200);
                timer.Tick += Timer_Tick;
                timer.Start();

                UpdateFrame();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void Timer_Tick(object? sender, EventArgs e)
        {
            currentFrame++;

            if (currentFrame >= Columns)
                currentFrame = 0;

            UpdateFrame();
        }

        private void UpdateFrame()
        {
            // Автоматично рахуємо розмір кадру
            int frameWidth = spriteSheet.PixelWidth / 5;
            int frameHeight = spriteSheet.PixelHeight / 3;

            int x = currentFrame * frameWidth;

            // Другий рядок спрайта
            int y = frameHeight;

            CroppedBitmap cropped = new CroppedBitmap(
                spriteSheet,
                new Int32Rect(x, y, frameWidth, frameHeight));

            SpriteImage.Source = cropped;

            // Підганяємо розмір Image під кадр
            SpriteImage.Width = frameWidth;
            SpriteImage.Height = frameHeight;
        }
    }
}