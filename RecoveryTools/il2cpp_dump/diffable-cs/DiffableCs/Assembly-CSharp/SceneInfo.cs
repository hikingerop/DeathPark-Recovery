//Type is in global namespace

[Token(Token = "0x20001A4")]
public class SceneInfo
{
	[CompilerGenerated]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40006C3")]
	private string <Name>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40006C4")]
	private bool <IsMain>k__BackingField; //Field offset: 0x18

	[Token(Token = "0x17000161")]
	public bool IsMain
	{
		[Address(RVA = "0xE597C8", Offset = "0xE597C8", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000801")]
		 get { } //Length: 8
		[Address(RVA = "0xE597D0", Offset = "0xE597D0", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000802")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000160")]
	public string Name
	{
		[Address(RVA = "0xE597B8", Offset = "0xE597B8", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60007FF")]
		 get { } //Length: 8
		[Address(RVA = "0xE597C0", Offset = "0xE597C0", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000800")]
		 set { } //Length: 8
	}

	[Address(RVA = "0xE58850", Offset = "0xE58850", Length = "0x30")]
	[Token(Token = "0x60007FE")]
	public SceneInfo(string sceneName, bool isMainScene = false) { }

	[Address(RVA = "0xE597C8", Offset = "0xE597C8", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000801")]
	public bool get_IsMain() { }

	[Address(RVA = "0xE597B8", Offset = "0xE597B8", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60007FF")]
	public string get_Name() { }

	[Address(RVA = "0xE597D0", Offset = "0xE597D0", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000802")]
	public void set_IsMain(bool value) { }

	[Address(RVA = "0xE597C0", Offset = "0xE597C0", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000800")]
	public void set_Name(string value) { }

}

