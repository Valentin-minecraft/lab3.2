using System;
using System.Windows;
using System.Windows.Controls;

namespace Runaway
{
    public partial class MainWindow : Window
    {
        private Random random = new Random();

        public MainWindow()
        {
            InitializeComponent();
        }

        private void RunawayButton_MouseEnter(object sender, System.Windows.Input.MouseEventArgs e)
        {
            double maxX = MainCanvas.ActualWidth - RunawayButton.ActualWidth;
            double maxY = MainCanvas.ActualHeight - RunawayButton.ActualHeight;

            if (maxX <= 0 || maxY <= 0) return;

            double newX = random.NextDouble() * maxX;
            double newY = random.NextDouble() * maxY;

            Canvas.SetLeft(RunawayButton, newX);
            Canvas.SetTop(RunawayButton, newY);
        }
    }
}