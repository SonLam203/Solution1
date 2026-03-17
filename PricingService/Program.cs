using Steeltoe.Discovery.Client;
using Steeltoe.Discovery.Eureka; // Thêm dòng này

var builder = WebApplication.CreateBuilder(args);

// Thêm dịch vụ Discovery
builder.Services.AddDiscoveryClient(builder.Configuration);

builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(Program).Assembly));

var app = builder.Build();

// Không cần app.UseDiscoveryClient() nữa vì bản mới tự nhận diện
// Chỉ cần giữ lại các dòng dưới đây

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseAuthorization();
app.MapControllers();

app.Run();