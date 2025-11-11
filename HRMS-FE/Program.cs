var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorPages();


// Cấu hình HttpClient để gọi API Backend
builder.Services.AddHttpClient("ApiClient", client =>
{
    // Lấy địa chỉ API backend từ log bạn vừa gửi
    client.BaseAddress = new Uri("https://localhost:7032/");
    client.DefaultRequestHeaders.Add("Accept", "application/json");
});
// ------------------------------

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapRazorPages();

app.Run();