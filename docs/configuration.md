# Configuration

This document details the configuration management, environment variables, secrets handling, and settings for the Security & Visitor Management System.

## Configuration Overview

The VMS uses a layered configuration approach with environment-specific settings, secure secret management, and runtime configuration updates.

```mermaid
graph TB
    subgraph Sources[Configuration Sources]
        ENV[Environment Variables]
        FILES[Config Files]
        SECRETS[Secret Management]
        RUNTIME[Runtime Settings]
    end
    
    subgraph Processing[Configuration Processing]
        BUILDER[Configuration Builder]
        VALIDATION[Validation]
        BINDING[Model Binding]
    end
    
    subgraph Application[Application Layer]
        SERVICES[Service Configuration]
        MIDDLEWARE[Middleware Settings]
        FEATURES[Feature Flags]
    end
    
    ENV --> BUILDER
    FILES --> BUILDER
    SECRETS --> BUILDER
    RUNTIME --> BUILDER
    
    BUILDER --> VALIDATION
    VALIDATION --> BINDING
    BINDING --> SERVICES
    BINDING --> MIDDLEWARE
    BINDING --> FEATURES
```

## Configuration Files

### ASP.NET Core Configuration

#### appsettings.json (Base Configuration)

```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning",
      "Microsoft.EntityFrameworkCore": "Warning"
    }
  },
  "AllowedHosts": "*",
  
  "ConnectionStrings": {
    "DefaultConnection": "",
    "Redis": ""
  },
  
  "Jwt": {
    "Secret": "",
    "Issuer": "VMS",
    "Audience": "VMS-Client",
    "AccessTokenExpiryMinutes": 15,
    "RefreshTokenExpiryDays": 7
  },
  
  "Email": {
    "SmtpHost": "",
    "SmtpPort": 587,
    "SmtpUser": "",
    "SmtpPassword": "",
    "SenderName": "VMS Notifications",
    "SenderEmail": "noreply@vms.local",
    "EnableSsl": true
  },
  
  "FileStorage": {
    "BasePath": "./uploads",
    "MaxFileSize": 5242880,
    "AllowedExtensions": [".jpg", ".jpeg", ".png", ".pdf"],
    "EnableVirusScanning": false
  },
  
  "QrCode": {
    "Secret": "",
    "ExpiryHours": 24,
    "Size": 200,
    "ErrorCorrectionLevel": "M"
  },
  
  "RateLimit": {
    "EnableRateLimiting": true,
    "DefaultRequests": 100,
    "DefaultWindow": "1h",
    "KioskRequests": 1000,
    "KioskWindow": "1h"
  },
  
  "Features": {
    "EnableRegistration": true,
    "EnablePreRegistration": true,
    "EnableWalkInRegistration": true,
    "EnableFacialRecognition": false,
    "EnableSmsNotifications": false,
    "EnableWebhooks": true
  },
  
  "Security": {
    "RequireHttps": true,
    "EnableCors": true,
    "AllowedCorsOrigins": [],
    "PasswordRequirements": {
      "RequireDigit": true,
      "RequiredLength": 8,
      "RequireNonAlphanumeric": true,
      "RequireUppercase": true,
      "RequireLowercase": true
    }
  },
  
  "Hangfire": {
    "DatabaseConnectionString": "",
    "DashboardPath": "/hangfire",
    "EnableDashboard": false,
    "WorkerCount": 5
  },
  
  "Monitoring": {
    "EnableHealthChecks": true,
    "EnableMetrics": true,
    "MetricsPath": "/metrics"
  }
}
```

#### appsettings.Development.json

