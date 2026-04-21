-- Create the bank application database and tables for SQL Server
-- Run this script in SQL Server Management Studio or Azure Data Studio.

IF DB_ID('BankAppDb') IS NOT NULL
BEGIN
    DROP DATABASE BankAppDb;
END
GO

CREATE DATABASE BankAppDb;
GO

USE BankAppDb;
GO

-- Employees Table (SM, BM, BCM)
CREATE TABLE Employees (
    EmployeeId INT IDENTITY(1,1) PRIMARY KEY,
    EmployeeCode NVARCHAR(50) NOT NULL UNIQUE,
    Name NVARCHAR(200) NOT NULL,
    Phone NVARCHAR(50) NOT NULL,
    Email NVARCHAR(200) NOT NULL,
    Department NVARCHAR(100) NOT NULL, -- Sales, Branch Management, Credit
    Designation NVARCHAR(100) NOT NULL, -- SM, BM, BCM
    Status NVARCHAR(50) NOT NULL DEFAULT 'Active', -- Active, Inactive
    Username NVARCHAR(100) NOT NULL UNIQUE,
    PasswordHash NVARCHAR(500) NOT NULL,
    CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    UpdatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME()
);
GO

-- Targets Table (Potential Clients)
CREATE TABLE Targets (
    TargetId INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(200) NOT NULL,
    SpouseName NVARCHAR(200) NULL,
    Phone NVARCHAR(50) NOT NULL,
    Address NVARCHAR(500) NOT NULL,
    Email NVARCHAR(200) NULL,
    OccupationType NVARCHAR(100) NOT NULL,
    MonthlyIncome DECIMAL(18,2) NOT NULL,
    Status NVARCHAR(50) NOT NULL DEFAULT 'Active', -- Active, ConvertedToClient, Inactive
    ConvertedCustomerId INT NULL,
    SMEmpId INT NOT NULL, -- SM who identified this target
    Village NVARCHAR(200) NOT NULL,
    CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    UpdatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    CONSTRAINT FK_Targets_Employees FOREIGN KEY (SMEmpId) REFERENCES Employees(EmployeeId)
);
GO

-- Groups Table (For Group Lending)
CREATE TABLE Groups (
    GroupId INT IDENTITY(1,1) PRIMARY KEY,
    GroupName NVARCHAR(200) NOT NULL,
    GroupCode NVARCHAR(50) NOT NULL UNIQUE,
    Village NVARCHAR(200) NOT NULL,
    SMEmpId INT NOT NULL, -- SM who created the group
    Status NVARCHAR(50) NOT NULL DEFAULT 'Active', -- Active, Inactive, Completed
    CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    UpdatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    CONSTRAINT FK_Groups_Employees FOREIGN KEY (SMEmpId) REFERENCES Employees(EmployeeId)
);
GO

-- Group Members Table
CREATE TABLE GroupMembers (
    GroupMemberId INT IDENTITY(1,1) PRIMARY KEY,
    GroupId INT NOT NULL,
    TargetId INT NOT NULL,
    IsLeader BIT NOT NULL DEFAULT 0,
    JoinedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    CONSTRAINT FK_GroupMembers_Groups FOREIGN KEY (GroupId) REFERENCES Groups(GroupId),
    CONSTRAINT FK_GroupMembers_Targets FOREIGN KEY (TargetId) REFERENCES Targets(TargetId)
);
GO

