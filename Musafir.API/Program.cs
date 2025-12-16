using Musafir.Service;
using Musafir.Service.Interfaces;
using Musafir.Data;
using Microsoft.AspNetCore.Server.Kestrel.Core;

var builder = WebApplication.CreateBuilder(args);

// --------------------
// SERVICES
// --------------------
builder.Services.AddControllers();

// 🔹 REGISTER XmlBookReader (FIX)
builder.Services.AddSingleton<XmlBookReader>();

builder.Services.AddScoped<IBookService, BookService>();

builder.Services.AddScoped<IBookRepository>(sp =>
{
	var env = sp.GetRequiredService<IWebHostEnvironment>();
	var reader = sp.GetRequiredService<XmlBookReader>();

	var path = Path.Combine(env.ContentRootPath, "SampleXMLFile.xml");

	if (!File.Exists(path))
		throw new FileNotFoundException("XML file missing", path);

	return new BookRepository(path);
});

// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// 🔹 Force HTTP/1.1 (important for streaming stability)
builder.WebHost.ConfigureKestrel(options =>
{
	options.ConfigureEndpointDefaults(lo =>
	{
		lo.Protocols = HttpProtocols.Http1;
	});
});

var app = builder.Build();

// --------------------
// PIPELINE
// --------------------
if (app.Environment.IsDevelopment())
{
	app.UseSwagger();
	app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();