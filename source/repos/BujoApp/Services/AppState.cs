using System.Collections.Generic;

namespace BujoApp.Services
{
    public static class AppState
    {
        // Su
        public static int WaterCount { get; set; } = 0;
        public static int WaterGoal { get; set; } = 8;

        // Mood
        public static string MoodEmoji { get; set; } = "🌸";
        public static string MoodLabel { get; set; } = "henüz seçilmedi";

        // Birikim
        public static decimal SavingsTotal { get; set; } = 0;
        public static decimal SavingsGoal { get; set; } = 3000;

        // Görevler
        public static int TaskDone { get; set; } = 0;
        public static int TaskTotal { get; set; } = 0;
        public static List<TaskItem> Tasks { get; set; } = new List<TaskItem>();

        // Takvim
        public static Dictionary<string, List<(string text, string color)>> CalendarNotes { get; set; } = new Dictionary<string, List<(string text, string color)>>();

        // Streak
        public static int StreakDays { get; set; } = 0;
        public static string LastOpenDate { get; set; } = "";
    }

    public class TaskItem
    {
        public string Name { get; set; } = "";
        public string Category { get; set; } = "";
        public string Priority { get; set; } = "";
        public string DueDate { get; set; } = "";
        public string Month { get; set; } = "";
        public string Repeat { get; set; } = "";
        public bool IsDone { get; set; } = false;
    }
}