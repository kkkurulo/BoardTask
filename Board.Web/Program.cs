namespace Board.Web
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddRazorPages();
            builder.Services.AddHttpClient("BoardApi", client =>
            {
                client.BaseAddress = new Uri("https://board-api-kkkurulo-bte6bhh5e4d4bpcm.uksouth-01.azurewebsites.net/");
            });
            builder.Services.AddScoped<Services.ApiService>();
            var app = builder.Build();

            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Error");
                app.UseHsts();
            }

            app.UseHttpsRedirection();

            app.UseRouting();

            app.UseAuthorization();

            app.MapStaticAssets();
            app.MapRazorPages()
               .WithStaticAssets();

            app.Run();
        }
    }
}
