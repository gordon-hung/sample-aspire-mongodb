using MediatR;

namespace SampleAspireMongoDB.Core.ApplicationServices;
public record UserGetByIdRequest(
	string Id) : IRequest<UserInfoResponse?>;
