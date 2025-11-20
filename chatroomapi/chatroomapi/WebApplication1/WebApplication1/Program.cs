using ChatHubServer.Hubs;
using Microsoft.EntityFrameworkCore; // 引入 Entity Framework Core 命名空間
using WebApplication1.Models; // 引入您的 DbContext 所在命名空間，假設是 WebApplication1.Models

var builder = WebApplication.CreateBuilder(args);

// ===========================================
// 1. 服務註冊 (Services Configuration)
// ===========================================

// 【⭐⭐ 關鍵修復點：註冊 AppdbContext 服務到 DI 容器 ⭐⭐】
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

if (string.IsNullOrEmpty(connectionString))
{
    // 如果連線字串遺失，在開發環境中拋出錯誤提示。
    throw new InvalidOperationException("Connection string 'DefaultConnection' not found in appsettings.json.");
}

// 將 AppdbContext 註冊為 Scoped Service，並配置它使用 SQL Server
// 請注意：如果您的 AppdbContext 在 WebApplication1.Models 命名空間下，此處無需修改。
builder.Services.AddDbContext<AppdbContext>(options =>
{
    // 假設您使用 SQL Server，請替換成您實際使用的資料庫提供者 (e.g. UseSqlite, UseNpgsql)
    options.UseSqlServer(connectionString);
});

// 加入 Swagger：註冊服務
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// 加入 Controllers 和 SignalR
builder.Services.AddControllers();
builder.Services.AddSignalR();

// 設定 CORS：允許前端跨域存取
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
    {
        // 🚨 根據您的 Vue 實際運行埠號調整此處
        policy.WithOrigins("http://localhost:5173", "https://localhost:7020")
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials(); // 允許傳遞 Cookies, 認證資訊等
    });
});


var app = builder.Build();

// ===========================================
// 2. 中介軟體管道 (Middleware Pipeline)
// ===========================================

// 【重要修正！】啟用 Swagger
app.UseSwagger();
app.UseSwaggerUI();

// 設定 CORS 中介軟體
app.UseCors("AllowFrontend");

// 啟用路由
app.UseRouting();

// 啟用 Controller 端點
app.MapControllers();

// 映射 SignalR Hub
app.MapHub<ChatHub>("/chathub");


app.Run();
