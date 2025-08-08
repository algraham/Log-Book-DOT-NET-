# Create a .NET Windows Aviation Pilot Logbook Application

## Project Requirements

Create a complete .NET Windows desktop application (WPF preferred, or WinForms) for an aviation pilot logbook system. The application should manage flight records, aircraft, pilots, and comply with aviation regulations for flight time tracking.

## Technology Stack

- **Framework**: .NET 6.0 or later (or .NET Framework 4.8 if needed)
- **UI**: WPF with MVVM pattern (preferred) or WinForms
- **Database**: SQL Server LocalDB or SQLite
- **ORM**: Entity Framework Core
- **Architecture**: Clean Architecture with Repository pattern
- **Additional**: 
  - AutoMapper for DTO mappings
  - FluentValidation for validation rules
  - Dependency Injection
  - Async/await patterns throughout

## Database Schema

Create the following 20 tables with Entity Framework Code First approach:

### Core Tables

```
lar_flight
- lar_flightid (Guid, PK)
- lar_name (string, 100)
- lar_flightnumber (string, 100)
- lar_type (int?)
- lar_registration (Guid?, FK to lar_airframe)
- lar_from (Guid?, FK to lar_airfield)
- lar_to (Guid?, FK to lar_airfield)
- lar_offblocks (DateTime?)
- lar_onblocks (DateTime?)
- lar_totaltime (int) - minutes
- lar_takeoffsday (int)
- lar_takeoffsnight (int)
- lar_landingsday (int)
- lar_landingsnight (int)
- lar_pic (int) - Pilot in Command time
- lar_picus (int) - PIC Under Supervision time
- lar_copilot (int)
- lar_dual (int)
- lar_instructor (int)
- lar_examiner (int)
- lar_night (int)
- lar_ifr (int) - Instrument Flight Rules
- lar_if (int) - Instrument Flight
- lar_ifsimulated (int)
- lar_xc (int) - Cross Country
- lar_simulator (int)
- lar_piccontact (Guid?, FK to lar_pilot)
- lar_copilotcontact (Guid?, FK to lar_pilot)
- lar_pilot3contact (Guid?, FK to lar_pilot)
- lar_morfiled (bool)
- lar_notes (string, max)
- createdby (Guid?)
- createdon (DateTime)
- modifiedby (Guid?)
- modifiedon (DateTime)
- statecode (int)
- statuscode (int)

lar_airframe
- lar_airframeid (Guid, PK)
- lar_registration (string, 100, unique)
- lar_model (Guid?, FK to lar_model)
- lar_basicweight (string, 100)
- lar_notes (string, max)
- lar_externalphoto (byte[])
- lar_instrumentpanel (byte[])
- [audit fields]

lar_model
- lar_modelid (Guid, PK)
- lar_name (string, 100)
- lar_displayas (string, 100)
- lar_manufacturer (Guid?, FK to lar_manufacturer)
- lar_difference (Guid?, FK to lar_difference)
- lar_notes (string, max)
- [audit fields]

lar_manufacturer
- lar_manufacturerid (Guid, PK)
- lar_name (string, 100)
- [audit fields]

lar_airfield
- lar_airfieldid (Guid, PK)
- lar_name (string, 100)
- lar_icaocode (string, 4, unique)
- lar_iatacode (string, 3, unique)
- lar_country (Guid?, FK to lar_country)
- [audit fields]

lar_country
- lar_countryid (Guid, PK)
- lar_name (string, 100)
- [audit fields]

lar_pilot
- lar_pilotid (Guid, PK)
- lar_name (string, 100)
- firstname (string, 50)
- lastname (string, 50)
- emailaddress (string, 100)
- [audit fields]

lar_passenger
- lar_passengerid (Guid, PK)
- lar_name (string, 100)
- lar_flight (Guid?, FK to lar_flight)
- [audit fields]

lar_simulator
- lar_simulatorid (Guid, PK)
- lar_name (string, 100)
- lar_level (string, 50) - "FFS Level D", "FNPT II", etc.
- lar_differenceortype (Guid?, FK to lar_difference)
- [audit fields]

lar_simulatorsession
- activityid (Guid, PK)
- subject (string, 200)
- scheduledstart (DateTime?)
- scheduledend (DateTime?)
- actualdurationminutes (int?)
- regardingobjectid (Guid?)
- resources (string, max)
- [audit fields]

lar_licenseendorsement
- lar_licenseendorsementid (Guid, PK)
- lar_name (string, 100) - "ATPL", "CPL", "PPL", "IR", etc.
- [audit fields]

lar_difference
- lar_differenceid (Guid, PK)
- lar_name (string, 100) - "B737-800", "A320", etc.
- [audit fields]

lar_powerplant
- lar_powerplantid (Guid, PK)
- lar_typeofpowerplant (string, 100)
- [audit fields]

lar_crewcomposition
- lar_crewcompositionid (Guid, PK)
- lar_name (string, 100)
- lar_description (string, max)
- lar_crew (Guid?)
- [audit fields]

lar_flighthours
- lar_flighthoursid (Guid, PK)
- lar_name (string, 100)
- total_hours (int)
- pic_hours (int)
- copilot_hours (int)
- night_hours (int)
- ifr_hours (int)
- [audit fields]

lar_document
- lar_documentid (Guid, PK)
- lar_name (string, 100)
- document_type (string, 50)
- expiry_date (DateTime?)
- [audit fields]

lar_airframedocument
- lar_airframedocumentid (Guid, PK)
- lar_name (string, 100)
- lar_airframe (Guid?, FK to lar_airframe)
- [audit fields]

lar_modeldocument
- lar_modeldocumentid (Guid, PK)
- lar_name (string, 100)
- lar_model (Guid?, FK to lar_model)
- [audit fields]

lar_simsession
- lar_simsessionid (Guid, PK)
- lar_name (string, 100)
- lar_reportfile (byte[])
- [audit fields]

lar_logbookglobalsettings
- lar_logbookglobalsettingsid (Guid, PK)
- lar_name (string, 100)
- lar_pilot (Guid?, FK to lar_pilot)
- [audit fields]
```

