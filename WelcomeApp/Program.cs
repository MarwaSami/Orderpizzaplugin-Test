using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.ChatCompletion;

namespace WelcomeApp
{
    public class Program
    {
        static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder();
            
            builder.Services.AddControllers();
            builder.Services.AddCors(
                options =>
                {
                    options.AddDefaultPolicy(builder =>
                    {
                        builder.AllowAnyOrigin();
                        builder.AllowAnyMethod();
                        builder.AllowAnyHeader();

                    });
                });
            // Kernel
            builder.Services.AddSingleton<ChatHistory>();
            builder.Services.AddScoped<MathPlugin>();
            builder.Services.AddScoped<OrderPizzaPlugin>();
            builder.Services.AddKernel().AddOpenAIChatCompletion("gpt-4o-mini", builder.Configuration["APIKey"]);
            var app = builder.Build();
             
           
            app.UseHttpsRedirection();
            app.UseAuthentication();
            app.UseAuthorization();
            app.UseCors();
            app.MapControllers();
            app.Run();
            
           
            
        }
    }
}
