# appsettings.json

Nguồn [Server/src/GameProto.Server/appsettings.json](../../../Server/src/GameProto.Server/appsettings.json).

```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    },
    "Console": {
      "FormatterName": "json",
      "FormatterOptions": { "IncludeScopes": true, "TimestampFormat": "yyyy-MM-ddTHH:mm:ss.fffZ", "UseUtcTimestamp": true }
    }
  },
  "AllowedHosts": "*",
  "Game": {
    "AllowedOrigins": [],
    "TrustForwardedHeaders": false,
    "HttpsRedirect": false,
    "Limits": {
      "MaxConnectionsPerIp": 8,
      "MessagesPerSecond": 20,
      "Burst": 60
    }
  }
}
```
