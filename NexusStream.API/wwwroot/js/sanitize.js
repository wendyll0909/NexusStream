// sanitize.js - Frontend input sanitization

const SANITIZER = {
    // Escape HTML to prevent XSS
    escapeHtml(text) {
        if (!text) return '';
        const div = document.createElement('div');
        div.textContent = text;
        return div.innerHTML;
    },

    // Strip HTML tags completely
    stripHtml(text) {
        if (!text) return '';
        return text.replace(/<[^>]*>/g, '');
    },

    // Validate username format
    isValidUsername(username) {
        return /^[a-zA-Z0-9_.-]{3,25}$/.test(username);
    },

    // Validate email format
    isValidEmail(email) {
        return /^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(email);
    },

    // Sanitize form input before sending to API
    sanitizeFormData(data) {
        const sanitized = {};
        for (const [key, value] of Object.entries(data)) {
            if (typeof value === 'string') {
                sanitized[key] = this.escapeHtml(value.trim());
            } else {
                sanitized[key] = value;
            }
        }
        return sanitized;
    },

    // Prevent SQL-like patterns in search inputs
    isSafeSearchInput(input) {
        const dangerous = /(\b(SELECT|INSERT|UPDATE|DELETE|DROP|UNION|ALTER|CREATE|TRUNCATE|EXEC|EXECUTE)\b)|(--|;|'|\|)/i;
        return !dangerous.test(input);
    }
};

// Export for use in other scripts
if (typeof module !== 'undefined' && module.exports) {
    module.exports = SANITIZER;
}