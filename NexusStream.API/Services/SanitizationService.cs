using System.Text.RegularExpressions;

namespace NexusStream.API.Services
{
    public class SanitizationService
    {
        // SQL injection patterns
        private static readonly Regex SqlInjectionPatterns = new Regex(
            @"(\b(SELECT|INSERT|UPDATE|DELETE|DROP|UNION|ALTER|CREATE|TRUNCATE|EXEC|EXECUTE|SCRIPT)\b|\-\-|;|\bOR\b.*\b=\b|\bAND\b.*\b=\b)",
            RegexOptions.IgnoreCase | RegexOptions.Compiled
        );

        // XSS patterns
        private static readonly Regex XssPatterns = new Regex(
            @"<script|javascript:|onclick|onload|onerror|onalert|onmouseover|alert\(|document\.|window\.|eval\(|expression\(",
            RegexOptions.IgnoreCase | RegexOptions.Compiled
        );

        // Strip HTML tags
        public string SanitizeInput(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
                return string.Empty;

            // Remove any HTML tags
            var noHtml = Regex.Replace(input, @"<[^>]*>", string.Empty);
            
            // Remove any script-like content
            var noScript = XssPatterns.Replace(noHtml, string.Empty);
            
            // Trim and limit length (prevent DoS)
            var trimmed = noScript.Trim();
            if (trimmed.Length > 500)
                trimmed = trimmed.Substring(0, 500);
            
            return trimmed;
        }

        public bool HasSqlInjectionPatterns(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
                return false;
            
            return SqlInjectionPatterns.IsMatch(input);
        }

        public bool HasXssPatterns(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
                return false;
            
            return XssPatterns.IsMatch(input);
        }

        public string SanitizeForEmail(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
                return string.Empty;
            
            // Allow only alphanumeric, @, ., _, -, + for email
            return Regex.Replace(input, @"[^a-zA-Z0-9@._\-+]", string.Empty);
        }

        public string SanitizeForPhone(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
                return string.Empty;
            
            // Allow only numbers, +, -, (, ), space
            return Regex.Replace(input, @"[^0-9+\-\(\)\s]", string.Empty);
        }
    }
}