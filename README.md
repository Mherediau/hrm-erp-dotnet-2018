# Human Resource Management ERP System - ASP.NET MVC 5 (2018)

## Project Overview

A comprehensive enterprise HR management system built with ASP.NET MVC 5 for a manufacturing company managing 1,500+ employees across 5 locations. The system handles complete employee lifecycle management including recruitment, attendance, leave, payroll, and performance management.

## Business Context

Built to replace multiple disconnected legacy HR systems, providing:

- Centralized employee data management
- Automated HR workflows and approvals
- Self-service portal for employees
- Real-time reporting and analytics
- Compliance with labor laws (SOX, FLSA, ACA, GDPR)

## Technology Stack

| Category       | Technology           | Version |
| -------------- | -------------------- | ------- |
| Framework      | ASP.NET MVC          | 5.2.7   |
| Language       | C#                   | 7.3     |
| UI             | Bootstrap            | 4.1     |
| JavaScript     | jQuery               | 3.3     |
| Charts         | Chart.js             | 2.7     |
| ORM            | Entity Framework     | 6.2     |
| Database       | SQL Server           | 2016    |
| Cache          | Redis                | 4.0     |
| Web Server     | IIS                  | 10.0    |
| Authentication | Active Directory     | -       |
| DI Container   | Unity                | 5.8     |
| Logging        | NLog                 | 4.5     |
| Unit Testing   | NUnit                | 3.10    |
| Mocking        | Moq                  | 4.8     |
| PDF            | iTextSharp           | 5.5     |
| Excel          | EPPlus               | 4.5     |
| Email          | SendGrid             | 9.9     |
| Storage        | Azure Blob           | -       |
| CI/CD          | Jenkins              | 2.121   |
| Monitoring     | Application Insights | -       |

## Architecture

**Layered Architecture with Repository and Unit of Work Patterns**

```
┌─────────────────────────────────────────────────────────────┐
│                   Presentation Layer                        │
│  - ASP.NET MVC Controllers                                  │
│  - Razor Views, ViewModels                                  │
│  - JavaScript (jQuery), Bootstrap, Chart.js                 │
└────────────────────┬────────────────────────────────────────┘
                     │
┌────────────────────▼────────────────────────────────────────┐
│                Business Logic Layer                         │
│  - Business Services (EmployeeService, PayrollService)      │
│  - Business Rules, Validations, Workflows                   │
│  - DTOs (Data Transfer Objects)                             │
└────────────────────┬────────────────────────────────────────┘
                     │
┌────────────────────▼────────────────────────────────────────┐
│                 Data Access Layer                           │
│  - Repository Pattern + Unit of Work                        │
│  - Entity Framework 6.2 (Code First)                        │
│  - DbContext, LINQ to Entities                              │
└────────────────────┬────────────────────────────────────────┘
                     │
          ┌──────────┴─────────┬──────────────┬────────────┐
          │                    │              │            │
    ┌─────▼──────┐   ┌─────────▼────┐  ┌─────▼─────┐  ┌──▼────────┐
    │SQL Server  │   │Active Directory│  │Redis Cache│  │Azure Blob │
    │  Database  │   │   (LDAP/AD)    │  │           │  │ Storage   │
    └────────────┘   └────────────────┘  └───────────┘  └───────────┘
```

## Project Structure

