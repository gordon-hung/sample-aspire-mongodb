using SampleAspireMongoDB.Core.Enums;

namespace SampleAspireMongoDB.RESTful.ViewModels;

public record UserInfoViewModel(
	string Id,
	string Username,
	UserState State,
	DateTimeOffset CreatedAt,
	DateTimeOffset UpdateAt);