-- Customers Table (Approved Clients)
CREATE TABLE Customers (
    CustomerId INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(200) NOT NULL,
    Email NVARCHAR(200) NULL,
    Phone NVARCHAR(50) NULL,
    Address NVARCHAR(500) NULL,
    GroupId INT NULL,
    SMEmpId INT NOT NULL, -- SM who converted this customer
    BMEmpId INT NULL, -- BM who approved
    BCMEmpId INT NULL, -- BCM who approved
    Status NVARCHAR(50) NOT NULL DEFAULT 'Active', -- Active, Inactive, Defaulted
    CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    UpdatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    CONSTRAINT FK_Customers_Groups FOREIGN KEY (GroupId) REFERENCES Groups(GroupId),
    CONSTRAINT FK_Customers_SM FOREIGN KEY (SMEmpId) REFERENCES Employees(EmployeeId),
    CONSTRAINT FK_Customers_BM FOREIGN KEY (BMEmpId) REFERENCES Employees(EmployeeId),
    CONSTRAINT FK_Customers_BCM FOREIGN KEY (BCMEmpId) REFERENCES Employees(EmployeeId)
);
GO

-- Accounts Table
CREATE TABLE Accounts (
    AccountId INT IDENTITY(1,1) PRIMARY KEY,
    AccountNumber NVARCHAR(50) NOT NULL UNIQUE,
    AccountType NVARCHAR(100) NOT NULL,
    Balance DECIMAL(18,2) NOT NULL DEFAULT 0,
    CustomerId INT NOT NULL,
    CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    UpdatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    CONSTRAINT FK_Accounts_Customers FOREIGN KEY (CustomerId) REFERENCES Customers(CustomerId)
);
GO

-- Loans Table
CREATE TABLE Loans (
    LoanId INT IDENTITY(1,1) PRIMARY KEY,
    CustomerId INT NOT NULL,
    AccountId INT NOT NULL,
    LoanType NVARCHAR(50) NOT NULL, -- Personal, Business, Agricultural, MicroCredit
    Principal DECIMAL(18,2) NOT NULL,
    InterestRate DECIMAL(5,2) NOT NULL,
    TermMonths INT NOT NULL,
    Status NVARCHAR(50) NOT NULL DEFAULT 'Pending', -- Pending, Approved, Active, Closed, Defaulted
    Purpose NVARCHAR(500) NULL,
    ApprovedByBMEmpId INT NULL,
    ApprovedByBCMEmpId INT NULL,
    DisbursementDate DATETIME2 NULL,
    IsLoanClosed BIT NOT NULL DEFAULT 0, -- 0 = Open, 1 = Closed
    EMIsPaid INT NOT NULL DEFAULT 0, -- Total EMIs paid
    CurrentEMINumber INT NOT NULL DEFAULT 1, -- Next EMI to be collected (1, 2, 3...)
    EMIPaymentStatus INT NOT NULL DEFAULT 0, -- 0 = Miss/Pending, 1 = Paid on time
    CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    UpdatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    CONSTRAINT FK_Loans_Customers FOREIGN KEY (CustomerId) REFERENCES Customers(CustomerId),
    CONSTRAINT FK_Loans_Accounts FOREIGN KEY (AccountId) REFERENCES Accounts(AccountId),
    CONSTRAINT FK_Loans_BM FOREIGN KEY (ApprovedByBMEmpId) REFERENCES Employees(EmployeeId),
    CONSTRAINT FK_Loans_BCM FOREIGN KEY (ApprovedByBCMEmpId) REFERENCES Employees(EmployeeId)
);
GO

-- Loan Disbursements Table
CREATE TABLE LoanDisbursements (
    DisbursementId INT IDENTITY(1,1) PRIMARY KEY,
    LoanId INT NOT NULL,
    Amount DECIMAL(18,2) NOT NULL,
    DisbursementDate DATETIME2 NOT NULL,
    DisbursedByEmpId INT NOT NULL,
    Remarks NVARCHAR(500) NULL,
    CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    CONSTRAINT FK_LoanDisbursements_Loans FOREIGN KEY (LoanId) REFERENCES Loans(LoanId),
    CONSTRAINT FK_LoanDisbursements_Employees FOREIGN KEY (DisbursedByEmpId) REFERENCES Employees(EmployeeId)
);
GO

