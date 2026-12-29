using MediatR;

namespace SampleAspireMongoDB.Core.ApplicationServices;
public record UserAddRequest(
	string Username,
	string Password) : IRequest<string>;
