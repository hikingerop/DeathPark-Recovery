namespace System.Net;

[Token(Token = "0x200020D")]
internal class HeaderInfo
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000830")]
	internal readonly bool IsRequestRestricted; //Field offset: 0x10
	[FieldOffset(Offset = "0x11")]
	[Token(Token = "0x4000831")]
	internal readonly bool IsResponseRestricted; //Field offset: 0x11
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000832")]
	internal readonly HeaderParser Parser; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000833")]
	internal readonly string HeaderName; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000834")]
	internal readonly bool AllowMultiValues; //Field offset: 0x28

	[Address(RVA = "0x1764888", Offset = "0x1764888", Length = "0x54")]
	[Token(Token = "0x6000D9B")]
	internal HeaderInfo(string name, bool requestRestricted, bool responseRestricted, bool multi, HeaderParser p) { }

}