-- Payments Table (EMI Payments)
CREATE TABLE Payments (
    PaymentId INT IDENTITY(1,1) PRIMARY KEY,
    LoanId INT NOT NULL,
    CustomerId INT NOT NULL,
    Amount DECIMAL(18,2) NOT NULL,
    PaymentType NVARCHAR(50) NOT NULL, -- Cash, Bank Transfer, Cheque
    PaymentDate DATETIME2 NOT NULL,
    DueDate DATETIME2 NOT NULL,
    CollectedByEmpId INT NOT NULL,
    Status NVARCHAR(50) NOT NULL DEFAULT 'Paid', -- Paid, Pending, Overdue
    Remarks NVARCHAR(500) NULL,
    CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    CONSTRAINT FK_Payments_Loans FOREIGN KEY (LoanId) REFERENCES Loans(LoanId),
    CONSTRAINT FK_Payments_Customers FOREIGN KEY (CustomerId) REFERENCES Customers(CustomerId),
    CONSTRAINT FK_Payments_Employees FOREIGN KEY (CollectedByEmpId) REFERENCES Employees(EmployeeId)
);
GO

-- Arrears Table (Missed Payments)
CREATE TABLE Arrears (
    ArrearId INT IDENTITY(1,1) PRIMARY KEY,
    LoanId INT NOT NULL,
    CustomerId INT NOT NULL,
    PaymentId INT NULL, -- Reference to missed payment
    ArrearAmount DECIMAL(18,2) NOT NULL,
    ArrearType NVARCHAR(50) NOT NULL, -- EMI, Meeting, Both
    Status NVARCHAR(50) NOT NULL DEFAULT 'Active', -- Active, Resolved, WrittenOff
    ReportedByEmpId INT NOT NULL,
    ResolutionDate DATETIME2 NULL,
    Remarks NVARCHAR(500) NULL,
    CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    UpdatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    CONSTRAINT FK_Arrears_Loans FOREIGN KEY (LoanId) REFERENCES Loans(LoanId),
    CONSTRAINT FK_Arrears_Customers FOREIGN KEY (CustomerId) REFERENCES Customers(CustomerId),
    CONSTRAINT FK_Arrears_Payments FOREIGN KEY (PaymentId) REFERENCES Payments(PaymentId),
    CONSTRAINT FK_Arrears_Employees FOREIGN KEY (ReportedByEmpId) REFERENCES Employees(EmployeeId)
);
GO

-- Group Meetings Table
CREATE TABLE GroupMeetings (
    MeetingId INT IDENTITY(1,1) PRIMARY KEY,
    GroupId INT NOT NULL,
    MeetingDate DATETIME2 NOT NULL,
    ScheduledByEmpId INT NOT NULL,
    Status NVARCHAR(50) NOT NULL DEFAULT 'Scheduled', -- Scheduled, Completed, Cancelled
    AttendanceCount INT NULL,
    TotalMembers INT NOT NULL,
    Remarks NVARCHAR(500) NULL,
    CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    CONSTRAINT FK_GroupMeetings_Groups FOREIGN KEY (GroupId) REFERENCES Groups(GroupId),
    CONSTRAINT FK_GroupMeetings_Employees FOREIGN KEY (ScheduledByEmpId) REFERENCES Employees(EmployeeId)
);
GO

-- Meeting Attendance Table
CREATE TABLE MeetingAttendance (
    AttendanceId INT IDENTITY(1,1) PRIMARY KEY,
    MeetingId INT NOT NULL,
    CustomerId INT NOT NULL,
    IsPresent BIT NOT NULL DEFAULT 0,
    Remarks NVARCHAR(500) NULL,
    CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    CONSTRAINT FK_MeetingAttendance_Meetings FOREIGN KEY (MeetingId) REFERENCES GroupMeetings(MeetingId),
    CONSTRAINT FK_MeetingAttendance_Customers FOREIGN KEY (CustomerId) REFERENCES Customers(CustomerId)
);
GO

