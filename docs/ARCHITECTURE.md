# Architecture and data flow

```text
Android (.NET MAUI)
  explicit consent + location permission
       | HTTPS + X-Device-Key
       v
ASP.NET Core .NET 8 API ---- SignalR LocationHub
       |
       v
EF Core / SQL Server <---- WPF .NET 8 + Prism dashboard
                              X-Admin-Key
```

The API stores only updates received from registered device keys. The mobile number is metadata, not a locator. Desktop access is administrative and should be protected with proper identity and role-based authorization in production.
