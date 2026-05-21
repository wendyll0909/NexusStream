# Development Security Guide - NexusStream ISCMS

## Environment Setup

### Required Environment Variables
```bash
# .env file (never commit to GitHub)
DB_SERVER=localhost\SQLEXPRESS
DB_NAME=NexusStreamDB
DB_TRUSTED_CONNECTION=true
JWT_SECRET=your_32+_char_secret_key
ENCRYPTION_KEY=your_32+_char_encryption_key
SMTP_HOST=smtp.gmail.com
SMTP_USER=your_email@gmail.com
SMTP_PASS=your_app_password