```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Debug",
      "Microsoft.AspNetCore": "Information",
      "Microsoft.EntityFrameworkCore": "Information"
    }
  },
  
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Port=5432;Database=vms_db;Username=vms_user;Password=vms_password",
    "Redis": "localhost:6379"
  },
  
  "Jwt": {
    "Secret": "development-secret-key-32-chars-minimum-length",
    "AccessTokenExpiryMinutes": 1440
  },
  
  "Email": {
    "SmtpHost": "localhost",
    "SmtpPort": 1025,
    "EnableSsl": false
  },
  
  "FileStorage": {
    "BasePath": "./uploads",
    "EnableVirusScanning": false
  },
  
  "RateLimit": {
    "EnableRateLimiting": false
  },
  
  "Security": {
    "RequireHttps": false,
    "AllowedCorsOrigins": [
      "http://localhost:5173",
      "http://localhost:3000"
    ]
  },
  
  "Hangfire": {
    "DatabaseConnectionString": "Host=localhost;Port=5432;Database=vms_db;Username=vms_user;Password=vms_password",
    "EnableDashboard": true
  }
}
```

#### appsettings.Production.json

```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Warning",
      "VMS": "Information"
    }
  },
  
  "Security": {
    "RequireHttps": true,
    "AllowedCorsOrigins": [
      "https://app.visitormanagement.com",
      "https://admin.visitormanagement.com"
    ]
  },
  
  "RateLimit": {
    "EnableRateLimiting": true,
    "DefaultRequests": 1000,
    "KioskRequests": 5000
  },
  
  "FileStorage": {
    "EnableVirusScanning": true,
    "MaxFileSize": 10485760
  },
  
  "Hangfire": {
    "EnableDashboard": false,
    "WorkerCount": 10
  },
  
  "Monitoring": {
    "EnableHealthChecks": true,
    "EnableMetrics": true
  }
}
```

### Frontend Configuration

#### vite.config.ts

```typescript
import { defineConfig } from 'vite'
import react from '@vitejs/plugin-react'

export default defineConfig({
  plugins: [react()],
  server: {
    port: 5173,
    proxy: {
      '/api': {
        target: 'http://localhost:5000',
        changeOrigin: true
      }
    }
  },
  build: {
    outDir: 'dist',
    sourcemap: false,
    rollupOptions: {
      output: {
        manualChunks: {
          vendor: ['react', 'react-dom'],
          router: ['react-router-dom'],
          ui: ['@mui/material']
        }
      }
    }
  },
  define: {
    __APP_VERSION__: JSON.stringify(process.env.npm_package_version)
  }
})
```

#### .env (Frontend Environment Variables)

```bash
# API Configuration
VITE_API_URL=http://localhost:5000/api
VITE_API_TIMEOUT=30000

# Features
VITE_ENABLE_KIOSK_MODE=true
VITE_ENABLE_OFFLINE_MODE=false
VITE_ENABLE_ANALYTICS=true

# UI Configuration
VITE_DEFAULT_LANGUAGE=en
VITE_DEFAULT_THEME=light
VITE_BRAND_NAME="Visitor Management System"

# Build Configuration
VITE_BUILD_VERSION=$npm_package_version
VITE_BUILD_TIMESTAMP=$(date -u +"%Y-%m-%dT%H:%M:%SZ")
```

---

## Environment Variables

### Core Application Settings

#### Database Configuration

```bash
# PostgreSQL Database
ConnectionStrings__DefaultConnection="Host=db.example.com;Port=5432;Database=vms_prod;Username=vms_app;Password=${DB_PASSWORD};SSL Mode=Require"

# Connection Pool Settings
DB_MAX_POOL_SIZE=50
DB_MIN_POOL_SIZE=5
DB_CONNECTION_TIMEOUT=30
DB_COMMAND_TIMEOUT=60
```

#### Redis Configuration

```bash
# Redis Connection
ConnectionStrings__Redis="redis-cluster.example.com:6379,password=${REDIS_PASSWORD}"

# Redis Settings
REDIS_DATABASE=0
REDIS_KEY_PREFIX="vms:"
REDIS_CONNECTION_TIMEOUT=5000
REDIS_OPERATION_TIMEOUT=3000
```

