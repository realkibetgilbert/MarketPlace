var builder = DistributedApplication.CreateBuilder(args);

builder.AddProject<Projects.ProductService_Api>("productservice-api");

builder.Build().Run();
