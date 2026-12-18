namespace System.Net;

[Flags]
[Token(Token = "0x2000241")]
public enum DecompressionMethods
{
	None = 0,
	GZip = 1,
	Deflate = 2,
}

