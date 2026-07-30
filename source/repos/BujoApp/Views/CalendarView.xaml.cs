using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using BujoApp.Services;

namespace BujoApp.Views
{
    public partial class CalendarView : Page
    {
        private DateTime currentMonth = DateTime.Now;
        private DateTime selectedDate = DateTime.Now;

        public CalendarView()
        {
            InitializeComponent();
            TodayText.Text = DateTime.Now.ToString("dd MMMM yyyy, dddd",
                new System.Globalization.CultureInfo("tr-TR"));
            BuildCalendar();
        }

        private void BuildCalendar()
        {
            CalendarGrid.Children.Clear();
            MonthYearText.Text = currentMonth.ToString("MMMM yyyy",
                new System.Globalization.CultureInfo("tr-TR")).ToUpper();

            var firstDay = new DateTime(currentMonth.Year, currentMonth.Month, 1);
            int startOffset = ((int)firstDay.DayOfWeek + 6) % 7;
            int daysInMonth = DateTime.DaysInMonth(currentMonth.Year, currentMonth.Month);
            int totalCells = 42;

            for (int i = 0; i < totalCells; i++)
            {
                int dayNum = i - startOffset + 1;
                bool isCurrentMonth = dayNum >= 1 && dayNum <= daysInMonth;
                var date = isCurrentMonth
                    ? new DateTime(currentMonth.Year, currentMonth.Month, dayNum)
                    : DateTime.MinValue;

                bool isToday = isCurrentMonth && date.Date == DateTime.Today;
                bool isSelected = isCurrentMonth && date.Date == selectedDate.Date;
                bool isWeekend = i % 7 >= 5;

                string key = date.ToString("yyyy-MM-dd");
                bool hasNote = isCurrentMonth && AppState.CalendarNotes.ContainsKey(key)
                               && AppState.CalendarNotes[key].Count > 0;

                string bgColor = isSelected ? "#d63f7a"
                    : isToday ? "#fde0ee"
                    : "#ffffff";
                string fgColor = isSelected ? "#ffffff"
                    : isToday ? "#d63f7a"
                    : isWeekend ? "#e04040"
                    : isCurrentMonth ? "#1a0810"
                    : "#ddd";

                var cell = new Border
                {
                    Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString(bgColor)),
                    CornerRadius = new CornerRadius(10),
                    Margin = new Thickness(3),
                    Cursor = isCurrentMonth ? System.Windows.Input.Cursors.Hand : null,
                    MinHeight = 52
                };

                var stack = new StackPanel { HorizontalAlignment = HorizontalAlignment.Center };
                stack.Children.Add(new TextBlock
                {
                    Text = isCurrentMonth ? dayNum.ToString() : "",
                    FontSize = 14,
                    FontWeight = isToday || isSelected ? FontWeights.Bold : FontWeights.Normal,
                    Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString(fgColor)),
                    HorizontalAlignment = HorizontalAlignment.Center,
                    Margin = new Thickness(0, 8, 0, 2)
                });

                if (hasNote)
                {
                    var dot = new Border
                    {
                        Width = 6,
                        Height = 6,
                        Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString(
                            isSelected ? "#ffffff" : "#d63f7a")),
                        CornerRadius = new CornerRadius(3),
                        HorizontalAlignment = HorizontalAlignment.Center,
                        Margin = new Thickness(0, 2, 0, 0)
                    };
                    stack.Children.Add(dot);
                }

                cell.Child = stack;

                if (isCurrentMonth)
                {
                    var capturedDate = date;
                    cell.MouseLeftButtonDown += (s, e) =>
                    {
                        selectedDate = capturedDate;
                        BuildCalendar();
                        ShowDayPanel(capturedDate);
                    };
                }

                CalendarGrid.Children.Add(cell);
            }
        }

        private void ShowDayPanel(DateTime date)
        {
            var culture = new System.Globalization.CultureInfo("tr-TR");
            SelectedDayTitle.Text = date.ToString("dd MMMM yyyy", culture);
            SelectedDaySubtitle.Text = date.ToString("dddd", culture);
            NoteSection.Visibility = Visibility.Visible;
            DayNoteInput.Clear();
            EventInput.Clear();
            RefreshNotesList(date);
        }

        private void SaveDay_Click(object sender, RoutedEventArgs e)
        {
            string key = selectedDate.ToString("yyyy-MM-dd");
            if (!AppState.CalendarNotes.ContainsKey(key))
                AppState.CalendarNotes[key] = new List<(string, string)>();

            string color = ColorPink.IsChecked == true ? "#fde0ee"
                : ColorBlue.IsChecked == true ? "#e8f4ff"
                : ColorGreen.IsChecked == true ? "#f0fff4"
                : "#fff8e8";

            if (!string.IsNullOrWhiteSpace(EventInput.Text))
                AppState.CalendarNotes[key].Add((EventInput.Text, color));

            if (!string.IsNullOrWhiteSpace(DayNoteInput.Text))
                AppState.CalendarNotes[key].Add(("📝 " + DayNoteInput.Text, "#f8f8f8"));

            DayNoteInput.Clear();
            EventInput.Clear();
            BuildCalendar();
            RefreshNotesList(selectedDate);
        }

        private void RefreshNotesList(DateTime date)
        {
            DayNotesList.Children.Clear();
            string key = date.ToString("yyyy-MM-dd");
            if (!AppState.CalendarNotes.ContainsKey(key)) return;

            foreach (var (text, color) in AppState.CalendarNotes[key])
            {
                var item = new Border
                {
                    Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString(color)),
                    CornerRadius = new CornerRadius(10),
                    Padding = new Thickness(10, 8, 10, 8),
                    Margin = new Thickness(0, 0, 0, 6)
                };
                item.Child = new TextBlock
                {
                    Text = text,
                    FontSize = 12,
                    Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#1a0810")),
                    TextWrapping = TextWrapping.Wrap
                };
                DayNotesList.Children.Add(item);
            }
        }

        private void PrevMonth_Click(object sender, RoutedEventArgs e)
        {
            currentMonth = currentMonth.AddMonths(-1);
            BuildCalendar();
        }

        private void NextMonth_Click(object sender, RoutedEventArgs e)
        {
            currentMonth = currentMonth.AddMonths(1);
            BuildCalendar();
        }
    }
}