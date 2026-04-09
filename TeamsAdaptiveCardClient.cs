using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using AdaptiveCards;

namespace AcbelAlarmNotification2026
{
    public class TeamsAdaptiveCardClient
    {
        private readonly HttpClient _httpClient = new HttpClient();
        private readonly string _webhookUrl;

        public TeamsAdaptiveCardClient(string webhookUrl)
        {
            _webhookUrl = webhookUrl;
        }

        public async Task SendAdaptiveCardAsync(string title, string message)
        {
            try
            {
                var card = new AdaptiveCard(new AdaptiveSchemaVersion(1, 4))
                {
                    Body = new List<AdaptiveElement>
                    {
                        new AdaptiveTextBlock
                        {
                            Text = title,
                            Size = AdaptiveTextSize.Large,
                            Weight = AdaptiveTextWeight.Bolder
                        },
                        new AdaptiveTextBlock
                        {
                            Text = message,
                            Wrap = true
                        }
                    }
                };

                var teamsPayload = new
                {
                    type = "message",
                    attachments = new[]
                    {
                        new
                        {
                            contentType = "application/vnd.microsoft.card.adaptive",
                            content = card
                        }
                    }
                };

                var jsonPayload = System.Text.Json.JsonSerializer.Serialize(teamsPayload);
                var content = new StringContent(jsonPayload, Encoding.UTF8, "application/json");

                var response = await _httpClient.PostAsync(_webhookUrl, content);
                response.EnsureSuccessStatusCode();
            }
            catch (Exception ex)
            {
                // Log or handle the exception as needed
                Console.WriteLine($"Error sending adaptive card to Teams: {ex.Message}");
            }
        }
    }
}
