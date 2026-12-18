namespace Mono.Math.Prime.Generator;

[Token(Token = "0x2000056")]
internal class SequentialSearchPrimeGeneratorBase : PrimeGeneratorBase
{

	[Address(RVA = "0x113F4D0", Offset = "0x113F4D0", Length = "0x8")]
	[Token(Token = "0x60001DC")]
	public SequentialSearchPrimeGeneratorBase() { }

	[Address(RVA = "0x1140A10", Offset = "0x1140A10", Length = "0x10")]
	[Token(Token = "0x60001D9")]
	public virtual BigInteger GenerateNewPrime(int bits) { }

	[Address(RVA = "0x1140A20", Offset = "0x1140A20", Length = "0x2E4")]
	[Token(Token = "0x60001DA")]
	public override BigInteger GenerateNewPrime(int bits, object context) { }

	[Address(RVA = "0x114099C", Offset = "0x114099C", Length = "0x74")]
	[Token(Token = "0x60001D8")]
	protected override BigInteger GenerateSearchBase(int bits, object context) { }

	[Address(RVA = "0x1140D04", Offset = "0x1140D04", Length = "0x8")]
	[Token(Token = "0x60001DB")]
	protected override bool IsPrimeAcceptable(BigInteger bi, object context) { }

}

