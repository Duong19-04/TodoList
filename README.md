Cài package và tạo khóa bí mật
dotnet add TodoList.Infrastructure package Microsoft.Extensions.Configuration.Abstractions --version 10.0.15

dotnet user-secrets init --project TodoList.Web
$bytes = New-Object byte[] 48
[Security.Cryptography.RandomNumberGenerator]::Create().GetBytes($bytes)
dotnet user-secrets set "Jwt:Key" ([Convert]::ToBase64String($bytes)) --project TodoList.Web
