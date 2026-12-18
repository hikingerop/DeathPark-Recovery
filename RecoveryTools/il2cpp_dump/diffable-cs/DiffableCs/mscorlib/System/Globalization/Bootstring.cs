namespace System.Globalization;

[Token(Token = "0x2000552")]
internal class Bootstring
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400169F")]
	private readonly char delimiter; //Field offset: 0x10
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x40016A0")]
	private readonly int base_num; //Field offset: 0x14
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40016A1")]
	private readonly int tmin; //Field offset: 0x18
	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x40016A2")]
	private readonly int tmax; //Field offset: 0x1C
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40016A3")]
	private readonly int skew; //Field offset: 0x20
	[FieldOffset(Offset = "0x24")]
	[Token(Token = "0x40016A4")]
	private readonly int damp; //Field offset: 0x24
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40016A5")]
	private readonly int initial_bias; //Field offset: 0x28
	[FieldOffset(Offset = "0x2C")]
	[Token(Token = "0x40016A6")]
	private readonly int initial_n; //Field offset: 0x2C

	[Address(RVA = "0x1241F7C", Offset = "0x1241F7C", Length = "0x6C")]
	[Token(Token = "0x60027EA")]
	public Bootstring(char delimiter, int baseNum, int tmin, int tmax, int skew, int damp, int initialBias, int initialN) { }

	[Address(RVA = "0x1242000", Offset = "0x1242000", Length = "0x74")]
	[Token(Token = "0x60027EE")]
	private int Adapt(int delta, int numPoints, bool firstTime) { }

	[Address(RVA = "0x1241CA4", Offset = "0x1241CA4", Length = "0x2D8")]
	[Token(Token = "0x60027EF")]
	public string Decode(string s, int offset) { }

	[Address(RVA = "0x1242074", Offset = "0x1242074", Length = "0x40")]
	[Token(Token = "0x60027ED")]
	private int DecodeDigit(char c) { }

	[Address(RVA = "0x1241584", Offset = "0x1241584", Length = "0x348")]
	[Token(Token = "0x60027EB")]
	public string Encode(string s, int offset) { }

	[Address(RVA = "0x1241FE8", Offset = "0x1241FE8", Length = "0x18")]
	[Token(Token = "0x60027EC")]
	private char EncodeDigit(int d) { }

}