#### Authentication & Security

```bash
# JWT Configuration
JWT_SECRET="${VAULT_JWT_SECRET}"
JWT_ISSUER="VMS-Production"
JWT_AUDIENCE="VMS-Client"
JWT_ACCESS_TOKEN_EXPIRY_MINUTES=15
JWT_REFRESH_TOKEN_EXPIRY_DAYS=7

# QR Code Security
QR_CODE_SECRET="${VAULT_QR_SECRET}"
QR_CODE_EXPIRY_HOURS=24

# Password Policy
PASSWORD_MIN_LENGTH=8
PASSWORD_REQUIRE_DIGITS=true
PASSWORD_REQUIRE_UPPERCASE=true
PASSWORD_REQUIRE_LOWERCASE=true
PASSWORD_REQUIRE_SPECIAL_CHARS=true
```

### Email & Communication

```bash
# SMTP Configuration
EMAIL_SMTP_HOST="smtp.sendgrid.net"
EMAIL_SMTP_PORT=587
EMAIL_SMTP_USER="${SENDGRID_USERNAME}"
EMAIL_SMTP_PASSWORD="${SENDGRID_API_KEY}"
EMAIL_SENDER_NAME="VMS Notifications"
EMAIL_SENDER_EMAIL="noreply@visitormanagement.com"
EMAIL_ENABLE_SSL=true

# SMS Configuration (optional)
SMS_PROVIDER="twilio"
SMS_ACCOUNT_SID="${TWILIO_ACCOUNT_SID}"
SMS_AUTH_TOKEN="${TWILIO_AUTH_TOKEN}"
SMS_FROM_NUMBER="${TWILIO_PHONE_NUMBER}"
```

### File Storage & Media

```bash
# File Storage Configuration
FILE_STORAGE_TYPE="s3"  # local, s3, azure, gcp
FILE_STORAGE_BASE_PATH="https://vms-uploads.s3.amazonaws.com"
FILE_MAX_SIZE_MB=10
FILE_ALLOWED_EXTENSIONS=".jpg,.jpeg,.png,.pdf"
FILE_ENABLE_VIRUS_SCAN=true

# AWS S3 Configuration (if using S3)
AWS_ACCESS_KEY_ID="${AWS_ACCESS_KEY}"
AWS_SECRET_ACCESS_KEY="${AWS_SECRET_KEY}"
AWS_REGION="us-east-1"
AWS_S3_BUCKET="vms-uploads-prod"

# Image Processing
IMAGE_MAX_WIDTH=1920
IMAGE_MAX_HEIGHT=1080
IMAGE_QUALITY=85
IMAGE_ENABLE_THUMBNAILS=true
```

### Performance & Monitoring

```bash
# Performance Settings
ENABLE_RESPONSE_CACHING=true
CACHE_DEFAULT_EXPIRY_MINUTES=60
ENABLE_COMPRESSION=true

# Rate Limiting
RATE_LIMIT_ENABLE=true
RATE_LIMIT_REQUESTS_PER_MINUTE=100
RATE_LIMIT_KIOSK_REQUESTS_PER_MINUTE=1000

# Monitoring & Logging
LOG_LEVEL="Information"
ENABLE_STRUCTURED_LOGGING=true
ENABLE_REQUEST_LOGGING=true
ENABLE_PERFORMANCE_COUNTERS=true

# Application Insights (if using Azure)
APPLICATIONINSIGHTS_CONNECTION_STRING="${APPINSIGHTS_CONNECTION_STRING}"

# Sentry (for error tracking)
SENTRY_DSN="${SENTRY_DSN}"
SENTRY_ENVIRONMENT="production"
```

---

## Secrets Management

### Azure Key Vault Integration

#### Configuration Setup

