// đây là hàm main 
using SV22T1080069.Admin;
using System.Globalization;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddHttpContextAccessor();              // đăng ký dịch vụ truy cập HttpContext, lấy đường dẫn vật lý wwwroot
builder.Services.AddControllersWithViews()
                .AddMvcOptions(options =>
                {
                    options.SuppressImplicitRequiredAttributeForNonNullableReferenceTypes = true;
                });

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")  // định nghĩa quy tắc Route , tham số có "?" có cũng được không cũng được 
    .WithStaticAssets();
// /{id?}/{subid?} 

// cấu hình định dạng dữ liệu 
var cultureInfo = new CultureInfo("vi-VN");
CultureInfo.DefaultThreadCurrentCulture = cultureInfo;
CultureInfo.DefaultThreadCurrentUICulture = cultureInfo;

// khỏi tạo cấu hình cho ApplicationContext
ApplicationContext.Configure(
    app.Services.GetRequiredService<IHttpContextAccessor>(),
    app.Services.GetRequiredService<IWebHostEnvironment>(),
    app.Configuration);

// Khởi tạo cấu hình cho tầng tác nghiệp - Business Layers
string connectionString = builder.Configuration.GetConnectionString("LiteCommerceDB") ?? throw new Exception("ConnectionString error");
SV22T1080069.BusinessLayers.Configuration.Initialize(connectionString);
app.Run();
