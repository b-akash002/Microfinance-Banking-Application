using BankApp.BLL;
using BankApp.BankDAL;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddSession();
builder.Services.AddScoped<DatabaseHelper>(sp => new DatabaseHelper(builder.Configuration.GetConnectionString("DefaultConnection")!));
builder.Services.AddScoped<CustomerRepository>();
builder.Services.AddScoped<AccountRepository>();
builder.Services.AddScoped<TransactionRepository>();
builder.Services.AddScoped<LoanRepository>();
builder.Services.AddScoped<ArrearRepository>();
builder.Services.AddScoped<UserRepository>();
builder.Services.AddScoped<EmployeeRepository>();
builder.Services.AddScoped<TargetRepository>();
builder.Services.AddScoped<GroupRepository>();
builder.Services.AddScoped<PaymentRepository>();
builder.Services.AddScoped<CustomerService>();
builder.Services.AddScoped<AccountService>();
builder.Services.AddScoped<TransactionService>();
builder.Services.AddScoped<LoanService>();
builder.Services.AddScoped<ArrearService>();
builder.Services.AddScoped<AuthService>();
builder.Services.AddScoped<TargetService>();
builder.Services.AddScoped<GroupService>();
builder.Services.AddScoped<PaymentService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();
app.UseSession();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Auth}/{action=Login}/{id?}")
    .WithStaticAssets();


app.Run();