-- Transactions Table
CREATE TABLE Transactions (
    TransactionId INT IDENTITY(1,1) PRIMARY KEY,
    AccountId INT NOT NULL,
    Amount DECIMAL(18,2) NOT NULL,
    TransactionType NVARCHAR(50) NOT NULL,
    Description NVARCHAR(500) NULL,
    PaymentId INT NULL,
    CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    UpdatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    CONSTRAINT FK_Transactions_Accounts FOREIGN KEY (AccountId) REFERENCES Accounts(AccountId),
    CONSTRAINT FK_Transactions_Payments FOREIGN KEY (PaymentId) REFERENCES Payments(PaymentId)
);
GO

-- Insert default admin user
INSERT INTO Employees (EmployeeCode, Name, Phone, Email, Department, Designation, Status, Username, PasswordHash)
VALUES ('ADMIN001', 'System Administrator', '0000000000', 'admin@bankapp.com', 'Administration', 'Admin', 'Active', 'admin', '8c6976e5b5410415bde908bd4dee15dfb167a9c873fc4bb8a81f6f2ab448a918');
GO

-- Insert sample SM, BM, BCM
INSERT INTO Employees (EmployeeCode, Name, Phone, Email, Department, Designation, Status, Username, PasswordHash) VALUES
('SM001', 'Rajesh Kumar', '9876543210', 'rajesh.sm@bankapp.com', 'Sales', 'SM', 'Active', 'sm001', '8c6976e5b5410415bde908bd4dee15dfb167a9c873fc4bb8a81f6f2ab448a918'),
('BM001', 'Priya Sharma', '9123456780', 'priya.bm@bankapp.com', 'Branch Management', 'BM', 'Active', 'bm001', '8c6976e5b5410415bde908bd4dee15dfb167a9c873fc4bb8a81f6f2ab448a918'),
('BCM001', 'Amit Singh', '9988776655', 'amit.bcm@bankapp.com', 'Credit', 'BCM', 'Active', 'bcm001', '8c6976e5b5410415bde908bd4dee15dfb167a9c873fc4bb8a81f6f2ab448a918');
GO

-- Create indexes for better performance
CREATE INDEX IX_Targets_SMEmpId ON Targets(SMEmpId);
CREATE INDEX IX_Customers_GroupId ON Customers(GroupId);
CREATE INDEX IX_Loans_CustomerId ON Loans(CustomerId);
CREATE INDEX IX_Payments_LoanId ON Payments(LoanId);
CREATE INDEX IX_Arrears_LoanId ON Arrears(LoanId);
CREATE INDEX IX_GroupMeetings_GroupId ON GroupMeetings(GroupId);
GO

CREATE TABLE IF NOT EXISTS Loans (
    LoanId INT IDENTITY(1,1) PRIMARY KEY,
    CustomerId INT NOT NULL,
    AccountId INT NOT NULL,
    Principal DECIMAL(18,2) NOT NULL,
    InterestRate DECIMAL(5,2) NOT NULL,
    TermMonths INT NOT NULL,
    Status NVARCHAR(50) NOT NULL DEFAULT 'Pending',
    CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    UpdatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    CONSTRAINT FK_Loans_Customers FOREIGN KEY (CustomerId) REFERENCES Customers(CustomerId),
    CONSTRAINT FK_Loans_Accounts FOREIGN KEY (AccountId) REFERENCES Accounts(AccountId)
);
GO

CREATE TABLE IF NOT EXISTS Arrears (
    ArrearId INT IDENTITY(1,1) PRIMARY KEY,
    LoanId INT NOT NULL,
    AccountId INT NOT NULL,
    AmountDue DECIMAL(18,2) NOT NULL,
    DueDate DATETIME2 NOT NULL,
    IsRecovered BIT NOT NULL DEFAULT 0,
    CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    UpdatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    CONSTRAINT FK_Arrears_Loans FOREIGN KEY (LoanId) REFERENCES Loans(LoanId),
    CONSTRAINT FK_Arrears_Accounts FOREIGN KEY (AccountId) REFERENCES Accounts(AccountId)
);
GO

