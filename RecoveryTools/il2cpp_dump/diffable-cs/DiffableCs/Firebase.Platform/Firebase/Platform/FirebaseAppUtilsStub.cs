namespace Firebase.Platform;

[Token(Token = "0x2000018")]
internal class FirebaseAppUtilsStub : IFirebaseAppUtils
{
	[Token(Token = "0x4000027")]
	private static FirebaseAppUtilsStub _instance; //Field offset: 0x0

	[Token(Token = "0x1700000C")]
	public static FirebaseAppUtilsStub Instance
	{
		[Address(RVA = "0xEE3D58", Offset = "0xEE3D58", Length = "0x58")]
		[Token(Token = "0x6000038")]
		 get { } //Length: 88
	}

	[Address(RVA = "0xEE3DE4", Offset = "0xEE3DE4", Length = "0x5C")]
	[Token(Token = "0x600003D")]
	private static FirebaseAppUtilsStub() { }

	[Address(RVA = "0xEE3DDC", Offset = "0xEE3DDC", Length = "0x8")]
	[Token(Token = "0x600003C")]
	public FirebaseAppUtilsStub() { }

	[Address(RVA = "0xEE3D58", Offset = "0xEE3D58", Length = "0x58")]
	[Token(Token = "0x6000038")]
	public static FirebaseAppUtilsStub get_Instance() { }

	[Address(RVA = "0xEE3DD4", Offset = "0xEE3DD4", Length = "0x8")]
	[Token(Token = "0x600003B")]
	public override PlatformLogLevel GetLogLevel() { }

	[Address(RVA = "0xEE3DD0", Offset = "0xEE3DD0", Length = "0x4")]
	[Token(Token = "0x600003A")]
	public override void PollCallbacks() { }

	[Address(RVA = "0xEE3DB0", Offset = "0xEE3DB0", Length = "0x20")]
	[Token(Token = "0x6000039")]
	public override void TranslateDllNotFoundException(Action action) { }

}

