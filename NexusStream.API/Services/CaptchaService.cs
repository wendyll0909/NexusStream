using System.Text.Json;

namespace NexusStream.API.Services
{
    public class CaptchaService
    {
        private readonly HttpClient _httpClient;

        public CaptchaService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<bool> VerifyCaptchaAsync(string captchaToken)
        {
            if (string.IsNullOrEmpty(captchaToken))
                return false;

            var secretKey = Environment.GetEnvironmentVariable("RECAPTCHA_SECRET_KEY") ?? "";
            
            // For development, you can bypass captcha
            if (string.IsNullOrEmpty(secretKey) || secretKey == "6LeIxAcTAAAAAGG-vFI1TnRWxMZNFuojJ4WifJWe")
            {
                Console.WriteLine("Using test captcha key - always passes");
                return true;
            }

            var content = new FormUrlEncodedContent(new[]
            {
                new KeyValuePair<string, string>("secret", secretKey),
                new KeyValuePair<string, string>("response", captchaToken)
            });

            var response = await _httpClient.PostAsync("https://www.google.com/recaptcha/api/siteverify", content);
            var json = await response.Content.ReadAsStringAsync();
            var result = JsonSerializer.Deserialize<CaptchaResponse>(json);

            return result?.Success == true && result.Score >= 0.5;
        }

        private class CaptchaResponse
        {
            public bool Success { get; set; }
            public double Score { get; set; }
            public string? Action { get; set; }
        }
    }
}