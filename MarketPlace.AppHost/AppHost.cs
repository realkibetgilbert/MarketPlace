var builder = DistributedApplication.CreateBuilder(args);
var productSqlConnection = builder.AddSqlServer("ProductDbConnection")
                 .WithDataVolume()
                 .AddDatabase("ProductDb");

builder.AddProject<Projects.ProductService_Api>("productservice-api");


builder.Build().Run();
