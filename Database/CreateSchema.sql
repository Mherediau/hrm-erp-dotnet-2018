-- ============================================================================
-- HRM ERP System - Database Schema Creation Script
-- SQL Server 2016+
-- Description: Complete database schema for Human Resource Management System
-- ============================================================================

USE master;
GO

-- Drop database if exists (for clean installation)
IF EXISTS (SELECT name FROM sys.databases WHERE name = 'HRM_Production')
BEGIN
    ALTER DATABASE HRM_Production SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE HRM_Production;
END
GO

-- Create database
CREATE DATABASE HRM_Production
ON PRIMARY
(
    NAME = 'HRM_Data',
    FILENAME = 'C:\SQLData\HRM_Production.mdf',
    SIZE = 100MB,
    MAXSIZE = UNLIMITED,
    FILEGROWTH = 50MB
)
LOG ON
(
    NAME = 'HRM_Log',
    FILENAME = 'C:\SQLData\HRM_Production_log.ldf',
    SIZE = 50MB,
    MAXSIZE = UNLIMITED,
    FILEGROWTH = 10MB
);
GO

USE HRM_Production;
GO

-- ============================================================================
-- ORGANIZATION TABLES
-- ============================================================================

-- Locations Table
CREATE TABLE Locations (
    LocationID INT IDENTITY(1,1) PRIMARY KEY,
    LocationName NVARCHAR(100) NOT NULL,
    LocationCode NVARCHAR(20),
    AddressLine1 NVARCHAR(200),
    AddressLine2 NVARCHAR(200),
    City NVARCHAR(50),
    State NVARCHAR(50),
    PostalCode NVARCHAR(10),
    Country NVARCHAR(50),
    Phone NVARCHAR(20),
    Email NVARCHAR(100),
    IsHeadOffice BIT DEFAULT 0,
    IsActive BIT DEFAULT 1,
    CreatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    CreatedBy INT,
    UpdatedAt DATETIME2,
    UpdatedBy INT
);

-- Departments Table
CREATE TABLE Departments (
    DepartmentID INT IDENTITY(1,1) PRIMARY KEY,
    DepartmentName NVARCHAR(100) NOT NULL,
    DepartmentCode NVARCHAR(20) NOT NULL UNIQUE,
    Description NVARCHAR(500),
    ParentDepartmentID INT,
    ManagerID INT,
    LocationID INT,
    IsActive BIT DEFAULT 1,
    CreatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    CreatedBy INT,
    UpdatedAt DATETIME2,
    UpdatedBy INT,
    FOREIGN KEY (ParentDepartmentID) REFERENCES Departments(DepartmentID),
    FOREIGN KEY (LocationID) REFERENCES Locations(LocationID)
);

-- Designations Table
CREATE TABLE Designations (
    DesignationID INT IDENTITY(1,1) PRIMARY KEY,
    Title NVARCHAR(100) NOT NULL,
    Description NVARCHAR(500),
    Level INT,
    DepartmentID INT,
    IsActive BIT DEFAULT 1,
    CreatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    CreatedBy INT,
    UpdatedAt DATETIME2,
    UpdatedBy INT,
    FOREIGN KEY (DepartmentID) REFERENCES Departments(DepartmentID)
);

-- ============================================================================
-- EMPLOYEE TABLES
-- ============================================================================