```csharp
public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);
        
        // Add Azure Key Vault if in production
        if (builder.Environment.IsProduction())
        {
            var keyVaultUrl = builder.Configuration["KeyVault:Url"];
            if (!string.IsNullOrEmpty(keyVaultUrl))
            {
                builder.Configuration.AddAzureKeyVault(
                    new Uri(keyVaultUrl),
                    new DefaultAzureCredential());
            }
        }
        
        // Add configuration validation
        builder.Services.Configure<JwtSettings>(
            builder.Configuration.GetSection("Jwt"));
        builder.Services.Configure<EmailSettings>(
            builder.Configuration.GetSection("Email"));
            
        var app = builder.Build();
        app.Run();
    }
}
```

#### Key Vault Secrets Naming Convention

```bash
# Naming Convention: {Environment}-{Component}-{Setting}
prod-vms-jwt-secret
prod-vms-db-password  
prod-vms-redis-password
prod-vms-sendgrid-api-key
prod-vms-s3-access-key
prod-vms-s3-secret-key

# Development secrets (for reference only)
dev-vms-jwt-secret
dev-vms-db-password
```

### HashiCorp Vault Integration

#### Vault Agent Configuration

```hcl
# vault-agent.hcl
vault {
  address = "https://vault.company.com"
}

auto_auth {
  method "kubernetes" {
    mount_path = "auth/kubernetes"
    config = {
      role = "vms-api"
    }
  }
  
  sink "file" {
    config = {
      path = "/vault/secrets/token"
    }
  }
}

template {
  source      = "/vault/templates/config.json.tpl"
  destination = "/vault/secrets/config.json"
}
```

#### Configuration Template

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "{{ with secret "database/vms/prod" }}{{ .Data.connection_string }}{{ end }}",
    "Redis": "{{ with secret "cache/redis/prod" }}{{ .Data.connection_string }}{{ end }}"
  },
  "Jwt": {
    "Secret": "{{ with secret "auth/jwt/prod" }}{{ .Data.secret }}{{ end }}"
  },
  "Email": {
    "SmtpPassword": "{{ with secret "email/sendgrid/prod" }}{{ .Data.api_key }}{{ end }}"
  }
}
```

### Kubernetes Secrets

#### Secret Manifest

```yaml
apiVersion: v1
kind: Secret
metadata:
  name: vms-db-secret
  namespace: vms-production
type: Opaque
data:
  connection-string: <base64-encoded-connection-string>
  
---
apiVersion: v1
kind: Secret
metadata:
  name: vms-jwt-secret
  namespace: vms-production
type: Opaque
data:
  secret: <base64-encoded-jwt-secret>
  
---
apiVersion: v1
kind: Secret
metadata:
  name: vms-email-secret
  namespace: vms-production
type: Opaque
data:
  smtp-password: <base64-encoded-smtp-password>
```

#### Using Secrets in Deployment

```yaml
apiVersion: apps/v1
kind: Deployment
metadata:
  name: vms-api
spec:
  template:
    spec:
      containers:
      - name: vms-api
        image: vms-api:latest
        env:
        - name: ConnectionStrings__DefaultConnection
          valueFrom:
            secretKeyRef:
              name: vms-db-secret
              key: connection-string
        - name: JWT_SECRET
          valueFrom:
            secretKeyRef:
              name: vms-jwt-secret
              key: secret
        - name: EMAIL_SMTP_PASSWORD
          valueFrom:
            secretKeyRef:
              name: vms-email-secret
              key: smtp-password
```

---

## Configuration Models

### Strongly-Typed Configuration

#### Configuration Classes

```csharp
// JWT Configuration
public class JwtSettings
{
    public const string SectionName = "Jwt";
    
    public string Secret { get; set; } = string.Empty;
    public string Issuer { get; set; } = string.Empty;
    public string Audience { get; set; } = string.Empty;
    public int AccessTokenExpiryMinutes { get; set; } = 15;
    public int RefreshTokenExpiryDays { get; set; } = 7;
}

// Email Configuration
public class EmailSettings
{
    public const string SectionName = "Email";
    
