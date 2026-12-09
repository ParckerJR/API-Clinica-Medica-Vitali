using System.Net.Http.Headers;
using System.Security.Cryptography;
using System.Text;

namespace ClinicaVitali.Autenticacion;

public class BasicAuthenticationMiddleware
{
    private readonly RequestDelegate next;
    private readonly IConfiguration configuration;

    public BasicAuthenticationMiddleware(RequestDelegate next, IConfiguration configuration)
    {
        this.next = next;
        this.configuration = configuration;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        if (!context.Request.Path.StartsWithSegments("/api", StringComparison.OrdinalIgnoreCase))
        {
            await next(context);
            return;
        }

        var authorization = context.Request.Headers["Authorization"].ToString();
        if (!AuthenticationHeaderValue.TryParse(authorization, out var header) ||
            !string.Equals(header.Scheme, "Basic", StringComparison.OrdinalIgnoreCase) ||
            string.IsNullOrWhiteSpace(header.Parameter))
        {
            await DenegarAcceso(context);
            return;
        }

        try
        {
            var credenciales = Encoding.UTF8.GetString(Convert.FromBase64String(header.Parameter));
            var separador = credenciales.IndexOf(':');
            if (separador < 1)
            {
                await DenegarAcceso(context);
                return;
            }

            var usuario = credenciales[..separador];
            var contrasena = credenciales[(separador + 1)..];
            var usuarioValido = configuration["Autenticacion:Usuario"] ?? string.Empty;
            var contrasenaValida = configuration["Autenticacion:Contrasena"] ?? string.Empty;

            var usuarioCorrecto = CryptographicOperations.FixedTimeEquals(
                Encoding.UTF8.GetBytes(usuario), Encoding.UTF8.GetBytes(usuarioValido));
            var contrasenaCorrecta = CryptographicOperations.FixedTimeEquals(
                Encoding.UTF8.GetBytes(contrasena), Encoding.UTF8.GetBytes(contrasenaValida));

            if (!usuarioCorrecto || !contrasenaCorrecta)
            {
                await DenegarAcceso(context);
                return;
            }
        }
        catch (FormatException)
        {
            await DenegarAcceso(context);
            return;
        }

        await next(context);
    }

    private static async Task DenegarAcceso(HttpContext context)
    {
        context.Response.StatusCode = StatusCodes.Status401Unauthorized;
        context.Response.Headers["WWW-Authenticate"] = "Basic realm=\"ClinicaVitali\"";
        await context.Response.WriteAsJsonAsync(new
        {
            mensaje = "Debe ingresar un usuario y una contraseña válidos."
        });
    }
}