-- Employees Table
CREATE TABLE Employees (
    EmployeeID INT IDENTITY(1,1) PRIMARY KEY,
    EmployeeCode NVARCHAR(20) NOT NULL UNIQUE,
    FirstName NVARCHAR(50) NOT NULL,
    MiddleName NVARCHAR(50),
    LastName NVARCHAR(50) NOT NULL,
    Email NVARCHAR(100) NOT NULL UNIQUE,
    Phone NVARCHAR(20),
    Mobile NVARCHAR(20),
    DateOfBirth DATE NOT NULL,
    Gender NVARCHAR(10) NOT NULL,
    MaritalStatus NVARCHAR(20),
    AddressLine1 NVARCHAR(200),
    AddressLine2 NVARCHAR(200),
    City NVARCHAR(50),
    State NVARCHAR(50),
    PostalCode NVARCHAR(10),
    Country NVARCHAR(50),
    HireDate DATE NOT NULL,
    EmploymentType INT NOT NULL, -- 1=FullTime, 2=PartTime, 3=Contract, etc.
    Status INT NOT NULL, -- 1=Active, 2=Probation, 3=OnLeave, 4=Resigned, etc.
    DepartmentID INT NOT NULL,
    DesignationID INT NOT NULL,
    ManagerID INT,
    LocationID INT,
    TerminationDate DATE,
    TerminationReason NVARCHAR(500),
    PhotoUrl NVARCHAR(500),
    EmergencyContactName NVARCHAR(100),
    EmergencyContactPhone NVARCHAR(20),
    EmergencyContactRelationship NVARCHAR(50),
    CreatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    CreatedBy INT,
    UpdatedAt DATETIME2,
    UpdatedBy INT,
    IsDeleted BIT DEFAULT 0,
    FOREIGN KEY (DepartmentID) REFERENCES Departments(DepartmentID),
    FOREIGN KEY (DesignationID) REFERENCES Designations(DesignationID),
    FOREIGN KEY (ManagerID) REFERENCES Employees(EmployeeID),
    FOREIGN KEY (LocationID) REFERENCES Locations(LocationID)
);

-- Employee Documents Table
CREATE TABLE EmployeeDocuments (
    DocumentID INT IDENTITY(1,1) PRIMARY KEY,
    EmployeeID INT NOT NULL,
    DocumentName NVARCHAR(100) NOT NULL,
    DocumentType NVARCHAR(50) NOT NULL,
    DocumentUrl NVARCHAR(500) NOT NULL,
    ExpiryDate DATE,
    Description NVARCHAR(500),
    UploadedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    UploadedBy INT,
    FOREIGN KEY (EmployeeID) REFERENCES Employees(EmployeeID) ON DELETE CASCADE
);

-- ============================================================================
-- ATTENDANCE TABLES
-- ============================================================================

-- Shifts Table
CREATE TABLE Shifts (
    ShiftID INT IDENTITY(1,1) PRIMARY KEY,
    ShiftName NVARCHAR(50) NOT NULL,
    ShiftCode NVARCHAR(20),
    StartTime TIME NOT NULL,
    EndTime TIME NOT NULL,
    BreakDuration TIME,
    WorkHours DECIMAL(5,2),
    GracePeriodMinutes INT DEFAULT 15,
    IsNightShift BIT DEFAULT 0,
    IsActive BIT DEFAULT 1,
    CreatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    CreatedBy INT,
    UpdatedAt DATETIME2,
    UpdatedBy INT
);

-- Attendance Table
CREATE TABLE Attendance (
    AttendanceID INT IDENTITY(1,1) PRIMARY KEY,
    EmployeeID INT NOT NULL,
    Date DATE NOT NULL,
    CheckIn DATETIME2,
    CheckOut DATETIME2,
    WorkHours DECIMAL(5,2) DEFAULT 0,
    OvertimeHours DECIMAL(5,2) DEFAULT 0,
    BreakHours DECIMAL(5,2) DEFAULT 0,
    Status INT NOT NULL, -- 1=Present, 2=Absent, 3=OnLeave, 4=Holiday, etc.
    ShiftID INT,
    Remarks NVARCHAR(500),
    IsManualEntry BIT DEFAULT 0,
    IsLate BIT DEFAULT 0,
    IsEarlyDeparture BIT DEFAULT 0,
    LateMinutes INT DEFAULT 0,
    BiometricDeviceID NVARCHAR(50),
    CreatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    CreatedBy INT,
    UpdatedAt DATETIME2,
    UpdatedBy INT,
    FOREIGN KEY (EmployeeID) REFERENCES Employees(EmployeeID),
    FOREIGN KEY (ShiftID) REFERENCES Shifts(ShiftID)
);

-- Create composite index for efficient queries
CREATE UNIQUE INDEX IX_Attendance_Employee_Date ON Attendance(EmployeeID, Date);

-- ============================================================================
-- LEAVE MANAGEMENT TABLES
-- ============================================================================

