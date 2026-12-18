namespace UnityEngine;

[DefaultMember("Item")]
[Token(Token = "0x200011F")]
[UsedByNativeCode]
public struct Color32 : IEquatable<Color32>, IFormattable
{
	[FieldOffset(Offset = "0x0")]
	[Ignore(DoesNotContributeToSize = True)]
	[Token(Token = "0x40004F2")]
	private int rgba; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40004F3")]
	public byte r; //Field offset: 0x0
	[FieldOffset(Offset = "0x1")]
	[Token(Token = "0x40004F4")]
	public byte g; //Field offset: 0x1
	[FieldOffset(Offset = "0x2")]
	[Token(Token = "0x40004F5")]
	public byte b; //Field offset: 0x2
	[FieldOffset(Offset = "0x3")]
	[Token(Token = "0x40004F6")]
	public byte a; //Field offset: 0x3

	[Address(RVA = "0x1A1EEC0", Offset = "0x1A1EEC0", Length = "0x18")]
	[Token(Token = "0x60007A8")]
	public Color32(byte r, byte g, byte b, byte a) { }

	[Address(RVA = "0x1A1F20C", Offset = "0x1A1F20C", Length = "0x78")]
	[Token(Token = "0x60007AC")]
	public virtual bool Equals(object other) { }

	[Address(RVA = "0x1A1F284", Offset = "0x1A1F284", Length = "0x10")]
	[Token(Token = "0x60007AD")]
	public override bool Equals(Color32 other) { }

	[Address(RVA = "0x1A1F204", Offset = "0x1A1F204", Length = "0x8")]
	[Token(Token = "0x60007AB")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x1A1EED8", Offset = "0x1A1EED8", Length = "0x2F0")]
	[Token(Token = "0x60007A9")]
	public static Color32 op_Implicit(Color c) { }

	[Address(RVA = "0x1A1F1C8", Offset = "0x1A1F1C8", Length = "0x3C")]
	[Token(Token = "0x60007AA")]
	public static Color op_Implicit(Color32 c) { }

	[Address(RVA = "0x1A1F294", Offset = "0x1A1F294", Length = "0x10")]
	[Token(Token = "0x60007AE")]
	public virtual string ToString() { }

	[Address(RVA = "0x1A1F2A4", Offset = "0x1A1F2A4", Length = "0x1DC")]
	[Token(Token = "0x60007AF")]
	public override string ToString(string format, IFormatProvider formatProvider) { }

}