    public string SmtpHost { get; set; } = string.Empty;
    public int SmtpPort { get; set; } = 587;
    public string SmtpUser { get; set; } = string.Empty;
    public string SmtpPassword { get; set; } = string.Empty;
    public string SenderName { get; set; } = string.Empty;
    public string SenderEmail { get; set; } = string.Empty;
    public bool EnableSsl { get; set; } = true;
}

// File Storage Configuration
public class FileStorageSettings
{
    public const string SectionName = "FileStorage";
    
    public string BasePath { get; set; } = "./uploads";
    public int MaxFileSize { get; set; } = 5242880; // 5MB
    public string[] AllowedExtensions { get; set; } = Array.Empty<string>();
    public bool EnableVirusScanning { get; set; } = false;
}

// Feature Flags
public class FeatureFlags
{
    public const string SectionName = "Features";
    
    public bool EnableRegistration { get; set; } = true;
    public bool EnablePreRegistration { get; set; } = true;
    public bool EnableWalkInRegistration { get; set; } = true;
    public bool EnableFacialRecognition { get; set; } = false;
    public bool EnableSmsNotifications { get; set; } = false;
    public bool EnableWebhooks { get; set; } = true;
}
```

#### Configuration Validation

```csharp
public class JwtSettingsValidator : IValidateOptions<JwtSettings>
{
    public ValidateOptionsResult Validate(string name, JwtSettings options)
    {
        var errors = new List<string>();
        
        if (string.IsNullOrEmpty(options.Secret))
            errors.Add("JWT Secret is required");
        else if (options.Secret.Length < 32)
            errors.Add("JWT Secret must be at least 32 characters");
            
        if (string.IsNullOrEmpty(options.Issuer))
            errors.Add("JWT Issuer is required");
            
        if (options.AccessTokenExpiryMinutes <= 0)
            errors.Add("Access token expiry must be positive");
            
        if (options.RefreshTokenExpiryDays <= 0)
            errors.Add("Refresh token expiry must be positive");
            
        return errors.Count == 0 
            ? ValidateOptionsResult.Success 
            : ValidateOptionsResult.Fail(errors);
    }
}
```

#### Registration in DI Container

```csharp
public static class ConfigurationExtensions
{
    public static IServiceCollection AddConfigurationOptions(
        this IServiceCollection services, 
        IConfiguration configuration)
    {
        // Register configuration sections
        services.Configure<JwtSettings>(
            configuration.GetSection(JwtSettings.SectionName));
        services.Configure<EmailSettings>(
            configuration.GetSection(EmailSettings.SectionName));
        services.Configure<FileStorageSettings>(
            configuration.GetSection(FileStorageSettings.SectionName));
        services.Configure<FeatureFlags>(
            configuration.GetSection(FeatureFlags.SectionName));
            
        // Register validators
        services.AddSingleton<IValidateOptions<JwtSettings>, JwtSettingsValidator>();
        services.AddSingleton<IValidateOptions<EmailSettings>, EmailSettingsValidator>();
        
        // Validate configuration on startup
        services.AddOptions<JwtSettings>()
            .ValidateOnStart();
        services.AddOptions<EmailSettings>()
            .ValidateOnStart();
            
        return services;
    }
}
```

---

## Runtime Configuration

### Database-Stored Configuration

#### Tenant-Specific Settings

```csharp
public class TenantConfiguration : TenantEntity
{
    public string Key { get; set; } = string.Empty;
    public string Value { get; set; } = string.Empty;
    public string DataType { get; set; } = "string";
    public bool IsEncrypted { get; set; } = false;
    public string? Description { get; set; }
    public DateTime? ExpiresAt { get; set; }
}

public class TenantConfigurationService
{
    private readonly VmsDbContext _context;
    private readonly IMemoryCache _cache;
    private readonly ICurrentUserService _currentUser;
    
