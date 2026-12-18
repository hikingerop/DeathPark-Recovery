namespace System.Collections;

[Obsolete("Please use StringComparer instead.")]
[Token(Token = "0x2000586")]
public class CaseInsensitiveHashCodeProvider : IHashCodeProvider
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400171C")]
	private readonly CompareInfo _compareInfo; //Field offset: 0x10

	[Address(RVA = "0x1246ABC", Offset = "0x1246ABC", Length = "0x7C")]
	[Token(Token = "0x60028B2")]
	public CaseInsensitiveHashCodeProvider() { }

	[Address(RVA = "0x1246B38", Offset = "0x1246B38", Length = "0x84")]
	[Token(Token = "0x60028B3")]
	public CaseInsensitiveHashCodeProvider(CultureInfo culture) { }

	[Address(RVA = "0x1246BBC", Offset = "0x1246BBC", Length = "0xA0")]
	[Token(Token = "0x60028B4")]
	public override int GetHashCode(object obj) { }

}

