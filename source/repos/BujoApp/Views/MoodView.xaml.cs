using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using BujoApp.Services;

namespace BujoApp.Views
{
    public partial class MoodView : Page
    {
        private string selectedEmoji = "";
        private string selectedLabel = "";
        private string selectedBg = "#fde0ee";
        private string selectedFg = "#d63f7a";

        public MoodView()
        {
            InitializeComponent();
            TodayDateText.Text = DateTime.Now.ToString("dd MMMM yyyy, dddd",
                new System.Globalization.CultureInfo("tr-TR"));

            BigEmoji.Text = AppState.MoodEmoji;
            BigMoodLabel.Text = AppState.MoodLabel == "henüz seçilmedi"
                ? "nasıl hissediyorsun?"
                : AppState.MoodLabel + " hissediyorum";

            selectedEmoji = AppState.MoodEmoji;
            selectedLabel = AppState.MoodLabel;

            SetTodayInWeek();
        }

        private void MoodBtn_Click(object sender, RoutedEventArgs e)
        {
            var btn = sender as Button;
            string tag = btn?.Tag?.ToString() ?? "";
            var parts = tag.Split('|');
            if (parts.Length < 4) return;

            selectedEmoji = parts[0];
            selectedLabel = parts[1];
            selectedBg = parts[2];
            selectedFg = parts[3];

            AppState.MoodEmoji = selectedEmoji;
            AppState.MoodLabel = selectedLabel;

            BigEmoji.Text = selectedEmoji;
            BigMoodLabel.Text = selectedLabel + " hissediyorum";
        }

        private void SaveMood_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(selectedEmoji))
            {
                MessageBox.Show("Lütfen önce bir mood seç! 🌸", "GameChanger",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            AppState.MoodEmoji = selectedEmoji;
            AppState.MoodLabel = selectedLabel;

            string note = MoodNoteInput.Text;
            string date = DateTime.Now.ToString("dd MMM, HH:mm",
                new System.Globalization.CultureInfo("tr-TR"));

            var card = new Border
            {
                Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString(selectedBg)),
                CornerRadius = new CornerRadius(14),
                Padding = new Thickness(14, 12, 14, 12),
                Margin = new Thickness(0, 0, 0, 10)
            };

            var stack = new StackPanel();
            var topRow = new Grid();
            topRow.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            topRow.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            topRow.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            var emojiBlock = new TextBlock
            {
                Text = selectedEmoji,
                FontSize = 24,
                Margin = new Thickness(0, 0, 10, 0),
                VerticalAlignment = VerticalAlignment.Center
            };
            Grid.SetColumn(emojiBlock, 0);

            var labelBlock = new TextBlock
            {
                Text = selectedLabel,
                FontSize = 14,
                FontWeight = FontWeights.Bold,
                Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString(selectedFg)),
                VerticalAlignment = VerticalAlignment.Center
            };
            Grid.SetColumn(labelBlock, 1);

            var dateBlock = new TextBlock
            {
                Text = date,
                FontSize = 11,
                Foreground = new SolidColorBrush(Colors.Gray),
                VerticalAlignment = VerticalAlignment.Center
            };
            Grid.SetColumn(dateBlock, 2);

            topRow.Children.Add(emojiBlock);
            topRow.Children.Add(labelBlock);
            topRow.Children.Add(dateBlock);
            stack.Children.Add(topRow);

            if (!string.IsNullOrWhiteSpace(note))
            {
                stack.Children.Add(new TextBlock
                {
                    Text = note,
                    FontSize = 12,
                    Foreground = new SolidColorBrush(Colors.Gray),
                    TextWrapping = TextWrapping.Wrap,
                    Margin = new Thickness(0, 6, 0, 0)
                });
            }

            card.Child = stack;
            MoodHistoryPanel.Children.Insert(0, card);

            SetTodayInWeek();
            MoodNoteInput.Clear();

            MessageBox.Show("Mood kaydedildi! 🌸", "GameChanger",
                MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void SetTodayInWeek()
        {
            var today = DateTime.Now.DayOfWeek;
            var blocks = new[] { DayMon, DayTue, DayWed, DayThu, DayFri, DaySat, DaySun };
            var days = new[] { DayOfWeek.Monday, DayOfWeek.Tuesday, DayOfWeek.Wednesday,
                               DayOfWeek.Thursday, DayOfWeek.Friday, DayOfWeek.Saturday,
                               DayOfWeek.Sunday };

            for (int i = 0; i < days.Length; i++)
            {
                if (days[i] == today && !string.IsNullOrEmpty(AppState.MoodEmoji))
                    blocks[i].Text = AppState.MoodEmoji;
            }
        }
    }
}