    public async Task<T?> GetAsync<T>(string key, T? defaultValue = default)
    {
        var tenantId = _currentUser.TenantId;
        if (!tenantId.HasValue) return defaultValue;
        
        var cacheKey = $"tenant_config:{tenantId}:{key}";
        
        if (_cache.TryGetValue(cacheKey, out var cachedValue))
            return (T)cachedValue;
            
        var config = await _context.TenantConfigurations
            .Where(c => c.TenantId == tenantId && c.Key == key)
            .FirstOrDefaultAsync();
            
        if (config == null) return defaultValue;
        
        var value = ConvertValue<T>(config.Value, config.DataType);
        _cache.Set(cacheKey, value, TimeSpan.FromMinutes(15));
        
        return value;
    }
    
    public async Task SetAsync<T>(string key, T value, bool encrypt = false)
    {
        var tenantId = _currentUser.TenantId!.Value;
        
        var config = await _context.TenantConfigurations
            .Where(c => c.TenantId == tenantId && c.Key == key)
            .FirstOrDefaultAsync();
            
        var valueString = SerializeValue(value);
        
        if (config == null)
        {
            config = new TenantConfiguration
            {
                TenantId = tenantId,
                Key = key,
                Value = encrypt ? await EncryptAsync(valueString) : valueString,
                DataType = typeof(T).Name.ToLower(),
                IsEncrypted = encrypt
            };
            _context.TenantConfigurations.Add(config);
        }
        else
        {
            config.Value = encrypt ? await EncryptAsync(valueString) : valueString;
            config.IsEncrypted = encrypt;
        }
        
        await _context.SaveChangesAsync();
        
        // Invalidate cache
        var cacheKey = $"tenant_config:{tenantId}:{key}";
        _cache.Remove(cacheKey);
    }
}
```

### Feature Flags Service

```csharp
public interface IFeatureFlagService
{
    Task<bool> IsEnabledAsync(string featureName);
    Task<bool> IsEnabledForTenantAsync(string featureName, Guid tenantId);
    Task<T> GetFeatureValueAsync<T>(string featureName, T defaultValue = default);
}

public class FeatureFlagService : IFeatureFlagService
{
    private readonly TenantConfigurationService _tenantConfig;
    private readonly IConfiguration _configuration;
    
    public async Task<bool> IsEnabledAsync(string featureName)
    {
        // Check tenant-specific override first
        var tenantOverride = await _tenantConfig.GetAsync<bool?>($"features:{featureName}");
        if (tenantOverride.HasValue)
            return tenantOverride.Value;
            
        // Fall back to global configuration
        return _configuration.GetValue<bool>($"Features:{featureName}", false);
    }
    
    public async Task<T> GetFeatureValueAsync<T>(string featureName, T defaultValue = default)
    {
        var tenantValue = await _tenantConfig.GetAsync<T>($"features:{featureName}");
        if (tenantValue != null)
            return tenantValue;
            
        return _configuration.GetValue<T>($"Features:{featureName}", defaultValue);
    }
}
```

---

## Configuration Templates

### Docker Environment File Template

```bash
# .env.template
# Copy to .env and fill in the values

# ======================
# CORE SETTINGS
# ======================
ASPNETCORE_ENVIRONMENT=Production
ASPNETCORE_URLS=http://+:8080

# ======================
# DATABASE
# ======================
ConnectionStrings__DefaultConnection=Host=<DB_HOST>;Port=5432;Database=<DB_NAME>;Username=<DB_USER>;Password=<DB_PASSWORD>
DB_MAX_POOL_SIZE=50
DB_CONNECTION_TIMEOUT=30

# ======================
# REDIS CACHE
# ======================
ConnectionStrings__Redis=<REDIS_HOST>:6379,password=<REDIS_PASSWORD>
REDIS_DATABASE=0

# ======================
# AUTHENTICATION
# ======================
JWT_SECRET=<GENERATE_32_CHAR_SECRET>
JWT_ISSUER=VMS-Production
JWT_AUDIENCE=VMS-Client

