var builder = DistributedApplication.CreateBuilder(args);

var mongo = builder.AddMongoDB("mongo");
var mongodb = mongo.AddDatabase("mongodb");

builder.AddDotnetProject("sample-aspire-mongodb-restful", "../SampleAspireMongoDB.RESTful/SampleAspireMongoDB.RESTful.csproj").WithReference(mongodb)
	.WaitFor(mongodb);

await builder.Build().RunAsync().ConfigureAwait(false);