Note: [audit fields] = createdby, createdon, modifiedby, modifiedon, statecode, statuscode

## Core Features Required

### 1. Main Dashboard
- Summary statistics (total hours, recent flights, currency status)
- Charts showing flight hours by month, aircraft type, day/night
- Currency warnings (90-day recency, medical expiry, etc.)
- Quick actions panel

### 2. Flight Management
- **Flight Entry Form** with:
  - Aircraft selection (dropdown with registration)
  - Departure/Arrival airfield lookup (with ICAO/IATA code search)
  - Automatic total time calculation from off/on blocks times
  - Time distribution fields (PIC, copilot, dual, etc.)
  - Pilot/crew assignment
  - Multiple validation rules (e.g., sum of role times ≤ total time)
  
- **Flight List View** with:
  - Sortable/filterable grid
  - Search functionality
  - Export to Excel/PDF
  - Bulk operations

### 3. Aircraft Management
- Aircraft registry with model/manufacturer hierarchy
- Photo management for aircraft
- Document attachments
- Aircraft utilization reports

### 4. Pilot Management
- Pilot profiles
- License and endorsement tracking
- Currency calculations
- Personal logbook view

### 5. Reference Data Management
- Airfields (ICAO/IATA codes)
- Countries
- Aircraft models and manufacturers
- License types
- Simulator types

### 6. Reports
- **Logbook Report** - Traditional pilot logbook format
- **Currency Report** - 90-day, 6-month, annual summaries
- **Aircraft Utilization** - Hours by aircraft
- **Route Analysis** - Frequently flown routes
- **Monthly Summary** - Hours by category
- **Export capabilities** to PDF and Excel

### 7. Data Validation
- Off blocks must be before on blocks
- Total time auto-calculation
- Sum of time categories validation
- Required field validation
- Duplicate flight detection
- Registration format validation

