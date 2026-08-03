# Туториал: перенос проекта на .NET 6 и C# 10

Данный туториал описывает, как перенести проект `MaximInternship_Csharp` с **.NET 10 / C# 13** на **.NET 6 / C# 10**.

---

## 1. Почему проект не работает на .NET 6 из коробки

Проект изначально настроен на .NET 10:

- `TargetFramework` = `net10.0` в обоих `.csproj` файлах.
- Используются пакеты, требующие более новую платформу:
  - `Microsoft.AspNetCore.OpenApi` **10.0.6** — только для .NET 10.
  - `BenchmarkDotNet` **0.15.8** — требует .NET 8+.
  - `Microsoft.NET.Test.Sdk` **17.14.0** — может требовать .NET 8+.
  - `coverlet.collector` **6.0.4** — может требовать .NET 8+.

Сам **код** (язык C#) в основном совместим с C# 10:
- `PriorityQueue<TElement, TPriority>` — доступен в .NET 6.
- Top-level statements — C# 9+.
- `WebApplication.CreateBuilder` (минимальный API) — .NET 6+.
- `HashCode.Combine`, кортежи, LINQ — совместимы.

---

## 2. Установка .NET 6 SDK

Для сборки под `net6.0` нужен .NET 6 SDK (или хотя бы runtime).

### Windows (через winget)
```bash
winget install Microsoft.DotNet.SDK.6
```

### Windows (через установщик)
Скачайте установщик с официального сайта:
https://dotnet.microsoft.com/download/dotnet/6.0

### Linux (Ubuntu/Debian)
```bash
wget https://packages.microsoft.com/config/ubuntu/22.04/packages-microsoft-prod.deb -O packages-microsoft-prod.deb
sudo dpkg -i packages-microsoft-prod.deb
sudo apt-get update
sudo apt-get install dotnet-sdk-6.0
```

### macOS (через Homebrew)
```bash
brew install --cask dotnet-sdk6
```

### Проверка установки
```bash
dotnet --list-sdks
```
Должна появиться строка вида `6.0.xxx`.

---

## 3. Изменение `MaximInternship_Csharp.csproj`

Файл: `MaximInternship_Csharp/MaximInternship_Csharp.csproj`

**Было:**
```xml
<Project Sdk="Microsoft.NET.Sdk.Web">

  <PropertyGroup>
    <TargetFramework>net10.0</TargetFramework>
    <Nullable>enable</Nullable>
    <ImplicitUsings>enable</ImplicitUsings>
  </PropertyGroup>

  <ItemGroup>
    <PackageReference Include="BenchmarkDotNet" Version="0.15.8" />
    <PackageReference Include="Microsoft.AspNetCore.OpenApi" Version="10.0.6" />
  </ItemGroup>

</Project>
```

**Стало:**
```xml
<Project Sdk="Microsoft.NET.Sdk.Web">

  <PropertyGroup>
    <TargetFramework>net6.0</TargetFramework>
    <LangVersion>10.0</LangVersion>
    <Nullable>enable</Nullable>
    <ImplicitUsings>enable</ImplicitUsings>
  </PropertyGroup>

  <ItemGroup>
    <PackageReference Include="BenchmarkDotNet" Version="0.13.12" />
    <PackageReference Include="Microsoft.AspNetCore.OpenApi" Version="6.0.0" />
  </ItemGroup>

</Project>
```

**Пояснения:**
- `TargetFramework` → `net6.0`.
- `LangVersion` → `10.0` (явно фиксируем C# 10).
- `BenchmarkDotNet` → `0.13.12` (последняя версия, поддерживающая .NET 6).
- `Microsoft.AspNetCore.OpenApi` → `6.0.0` (версия для .NET 6).

---

## 4. Изменение `MaximInternship_Csharp.Tests.csproj`

Файл: `MaximInternship_Csharp.Tests/MaximInternship_Csharp.Tests.csproj`

**Было:**
```xml
<Project Sdk="Microsoft.NET.Sdk">

  <PropertyGroup>
    <TargetFramework>net10.0</TargetFramework>
    <LangVersion>latest</LangVersion>
    <ImplicitUsings>enable</ImplicitUsings>
    <Nullable>enable</Nullable>
    <IsPackable>false</IsPackable>
  </PropertyGroup>

  <ItemGroup>
    <PackageReference Include="coverlet.collector" Version="6.0.4" />
    <PackageReference Include="Microsoft.NET.Test.Sdk" Version="17.14.0" />
    <PackageReference Include="NUnit" Version="4.3.2" />
    <PackageReference Include="NUnit.Analyzers" Version="4.7.0" />
    <PackageReference Include="NUnit3TestAdapter" Version="5.0.0" />
  </ItemGroup>

  <ItemGroup>
    <Using Include="NUnit.Framework" />
  </ItemGroup>

  <ItemGroup>
    <ProjectReference Include="..\MaximInternship_Csharp\MaximInternship_Csharp.csproj" />
  </ItemGroup>

</Project>
```

**Стало:**
```xml
<Project Sdk="Microsoft.NET.Sdk">

  <PropertyGroup>
    <TargetFramework>net6.0</TargetFramework>
    <LangVersion>10.0</LangVersion>
    <ImplicitUsings>enable</ImplicitUsings>
    <Nullable>enable</Nullable>
    <IsPackable>false</IsPackable>
  </PropertyGroup>

  <ItemGroup>
    <PackageReference Include="coverlet.collector" Version="3.2.0" />
    <PackageReference Include="Microsoft.NET.Test.Sdk" Version="17.8.0" />
    <PackageReference Include="NUnit" Version="3.14.0" />
    <PackageReference Include="NUnit.Analyzers" Version="3.9.0" />
    <PackageReference Include="NUnit3TestAdapter" Version="4.5.0" />
  </ItemGroup>

  <ItemGroup>
    <Using Include="NUnit.Framework" />
  </ItemGroup>

  <ItemGroup>
    <ProjectReference Include="..\MaximInternship_Csharp\MaximInternship_Csharp.csproj" />
  </ItemGroup>

</Project>
```

**Пояснения:**
- `TargetFramework` → `net6.0`.
- `LangVersion` → `10.0`.
- `coverlet.collector` → `3.2.0` (совместим с .NET 6).
- `Microsoft.NET.Test.Sdk` → `17.8.0` (совместим с .NET 6).
- `NUnit` → `3.14.0` (стабильная версия для .NET 6; NUnit 4 также поддерживает .NET 6, но 3.x — максимально совместима).
- `NUnit.Analyzers` → `3.9.0`.
- `NUnit3TestAdapter` → `4.5.0`.

---

## 5. Проверка совместимости кода

Код в `DriverLocate.cs`, `Program.cs`, `Services`, `Controllers`, `Models` и тестах **не требует изменений** — он полностью совместим с C# 10 / .NET 6.

Единственное, на что стоит обратить внимание:
- `PriorityQueue<Point, int>` — доступен в .NET 6. ✅
- Top-level statements в `Program.cs` — C# 9+. ✅
- `WebApplication.CreateBuilder` — .NET 6+. ✅

---

## 6. Сборка и запуск

### Восстановление пакетов
```bash
dotnet restore
```

### Сборка решения
```bash
dotnet build MaximInternship_Csharp.sln
```

### Запуск веб-приложения
```bash
dotnet run --project MaximInternship_Csharp
```

### Запуск бенчмарков (BenchmarkDotNet)
```bash
dotnet run --project MaximInternship_Csharp -- --benchmark
```

### Запуск тестов (NUnit)
```bash
dotnet test MaximInternship_Csharp.Tests
```

---

## 7. Возможные проблемы и их решение

| Проблема | Решение |
|---------|---------|
| `NETSDK1045: The current .NET SDK does not support targeting .NET 6` | Установите .NET 6 SDK (см. раздел 2). |
| `Package BenchmarkDotNet 0.15.8 is not compatible with net6.0` | Понизьте версию до `0.13.12`. |
| `Package Microsoft.AspNetCore.OpenApi 10.0.6 is not compatible` | Понизьте версию до `6.0.0`. |
| `Package Microsoft.NET.Test.Sdk 17.14.0 is not compatible` | Понизьте версию до `17.8.0`. |
| `Package coverlet.collector 6.0.4 is not compatible` | Понизьте версию до `3.2.0`. |
| Ошибки компиляции из-за новых фич C# 11+ | Убедитесь, что `LangVersion` = `10.0`. |

---

## 8. Итог

После выполнения шагов 3–4 проект будет собираться и работать на **.NET 6 / C# 10**:

- Веб-приложение (ASP.NET Core 6) — работает.
- Три алгоритма поиска (BFS, Dijkstra, A*) — работают.
- Бенчмарки BenchmarkDotNet — работают.
- Тесты NUnit — работают.

Если вы не хотите менять код проекта, а лишь хотите понять процесс — этот туториал можно использовать как справочное руководство.