-- Leave Types Table
CREATE TABLE LeaveTypes (
    LeaveTypeID INT IDENTITY(1,1) PRIMARY KEY,
    LeaveTypeName NVARCHAR(50) NOT NULL,
    LeaveCode NVARCHAR(20),
    Description NVARCHAR(500),
    MaxDaysPerYear INT NOT NULL,
    RequiresApproval BIT DEFAULT 1,
    RequiresDocumentation BIT DEFAULT 0,
    IsPaid BIT DEFAULT 1,
    AllowNegativeBalance BIT DEFAULT 0,
    CarryForward BIT DEFAULT 0,
    MaxCarryForwardDays INT DEFAULT 0,
    MinDaysNotice INT DEFAULT 1,
    IsActive BIT DEFAULT 1,
    CreatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    CreatedBy INT,
    UpdatedAt DATETIME2,
    UpdatedBy INT
);

-- Leave Balances Table
CREATE TABLE LeaveBalances (
    LeaveBalanceID INT IDENTITY(1,1) PRIMARY KEY,
    EmployeeID INT NOT NULL,
    LeaveTypeID INT NOT NULL,
    Year INT NOT NULL,
    TotalEntitlement DECIMAL(5,2) NOT NULL,
    Used DECIMAL(5,2) DEFAULT 0,
    Available DECIMAL(5,2) NOT NULL,
    CarriedForward DECIMAL(5,2) DEFAULT 0,
    CreatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    UpdatedAt DATETIME2,
    FOREIGN KEY (EmployeeID) REFERENCES Employees(EmployeeID),
    FOREIGN KEY (LeaveTypeID) REFERENCES LeaveTypes(LeaveTypeID)
);

-- Leave Applications Table
CREATE TABLE LeaveApplications (
    LeaveApplicationID INT IDENTITY(1,1) PRIMARY KEY,
    EmployeeID INT NOT NULL,
    LeaveTypeID INT NOT NULL,
    FromDate DATE NOT NULL,
    ToDate DATE NOT NULL,
    Days DECIMAL(5,2) NOT NULL,
    Reason NVARCHAR(1000) NOT NULL,
    Status INT NOT NULL, -- 1=Pending, 2=Approved, 3=Rejected, 4=Cancelled, etc.
    ApprovedBy INT,
    ApprovedDate DATETIME2,
    ApproverComments NVARCHAR(500),
    DocumentUrl NVARCHAR(500),
    ContactDuringLeave NVARCHAR(20),
    AddressDuringLeave NVARCHAR(500),
    IsHalfDay BIT DEFAULT 0,
    HalfDaySession NVARCHAR(20),
    IsCompensatoryOff BIT DEFAULT 0,
    CompensatoryOffDate DATE,
    CreatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    UpdatedAt DATETIME2,
    FOREIGN KEY (EmployeeID) REFERENCES Employees(EmployeeID),
    FOREIGN KEY (LeaveTypeID) REFERENCES LeaveTypes(LeaveTypeID),
    FOREIGN KEY (ApprovedBy) REFERENCES Employees(EmployeeID)
);

-- Create index for performance
CREATE INDEX IX_LeaveApplications_Employee_Status ON LeaveApplications(EmployeeID, Status);

-- ============================================================================
-- PAYROLL TABLES
-- ============================================================================

-- Pay Periods Table
CREATE TABLE PayPeriods (
    PayPeriodID INT IDENTITY(1,1) PRIMARY KEY,
    PeriodName NVARCHAR(50) NOT NULL,
    StartDate DATE NOT NULL,
    EndDate DATE NOT NULL,
    PaymentDate DATE NOT NULL,
    Status INT NOT NULL, -- 1=Open, 2=Processing, 3=Closed
    Year INT NOT NULL,
    Month INT NOT NULL,
    IsClosed BIT DEFAULT 0,
    ClosedDate DATETIME2,
    ClosedBy INT,
    CreatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    CreatedBy INT,
    UpdatedAt DATETIME2,
    UpdatedBy INT
);

