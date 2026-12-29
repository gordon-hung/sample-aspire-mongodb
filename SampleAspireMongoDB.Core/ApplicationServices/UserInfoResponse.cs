using SampleAspireMongoDB.Core.Enums;

namespace SampleAspireMongoDB.Core.ApplicationServices;
public record UserInfoResponse(
	string Id,
	string Username,
	UserState State,
	DateTimeOffset CreatedAt,
	DateTimeOffset UpdateAt);
