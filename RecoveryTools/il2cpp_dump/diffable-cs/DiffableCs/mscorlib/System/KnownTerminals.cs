namespace System;

[Token(Token = "0x200018C")]
internal static class KnownTerminals
{

	[Token(Token = "0x1700015A")]
	public static Byte[] ansi
	{
		[Address(RVA = "0x12E138C", Offset = "0x12E138C", Length = "0x70")]
		[Token(Token = "0x6000F28")]
		 get { } //Length: 112
	}

	[Token(Token = "0x17000158")]
	public static Byte[] linux
	{
		[Address(RVA = "0x12E12AC", Offset = "0x12E12AC", Length = "0x70")]
		[Token(Token = "0x6000F26")]
		 get { } //Length: 112
	}

	[Token(Token = "0x17000159")]
	public static Byte[] xterm
	{
		[Address(RVA = "0x12E131C", Offset = "0x12E131C", Length = "0x70")]
		[Token(Token = "0x6000F27")]
		 get { } //Length: 112
	}

	[Address(RVA = "0x12E138C", Offset = "0x12E138C", Length = "0x70")]
	[Token(Token = "0x6000F28")]
	public static Byte[] get_ansi() { }

	[Address(RVA = "0x12E12AC", Offset = "0x12E12AC", Length = "0x70")]
	[Token(Token = "0x6000F26")]
	public static Byte[] get_linux() { }

	[Address(RVA = "0x12E131C", Offset = "0x12E131C", Length = "0x70")]
	[Token(Token = "0x6000F27")]
	public static Byte[] get_xterm() { }

}