-- Payroll Records Table
CREATE TABLE PayrollRecords (
    PayrollID INT IDENTITY(1,1) PRIMARY KEY,
    EmployeeID INT NOT NULL,
    PayPeriodID INT NOT NULL,
    BasicSalary DECIMAL(18,2) NOT NULL,
    HRA DECIMAL(18,2) DEFAULT 0,
    TransportAllowance DECIMAL(18,2) DEFAULT 0,
    MedicalAllowance DECIMAL(18,2) DEFAULT 0,
    SpecialAllowance DECIMAL(18,2) DEFAULT 0,
    OtherAllowances DECIMAL(18,2) DEFAULT 0,
    OvertimePay DECIMAL(18,2) DEFAULT 0,
    Bonus DECIMAL(18,2) DEFAULT 0,
    Commission DECIMAL(18,2) DEFAULT 0,
    GrossSalary DECIMAL(18,2) NOT NULL,
    FederalTax DECIMAL(18,2) DEFAULT 0,
    StateTax DECIMAL(18,2) DEFAULT 0,
    LocalTax DECIMAL(18,2) DEFAULT 0,
    SocialSecurityTax DECIMAL(18,2) DEFAULT 0,
    MedicareTax DECIMAL(18,2) DEFAULT 0,
    ProvidentFund DECIMAL(18,2) DEFAULT 0,
    HealthInsurance DECIMAL(18,2) DEFAULT 0,
    LoanDeduction DECIMAL(18,2) DEFAULT 0,
    OtherDeductions DECIMAL(18,2) DEFAULT 0,
    TotalTaxDeductions DECIMAL(18,2) NOT NULL,
    TotalOtherDeductions DECIMAL(18,2) NOT NULL,
    NetSalary DECIMAL(18,2) NOT NULL,
    Status INT NOT NULL, -- 1=Draft, 2=PendingApproval, 3=Approved, 4=Processed, 5=Disbursed, etc.
    PaymentMethod NVARCHAR(50) DEFAULT 'Bank Transfer',
    BankAccountNumber NVARCHAR(50),
    PaymentReference NVARCHAR(100),
    ProcessedDate DATETIME2,
    ProcessedBy INT,
    DisbursedDate DATETIME2,
    PayslipUrl NVARCHAR(500),
    Remarks NVARCHAR(1000),
    CreatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    CreatedBy INT,
    UpdatedAt DATETIME2,
    UpdatedBy INT,
    FOREIGN KEY (EmployeeID) REFERENCES Employees(EmployeeID),
    FOREIGN KEY (PayPeriodID) REFERENCES PayPeriods(PayPeriodID)
);

-- Create composite index
CREATE INDEX IX_PayrollRecords_Employee_PayPeriod ON PayrollRecords(EmployeeID, PayPeriodID);
CREATE INDEX IX_PayrollRecords_Status ON PayrollRecords(Status);

-- Payroll Components Table
CREATE TABLE PayrollComponents (
    ComponentID INT IDENTITY(1,1) PRIMARY KEY,
    PayrollID INT NOT NULL,
    ComponentName NVARCHAR(50) NOT NULL,
    ComponentType INT NOT NULL, -- 1=Earning, 2=Deduction, 3=Tax
    Amount DECIMAL(18,2) NOT NULL,
    Description NVARCHAR(200),
    FOREIGN KEY (PayrollID) REFERENCES PayrollRecords(PayrollID) ON DELETE CASCADE
);

-- ============================================================================
-- PERFORMANCE MANAGEMENT TABLES
-- ============================================================================

-- Performance Reviews Table
CREATE TABLE PerformanceReviews (
    ReviewID INT IDENTITY(1,1) PRIMARY KEY,
    EmployeeID INT NOT NULL,
    ReviewerID INT NOT NULL,
    ReviewPeriodID INT NOT NULL,
    ReviewDate DATE NOT NULL,
    OverallRating INT NOT NULL, -- 1=Unsatisfactory, 2=NeedsImprovement, 3=MeetsExpectations, 4=ExceedsExpectations, 5=Outstanding
    Strengths NVARCHAR(2000),
    AreasForImprovement NVARCHAR(2000),
    Goals NVARCHAR(2000),
    ReviewerComments NVARCHAR(2000),
    EmployeeComments NVARCHAR(2000),
    Status INT NOT NULL, -- 1=Draft, 2=Submitted, 3=Acknowledged, 4=Completed
    EmployeeAcknowledgedDate DATETIME2,
    CreatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    UpdatedAt DATETIME2,
    FOREIGN KEY (EmployeeID) REFERENCES Employees(EmployeeID),
    FOREIGN KEY (ReviewerID) REFERENCES Employees(EmployeeID)
);

-- ============================================================================
-- TRAINING MANAGEMENT TABLES
-- ============================================================================

