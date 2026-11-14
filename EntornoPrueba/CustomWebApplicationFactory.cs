using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.HttpsPolicy;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using SmartParkApi.Services;
using SmartParkApi.Servicios;
using EntornoPrueba.Fakes;

namespace EntornoPrueba;

public class CustomWebApplicationFactory : WebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");

        builder.ConfigureServices(services =>
        {
            // Silenciar advertencia de redirección HTTPS en ambiente de pruebas
            services.Configure<HttpsRedirectionOptions>(options =>
            {
                options.HttpsPort = 443;
            });

            // Reemplazar implementaciones de base de datos directa por fakes para pruebas herméticas
            services.RemoveAll<UsuarioService>();
            services.AddScoped<UsuarioService, TestUsuarioService>();

            services.RemoveAll<TarifaService>();
            services.AddScoped<TarifaService, TestTarifaService>();

            services.RemoveAll<RegistraEntradaService>();
            services.AddScoped<RegistraEntradaService, TestRegistraEntradaService>();

            services.RemoveAll<EspacioService>();
            services.AddScoped<EspacioService, TestEspacioService>();

            services.RemoveAll<NivelService>();
            services.AddScoped<NivelService, TestNivelService>();

            services.RemoveAll<RegistraSalidaService>();
            services.AddScoped<RegistraSalidaService, TestRegistraSalidaService>();

            services.RemoveAll<TransaccionService>();
            services.AddScoped<TransaccionService, TestTransaccionService>();
        });
    }
}