```
HRM.Web/                        # ASP.NET MVC Web Application
├── Controllers/                # MVC Controllers
│   ├── EmployeeController.cs   # Employee management
│   ├── AttendanceController.cs # Attendance tracking
│   ├── LeaveController.cs      # Leave management
│   └── PayrollController.cs    # Payroll processing
├── Views/                      # Razor Views
│   ├── Employee/
│   ├── Attendance/
│   ├── Leave/
│   └── Payroll/
├── ViewModels/                 # View Models
├── Scripts/                    # JavaScript files
└── Content/                    # CSS, images

HRM.Business/                   # Business Logic Layer
├── Services/                   # Business Services
│   ├── EmployeeService.cs
│   ├── AttendanceService.cs
│   ├── LeaveService.cs
│   └── PayrollService.cs
├── DTOs/                       # Data Transfer Objects
├── Validators/                 # Business Validators
└── Interfaces/                 # Service Interfaces

HRM.Data/                       # Data Access Layer
├── Context/                    # EF DbContext
│   └── HrmDbContext.cs
├── Entities/                   # Entity Models
│   ├── Employee.cs
│   ├── Attendance.cs
│   ├── LeaveApplication.cs
│   └── PayrollRecord.cs
├── Repositories/               # Repository Implementations
│   ├── EmployeeRepository.cs
│   ├── AttendanceRepository.cs
│   └── IRepository.cs
└── Migrations/                 # EF Migrations

HRM.Infrastructure/             # Cross-cutting Concerns
├── Caching/                    # Redis Caching
├── Logging/                    # NLog Configuration
├── Email/                      # SendGrid Integration
└── Storage/                    # Azure Blob Storage

HRM.Tests/                      # Unit Tests
├── Controllers/
├── Services/
└── Repositories/

Database/                       # SQL Scripts
└── CreateSchema.sql
```

## Core Features

### 1. Employee Management

- Complete employee profile management
- Organization hierarchy and reporting structure
- Employee onboarding workflows
- Document management
- Transfer and promotion tracking

### 2. Recruitment Management

- Job requisition and approval workflow
- Applicant tracking system (ATS)
- Resume parsing and candidate evaluation
- Interview scheduling and feedback
- Offer letter generation

### 3. Attendance & Time Management

- Biometric integration (fingerprint, facial recognition)
- Shift management and rostering
- Overtime calculation and approval
- Absence tracking
- Timesheet management

### 4. Leave Management

- Leave types configuration (annual, sick, maternity)
- Leave application and approval workflow
- Leave balance tracking
- Leave calendar and team visibility
- Leave encashment processing

### 5. Payroll Management

- Salary structure configuration
- Earnings and deductions management
- Tax calculations (federal, state, local)
- Payslip generation (PDF)
- Bonus and incentive processing
- Bank file generation for direct deposit

### 6. Performance Management

- Goal setting and KPI definition
- Periodic performance reviews (quarterly, annual)
- 360-degree feedback
- Performance rating and calibration
- Development plans

### 7. Training & Development

- Training catalog and course management
- Training nominations and approvals
- Training scheduling
- Training feedback and effectiveness
- Certification tracking

### 8. Employee Self-Service (ESS)

- Personal information updates
- Leave applications
- Attendance regularization
- Payslip download
- Tax documents (W-2, Form 16)
- Reimbursement claims

### 9. Reporting & Analytics

- Headcount and demographics reports
- Attendance and leave reports
- Payroll summary and detailed reports
- Turnover and retention analytics
- Performance distribution reports
- Custom report builder

## Database Schema

### Core Tables

**Employees** - Employee master data

- EmployeeID (PK)
- EmployeeCode, FirstName, LastName
- Email, Phone, DateOfBirth
- DepartmentID, DesignationID, ManagerID
- HireDate, EmploymentType, Status

**Departments** - Organization structure

- DepartmentID (PK)
- DepartmentName, DepartmentCode
- ParentDepartmentID, ManagerID

**Attendance** - Daily attendance records

- AttendanceID (PK)
- EmployeeID, Date
- CheckIn, CheckOut
- WorkHours, OvertimeHours
- Status, Remarks

**LeaveApplications** - Leave requests

- LeaveApplicationID (PK)
- EmployeeID, LeaveTypeID
- FromDate, ToDate, Days
- Reason, Status
- ApprovedBy, ApprovedDate

**PayrollRecords** - Payroll transactions

- PayrollID (PK)
- EmployeeID, PayPeriodID
- BasicSalary, Allowances, GrossSalary
- TaxDeductions, OtherDeductions, NetSalary
- Status, ProcessedDate

