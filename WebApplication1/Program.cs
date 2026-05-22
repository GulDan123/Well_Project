using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {     
        options.JsonSerializerOptions.ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;
    });
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowBlazorClient", policy =>
    {
        policy.WithOrigins("https://localhost:7249")
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseMySql(connectionString, new MySqlServerVersion(new Version(8, 0, 0))));

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseCors("AllowBlazorClient");
app.UseAuthorization();
app.MapControllers();


using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

   
    if (!context.Subsidiaries.Any())
    {
        
        var sub = new Subsidiary { Name = "ООО \"РН-Юганскнефтегаз\"" };
        context.Subsidiaries.Add(sub);
        context.SaveChanges();

        
        var ngdu = new Ngdu { Name = "НГДУ Мамонтовнефть", SubsidiaryId = sub.Id };
        context.Ngdus.Add(ngdu);
        context.SaveChanges();

        
        var cdng = new Cdng { Name = "ЦДНГ-1", NgduId = ngdu.Id };
        context.Cdngs.Add(cdng);
        context.SaveChanges();

        
        var plot = new SubsoilPlot { Name = "Мамонтовский лицензионный участок" };
        context.SubsoilPlots.Add(plot);
        context.SaveChanges();

        
        var field = new Field { Name = "Мамонтовское", SubsoilPlotId = plot.Id };
        context.Fields.Add(field);
        context.SaveChanges();

        
        var pad = new WellPad { Name = "Куст 104", FieldId = field.Id, CdngId = cdng.Id };
        context.WellPads.Add(pad);
        context.SaveChanges();
    }
}




app.Run();