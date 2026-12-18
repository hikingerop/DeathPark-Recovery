namespace Firebase.Platform;

[Token(Token = "0x200002B")]
internal class FirebaseAppUtils : IFirebaseAppUtils
{
	[Token(Token = "0x4000080")]
	private static FirebaseAppUtils instance; //Field offset: 0x0

	[Token(Token = "0x17000021")]
	public static FirebaseAppUtils Instance
	{
		[Address(RVA = "0xEDE840", Offset = "0xEDE840", Length = "0x58")]
		[Token(Token = "0x6000148")]
		 get { } //Length: 88
	}

	[Address(RVA = "0xEE1F50", Offset = "0xEE1F50", Length = "0x5C")]
	[Token(Token = "0x600014D")]
	private static FirebaseAppUtils() { }

	[Address(RVA = "0xEE1F48", Offset = "0xEE1F48", Length = "0x8")]
	[Token(Token = "0x600014C")]
	public FirebaseAppUtils() { }

	[Address(RVA = "0xEDE840", Offset = "0xEDE840", Length = "0x58")]
	[Token(Token = "0x6000148")]
	public static FirebaseAppUtils get_Instance() { }

	[Address(RVA = "0xEE1E50", Offset = "0xEE1E50", Length = "0xF8")]
	[Token(Token = "0x600014B")]
	public override PlatformLogLevel GetLogLevel() { }

	[Address(RVA = "0xEE1E4C", Offset = "0xEE1E4C", Length = "0x4")]
	[Token(Token = "0x600014A")]
	public override void PollCallbacks() { }

	[Address(RVA = "0xEE1DF8", Offset = "0xEE1DF8", Length = "0x54")]
	[Token(Token = "0x6000149")]
	public override void TranslateDllNotFoundException(Action action) { }

}