CREATE TABLE IF NOT EXISTS Users (
    UserId INT IDENTITY(1,1) PRIMARY KEY,
    Username NVARCHAR(100) NOT NULL UNIQUE,
    PasswordHash NVARCHAR(500) NOT NULL,
    Role NVARCHAR(100) NOT NULL DEFAULT 'Customer',
    CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    UpdatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME()
);
GO

-- Stored Procedures

-- Customers
CREATE PROCEDURE sp_InsertCustomer
    @Name NVARCHAR(200),
    @Email NVARCHAR(200),
    @Phone NVARCHAR(50),
    @Address NVARCHAR(500)
AS
BEGIN
    INSERT INTO Customers (Name, Email, Phone, Address) VALUES (@Name, @Email, @Phone, @Address);
END
GO

CREATE PROCEDURE sp_UpdateCustomer
    @CustomerId INT,
    @Name NVARCHAR(200),
    @Email NVARCHAR(200),
    @Phone NVARCHAR(50),
    @Address NVARCHAR(500)
AS
BEGIN
    UPDATE Customers SET Name = @Name, Email = @Email, Phone = @Phone, Address = @Address, UpdatedAt = SYSUTCDATETIME() WHERE CustomerId = @CustomerId;
END
GO

-- Accounts
CREATE PROCEDURE sp_InsertAccount
    @AccountNumber NVARCHAR(50),
    @AccountType NVARCHAR(100),
    @Balance DECIMAL(18,2),
    @CustomerId INT
AS
BEGIN
    INSERT INTO Accounts (AccountNumber, AccountType, Balance, CustomerId) VALUES (@AccountNumber, @AccountType, @Balance, @CustomerId);
END
GO

CREATE PROCEDURE sp_UpdateAccount
    @AccountId INT,
    @AccountNumber NVARCHAR(50),
    @AccountType NVARCHAR(100),
    @Balance DECIMAL(18,2),
    @CustomerId INT
AS
BEGIN
    UPDATE Accounts SET AccountNumber = @AccountNumber, AccountType = @AccountType, Balance = @Balance, CustomerId = @CustomerId, UpdatedAt = SYSUTCDATETIME() WHERE AccountId = @AccountId;
END
GO

-- Transactions
CREATE PROCEDURE sp_InsertTransaction
    @AccountId INT,
    @Amount DECIMAL(18,2),
    @TransactionType NVARCHAR(50),
    @Description NVARCHAR(500)
AS
BEGIN
    INSERT INTO Transactions (AccountId, Amount, TransactionType, Description) VALUES (@AccountId, @Amount, @TransactionType, @Description);
END
GO

-- Loans
CREATE PROCEDURE sp_InsertLoan
    @CustomerId INT,
    @AccountId INT,
    @Principal DECIMAL(18,2),
    @InterestRate DECIMAL(5,2),
    @TermMonths INT,
    @Status NVARCHAR(50)
AS
BEGIN
    INSERT INTO Loans (CustomerId, AccountId, Principal, InterestRate, TermMonths, Status) VALUES (@CustomerId, @AccountId, @Principal, @InterestRate, @TermMonths, @Status);
END
GO

CREATE PROCEDURE sp_UpdateLoan
    @LoanId INT,
    @CustomerId INT,
    @AccountId INT,
    @Principal DECIMAL(18,2),
    @InterestRate DECIMAL(5,2),
    @TermMonths INT,
    @Status NVARCHAR(50)
AS
BEGIN
    UPDATE Loans SET CustomerId = @CustomerId, AccountId = @AccountId, Principal = @Principal, InterestRate = @InterestRate, TermMonths = @TermMonths, Status = @Status, UpdatedAt = SYSUTCDATETIME() WHERE LoanId = @LoanId;
