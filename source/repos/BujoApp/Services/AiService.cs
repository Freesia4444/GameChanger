using System;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.IO;

namespace BujoApp.Services
{
    public class AiService
    {
        private static readonly HttpClient _client = new HttpClient();
        private readonly string _apiKey;

        public AiService()
        {
            var json = File.ReadAllText("appsettings.json");
            var doc = JsonDocument.Parse(json);
            _apiKey = doc.RootElement.GetProperty("OpenRouterApiKey").GetString() ?? "";

            _client.DefaultRequestHeaders.Clear();
            _client.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", _apiKey);
            _client.DefaultRequestHeaders.Add("HTTP-Referer", "https://gamechanger.app");
            _client.DefaultRequestHeaders.Add("X-Title", "GameChanger");
        }

        public async Task<string> GetSuggestionAsync(
    int waterCount, int waterGoal,
    decimal savings, decimal savingsGoal,
    int tasksDone, int tasksTotal,
    string todayMood)
        {
            int hour = DateTime.Now.Hour;
            string timeOfDay = hour < 12 ? "sabah" : hour < 18 ? "öğleden sonra" : "akşam";
            bool isFirstOfMonth = DateTime.Now.Day == 1;
            bool isEvening = hour >= 20;
            bool lowWater = waterCount < waterGoal / 2 && hour >= 14;
            bool lowSavings = savingsGoal > 0 && savings < savingsGoal * 0.1m;

            string prompt;

            if (isFirstOfMonth)
            {
                prompt = $"GameChanger adlı bullet journal uygulamasısın. Bugün ayın 1'i! Kullanıcının geçen ay verileri: su hedefi %{(waterGoal > 0 ? waterCount * 100 / waterGoal : 0)} tamamlandı, birikim ₺{savings}/₺{savingsGoal}, görevler {tasksDone}/{tasksTotal} tamamlandı. Geçen ayı tatlı bir dille özetle ve yeni ay için motive edici 2-3 cümle yaz. Emoji kullan.";
            }
            else if (isEvening)
            {
                prompt = $"GameChanger adlı bullet journal uygulamasısın. Akşam oldu! Kullanıcı bugün {tasksDone}/{tasksTotal} görev tamamladı, {waterCount}/{waterGoal} bardak su içti, mood: {todayMood}. Günü değerlendiren, 'elinden geleni yaptın' temalı tatlı ve kısa (1-2 cümle) Türkçe bir mesaj yaz. Emoji kullan.";
            }
            else if (lowWater)
            {
                prompt = $"GameChanger adlı bullet journal uygulamasısın. Kullanıcı bugün sadece {waterCount}/{waterGoal} bardak su içti ve öğleden sonra oldu. Su içmesini hatırlatan, sevecen ve eğlenceli kısa (1 cümle) Türkçe bir uyarı yaz. Emoji kullan.";
            }
            else if (lowSavings)
            {
                prompt = $"GameChanger adlı bullet journal uygulamasısın. Kullanıcının birikimi ₺{savings}, hedefi ₺{savingsGoal}. Tutumlu olmayı hatırlatan, yargılamayan, motive edici kısa (1-2 cümle) Türkçe bir mesaj yaz. Emoji kullan.";
            }
            else
            {
                prompt = $"GameChanger adlı bullet journal uygulamasısın. Kullanıcı verileri: su {waterCount}/{waterGoal} bardak, birikim ₺{savings}/₺{savingsGoal}, görevler {tasksDone}/{tasksTotal} tamamlandı, mood: {todayMood}, şu an {timeOfDay}. Duruma göre kişisel, tatlı, motive edici kısa (1-2 cümle) Türkçe bir öneri yaz. Emoji kullan.";
            }

            var requestBody = new
            {
                model = "google/gemma-3-4b-it:free",
                messages = new[]
                {
            new { role = "user", content = prompt }
        },
                max_tokens = 150
            };

            var content = new StringContent(
                JsonSerializer.Serialize(requestBody),
                Encoding.UTF8,
                "application/json");

            var response = await _client.PostAsync(
                "https://openrouter.ai/api/v1/chat/completions", content);

            var responseString = await response.Content.ReadAsStringAsync();
            var doc = JsonDocument.Parse(responseString);

            return doc.RootElement
                .GetProperty("choices")[0]
                .GetProperty("message")
                .GetProperty("content")
                .GetString() ?? "Bugün de harika bir gün! 🌸";
        }
    }
}