**PerformanceReviews** - Performance evaluations

- ReviewID (PK)
- EmployeeID, ReviewPeriodID
- ReviewerID, ReviewDate
- Rating, Comments, Status

## Security

### Authentication & Authorization

- Active Directory integration for Single Sign-On (SSO)
- Role-based access control (RBAC)
- Fine-grained permissions per module
- Password policies and MFA support

### Data Protection

- Data encryption at rest and in transit (SSL/TLS)
- PII (Personally Identifiable Information) protection
- Audit trail for all sensitive operations
- SOX compliance for financial data
- GDPR compliance for European employees

### Security Best Practices

- Input validation and sanitization
- SQL injection prevention (parameterized queries)
- XSS protection (AntiXSS library)
- CSRF tokens on all forms
- Secure session management

## Performance Optimization

### Caching Strategy

- Redis for frequently accessed data
- Output caching for reports
- Session state in Redis
- Cache invalidation strategies

### Database Optimization

- Proper indexing on frequently queried columns
- Query optimization with execution plans
- Database partitioning for large tables
- Regular maintenance and statistics updates

### Application Performance

- Asynchronous operations for long-running tasks
- Lazy loading of navigation properties
- Pagination for large datasets
- CDN for static assets
- Bundling and minification of CSS/JS

## Deployment

### Infrastructure

```
┌──────────────────────────────────────────────────────────────┐
│                    Load Balancer (IIS ARR)                   │
└────────────┬───────────────────────────┬────────────────────┘
             │                           │
    ┌────────▼────────┐        ┌────────▼────────┐
    │  Web Server 1   │        │  Web Server 2   │
    │  (IIS 10)       │        │  (IIS 10)       │
    └─────────────────┘        └─────────────────┘
             │                           │
             └───────────┬───────────────┘
                         │
              ┌──────────▼──────────┐
              │   SQL Server 2016   │
              │  (Always On Cluster)│
              └─────────────────────┘
```

### CI/CD Pipeline (Jenkins)

1. Source checkout from Git
2. NuGet package restore
3. Build solution (Release configuration)
4. Run unit tests (NUnit)
5. Code analysis (SonarQube)
6. Deploy to staging
7. Integration tests
8. Manual approval gate
9. Deploy to production
10. Smoke tests

### Configuration Management

- Web.config transforms (Debug, Release, Production)
- Environment-specific connection strings
- Application settings in Azure Key Vault
- Feature flags for gradual rollouts

## Monitoring & Logging

### Application Monitoring

- Application Insights for performance monitoring
- Real-time error tracking
- User behavior analytics
- Dependency tracking (SQL, Redis, APIs)

### Logging

- Structured logging with NLog
- Log levels: Debug, Info, Warn, Error, Fatal
- Centralized log aggregation
- Log retention policies

### Health Checks

- Application health endpoint
- Database connectivity checks
- External service availability
- Disk space and memory monitoring

## API Endpoints (for Mobile Integration)

### Employee APIs

```
GET    /api/employees              # Get all employees
GET    /api/employees/{id}         # Get employee by ID
POST   /api/employees              # Create new employee
PUT    /api/employees/{id}         # Update employee
DELETE /api/employees/{id}         # Delete employee
```

### Attendance APIs

```
GET    /api/attendance/employee/{id}     # Get employee attendance
POST   /api/attendance/checkin           # Check-in
POST   /api/attendance/checkout          # Check-out
GET    /api/attendance/report            # Attendance report
```

### Leave APIs

```
GET    /api/leaves/employee/{id}         # Get employee leaves
POST   /api/leaves                       # Apply for leave
PUT    /api/leaves/{id}/approve          # Approve leave
PUT    /api/leaves/{id}/reject           # Reject leave
GET    /api/leaves/balance/{employeeId}  # Leave balance
```

### Payroll APIs

