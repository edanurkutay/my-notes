var builder = WebApplication.CreateBuilder(args); // builder nesnesi uygulama ile ilgili tüm ayarlarýn yapýldýðý nesnedir. Builder oluþturuldu. 

builder.Services.AddControllersWithViews(); // Controller ve view devreye girdi artýk MVC mimarisinin çalýþacaðýný biliyor.

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();  // Gelen isteðin rotasý bu middleware tarafýndan belirlenir.

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");  // Default olan endpoint þemasý. Bu uygulamaya yapýlacak olan istekler bu þemaya göre yönlendirilecek.

app.Run();

// Endpoint: Yapýlan isteðin varýþ noktasýdýr. Örneðin, bir web uygulamasýnda belirli bir URL'ye yapýlan istek bir endpoint olabilir.