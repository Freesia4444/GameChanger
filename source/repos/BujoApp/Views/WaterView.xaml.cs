using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using BujoApp.Services;

namespace BujoApp.Views
{
    public partial class WaterView : Page
    {
        public WaterView()
        {
            InitializeComponent();
            DateText.Text = DateTime.Now.ToString("dd MMMM yyyy, dddd",
                new System.Globalization.CultureInfo("tr-TR"));
            UpdateUI();
            RefreshCups();
        }

        private void QuickAdd_Click(object sender, RoutedEventArgs e)
        {
            var btn = sender as Button;
            int amount = int.Parse(btn?.Tag?.ToString() ?? "1");
            for (int i = 0; i < amount; i++)
                if (AppState.WaterCount < AppState.WaterGoal) AppState.WaterCount++;
            UpdateUI();
            AddHistory($"{amount} bardak eklendi");
        }

        private void AddCustomWater_Click(object sender, RoutedEventArgs e)
        {
            if (int.TryParse(WaterAmountInput.Text, out int ml))
            {
                int cups = Math.Max(1, ml / 250);
                for (int i = 0; i < cups; i++)
                    if (AppState.WaterCount < AppState.WaterGoal) AppState.WaterCount++;
                UpdateUI();
                AddHistory($"{ml}ml eklendi (~{cups} bardak)");
                WaterAmountInput.Clear();
            }
        }

        private void SetGoal_Click(object sender, RoutedEventArgs e)
        {
            if (int.TryParse(GoalInput.Text, out int goal) && goal > 0)
            {
                AppState.WaterGoal = goal;
                AppState.WaterCount = Math.Min(AppState.WaterCount, AppState.WaterGoal);
                UpdateUI();
                RefreshCups();
            }
        }

        private void Reset_Click(object sender, RoutedEventArgs e)
        {
            AppState.WaterCount = 0;
            UpdateUI();
            RefreshCups();
            AddHistory("Gün sıfırlandı");
        }

        private void UpdateUI()
        {
            BigCount.Text = AppState.WaterCount.ToString();
            double pct = AppState.WaterGoal == 0 ? 0 :
                (AppState.WaterCount / (double)AppState.WaterGoal) * 100;
            ProgressPct.Text = $"{(int)pct}%";

            double maxWidth = 500;
            WaterProgressBar.Width = (AppState.WaterCount / (double)AppState.WaterGoal) * maxWidth;

            StatusText.Text = AppState.WaterCount == 0
                ? "Bugün henüz su içmedin, hadi başla! 💧"
                : AppState.WaterCount < AppState.WaterGoal / 2
                ? "Daha fazla su iç, vücut teşekkür eder! 💙"
                : AppState.WaterCount < AppState.WaterGoal
                ? $"Harika gidiyorsun! {AppState.WaterGoal - AppState.WaterCount} bardak kaldı ✨"
                : "Günlük hedefe ulaştın! Süpersin! 🎉";

            WaterStatusLabel.Text = AppState.WaterCount == 0 ? "içmeye başla!"
                : AppState.WaterCount >= AppState.WaterGoal ? "hedefe ulaştın! 🎉"
                : $"{AppState.WaterCount}/{AppState.WaterGoal} bardak";

            RefreshCups();
        }

        private void RefreshCups()
        {
            CupPanel.Children.Clear();
            for (int i = 0; i < AppState.WaterGoal; i++)
            {
                bool filled = i < AppState.WaterCount;
                var cup = new Border
                {
                    Width = 44,
                    Height = 52,
                    Margin = new Thickness(0, 0, 8, 8),
                    Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString(
                        filled ? "#4090e8" : "#f0f0f0")),
                    CornerRadius = new CornerRadius(10),
                    Child = new TextBlock
                    {
                        Text = filled ? "💧" : "○",
                        FontSize = filled ? 22 : 16,
                        HorizontalAlignment = HorizontalAlignment.Center,
                        VerticalAlignment = VerticalAlignment.Center,
                        Foreground = filled ? Brushes.White :
                            new SolidColorBrush(Colors.LightGray)
                    }
                };
                CupPanel.Children.Add(cup);
            }
        }

        private void AddHistory(string message)
        {
            var item = new Border
            {
                Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#e8f4ff")),
                CornerRadius = new CornerRadius(10),
                Padding = new Thickness(12, 8, 12, 8),
                Margin = new Thickness(0, 0, 0, 6)
            };
            var grid = new Grid();
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            var msg = new TextBlock
            {
                Text = message,
                FontSize = 12,
                Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#4090e8")),
                FontWeight = FontWeights.SemiBold
            };
            var time = new TextBlock
            {
                Text = DateTime.Now.ToString("HH:mm"),
                FontSize = 11,
                Foreground = new SolidColorBrush(Colors.Gray)
            };
            Grid.SetColumn(time, 1);
            grid.Children.Add(msg);
            grid.Children.Add(time);
            item.Child = grid;
            HistoryPanel.Children.Insert(0, item);
        }
    }
}