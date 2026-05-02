# 🏦 BankApp

A modern mobile banking application built with **.NET MAUI**, following a clean layered architecture, SOLID principles, best practices, and unit testing.

---

## 📋 Table of Contents

- [Overview](#overview)
- [Architecture](#architecture)
- [Project Structure](#project-structure)
- [Technologies & Packages](#technologies--packages)
- [Getting Started](#getting-started)
- [Testing](#testing)

---

## Overview

BankApp is a cross-platform banking application developed with .NET 9 MAUI. The project is structured in well-defined layers to ensure separation of concerns, scalability, and testability, making it easy to maintain and extend over time.

---

## Architecture

The solution is organized into three layers, each with a clearly defined responsibility:

```
BankApp/
├── BankApp             # Presentation Layer (.NET 9 MAUI)
├── BankApp.Core        # Business Layer (.NET 9 Class Library)
└── BankApp.Tests       # Test Layer (.NET 9 xUnit)
```

---

### 🖥️ 1. Presentation Layer — `BankApp`

Responsible for the user interface and all platform-specific concerns.

**Key responsibilities:**

- Rendering views and binding them to their respective ViewModels.
- Dependency Injection (DI) and Inversion of Control (IoC) registration.
- Managing device permissions and native resources.
- Supporting behaviors, converters, images, styles, and external libraries (e.g. Uranium UI).
- Shell-based navigation with route management and parameter passing.
- Providing Core layer with platform capabilities such as alerts and local storage.
- Persisting sensitive data via `SecureStorage` and general preferences via `Preferences`.

**Conventions & Best Practices:**

- Route naming pattern: View name followed by `Page` (e.g. `DashboardPage`).
- Code-behind is used only when strictly necessary (currently limited to biometric authentication and the logout button).
- A `BasePage` class consolidates shared behavior across all views.
- All XAML views must declare `x:DataType` for safe bindings and IntelliSense support (e.g. `x:DataType="vm:LoginViewModel"`).
- Every ViewModel must be registered in the DI container (`MauiProgram.cs`).
- A single interface handles communication with the Core layer, grouping platform capabilities into a cohesive contract.

**Folder Structure:**

```
BankApp/
├── Libraries/       # External library integrations
├── Utils/           # Behaviors, converters, storage helpers
├── Views/           # Reusable components, XAML pages, BasePage
├── App/Base/        # Mandatory base class for all views
└── MauiProgram.cs   # DI/IoC configuration and appsettings loading
```

**Required References:** `BankApp.Core`

**Recommended Packages:**
- `CommunityToolkit.Mvvm`
- `Microsoft.Extensions.Http`

---

### ⚙️ 2. Business Layer — `BankApp.Core`

Responsible for business rules, ViewModels, and shared entities. This project has **no dependency on the UI layer**, ensuring full decoupling.

**Key responsibilities:**

- **Models:** Domain entities defined in PascalCase following .NET conventions.
- **ViewModels:** Bound to views via DI, inheriting from `BaseCore`.
- **Interfaces:** Contracts abstracting UI concerns (e.g. `DisplayAlert`, Shell navigation, Connectivity), enabling IoC and testability.
- **Services:** External integrations (APIs, web services), always consumed through interfaces.

**Navigation Rules:**

| Route Type | Registration Method |
|---|---|
| Main routes (menus, tabs, primary flow) | Registered in XAML |
| Secondary routes (detail pages, forms, tokens) | Registered via code-behind |

Centralizing route definitions (e.g. in a `Routes.cs` file) improves navigation scalability and maintainability.

**Best Practices:**

- Clear sensitive data (local tables, sessions, tokens) on logout or at critical transition points.

**Required References:** None — this project must remain fully independent of the UI layer.

**Recommended Packages:**
- `CommunityToolkit.Mvvm`
- `Microsoft.Extensions.Http`

---

### 🧪 3. Test Layer — `BankApp.Tests`

Responsible for unit tests, mocks, and isolated business logic validation.

**Key responsibilities:**

- Unit tests covering ViewModels, services, and isolated business logic.
- Dependency mocking using `Moq`.
- Simulating asynchronous calls, API responses, database operations, and navigation flows.

**Design considerations:**

ViewModels are intentionally decoupled from the UI, making them straightforward to test in isolation. Platform concerns (e.g. `DisplayAlert`, Shell navigation) are abstracted through shared interfaces, so they can be mocked in tests without any dependency on the MAUI runtime.

**Required References:** `BankApp.Core`

**Required Packages:**

| Package | Purpose |
|---|---|
| `xUnit` | Test framework |
| `Moq` | Dependency mocking |
| `FluentAssertions` | Readable and expressive assertions (optional) |

---

## Technologies & Packages

| Technology | Version |
|---|---|
| .NET MAUI | 9 |
| C# | 13 |
| CommunityToolkit.Mvvm | Latest |
| Uranium UI | Latest |
| Microsoft.Extensions.Http | Latest |
| xUnit | Latest |
| Moq | Latest |
| FluentAssertions | Latest |

---

## Getting Started

### Prerequisites

- [.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)
- [Visual Studio 2022](https://visualstudio.microsoft.com/) with the **.NET MAUI** workload installed
- Android SDK or iOS toolchain configured (depending on your target platform)

### Running the App

```bash
# Clone the repository
git clone https://github.com/your-username/BankApp.git
cd BankApp

# Restore dependencies
dotnet restore

# Run on Android
dotnet build -t:Run -f net9.0-android
```

---

## Testing

```bash
# Run all unit tests
dotnet test BankApp.Tests/BankApp.Tests.csproj
```

Tests are isolated from the UI layer and can be run without any device or emulator.

---

> Built with ❤️ using .NET MAUI
