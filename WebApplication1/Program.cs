using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));
builder.Services.AddDatabaseDeveloperPageExceptionFilter();

builder.Services.AddDefaultIdentity<IdentityUser>(options => options.SignIn.RequireConfirmedAccount = true)
    .AddEntityFrameworkStores<ApplicationDbContext>();
builder.Services.AddControllersWithViews();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseMigrationsEndPoint();
}
else
{//Home找不到就會去Shared資料夾找
    //只有非開發環境才顯示使用者端錯誤訊息
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

//明管1
app.UseHttpsRedirection();
//明管2
app.UseStaticFiles();//檔案上傳、圖檔、等等預設存放資料夾(網站根目錄)
//明管3
app.UseRouting(); // URL Routing / URL Rewriting(隱藏重要訊息)
//明管4
app.UseAuthorization();//啟用權限管制(Authenticate(先身分驗證)-->Authorize)
//定義routing規則
app.MapControllerRoute(
    name: "default",
    //預設路由規則
    pattern: "{controller=Home}/{action=Index}/{id?}");
app.MapRazorPages();

app.Run();
