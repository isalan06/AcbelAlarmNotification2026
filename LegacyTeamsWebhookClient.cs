using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using System.Net.Http;
using System.Security.Cryptography.Pkcs;
using System.Configuration;

namespace AcbelAlarmNotification2026
{
    public class LegacyTeamsWebhookClient
    {
        private static readonly HttpClient _httpClient = new HttpClient();
        private readonly string _webhookUrl;

        public LegacyTeamsWebhookClient(string webhookUrl)
        {
            _webhookUrl = webhookUrl;
        }

        public async Task SendPlainMessageAsync(string title, string text, string themeColor = "0076D7")
        {
            var messageCard = new
            {
                @type = "MessageCard",
                @context = "http://schema.org/extensions",
                themeColor = themeColor,
                summary = title,
                title = title,
                text = text
            };

            var jsonPayload = JsonConvert.SerializeObject(messageCard);
            var content = new StringContent(jsonPayload, Encoding.UTF8, "application/json");
            try
            {
                var response = await _httpClient.PostAsync(_webhookUrl, content);
                response.EnsureSuccessStatusCode();
            }
            catch (Exception ex)
            {
                // Log or handle the exception as needed
                Console.WriteLine($"Error sending message to Teams: {ex.Message}");
            }
        }
    }
}