## UI/UX Requirements

### Main Window Structure
```
- Ribbon Menu or Traditional Menu Bar
  - File (New Flight, Import, Export, Settings, Exit)
  - Flights (Add, Edit, Delete, List View)
  - Aircraft (Manage Aircraft, Models, Manufacturers)
  - Pilots (Manage Pilots, Licenses)
  - Reports (Various report options)
  - Tools (Settings, Import/Export, Backup)
  - Help (Documentation, About)

- Navigation Panel (left side)
  - Dashboard
  - Flights
  - Aircraft
  - Pilots
  - Simulators
  - Reports
  - Settings

- Main Content Area
  - Context-sensitive based on navigation

- Status Bar
  - User info
  - Database connection status
  - Last sync time
```

### Design Patterns
- Use Material Design or Fluent Design principles
- Dark/Light theme support
- Responsive layouts
- Keyboard shortcuts for common operations
- Context menus for quick actions
- Loading indicators for async operations

## Business Logic Requirements

### Flight Time Calculations
```csharp
// Auto-calculate total time
TotalTime = (OnBlocks - OffBlocks).TotalMinutes;

// Validation rules
if (PIC + Copilot + Dual > TotalTime) 
    throw ValidationException;

if (Night > TotalTime) 
    throw ValidationException;

if (IFR > TotalTime) 
    throw ValidationException;
```

### Currency Calculations
- Last 90 days: minimum 3 takeoffs and landings
- Night currency: 3 night takeoffs/landings in 90 days
- IFR currency: 6 approaches in 6 months
- Medical certificate expiry warnings

## Sample Data
Include seed data for:
- 10 airfields (major international airports)
- 5 countries
- 3 manufacturers (Boeing, Airbus, Cessna)
- 5 aircraft models
- 5 aircraft registrations
- 3 pilots
- 20 sample flights with various scenarios
- 5 simulator sessions

## Project Structure
```
AviationLogbook/
├── AviationLogbook.Domain/
│   ├── Entities/
│   ├── Enums/
│   ├── Interfaces/
│   └── ValueObjects/
├── AviationLogbook.Application/
│   ├── DTOs/
│   ├── Interfaces/
│   ├── Services/
│   ├── Validators/
│   └── Mappings/
├── AviationLogbook.Infrastructure/
│   ├── Data/
│   │   ├── Context/
│   │   ├── Migrations/
│   │   └── Repositories/
│   └── Services/
├── AviationLogbook.WPF/
│   ├── Views/
│   ├── ViewModels/
│   ├── Controls/
│   ├── Converters/
│   ├── Resources/
│   └── App.xaml
└── AviationLogbook.Tests/
    ├── Unit/
    └── Integration/
```

## Additional Requirements

1. **Error Handling**: Comprehensive error handling with user-friendly messages
2. **Logging**: Use NLog or Serilog for application logging
3. **Settings**: User preferences (theme, default values, display options)
4. **Backup/Restore**: Database backup and restore functionality
5. **Import/Export**: 
   - Import from CSV/Excel
   - Export to PDF (logbook format)
   - Export to Excel for analysis
6. **Performance**: Lazy loading, pagination for large datasets
7. **Security**: Basic user authentication (optional)
8. **Help System**: Context-sensitive help, tooltips

## Deliverables

1. Complete Visual Studio solution with all projects
2. Database creation scripts (EF migrations)
3. Sample data seed
4. Basic user documentation (README.md)
5. Executable installer (using WiX or ClickOnce)

## Development Priorities

1. Set up project structure and database
2. Implement core entities and EF configuration
3. Create main window and navigation
4. Implement flight CRUD operations
5. Add validation and business logic
6. Create reporting functionality
7. Add import/export features
8. Polish UI and add themes
9. Testing and bug fixes
10. Create installer

Please create this application following best practices for .NET desktop development, with clean, maintainable, and well-documented code. Use async/await for all database operations, implement proper disposal patterns, and ensure the application is responsive and user-friendly.