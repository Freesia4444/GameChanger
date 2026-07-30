using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace BujoApp.Services
{
    public static class DataService
    {
        private static string SavePath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "GameChanger", "data.json");

        public static void Save()
        {
            try
            {
                var data = new SaveData
                {
                    WaterCount = AppState.WaterCount,
                    WaterGoal = AppState.WaterGoal,
                    MoodEmoji = AppState.MoodEmoji,
                    MoodLabel = AppState.MoodLabel,
                    SavingsTotal = AppState.SavingsTotal,
                    SavingsGoal = AppState.SavingsGoal,
                    TaskDone = AppState.TaskDone,
                    TaskTotal = AppState.TaskTotal,
                    Tasks = AppState.Tasks,
                    StreakDays = AppState.StreakDays,
                    LastOpenDate = DateTime.Now.ToString("yyyy-MM-dd")
                };

                Directory.CreateDirectory(Path.GetDirectoryName(SavePath)!);
                File.WriteAllText(SavePath, JsonSerializer.Serialize(data));
            }
            catch { }
        }

        public static void Load()
        {
            if (!File.Exists(SavePath)) return;
            try
            {
                var json = File.ReadAllText(SavePath);
                var data = JsonSerializer.Deserialize<SaveData>(json);
                if (data == null) return;
                // Streak hesapla
                string today = DateTime.Now.ToString("yyyy-MM-dd");
                string yesterday = DateTime.Now.AddDays(-1).ToString("yyyy-MM-dd");

                if (data.LastOpenDate == today)
                {
                    // Aynı gün — streak değişmez
                    AppState.StreakDays = data.StreakDays;
                }
                else if (data.LastOpenDate == yesterday)
                {
                    // Dün açmış — streak +1
                    AppState.StreakDays = data.StreakDays + 1;
                }
                else
                {
                    // 2+ gün açmamış — streak sıfırla
                    AppState.StreakDays = 1;
                }
                // Kalıcı veriler her zaman yükle
                AppState.SavingsTotal = data.SavingsTotal;
                AppState.SavingsGoal = data.SavingsGoal;
                AppState.StreakDays = data.StreakDays;
                AppState.LastOpenDate = data.LastOpenDate;

                // Günlük veriler — bugün mü yoksa yeni gün mü?
                
                if (data.LastOpenDate == today)
                {
                    // Aynı gün — verileri yükle
                    AppState.WaterCount = data.WaterCount;
                    AppState.WaterGoal = data.WaterGoal;
                    AppState.MoodEmoji = data.MoodEmoji;
                    AppState.MoodLabel = data.MoodLabel;
                    AppState.TaskDone = data.TaskDone;
                    AppState.TaskTotal = data.TaskTotal;
                    AppState.Tasks = data.Tasks ?? new List<TaskItem>();
                }
                else
                {
                    // Yeni gün — günlük verileri sıfırla
                    AppState.WaterCount = 0;
                    AppState.WaterGoal = data.WaterGoal;
                    AppState.MoodEmoji = "🌸";
                    AppState.MoodLabel = "henüz seçilmedi";
                    AppState.TaskDone = 0;
                    AppState.TaskTotal = 0;
                    AppState.Tasks = new List<TaskItem>();
                }
            }
            catch { }
        }
    }

    public class SaveData
    {
        public int WaterCount { get; set; }
        public int WaterGoal { get; set; }
        public string MoodEmoji { get; set; } = "";
        public string MoodLabel { get; set; } = "";
        public decimal SavingsTotal { get; set; }
        public decimal SavingsGoal { get; set; }
        public int TaskDone { get; set; }
        public int TaskTotal { get; set; }
        public List<TaskItem> Tasks { get; set; } = new();
        public int StreakDays { get; set; }
        public string LastOpenDate { get; set; } = "";
    }
}