END
GO

-- Arrears
CREATE PROCEDURE sp_InsertArrear
    @LoanId INT,
    @AccountId INT,
    @AmountDue DECIMAL(18,2),
    @DueDate DATETIME2,
    @IsRecovered BIT
AS
BEGIN
    INSERT INTO Arrears (LoanId, AccountId, AmountDue, DueDate, IsRecovered) VALUES (@LoanId, @AccountId, @AmountDue, @DueDate, @IsRecovered);
END
GO

-- Employees
CREATE PROCEDURE sp_GetEmployeeByUsername
    @Username NVARCHAR(100)
AS
BEGIN
    SELECT EmployeeId, Name, Username, PasswordHash, Designation, Status, CreatedAt, UpdatedAt
    FROM Employees
    WHERE Username = @Username AND Status = 'Active';
END
GO

CREATE PROCEDURE sp_GetAllEmployees
AS
BEGIN
    SELECT EmployeeId, Name, Username, Designation, Status, CreatedAt, UpdatedAt
    FROM Employees
    WHERE Status = 'Active'
    ORDER BY CreatedAt DESC;
END
GO

CREATE PROCEDURE sp_InsertEmployee
    @EmployeeCode NVARCHAR(50),
    @Name NVARCHAR(200),
    @Phone NVARCHAR(50),
    @Email NVARCHAR(200),
    @Department NVARCHAR(100),
    @Designation NVARCHAR(100),
    @Username NVARCHAR(100),
    @PasswordHash NVARCHAR(500)
AS
BEGIN
    INSERT INTO Employees (EmployeeCode, Name, Phone, Email, Department, Designation, Username, PasswordHash)
    VALUES (@EmployeeCode, @Name, @Phone, @Email, @Department, @Designation, @Username, @PasswordHash);
END
GO

CREATE PROCEDURE sp_UpdateEmployee
    @EmployeeId INT,
    @Name NVARCHAR(200),
    @Phone NVARCHAR(50),
    @Email NVARCHAR(200),
    @Department NVARCHAR(100),
    @Designation NVARCHAR(100),
    @Username NVARCHAR(100)
AS
BEGIN
    UPDATE Employees SET Name = @Name, Phone = @Phone, Email = @Email, Department = @Department, Designation = @Designation, Username = @Username, UpdatedAt = SYSUTCDATETIME()
    WHERE EmployeeId = @EmployeeId;
END
GO

CREATE PROCEDURE sp_ChangeEmployeePassword
    @EmployeeId INT,
    @PasswordHash NVARCHAR(500)
AS
BEGIN
    UPDATE Employees SET PasswordHash = @PasswordHash, UpdatedAt = SYSUTCDATETIME()
    WHERE EmployeeId = @EmployeeId;
END
GO

-- Targets
CREATE PROCEDURE sp_GetAllTargets
AS
BEGIN
    SELECT TargetId, Name, SpouseName, Phone, Address, Email, OccupationType, MonthlyIncome, Status, ConvertedCustomerId, SMEmpId, Village, CreatedAt, UpdatedAt
    FROM Targets;
END
GO

CREATE PROCEDURE sp_GetTargetById
    @TargetId INT
AS
BEGIN
    SELECT TargetId, Name, SpouseName, Phone, Address, Email, OccupationType, MonthlyIncome, Status, ConvertedCustomerId, SMEmpId, Village, CreatedAt, UpdatedAt
    FROM Targets WHERE TargetId = @TargetId;
END
GO

CREATE PROCEDURE sp_InsertTarget
    @Name NVARCHAR(200),
    @SpouseName NVARCHAR(200),
    @Phone NVARCHAR(50),
    @Address NVARCHAR(500),
    @Email NVARCHAR(200),
    @OccupationType NVARCHAR(100),
    @MonthlyIncome DECIMAL(18,2),
    @SMEmpId INT,
    @Village NVARCHAR(200)
