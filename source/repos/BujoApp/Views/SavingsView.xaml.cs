using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using BujoApp.Services;

namespace BujoApp.Views
{
    public partial class SavingsView : Page
    {
        public SavingsView()
        {
            InitializeComponent();
            DateText.Text = DateTime.Now.ToString("dd MMMM yyyy",
                new System.Globalization.CultureInfo("tr-TR"));
            UpdateUI();
        }

        private void QuickAdd_Click(object sender, RoutedEventArgs e)
        {
            var btn = sender as Button;
            if (decimal.TryParse(btn?.Tag?.ToString(), out decimal amount))
            {
                AppState.SavingsTotal += amount;
                UpdateUI();
                AddHistory($"+₺{amount:N0}", "#30b060", NoteInput.Text);
            }
        }

        private void AddAmount_Click(object sender, RoutedEventArgs e)
        {
            if (decimal.TryParse(AmountInput.Text, out decimal amount) && amount > 0)
            {
                AppState.SavingsTotal += amount;
                UpdateUI();
                AddHistory($"+₺{amount:N0}", "#30b060", NoteInput.Text);
                AmountInput.Clear();
                NoteInput.Clear();
            }
        }

        private void SetGoal_Click(object sender, RoutedEventArgs e)
        {
            if (decimal.TryParse(GoalInput.Text, out decimal g) && g > 0)
            {
                AppState.SavingsGoal = g;
                UpdateUI();
                GoalInput.Clear();
            }
        }

        private void Withdraw_Click(object sender, RoutedEventArgs e)
        {
            if (decimal.TryParse(WithdrawInput.Text, out decimal amount) && amount > 0)
            {
                if (amount > AppState.SavingsTotal)
                {
                    MessageBox.Show("Yetersiz birikim! 🪙", "GameChanger",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                AppState.SavingsTotal -= amount;
                UpdateUI();
                AddHistory($"-₺{amount:N0}", "#e04040", "para çekildi");
                WithdrawInput.Clear();
            }
        }

        private void Reset_Click(object sender, RoutedEventArgs e)
        {
            var result = MessageBox.Show("Birikimi sıfırlamak istediğine emin misin?",
                "GameChanger", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (result == MessageBoxResult.Yes)
            {
                AppState.SavingsTotal = 0;
                UpdateUI();
                AddHistory("Birikim sıfırlandı", "#aaa", "");
            }
        }

        private void UpdateUI()
        {
            TotalText.Text = $"₺{AppState.SavingsTotal:N0}";
            GoalText.Text = AppState.SavingsGoal > 0 ? $"₺{AppState.SavingsGoal:N0}" : "hedef yok";
            decimal remaining = AppState.SavingsGoal > 0
                ? Math.Max(0, AppState.SavingsGoal - AppState.SavingsTotal) : 0;
            RemainingText.Text = AppState.SavingsGoal > 0 ? $"₺{remaining:N0}" : "-";

            double pct = AppState.SavingsGoal > 0
                ? Math.Min(100, (double)(AppState.SavingsTotal / AppState.SavingsGoal) * 100) : 0;
            ProgressPct.Text = $"{(int)pct}%";

            double maxWidth = 500;
            SavingsProgressBar.Width = AppState.SavingsGoal > 0
                ? (double)(AppState.SavingsTotal / AppState.SavingsGoal) * maxWidth : 0;

            double jarHeight = AppState.SavingsGoal > 0
                ? Math.Min(72, (double)(AppState.SavingsTotal / AppState.SavingsGoal) * 72) : 0;
            JarWater.Height = jarHeight;
            JarWater.SetValue(System.Windows.Controls.Canvas.TopProperty, 92.0 - jarHeight);
            JarCoinText.Opacity = AppState.SavingsTotal > 0 ? 1.0 : 0.3;
        }

        private void AddHistory(string amount, string color, string note)
        {
            var card = new Border
            {
                Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#fff8e8")),
                CornerRadius = new CornerRadius(12),
                Padding = new Thickness(14, 10, 14, 10),
                Margin = new Thickness(0, 0, 0, 8)
            };

            var grid = new Grid();
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            var left = new StackPanel();
            left.Children.Add(new TextBlock
            {
                Text = amount,
                FontSize = 15,
                FontWeight = FontWeights.Bold,
                Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString(color))
            });

            if (!string.IsNullOrWhiteSpace(note))
            {
                left.Children.Add(new TextBlock
                {
                    Text = note,
                    FontSize = 11,
                    Foreground = new SolidColorBrush(Colors.Gray),
                    Margin = new Thickness(0, 2, 0, 0)
                });
            }

            var right = new StackPanel { HorizontalAlignment = HorizontalAlignment.Right };
            right.Children.Add(new TextBlock
            {
                Text = DateTime.Now.ToString("dd MMM",
                    new System.Globalization.CultureInfo("tr-TR")),
                FontSize = 11,
                Foreground = new SolidColorBrush(Colors.Gray)
            });
            right.Children.Add(new TextBlock
            {
                Text = $"toplam: ₺{AppState.SavingsTotal:N0}",
                FontSize = 11,
                Foreground = new SolidColorBrush(
                    (Color)ColorConverter.ConvertFromString("#e8a020")),
                FontWeight = FontWeights.SemiBold
            });

            Grid.SetColumn(right, 1);
            grid.Children.Add(left);
            grid.Children.Add(right);
            card.Child = grid;

            HistoryPanel.Children.Insert(0, card);
        }
    }
}