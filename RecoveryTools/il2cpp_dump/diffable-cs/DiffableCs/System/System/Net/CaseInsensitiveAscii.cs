namespace System.Net;

[Token(Token = "0x2000206")]
internal class CaseInsensitiveAscii : IEqualityComparer, IComparer
{
	[Token(Token = "0x400081D")]
	internal static readonly CaseInsensitiveAscii StaticInstance; //Field offset: 0x0
	[Token(Token = "0x400081E")]
	internal static readonly Byte[] AsciiToLower; //Field offset: 0x8

	[Address(RVA = "0x1762D24", Offset = "0x1762D24", Length = "0xB4")]
	[Token(Token = "0x6000D64")]
	private static CaseInsensitiveAscii() { }

	[Address(RVA = "0x1762D1C", Offset = "0x1762D1C", Length = "0x8")]
	[Token(Token = "0x6000D63")]
	public CaseInsensitiveAscii() { }

	[Address(RVA = "0x1762928", Offset = "0x1762928", Length = "0x180")]
	[Token(Token = "0x6000D60")]
	public override int Compare(object firstObject, object secondObject) { }

	[Address(RVA = "0x1762B98", Offset = "0x1762B98", Length = "0x184")]
	[Token(Token = "0x6000D62")]
	public override bool Equals(object firstObject, object secondObject) { }

	[Address(RVA = "0x1762AA8", Offset = "0x1762AA8", Length = "0xF0")]
	[Token(Token = "0x6000D61")]
	private int FastGetHashCode(string myString) { }

	[Address(RVA = "0x1762820", Offset = "0x1762820", Length = "0x108")]
	[Token(Token = "0x6000D5F")]
	public override int GetHashCode(object myObject) { }

}

