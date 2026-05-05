using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;

namespace Lab_3_Task1
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        // створення кнопок
        private void CreateButtons_Click(object sender, RoutedEventArgs e)
        {
            TxtError.Text = "";

            bool okFrom = long.TryParse(TxtFrom.Text, out long start);
            bool okTo = long.TryParse(TxtTo.Text, out long end);
            bool okStep = long.TryParse(TxtStep.Text, out long step);

            if (!okFrom || !okTo || !okStep)
            {
                TxtError.Text = "Помилка введення.";
            }
            else if (step <= 0)
            {
                TxtError.Text = "Крок має бути > 0.";
            }
            else if (start > end)
            {
                TxtError.Text = "Початок більше кінця.";
            }
            else
            {
                long amount = (end - start) / step + 1;

                if (amount > 3000)
                {
                    TxtError.Text = "Занадто багато елементів.";
                }
                else
                {
                    for (long i = start; i <= end; i += step)
                    {
                        Button b = new Button();
                        b.Content = i.ToString();
                        b.Width = 70;
                        b.Height = 30;
                        b.Margin = new Thickness(3);

                        // Tag = число + чи натискалась
                        b.Tag = new object[] { i, false };

                        b.Click += Button_Click;
                        ButtonPanel.Children.Add(b);
                    }
                }
            }
        }

        // натиск кнопки
        private void Button_Click(object sender, RoutedEventArgs e)
        {
            Button b = (Button)sender;

            object[] data = (object[])b.Tag;
            long num = (long)data[0];
            bool wasClicked = (bool)data[1];

            if (wasClicked)
            {
                MessageBox.Show("Вже натиснуто: " + num);
            }
            else
            {
                data[1] = true;
                MessageBox.Show("Натиснуто: " + num);
            }
        }

        // фільтр
        private void RemoveByNumber_Click(object sender, RoutedEventArgs e)
        {
            TxtError.Text = "";

            if (!long.TryParse(TxtFilter.Text, out long d) || d == 0)
            {
                TxtError.Text = "Невірне число.";
                return;
            }

            List<UIElement> removeList = new List<UIElement>();

            foreach (UIElement el in ButtonPanel.Children)
            {
                if (el is Button b)
                {
                    object[] data = (object[])b.Tag;
                    long num = (long)data[0];

                    if (num % d == 0)
                        removeList.Add(b);
                }
            }

            foreach (var el in removeList)
                ButtonPanel.Children.Remove(el);
        }

        // очистити все
        private void ClearAll_Click(object sender, RoutedEventArgs e)
        {
            ButtonPanel.Children.Clear();
        }
    }
}