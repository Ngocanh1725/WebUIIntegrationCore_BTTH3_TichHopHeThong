using WebUIIntegrationCore.Hubs;   // Thêm dòng này để dùng ProductHub

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorPages();
builder.Services.AddSignalR();                    // Đăng ký SignalR

// Nếu muốn cấu hình SignalR chi tiết hơn (tùy chọn)
builder.Services.AddSignalR(options =>
{
    options.EnableDetailedErrors = true;          // Hiển thị lỗi chi tiết khi debug
    options.MaximumReceiveMessageSize = 102400;   // Tăng giới hạn kích thước message (bytes)
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();

// Map Razor Pages
app.MapRazorPages();

// Map SignalR Hub - Đây là dòng quan trọng nhất
app.MapHub<ProductHub>("/productHub");
app.Run();

