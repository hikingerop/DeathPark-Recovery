namespace GooglePlayGames.BasicApi;

[Token(Token = "0x2000076")]
public enum ResponseStatus
{
	Success = 1,
	SuccessWithStale = 2,
	LicenseCheckFailed = -1,
	InternalError = -2,
	NotAuthorized = -3,
	VersionUpdateRequired = -4,
	Timeout = -5,
	ResolutionRequired = -6,
}

