using SampleAspireMongoDB.Core;
using SampleAspireMongoDB.Repositories;

namespace Microsoft.Extensions.DependencyInjection;

public static class ServiceCollectionExtensions
{
	public static IServiceCollection AddSampleAspireMongoDBRepository(
		this IServiceCollection services)
		=> services
		.AddSingleton(TimeProvider.System)
		.AddScoped<IUserIdGenerator, UserIdGenerator>()
		.AddScoped<IPasswordHasher, PasswordHasher>()
		.AddTransient<IUserRepository, UserRepository>();
}
