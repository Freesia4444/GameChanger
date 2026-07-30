using BujoApp.Services;
using BujoApp.Views;
using System.Windows;
using System.Windows.Controls;

namespace BujoApp
{
    public partial class MainWindow : Window
    {
        private Button? _activeBtn;

        public MainWindow()
        {
            InitializeComponent();
            UpdateStreak();
            _activeBtn = BtnDashboard;
            MainFrame.Navigate(new DashboardView());
        }
        private void UpdateStreak()
        {
            // MainWindow'daki streak TextBlock'u güncelle
            StreakText.Text = $"🔥 {AppState.StreakDays}";
        }
        private void NavButton_Click(object sender, RoutedEventArgs e)
        {
            var btn = sender as Button;
            if (btn == null) return;

            // Aktif butonu sıfırla
            if (_activeBtn != null)
                _activeBtn.Style = (Style)Resources["NavButton"];

            // Yeni aktif buton
            btn.Style = (Style)Resources["NavButtonActive"];
            _activeBtn = btn;

            switch (btn.Tag?.ToString())
            {
                case "Dashboard": MainFrame.Navigate(new DashboardView()); break;
                case "Calendar": MainFrame.Navigate(new CalendarView()); break;
                case "Tasks": MainFrame.Navigate(new TasksView()); break;
                case "Mood": MainFrame.Navigate(new MoodView()); break;
                case "Water": MainFrame.Navigate(new WaterView()); break;
                case "Savings": MainFrame.Navigate(new SavingsView()); break;
            }
        }
    }
}