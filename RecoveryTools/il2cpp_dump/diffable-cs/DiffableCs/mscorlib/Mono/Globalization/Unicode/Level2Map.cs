namespace Mono.Globalization.Unicode;

[Token(Token = "0x2000035")]
internal class Level2Map
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40000E2")]
	public byte Source; //Field offset: 0x10
	[FieldOffset(Offset = "0x11")]
	[Token(Token = "0x40000E3")]
	public byte Replace; //Field offset: 0x11

	[Address(RVA = "0x112AA18", Offset = "0x112AA18", Length = "0x30")]
	[Token(Token = "0x60000A2")]
	public Level2Map(byte source, byte replace) { }

}

