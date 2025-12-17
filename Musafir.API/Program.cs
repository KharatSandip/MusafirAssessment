using Musafir.Service;
using Musafir.Service.Interfaces;
//using Microsoft.AspNetCore.Server.Kestrel.Core;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddScoped<IBookService, BookService>();

builder.Services.AddScoped<IBookRepository>(sp =>
{
	var env = sp.GetRequiredService<IWebHostEnvironment>();
	var path = Path.Combine(env.ContentRootPath, "SampleXMLFile.xml");

	if (!File.Exists(path))
		throw new FileNotFoundException("XML file missing", path);

	return new BookRepository(path);
});

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

//builder.WebHost.ConfigureKestrel(options =>
//{
//	options.ConfigureEndpointDefaults(lo =>
//	{
//		lo.Protocols = HttpProtocols.Http1;
//	});
//});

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