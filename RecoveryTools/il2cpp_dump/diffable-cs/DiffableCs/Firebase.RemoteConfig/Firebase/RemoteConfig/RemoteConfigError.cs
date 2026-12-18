namespace Firebase.RemoteConfig;

[Token(Token = "0x2000006")]
public enum RemoteConfigError
{
	Unimplemented = -1,
	None = 0,
	ConfigUpdateStreamError = 1,
	ConfigUpdateMessageInvalid = 2,
	ConfigUpdateNotFetched = 3,
	ConfigUpdateUnavailable = 4,
}

