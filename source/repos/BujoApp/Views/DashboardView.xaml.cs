using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using BujoApp.Services;

namespace BujoApp.Views
{
    public partial class DashboardView : Page
    {
        private readonly AiService _aiService = new AiService();

        public DashboardView()
        {
            InitializeComponent();
            DateText.Text = DateTime.Now.ToString("dd MMMM yyyy",
                new System.Globalization.CultureInfo("tr-TR"));

            WaterVal.Text = $"{AppState.WaterCount} / 8";
            WaterSub.Text = AppState.WaterCount == 8
                ? "günlük hedefe ulaştın! 🎉"
                : $"{8 - AppState.WaterCount} bardak daha içmelisin";
            WaterBar.Width = (AppState.WaterCount / 8.0) * 260;

            MoodEmoji.Text = AppState.MoodEmoji;
            MoodLabel.Text = AppState.MoodLabel;
            SavingsGoalText.Text = $"hedef: ₺{AppState.SavingsGoal:N0}";
            SavingsVal.Text = $"₺{AppState.SavingsTotal:N0}";
            JarFill.Height = Math.Min((double)(AppState.SavingsTotal / 3000) * 46, 46);
            SavingsBar.Width = Math.Min((double)(AppState.SavingsTotal / 3000) * 130, 130);

            TaskVal.Text = $"{AppState.TaskDone} / {AppState.TaskTotal}";
            TaskSub.Text = AppState.TaskTotal == 0 ? "görev eklemeye başla"
                : $"{AppState.TaskTotal - AppState.TaskDone} görev bekliyor";

            LoadAiMessage();
        }

        private async void LoadAiMessage()
        {
            try
            {
                AiMessage.Text = "düşünüyorum... 🤔";
                var message = await _aiService.GetSuggestionAsync(
                    AppState.WaterCount, waterGoal: 8,
                    savings: AppState.SavingsTotal, savingsGoal: AppState.SavingsGoal,
                    tasksDone: AppState.TaskDone, tasksTotal: AppState.TaskTotal,
                    todayMood: AppState.MoodLabel);
                AiMessage.Text = message;
            }
            catch
            {
                AiMessage.Text = "Bugün de harika bir gün! Küçük adımlar büyük değişimler yaratır. 🌸";
            }
        }

        private void AddWater_Click(object sender, RoutedEventArgs e)
        {
            if (AppState.WaterCount < 8) AppState.WaterCount++;
            WaterVal.Text = $"{AppState.WaterCount} / 8";
            WaterSub.Text = AppState.WaterCount == 8
                ? "günlük hedefe ulaştın! 🎉"
                : $"{8 - AppState.WaterCount} bardak daha içmelisin";
            WaterBar.Width = (AppState.WaterCount / 8.0) * 260;
        }

        private void SetMood_Click(object sender, RoutedEventArgs e)
        {
            var btn = sender as Button;
            string tag = btn?.Tag?.ToString() ?? "";
            string[] parts = tag.Split(' ');
            AppState.MoodEmoji = parts.Length > 0 ? parts[0] : "🙂";
            AppState.MoodLabel = parts.Length > 1 ? parts[1] : tag;
            MoodEmoji.Text = AppState.MoodEmoji;
            MoodLabel.Text = AppState.MoodLabel;
        }

        private void AddSavings_Click(object sender, RoutedEventArgs e)
        {
            if (decimal.TryParse(SavingsInput.Text, out decimal amount))
            {
                AppState.SavingsTotal += amount;
                SavingsVal.Text = $"₺{AppState.SavingsTotal:N0}";
                SavingsInput.Clear();
                JarFill.Height = Math.Min((double)(AppState.SavingsTotal / 3000) * 46, 46);
                SavingsBar.Width = Math.Min((double)(AppState.SavingsTotal / 3000) * 130, 130);
            }
            SavingsGoalText.Text = $"hedef: ₺{AppState.SavingsGoal:N0}";
        }

        private void AddTask_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TaskInput.Text)) return;

            AppState.TaskTotal++;
            UpdateTaskBar();

            var panel = new StackPanel
            {
                Orientation = Orientation.Horizontal,
                Margin = new Thickness(0, 4, 0, 4)
            };

            var cb = new CheckBox
            {
                Content = TaskInput.Text,
                Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#1a0810")),
                FontSize = 13,
                VerticalContentAlignment = VerticalAlignment.Center
            };
            cb.Checked += (s, ev) => { AppState.TaskDone++; UpdateTaskBar(); };
            cb.Unchecked += (s, ev) => { AppState.TaskDone--; UpdateTaskBar(); };

            panel.Children.Add(cb);
            TaskList.Children.Add(panel);
            TaskInput.Clear();
        }

        private void UpdateTaskBar()
        {
            TaskVal.Text = $"{AppState.TaskDone} / {AppState.TaskTotal}";
            TaskSub.Text = AppState.TaskTotal == 0 ? "görev eklemeye başla"
                : AppState.TaskDone == AppState.TaskTotal ? "hepsi tamam! 🎉"
                : $"{AppState.TaskTotal - AppState.TaskDone} görev bekliyor";
            TaskBar.Width = AppState.TaskTotal == 0 ? 0 :
                (AppState.TaskDone / (double)AppState.TaskTotal) * 260;
        }
    }
}