AS
BEGIN
    INSERT INTO Targets (Name, SpouseName, Phone, Address, Email, OccupationType, MonthlyIncome, SMEmpId, Village)
    VALUES (@Name, @SpouseName, @Phone, @Address, @Email, @OccupationType, @MonthlyIncome, @SMEmpId, @Village);
END
GO

CREATE PROCEDURE sp_UpdateTarget
    @TargetId INT,
    @Name NVARCHAR(200),
    @SpouseName NVARCHAR(200),
    @Phone NVARCHAR(50),
    @Address NVARCHAR(500),
    @Email NVARCHAR(200),
    @OccupationType NVARCHAR(100),
    @MonthlyIncome DECIMAL(18,2),
    @Status NVARCHAR(50),
    @Village NVARCHAR(200)
AS
BEGIN
    UPDATE Targets SET Name = @Name, SpouseName = @SpouseName, Phone = @Phone, Address = @Address, Email = @Email, OccupationType = @OccupationType, MonthlyIncome = @MonthlyIncome, Status = @Status, Village = @Village, UpdatedAt = SYSUTCDATETIME()
    WHERE TargetId = @TargetId;
END
GO

CREATE PROCEDURE sp_DeleteTarget
    @TargetId INT
AS
BEGIN
    DELETE FROM Targets WHERE TargetId = @TargetId;
END
GO

CREATE PROCEDURE sp_UpdateArrear
    @ArrearId INT,
    @LoanId INT,
    @AccountId INT,
    @AmountDue DECIMAL(18,2),
    @DueDate DATETIME2,
    @IsRecovered BIT
AS
BEGIN
    UPDATE Arrears SET LoanId = @LoanId, AccountId = @AccountId, AmountDue = @AmountDue, DueDate = @DueDate, IsRecovered = @IsRecovered, UpdatedAt = SYSUTCDATETIME() WHERE ArrearId = @ArrearId;
END
GO

-- Targets
CREATE PROCEDURE sp_InsertTarget
    @Name NVARCHAR(200),
    @SpouseName NVARCHAR(200),
    @Phone NVARCHAR(50),
    @Address NVARCHAR(500),
    @Email NVARCHAR(200),
    @OccupationType NVARCHAR(100),
    @MonthlyIncome DECIMAL(18,2),
    @Status NVARCHAR(50),
    @ConvertedCustomerId INT,
    @SMEmpId INT,
    @Village NVARCHAR(200),
    @CreatedAt DATETIME2,
    @UpdatedAt DATETIME2
AS
BEGIN
    INSERT INTO Targets (Name, SpouseName, Phone, Address, Email, OccupationType, MonthlyIncome, Status, ConvertedCustomerId, SMEmpId, Village, CreatedAt, UpdatedAt)
    VALUES (@Name, @SpouseName, @Phone, @Address, @Email, @OccupationType, @MonthlyIncome, @Status, @ConvertedCustomerId, @SMEmpId, @Village, @CreatedAt, @UpdatedAt);
END
GO

-- Users
CREATE PROCEDURE sp_InsertUser
    @Username NVARCHAR(100),
    @PasswordHash NVARCHAR(500),
    @Role NVARCHAR(100)
AS
BEGIN
    INSERT INTO Users (Username, PasswordHash, Role) VALUES (@Username, @PasswordHash, @Role);
END
GO

CREATE PROCEDURE sp_UpdateUser
    @UserId INT,
    @Username NVARCHAR(100),
    @PasswordHash NVARCHAR(500),
    @Role NVARCHAR(100)
AS
BEGIN
    UPDATE Users SET Username = @Username, PasswordHash = @PasswordHash, Role = @Role, UpdatedAt = SYSUTCDATETIME() WHERE UserId = @UserId;
END
GO
