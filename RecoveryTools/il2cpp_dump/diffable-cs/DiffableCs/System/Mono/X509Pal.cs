namespace Mono;

[Token(Token = "0x2000004")]
internal static class X509Pal
{

	[Token(Token = "0x17000006")]
	public static X509PalImpl Instance
	{
		[Address(RVA = "0x14245C0", Offset = "0x14245C0", Length = "0x60")]
		[Token(Token = "0x6000012")]
		 get { } //Length: 96
	}

	[Address(RVA = "0x14245C0", Offset = "0x14245C0", Length = "0x60")]
	[Token(Token = "0x6000012")]
	public static X509PalImpl get_Instance() { }

}

