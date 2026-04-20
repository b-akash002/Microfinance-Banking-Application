# Bank Application - Quick Start Guide

## Prerequisites
- .NET 9.0 SDK installed
- SQL Server Express or SQL Server installed
- Visual Studio 2022 or VS Code
- Git (optional)

## Setup Instructions

### 1. Database Setup

**Execute the database script:**
```bash
# Using SQL Server Management Studio (SSMS):
# 1. Open DatabaseSetup.sql
# 2. Connect to your SQL Server
# 3. Execute all statements

# Or using sqlcmd:
sqlcmd -S YOUR_SERVER_NAME -U sa -P YOUR_PASSWORD -i DatabaseSetup.sql
```

**Update Connection String:** 
Edit `appsettings.json`:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=YOUR_SERVER_NAME;Database=BankAppDb;User Id=sa;Password=YOUR_PASSWORD;"
  }
}
```

### 2. Build and Run

```bash
# Navigate to project directory
cd "d:\Bank Application\src\BankApp"

# Restore dependencies
dotnet restore

# Build project
dotnet build

# Run application
dotnet run

# Application will be available at:
# https://localhost:5001 or http://localhost:5000
```

### 3. Create Initial Employee Records (Optional)

Execute in SQL Server:
```sql
INSERT INTO Employees (Name, Username, PasswordHash, Phone, Email, Role, EMPId, IsSM, IsBM, IsBCM, CreatedAt)
VALUES 
('Rajesh Kumar', 'sm1', HASHBYTES('SHA2_256', 'password123'), '9876543210', 'sm1@bank.com', 'SM', 'SM001', 1, 0, 0, GETUTCDATE()),
('Vikram Singh', 'bm1', HASHBYTES('SHA2_256', 'password123'), '9123456789', 'bm1@bank.com', 'BM', 'BM001', 0, 1, 0, GETUTCDATE()),
('Priya Sharma', 'bcm1', HASHBYTES('SHA2_256', 'password123'), '9111223344', 'bcm1@bank.com', 'BCM', 'BCM001', 0, 0, 1, GETUTCDATE());
```

### 4. Login Credentials

**Test User 1 (SM - Sales Manager):**
- Username: `sm1`
- Password: `password123`
- Role: Can identify targets, form groups, submit loans

**Test User 2 (BM - Branch Manager):**
- Username: `bm1`
- Password: `password123`
- Role: Can approve targets, approve groups

**Test User 3 (BCM - Branch Compliance Manager):**
- Username: `bcm1`
- Password: `password123`
- Role: Final approval for loans, escalate arrears

---

## Application Workflow

### Step 1: Login
1. Go to `http://localhost:5000/Auth/Login`
2. Enter username and password
3. Select Login

### Step 2: View Dashboard
- Logged-in to `/Home/Index`
- See role-specific statistics
- View recent activities

### Step 3: SM - Identify a Target
1. Go to **Target** menu
2. Click **Create Target**
3. Fill in Target Information:
   - **Name:** "Ramesh Kumar"
   - **Spouse Name:** "Savitri Devi"
   - **Phone:** "9876543456"
   - **Email:** "ramesh@email.com"
   - **Address:** "Plot No. 123, Main Road"
   - **Village:** "Patna"
   - **Occupation:** "Farmer"
   - **Monthly Income:** "15000"
   - **Status:** "Active"
4. Click **Save Target**

### Step 4: BM - Approve Target
**Login as BM (bm1)**
1. Go to **Target** menu
2. Find the target you created
3. Click **Approve** button
4. Status changes to "Approved"

### Step 5: BCM - Final Approval (Optional)
**Login as BCM (bcm1)**
1. Go to **Target** menu
2. Click on target
3. Give final approval

### Step 6: Convert Target to Customer
1. Still in **Target** view
2. Click **Convert** button
3. Target is converted to Customer
4. New Customer record created

### Step 7: Form a Group
**Login as SM (sm1)**
1. Go to **Group** menu
2. Click **Create Group**
3. Fill Group Info:
   - **Group Name:** "Savitri Self Help Group"
   - **Village:** "Patna"
4. Click **Save**
5. Click **Add Members**
6. Select customer to add
7. Save members

### Step 8: Apply for Loan
1. Go to **Loan** menu
2. Click **Create Loan**
3. Select customer/group
4. Enter:
   - **Loan Amount:** 50,000
   - **Duration (months):** 24
   - **Interest Rate:** 12