```
GET    /api/payroll/employee/{id}        # Get employee payroll
GET    /api/payroll/payslip/{id}         # Get payslip PDF
POST   /api/payroll/process              # Process payroll
```

## Installation & Setup

### Prerequisites

- Visual Studio 2017 or later
- SQL Server 2016 or later
- IIS 10.0 or later
- .NET Framework 4.7.2
- Redis Server 4.0 or later

### Database Setup

1. Create database: `HRM_Production`
2. Run migration script: `Database/CreateSchema.sql`
3. Update connection string in `Web.config`
4. Run EF migrations: `Update-Database`

### Application Configuration

1. Configure Active Directory connection
2. Set up Redis connection string
3. Configure SendGrid API key
4. Set up Azure Blob Storage credentials
5. Configure Application Insights instrumentation key

### Build & Run

```powershell
# Restore NuGet packages
nuget restore HRM.sln

# Build solution
msbuild HRM.sln /p:Configuration=Release

# Run unit tests
nunit3-console HRM.Tests\bin\Release\HRM.Tests.dll

# Publish to IIS
msdeploy -verb:sync -source:package=HRM.Web.zip -dest:auto
```

## Testing

### Unit Tests

- NUnit framework
- Moq for mocking dependencies
- FluentAssertions for readable assertions
- Test coverage target: 80%+

### Integration Tests

- Database integration tests
- API endpoint tests
- Authentication/authorization tests

### Load Testing

- JMeter for load testing
- Target: 1,500 concurrent users
- Response time: < 2 seconds (p95)

## Compliance & Standards

### Regulatory Compliance

- **SOX (Sarbanes-Oxley)**: Audit trail for financial data
- **FLSA (Fair Labor Standards Act)**: Overtime calculations
- **ACA (Affordable Care Act)**: Healthcare reporting
- **EEO (Equal Employment Opportunity)**: Diversity reporting
- **GDPR**: European employee data protection

### Code Standards

- C# coding conventions (PascalCase for public members)
- XML documentation comments on public APIs
- SOLID principles
- Repository and Unit of Work patterns
- Dependency injection throughout
- Async/await for I/O operations

## Future Enhancements

### Technical Upgrades

- Migrate to .NET Core/ASP.NET Core 8
- Microservices architecture
- Containerization with Docker/Kubernetes
- Cloud migration to Azure App Services
- GraphQL API implementation

### Functional Enhancements

- AI-powered recruitment (ML-based resume screening)
- Chatbot for HR queries
- Predictive analytics (attrition prediction)
- Native mobile apps (iOS/Android)
- Advanced biometric authentication
- Benefits management module
- Succession planning tools
- Employee engagement surveys

### Integration Enhancements

- Integration with Indeed, LinkedIn, Glassdoor
- Accounting software integration (QuickBooks, SAP)
- Background verification services
- Learning management systems (Udemy, Coursera)
- Calendar integration (Outlook, Google Calendar)

## Support & Maintenance

### Production Support

- 24/7 monitoring and alerting
- On-call rotation schedule
- Incident response procedures
- Root cause analysis for critical issues

### Maintenance Windows

- Monthly security patches
- Quarterly feature releases
- Annual major version upgrades
- Weekly database maintenance

## License

Proprietary - Corporate Internal Use Only

## Team

- **Development Team**: 8 developers (4 backend, 2 frontend, 2 full-stack)
- **QA Team**: 3 testers
- **DevOps**: 2 engineers
- **Product Owner**: HR Director
- **Scrum Master**: Senior Developer

## Project Timeline

- **Planning & Design**: 2 months
- **Development Phase 1** (Core modules): 4 months
- **Development Phase 2** (ESS & Reports): 3 months
- **Testing & UAT**: 2 months
- **Deployment & Training**: 1 month
- **Total Duration**: 12 months

---

**Last Updated**: November 2025  
**Version**: 1.0.0  
**Status**: Production - Active Development
