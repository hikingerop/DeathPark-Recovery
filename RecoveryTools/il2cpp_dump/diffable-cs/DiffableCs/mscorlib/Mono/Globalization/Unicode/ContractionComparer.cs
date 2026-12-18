namespace Mono.Globalization.Unicode;

[Token(Token = "0x2000034")]
internal class ContractionComparer : IComparer<Contraction>
{
	[Token(Token = "0x40000E1")]
	public static readonly ContractionComparer Instance; //Field offset: 0x0

	[Address(RVA = "0x112A9BC", Offset = "0x112A9BC", Length = "0x5C")]
	[Token(Token = "0x60000A1")]
	private static ContractionComparer() { }

	[Address(RVA = "0x112A9B4", Offset = "0x112A9B4", Length = "0x8")]
	[Token(Token = "0x60000A0")]
	public ContractionComparer() { }

	[Address(RVA = "0x112A91C", Offset = "0x112A91C", Length = "0x98")]
	[Token(Token = "0x600009F")]
	public override int Compare(Contraction c1, Contraction c2) { }

}