5. EMI calculates automatically
6. Click **Submit for Approval**

### Step 9: BM - Approve Loan
**Login as BM (bm1)**
1. Go to **Loan** menu
2. Select pending loan
3. Click **Approve**

### Step 10: Disburse Loan
1. Click **Disburse** button
2. Funds transferred
3. Loan status: "Disbursed"

### Step 11: Record Payment
**Go to Payment menu**
1. Click **Record Payment**
2. Select Customer
3. Select Loan
4. Enter:
   - **Amount:** EMI amount (auto-filled)
   - **Payment Type:** "EMI"
   - **Reference:** "CHQ12345"
5. Click **Save**

### Step 12: Monitor Arrears
**Go to Arrear menu**
1. View pending arrears
2. Days overdue calculated automatically
3. For overdue payment:
   - Click **View**
   - Select resolution action
   - Mark as recovered/waived or escalate

### Step 13: Group Meeting
**Go to Group menu**
1. Click on group name
2. Click **Meeting**
3. View:
   - List of members
   - Monthly EMI per member
   - Total EMI to collect
   - Meeting date

---

## Key Features Demo

### Feature: EMI Calculation
- When loan is created: EMI = (Principal × Rate) / Duration
- Example: ₹50,000 at 12% for 24 months
- Monthly EMI ≈ ₹2,330

### Feature: Arrear Auto-Creation
- If EMI not paid by due date
- System creates arrear record
- Tracked separately for recovery

### Feature: Group Meetings
- All members and their EMIs shown
- Total collection target visible
- Track attendance and compliance

### Feature: Role-Based Access
- SM sees only their targets/customers/groups
- BM sees targets assigned to them
- BCM sees all for final approvals
- Admin sees everything

---

## Database Architecture

### Core Tables:
- **Employees** - Employee master with roles
- **Targets** - Potential customers (KYC)
- **Customers** - Approved targets (converted after loan approval)
- **Groups** - Group lending circles
- **Loans** - Loan applications and tracking
- **Payments** - Payment history
- **Arrears** - Overdue tracking
- **Accounts** - Customer accounts
- **Transactions** - Account transactions

---

## Troubleshooting

### Issue: Database Connection Error
**Solution:**
1. Check connection string in `appsettings.json`
2. Verify SQL Server is running
3. Ensure database exists: `SELECT * FROM DATABASES WHERE name = 'BankAppDb'`
4. Check firewall allows SQL Server port (1433)

### Issue: Login Failed
**Solution:**
1. Ensure employee records exist in database
2. Verify username and password match
3. Check database tables are created from script
4. Verify role fields (IsSM, IsBM, IsBCM) match user roles

### Issue: View Not Loading
**Solution:**
1. Check browser console for JavaScript errors
2. Verify jQuery libraries are loaded
3. Check Bootstrap CSS is loaded
4. Look at server logs for exceptions

### Issue: AJAX Calls Return 404
**Solution:**
1. Verify controller names match (e.g., `/Target/GetAll` for TargetController)
2. Check method names match [HttpGet] attributes
3. Verify authentication - user is logged in
4. Check firewall isn't blocking AJAX calls

---

## Common Commands

```bash
# Run with live reload
dotnet watch run

# Run specific configuration
dotnet run --configuration Debug

# Test connection
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "your_connection_string"

# View logs
# Check: Program.cs for logging configuration
```

---

## Next Steps

1. **Create test data:**
   - Add 5-10 targets
   - Form 2-3 groups
   - Create 3-4 loans
   - Record some payments

2. **Test complete workflow:**
   - Login as SM → Create target
   - Login as BM → Approve target
   - Convert to customer and create loan
   - Record payments and track arrears

3. **Verify reports:**
   - Check dashboard metrics
   - View monthly collections
   - List pending arrears

4. **Customize:**
   - Update colors in views
   - Add your organization logo
   - Customize dashboard welcome message
   - Add custom reports

---

## Support

For issues or questions:
1. Check error logs in console
2. Review database structure in SSMS
3. Verify all views are created
4. Test with simple workflows first
5. Check browser developer console (F12) for JavaScript errors

---

## Production Deployment

Before deploying to production:
1. ✅ Test all workflows with test data
2. ✅ Backup database
3. ✅ Review and update appsettings for production
4. ✅ Enable HTTPS
5. ✅ Set up email notifications
6. ✅ Configure logging
7. ✅ Set up database backups
8. ✅ Review security settings
9. ✅ Load test the application
10. ✅ Train users on the system