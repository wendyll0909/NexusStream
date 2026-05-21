# NexusStream ISCMS - Security Policy Documentation

## 1. Password Policy

| Requirement | Value |
|-------------|-------|
| Minimum Length | 8 characters |
| Complexity | At least 1 uppercase, 1 lowercase, 1 number |
| Hash Algorithm | BCrypt (work factor: 11) |
| Maximum Age | 90 days |
| Prevent Reuse | Last 5 passwords |
| Lockout After | 5 failed attempts (15 minutes) |

## 2. Access Control Policy (RBAC)

| Role | Permissions |
|------|-------------|
| **Admin** | Full system access, user management, audit logs |
| **ProcurementOfficer** | Supplier management, bid creation/approval |
| **InventoryManager** | Stock management, inventory adjustments |
| **LogisticsCoordinator** | Shipment tracking, delivery updates |

## 3. Data Encryption Standards

| Data Type | Encryption Method | Key Length |
|-----------|------------------|------------|
| Passwords | BCrypt | N/A (salt + hash) |
| PII (SSN, Credit Cards) | AES-256-CBC | 256 bits |
| Session Tokens | JWT with HS256 | 256 bits |
| Data in Transit | TLS 1.2+ | 2048 bits |

## 4. Logging & Audit Policy

| Event Type | Logged Data | Retention |
|------------|-------------|-----------|
| Login Attempts | Username, IP, timestamp, success/fail | 1 year |
| Data Modifications | User ID, action, entity, old/new values | 1 year |
| Admin Actions | Full details with IP address | 2 years |
| System Errors | Stack trace (internal only) | 90 days |

## 5. Backup Strategy

| Backup Type | Frequency | Retention | Location |
|-------------|-----------|-----------|----------|
| Full Database | Daily | 30 days | Encrypted Azure Storage |
| Transaction Logs | Every 15 min | 7 days | Separate container |
| Application Code | Per commit | Forever | GitHub (private) |

## 6. Incident Response Plan

### Detection
- Real-time monitoring via audit logs
- Failed login attempt alerts after 5 attempts
- Suspicious IP blocking

### Containment
- Automatic account lockout after 5 failures
- Manual admin override available
- IP blacklisting capability

### Eradication
- Password reset for compromised accounts
- Session token invalidation
- Security patch deployment within 24 hours

### Recovery
- Restore from encrypted backups
- Verify data integrity
- Re-enable locked accounts after verification

### Notification
- Admin email alerts for security events
- User notification for password changes
- Breach notification within 72 hours (legal requirement)

## 7. API Security

| Protection | Implementation |
|------------|----------------|
| Rate Limiting | 100 requests/minute per IP |
| CORS | Restricted to allowed origins |
| JWT Expiry | 2 hours (extendable with refresh token) |
| Input Validation | All endpoints validated |
| SQL Injection | Parameterized queries (EF Core) |
| XSS Protection | HTML encoding, CSP headers |

## 8. Compliance

- GDPR compliant for EU users
- Data Processing Agreement available
- Right to be forgotten (account deletion within 30 days)

---

**Document Version:** 1.0  
**Last Updated:** March 2026  
**Security Contact:** security@nexusstream.com