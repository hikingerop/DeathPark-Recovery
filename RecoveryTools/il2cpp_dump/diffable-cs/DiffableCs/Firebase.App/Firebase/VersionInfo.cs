namespace Firebase;

[Token(Token = "0x200002A")]
internal class VersionInfo
{

	[Token(Token = "0x17000020")]
	internal static string BuildSource
	{
		[Address(RVA = "0xEDE8D8", Offset = "0xEDE8D8", Length = "0x40")]
		[Token(Token = "0x6000147")]
		internal get { } //Length: 64
	}

	[Token(Token = "0x1700001F")]
	internal static string SdkVersion
	{
		[Address(RVA = "0xEDE898", Offset = "0xEDE898", Length = "0x40")]
		[Token(Token = "0x6000146")]
		internal get { } //Length: 64
	}

	[Address(RVA = "0xEDE8D8", Offset = "0xEDE8D8", Length = "0x40")]
	[Token(Token = "0x6000147")]
	internal static string get_BuildSource() { }

	[Address(RVA = "0xEDE898", Offset = "0xEDE898", Length = "0x40")]
	[Token(Token = "0x6000146")]
	internal static string get_SdkVersion() { }

}

