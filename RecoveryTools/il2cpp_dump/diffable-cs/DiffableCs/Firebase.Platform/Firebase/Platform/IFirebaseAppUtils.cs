namespace Firebase.Platform;

[Token(Token = "0x2000017")]
internal interface IFirebaseAppUtils
{

	[Token(Token = "0x6000037")]
	public PlatformLogLevel GetLogLevel() { }

	[Token(Token = "0x6000036")]
	public void PollCallbacks() { }

	[Token(Token = "0x6000035")]
	public void TranslateDllNotFoundException(Action action) { }

}

