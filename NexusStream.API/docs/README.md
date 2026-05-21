# NexusStream ISCMS Documentation

## Security Documents
- [Security Policy](./SECURITY_POLICY.md)
- [Security Audit Report](./SECURITY_AUDIT_REPORT.md)
- [Development Security Guide](./DEVELOPMENT_SECURITY_GUIDE.md)

## API Documentation
- Swagger UI: `http://localhost:5230/swagger`

## Deployment Guide

### Azure Deployment
1. Set environment variables in Azure App Service
2. Configure SSL certificate
3. Enable Application Insights for monitoring
4. Set up backup schedule

### Production Environment Variables
```env
JWT_SECRET= (32+ chars)
ENCRYPTION_KEY= (32+ chars)
DB_SERVER=
DB_NAME=
DB_USER=
DB_PASSWORD=
SMTP_HOST=
SMTP_USER=
SMTP_PASS=