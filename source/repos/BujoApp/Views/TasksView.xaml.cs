using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using BujoApp.Services;

namespace BujoApp.Views
{
    public partial class TasksView : Page
    {
        public TasksView()
        {
            InitializeComponent();
            LoadTasks();
            UpdateStats();
        }

        private void LoadTasks()
        {
            TaskListPanel.Children.Clear();
            foreach (var task in AppState.Tasks)
                AddTaskCard(task);
        }

        private void AddTask_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TaskNameInput.Text)) return;

            var task = new TaskItem
            {
                Name = TaskNameInput.Text,
                Category = (CategoryCombo.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "🌸 kişisel",
                Priority = PrioHigh.IsChecked == true ? "yüksek" :
                           PrioMid.IsChecked == true ? "orta" : "düşük",
                DueDate = DueDatePicker.SelectedDate?.ToString("dd MMM",
                    new System.Globalization.CultureInfo("tr-TR")) ?? "",
                Month = (MonthCombo.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "",
                Repeat = (RepeatCombo.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "tekrar yok",
                IsDone = false
            };

            AppState.Tasks.Add(task);
            AppState.TaskTotal++;
            AddTaskCard(task);
            UpdateStats();

            TaskNameInput.Clear();
            TaskDescInput.Clear();
            DueDatePicker.SelectedDate = null;
        }

        private void AddTaskCard(TaskItem task)
        {
            string prioColor = task.Priority == "yüksek" ? "#e04040" :
                               task.Priority == "orta" ? "#e8a020" : "#30b060";

            var card = new Border
            {
                Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#fff8fb")),
                BorderBrush = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#fcd0e4")),
                BorderThickness = new Thickness(1.5),
                CornerRadius = new CornerRadius(14),
                Padding = new Thickness(14, 12, 14, 12),
                Margin = new Thickness(0, 0, 0, 10)
            };

            var grid = new Grid();
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            var nameBlock = new TextBlock
            {
                Text = task.Name,
                FontSize = 14,
                FontWeight = FontWeights.SemiBold,
                Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#1a0810")),
                TextWrapping = TextWrapping.Wrap
            };

            if (task.IsDone)
            {
                nameBlock.TextDecorations = TextDecorations.Strikethrough;
                nameBlock.Foreground = new SolidColorBrush(Colors.Gray);
            }

            var cb = new CheckBox
            {
                IsChecked = task.IsDone,
                VerticalAlignment = VerticalAlignment.Top,
                Margin = new Thickness(0, 2, 10, 0)
            };
            cb.Checked += (s, ev) =>
            {
                task.IsDone = true;
                AppState.TaskDone++;
                nameBlock.TextDecorations = TextDecorations.Strikethrough;
                nameBlock.Foreground = new SolidColorBrush(Colors.Gray);
                UpdateStats();
            };
            cb.Unchecked += (s, ev) =>
            {
                task.IsDone = false;
                AppState.TaskDone--;
                nameBlock.TextDecorations = null;
                nameBlock.Foreground = new SolidColorBrush(
                    (Color)ColorConverter.ConvertFromString("#1a0810"));
                UpdateStats();
            };
            Grid.SetColumn(cb, 0);

            var content = new StackPanel();
            content.Children.Add(nameBlock);

            var infoPanel = new WrapPanel { Margin = new Thickness(0, 6, 0, 0) };

            void AddPill(string text, string bg, string fg)
            {
                var pill = new Border
                {
                    Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString(bg)),
                    CornerRadius = new CornerRadius(6),
                    Padding = new Thickness(6, 2, 6, 2),
                    Margin = new Thickness(0, 0, 6, 0)
                };
                pill.Child = new TextBlock
                {
                    Text = text,
                    FontSize = 11,
                    FontWeight = FontWeights.SemiBold,
                    Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString(fg))
                };
                infoPanel.Children.Add(pill);
            }

            AddPill(task.Category, "#fde0ee", "#d63f7a");
            AddPill(task.Priority, "#fff0f0", prioColor);
            if (!string.IsNullOrWhiteSpace(task.DueDate))
                AddPill("📅 " + task.DueDate, "#e8f4ff", "#4090e8");
            if (!string.IsNullOrWhiteSpace(task.Month))
                AddPill("🗓 " + task.Month, "#f0fff4", "#30b060");
            if (task.Repeat != "tekrar yok")
                AddPill("🔄 " + task.Repeat, "#fff8e8", "#e8a020");

            content.Children.Add(infoPanel);
            Grid.SetColumn(content, 1);

            var delBtn = new Button
            {
                Content = "✕",
                Background = Brushes.Transparent,
                BorderThickness = new Thickness(0),
                Foreground = new SolidColorBrush(Colors.LightGray),
                FontSize = 14,
                Cursor = System.Windows.Input.Cursors.Hand,
                VerticalAlignment = VerticalAlignment.Top
            };
            delBtn.Click += (s, ev) =>
            {
                if (task.IsDone) AppState.TaskDone--;
                AppState.TaskTotal--;
                AppState.Tasks.Remove(task);
                TaskListPanel.Children.Remove(card);
                UpdateStats();
            };
            Grid.SetColumn(delBtn, 2);

            grid.Children.Add(cb);
            grid.Children.Add(content);
            grid.Children.Add(delBtn);
            card.Child = grid;

            TaskListPanel.Children.Add(card);
        }

        private void ClearAll_Click(object sender, RoutedEventArgs e)
        {
            TaskListPanel.Children.Clear();
            AppState.Tasks.Clear();
            AppState.TaskTotal = 0;
            AppState.TaskDone = 0;
            UpdateStats();
        }

        private void UpdateStats()
        {
            TaskCountText.Text = $"{AppState.TaskTotal} görev · {AppState.TaskDone} tamamlandı";
            double pct = AppState.TaskTotal == 0 ? 0 :
                (AppState.TaskDone / (double)AppState.TaskTotal) * 100;
            ProgressText.Text = $"{(int)pct}%";
            double maxWidth = 600;
            ProgressBar.Width = AppState.TaskTotal == 0 ? 0 :
                (AppState.TaskDone / (double)AppState.TaskTotal) * maxWidth;
        }
    }
}