# ======================
# EMAIL SETTINGS
# ======================
EMAIL_SMTP_HOST=<SMTP_HOST>
EMAIL_SMTP_PORT=587
EMAIL_SMTP_USER=<SMTP_USERNAME>
EMAIL_SMTP_PASSWORD=<SMTP_PASSWORD>
EMAIL_SENDER_EMAIL=<FROM_EMAIL>

# ======================
# FILE STORAGE
# ======================
FILE_STORAGE_BASE_PATH=<STORAGE_PATH_OR_URL>
AWS_ACCESS_KEY_ID=<AWS_KEY>      # If using S3
AWS_SECRET_ACCESS_KEY=<AWS_SECRET>
AWS_S3_BUCKET=<BUCKET_NAME>

# ======================
# SECURITY
# ======================
CORS_ORIGINS=https://app.example.com,https://admin.example.com
QR_CODE_SECRET=<GENERATE_SECRET>

# ======================
# MONITORING
# ======================
SENTRY_DSN=<SENTRY_DSN>          # Optional
APPLICATIONINSIGHTS_CONNECTION_STRING=<CONNECTION_STRING>  # Optional
```

### Kubernetes ConfigMap Template

```yaml
apiVersion: v1
kind: ConfigMap
metadata:
  name: vms-config
  namespace: vms-production
data:
  appsettings.json: |
    {
      "Logging": {
        "LogLevel": {
          "Default": "Information"
        }
      },
      "Security": {
        "RequireHttps": true,
        "AllowedCorsOrigins": [
          "https://app.visitormanagement.com"
        ]
      },
      "Features": {
        "EnableRegistration": true,
        "EnableWebhooks": true
      },
      "RateLimit": {
        "EnableRateLimiting": true,
        "DefaultRequests": 1000
      }
    }
  
  file-storage.json: |
    {
      "FileStorage": {
        "BasePath": "https://vms-uploads.s3.amazonaws.com",
        "MaxFileSize": 10485760,
        "AllowedExtensions": [".jpg", ".jpeg", ".png", ".pdf"]
      }
    }
```

---

## Configuration Best Practices

### Security Guidelines

1. **Never Store Secrets in Configuration Files**
   - Use environment variables or secret management systems
   - Rotate secrets regularly (every 90 days)
   - Use different secrets per environment

2. **Environment Separation**
   - Separate configuration per environment
   - Use infrastructure-as-code for consistency
   - Validate configuration in CI/CD pipeline

3. **Access Control**
   - Restrict configuration access to authorized personnel
   - Audit configuration changes
   - Use least-privilege principle

### Performance Optimization

1. **Configuration Caching**
   ```csharp
   services.AddMemoryCache();
   services.Configure<MySettings>(options => 
   {
       // Cache settings for 5 minutes
       options.CacheTimeout = TimeSpan.FromMinutes(5);
   });
   ```

2. **Lazy Loading**
   ```csharp
   services.AddSingleton<Lazy<IOptions<MySettings>>>();
   ```

3. **Configuration Validation**
   ```csharp
   services.PostConfigure<MySettings>(settings =>
   {
       if (string.IsNullOrEmpty(settings.RequiredValue))
           throw new InvalidOperationException("RequiredValue must be configured");
   });
   ```

### Monitoring and Alerting

1. **Configuration Drift Detection**
   - Monitor for unauthorized configuration changes
   - Alert on security-sensitive setting modifications
   - Log all configuration access and updates

2. **Health Checks**
   ```csharp
   services.AddHealthChecks()
       .AddCheck<ConfigurationHealthCheck>("configuration")
       .AddCheck<DatabaseHealthCheck>("database")
       .AddCheck<RedisHealthCheck>("redis");
   ```

---

**Next**: [Testing Strategy](testing-strategy.md) | **Previous**: [Deployment](deployment.md)