-- Training Courses Table
CREATE TABLE TrainingCourses (
    TrainingCourseID INT IDENTITY(1,1) PRIMARY KEY,
    CourseName NVARCHAR(200) NOT NULL,
    Description NVARCHAR(1000),
    Provider NVARCHAR(100),
    DurationHours INT,
    Cost DECIMAL(18,2),
    IsActive BIT DEFAULT 1,
    CreatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    UpdatedAt DATETIME2
);

-- Training Records Table
CREATE TABLE TrainingRecords (
    TrainingRecordID INT IDENTITY(1,1) PRIMARY KEY,
    EmployeeID INT NOT NULL,
    TrainingCourseID INT NOT NULL,
    EnrollmentDate DATE NOT NULL,
    CompletionDate DATE,
    Status INT NOT NULL, -- 1=Enrolled, 2=InProgress, 3=Completed, 4=Failed, 5=Cancelled
    Score INT,
    CertificateUrl NVARCHAR(500),
    Feedback NVARCHAR(1000),
    CreatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    UpdatedAt DATETIME2,
    FOREIGN KEY (EmployeeID) REFERENCES Employees(EmployeeID),
    FOREIGN KEY (TrainingCourseID) REFERENCES TrainingCourses(TrainingCourseID)
);

-- ============================================================================
-- SAMPLE DATA INSERTION
-- ============================================================================

-- Insert Locations
INSERT INTO Locations (LocationName, LocationCode, City, State, Country, IsHeadOffice, IsActive)
VALUES 
('Headquarters', 'HQ', 'New York', 'NY', 'USA', 1, 1),
('West Coast Office', 'WC', 'San Francisco', 'CA', 'USA', 0, 1),
('European Office', 'EU', 'London', NULL, 'UK', 0, 1);

-- Insert Departments
INSERT INTO Departments (DepartmentName, DepartmentCode, Description, IsActive)
VALUES 
('Information Technology', 'IT', 'IT and Technology Services', 1),
('Human Resources', 'HR', 'Human Resources Management', 1),
('Finance', 'FIN', 'Finance and Accounting', 1),
('Sales', 'SALES', 'Sales and Business Development', 1),
('Marketing', 'MKT', 'Marketing and Communications', 1);

-- Insert Designations
INSERT INTO Designations (Title, Level, IsActive)
VALUES 
('Chief Executive Officer', 1, 1),
('Vice President', 2, 1),
('Director', 3, 1),
('Manager', 4, 1),
('Senior Developer', 5, 1),
('Developer', 6, 1),
('Junior Developer', 7, 1);

-- Insert Shifts
INSERT INTO Shifts (ShiftName, ShiftCode, StartTime, EndTime, WorkHours, IsActive)
VALUES 
('General Shift', 'GEN', '09:00:00', '18:00:00', 8.0, 1),
('Morning Shift', 'MRN', '06:00:00', '15:00:00', 8.0, 1),
('Night Shift', 'NGT', '22:00:00', '07:00:00', 8.0, 1);

-- Insert Leave Types
INSERT INTO LeaveTypes (LeaveTypeName, LeaveCode, MaxDaysPerYear, RequiresApproval, IsPaid, CarryForward, MaxCarryForwardDays, IsActive)
VALUES 
('Annual Leave', 'AL', 20, 1, 1, 1, 5, 1),
('Sick Leave', 'SL', 10, 1, 1, 0, 0, 1),
('Maternity Leave', 'ML', 90, 1, 1, 0, 0, 1),
('Paternity Leave', 'PL', 10, 1, 1, 0, 0, 1),
('Casual Leave', 'CL', 7, 1, 1, 0, 0, 1);

-- Insert Sample Employee (System Administrator)
INSERT INTO Employees (EmployeeCode, FirstName, LastName, Email, Phone, DateOfBirth, Gender, HireDate, EmploymentType, Status, DepartmentID, DesignationID)
VALUES ('EMP-001', 'System', 'Administrator', 'admin@company.com', '+1-555-0100', '1980-01-01', 'Male', '2018-01-01', 1, 1, 1, 1);

GO

PRINT 'Database schema created successfully!';
PRINT 'Total tables created: 21';
PRINT 'Sample data inserted: 5 locations, 5 departments, 7 designations, 3 shifts, 5 leave types, 1 employee';
GO
