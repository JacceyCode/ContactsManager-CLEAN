using Services;
using Serilog;
using ContactManager;
using ContactManager.Middleware;

var builder = WebApplication.CreateBuilder(args);

// Serilog
builder.Host.UseSerilog((HostBuilderContext context, IServiceProvider builder, LoggerConfiguration loggerConfiguration) => { 
    loggerConfiguration
    .ReadFrom.Configuration(context.Configuration)
    .ReadFrom.Services(builder);
});

// Configure builder
builder.Services.ConfigureServices(builder.Configuration);


var app = builder.Build();

if(builder.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}
else
{
    app.UseExceptionHandler("/Error");
    app.UseExceptionHandlingMiddleware();
    //app.UseHsts();
}

if (builder.Environment.IsEnvironment("Test") == false)
{
Rotativa.AspNetCore.RotativaConfiguration.Setup("wwwroot", wkhtmltopdfRelativePath: "Rotativa");
}

app.UseHsts();
app.UseHttpsRedirection();
app.UseSerilogRequestLogging();
app.UseHttpLogging();
app.UseStaticFiles();
app.UseRouting(); // Identifying action method based route
app.UseAuthentication(); // Reading Identity cookies
app.UseAuthorization(); // Validates access permissions of the user
app.MapControllers(); // execute the filter pipeline(action + filters)

// Conventional routing
app.UseEndpoints(endpoints =>
{
    endpoints.MapControllerRoute(
        name: "areas",
        pattern: "{area:exists}/{controller=Home}/{action=Index}");
});

app.Run();


public partial class Program { } // Makes the auto-generated Program class accessible programmatically