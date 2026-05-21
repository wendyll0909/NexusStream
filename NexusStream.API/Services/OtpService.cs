using System.Collections.Concurrent;

namespace NexusStream.API.Services
{
    public class OtpService
    {
        // Store OTPs in memory with expiration (use Redis in production)
        private static readonly ConcurrentDictionary<string, OtpRecord> _otpStore = new();

        public string GenerateOtp(string userId)
        {
            var otpCode = new Random().Next(100000, 999999).ToString();
            var expiry = DateTime.UtcNow.AddMinutes(5);
            
            _otpStore[userId] = new OtpRecord
            {
                Code = otpCode,
                ExpiresAt = expiry,
                Attempts = 0
            };
            
            // Clean up expired OTPs
            CleanExpiredOtps();
            
            return otpCode;
        }

        public bool ValidateOtp(string userId, string enteredCode)
        {
            if (!_otpStore.TryGetValue(userId, out var record))
                return false;

            if (record.ExpiresAt < DateTime.UtcNow)
            {
                _otpStore.TryRemove(userId, out _);
                return false;
            }

            if (record.Attempts >= 3)
            {
                _otpStore.TryRemove(userId, out _);
                return false;
            }

            if (record.Code != enteredCode)
            {
                record.Attempts++;
                return false;
            }

            // Valid OTP - remove it
            _otpStore.TryRemove(userId, out _);
            return true;
        }

        private void CleanExpiredOtps()
        {
            var expiredKeys = _otpStore.Where(x => x.Value.ExpiresAt < DateTime.UtcNow)
                                       .Select(x => x.Key)
                                       .ToList();
            
            foreach (var key in expiredKeys)
            {
                _otpStore.TryRemove(key, out _);
            }
        }

        private class OtpRecord
        {
            public string Code { get; set; } = string.Empty;
            public DateTime ExpiresAt { get; set; }
            public int Attempts { get; set; }
        }
    }
}