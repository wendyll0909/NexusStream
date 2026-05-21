// config.js - Centralized configuration
const CONFIG = {
    // Use the actual API port (5230 from launchSettings.json)
    API_BASE_URL: 'http://localhost:5230/api',
    
    APP_NAME: 'NexusStream ISCMS',
    VERSION: '1.0.0',
    
    SESSION_TIMEOUT: 120,
    
    VALIDATION: {
        USERNAME_MIN_LENGTH: 3,
        PASSWORD_MIN_LENGTH: 6,
        MAX_SEARCH_RESULTS: 100
    }
};

console.log('Config loaded - API URL:', CONFIG.API_BASE_URL);