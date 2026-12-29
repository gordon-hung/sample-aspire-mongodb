using SampleAspireMongoDB.Core.Enums;

namespace SampleAspireMongoDB.Core.Models;
public record UserInfo(
	string Id,
	string Username,
	string Password,
	UserState State,
	DateTimeOffset CreatedAt,
	DateTimeOffset UpdateAt);
