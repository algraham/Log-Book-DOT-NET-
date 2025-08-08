# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Project Overview

Aviation Logbook is a comprehensive .NET Windows desktop application (WPF) designed for aviation pilot logbook management. The application follows Clean Architecture principles and uses Entity Framework Core with SQLite for data persistence.

## Technology Stack

- **Framework**: .NET 8.0 (Windows targeted)
- **UI Framework**: WPF with Material Design themes
- **Architecture Pattern**: Clean Architecture with MVVM
- **Database**: SQLite with Entity Framework Core
- **ORM**: Entity Framework Core 8.0.11
- **UI Patterns**: MVVM using CommunityToolkit.Mvvm
- **Dependency Injection**: Microsoft.Extensions.DependencyInjection
- **Validation**: FluentValidation
- **Object Mapping**: AutoMapper
- **Logging**: NLog (configured)

## Project Structure

```
AviationLogbook/
├── AviationLogbook.Domain/          # Domain entities, enums, interfaces
│   ├── Entities/                    # 20+ domain entities (Flight, Aircraft, etc.)
│   ├── Enums/                       # FlightType, etc.
│   ├── Interfaces/                  # Repository interfaces
│   └── Common/                      # BaseEntity, shared models
├── AviationLogbook.Application/     # Business logic and services
│   ├── DTOs/                        # Data Transfer Objects
│   ├── Interfaces/                  # Service interfaces
│   ├── Services/                    # Business logic implementation
│   └── Validators/                  # FluentValidation rules
├── AviationLogbook.Infrastructure/  # Data access and external services
│   ├── Data/                        # EF DbContext, configurations
│   └── Repositories/                # Repository implementations
├── AviationLogbook.WPF/            # WPF User Interface
│   ├── Views/                       # XAML views
│   ├── ViewModels/                  # MVVM ViewModels
│   ├── Controls/                    # Custom user controls
│   └── Resources/                   # Themes, styles, templates
├── AviationLogbook.Tests/          # Unit and integration tests
└── AviationLogbook.sln             # Solution file
```

## Common Development Commands

### Building the Application
```bash
# Build entire solution
dotnet build

# Build specific project
dotnet build AviationLogbook.WPF/

# Build for release
dotnet build -c Release
```

### Running the Application
```bash
# Run WPF application (requires Windows)
dotnet run --project AviationLogbook.WPF/

# Run with specific configuration
dotnet run --project AviationLogbook.WPF/ -c Debug
```

### Testing
```bash
# Run all tests
dotnet test

# Run tests with coverage
dotnet test --collect:"XPlat Code Coverage"
```

### Database Operations
```bash
# Create migration (from Infrastructure project directory)
cd AviationLogbook.Infrastructure/
dotnet ef migrations add MigrationName --startup-project ../AviationLogbook.WPF/

# Update database
dotnet ef database update --startup-project ../AviationLogbook.WPF/
```

## Key Architecture Patterns

### Domain Entities
All domain entities inherit from `BaseEntity` which provides:
- `Id` (Guid primary key)
- Audit fields: `CreatedBy`, `CreatedOn`, `ModifiedBy`, `ModifiedOn`
- State management: `StateCode`, `StatusCode`

### Repository Pattern
Generic repository pattern implemented with:
- `IRepository<T>` interface in Domain layer
- `Repository<T>` implementation in Infrastructure layer
- Async/await throughout for database operations

### Service Layer
Business logic encapsulated in services:
- `IFlightService` / `FlightService` - Flight management
- `IAircraftService` / `AircraftService` - Aircraft management  
- `IPilotService` / `PilotService` - Pilot management

### MVVM Pattern
WPF follows MVVM with:
- ViewModels use `CommunityToolkit.Mvvm` for property change notification
- Commands implemented using `RelayCommand` and `AsyncRelayCommand`
- Navigation handled through `MainWindowViewModel`

## Database Schema

The application implements 20 core tables following aviation logbook standards:
- `lar_flight` - Main flight records
- `lar_airframe` - Aircraft information
- `lar_model` - Aircraft models
- `lar_manufacturer` - Aircraft manufacturers
- `lar_airfield` - Airport/airfield data
- `lar_pilot` - Pilot information
- Plus 14 additional supporting tables

## Development Guidelines

### Naming Conventions
- Database tables: `lar_tablename` (following the original specification)
- Entities: PascalCase (e.g., `Flight`, `Airframe`)
- Properties: PascalCase
- Private fields: `_camelCase`
- ViewModels: `[Name]ViewModel`

### Async/Await Usage
- All database operations are async
- ViewModels use async commands where appropriate
- Proper exception handling in service layers

### Data Validation
- Business logic validation in services
- FluentValidation for complex validation rules
- Basic validation in ViewModels for UI responsiveness

## Key Features Implemented

1. **Flight Management**: CRUD operations for flights with validation
2. **Aircraft Management**: Aircraft, model, and manufacturer tracking
3. **Pilot Management**: Pilot information and flight time tracking
4. **Dashboard**: Summary statistics and currency warnings
5. **Navigation**: Material Design sidebar navigation
6. **Data Seeding**: Sample data for development and testing

## Notes for Development

- The application targets Windows due to WPF requirements
- SQLite database is created automatically on first run
- Sample data is seeded on application startup
- Material Design themes provide modern UI styling
- Clean Architecture ensures separation of concerns
- Dependency injection configured for testability

## Special Requirements

- Requires Windows for WPF support
- Enable Windows targeting: `<EnableWindowsTargeting>true</EnableWindowsTargeting>`
- SQLite database file created in application directory
- Material Design packages provide UI theming