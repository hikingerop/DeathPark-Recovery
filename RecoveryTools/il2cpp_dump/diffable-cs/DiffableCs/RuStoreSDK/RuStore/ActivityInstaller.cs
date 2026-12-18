namespace RuStore;

[Token(Token = "0x2000007")]
public sealed class ActivityInstaller
{
	[Token(Token = "0x4000008")]
	private static ActivityInstaller instance; //Field offset: 0x0
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000009")]
	private AndroidJavaObject activityProviderJavaInstance; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400000A")]
	private ActivityProviderListener activityProviderListener; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400000B")]
	private bool isInstalled; //Field offset: 0x20

	[Token(Token = "0x17000001")]
	public static ActivityInstaller Instance
	{
		[Address(RVA = "0x139DC20", Offset = "0x139DC20", Length = "0x6C")]
		[Token(Token = "0x6000007")]
		 get { } //Length: 108
	}

	[Address(RVA = "0x139DC8C", Offset = "0x139DC8C", Length = "0x8")]
	[Token(Token = "0x6000008")]
	private ActivityInstaller() { }

	[Address(RVA = "0x139DC20", Offset = "0x139DC20", Length = "0x6C")]
	[Token(Token = "0x6000007")]
	public static ActivityInstaller get_Instance() { }

	[Address(RVA = "0x139DC94", Offset = "0x139DC94", Length = "0x2CC")]
	[Token(Token = "0x6000009")]
	public void Install() { }

	[Address(RVA = "0x139E038", Offset = "0x139E038", Length = "0x17C")]
	[Token(Token = "0x600000A")]
	public void Uninstall() { }

}

