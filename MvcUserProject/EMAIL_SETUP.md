# Email Setup Instructions

## To Enable Real Email Sending:

### 1. Create Gmail App Password
1. Go to your Gmail account settings
2. Enable 2-Factor Authentication
3. Go to Security → App Passwords
4. Generate new app password for "Mail"
5. Copy the 16-character password

### 2. Update Configuration
In `appsettings.json`, replace:
```json
"SenderEmail": "your-actual-gmail@gmail.com",
"SenderPassword": "your-16-char-app-password"
```

### 3. Alternative Email Providers

**Outlook/Hotmail:**
```json
"SmtpServer": "smtp-mail.outlook.com",
"SmtpPort": 587
```

**Yahoo:**
```json
"SmtpServer": "smtp.mail.yahoo.com", 
"SmtpPort": 587
```

### 4. Test Email
- Use your real email in forgot password
- Check spam folder if not received
- Verify SMTP settings are correct

## Current Status:
- ✅ SMTP configuration ready
- ⚠️ Need to add real Gmail credentials
- ✅ Fallback to show reset link if email fails

## Security Note:
- Never commit real passwords to version control
- Use environment variables in production
- Consider using SendGrid/AWS SES for production