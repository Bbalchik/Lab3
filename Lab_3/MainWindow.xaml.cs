using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace Lab_3
{
    public partial class MainWindow : Window
    {
        Random rnd = new Random();

        public MainWindow()
        {
            InitializeComponent();
        }

        private void Btn_Learn_MouseEnter(object sender, MouseEventArgs e)
        {
            MoveLearnButton();
        }

        private void MoveLearnButton()
        {
            double maxX = MainCanvas.ActualWidth - Btn_Learn.Width;
            double maxY = MainCanvas.ActualHeight - Btn_Learn.Height;

            double x = rnd.NextDouble() * maxX;
            double y = rnd.NextDouble() * maxY;

            double x2 = Canvas.GetLeft(Btn_Spc);
            double y2 = Canvas.GetTop(Btn_Spc);

            Rect r1 = new Rect(x, y, Btn_Learn.Width, Btn_Learn.Height);
            Rect r2 = new Rect(x2, y2, Btn_Spc.Width, Btn_Spc.Height);

            if (r1.IntersectsWith(r2))
            {
                MoveLearnButton(); // ще раз
            }
            else
            {
                Canvas.SetLeft(Btn_Learn, x);
                Canvas.SetTop(Btn_Learn, y);
            }
        }

        private void Btn_Learn_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Не сьогодні 😅");
            OpenDota();
        }

        private void Btn_Spc_Click(object sender, RoutedEventArgs e)
        {
            OpenDota();
        }

        private void OpenDota()
        {
            Process.Start(new ProcessStartInfo("https://store.steampowered.com/app/570/Dota_2/?l=ukrainian")
            {
                UseShellExecute = true
            });
        }
    }
}