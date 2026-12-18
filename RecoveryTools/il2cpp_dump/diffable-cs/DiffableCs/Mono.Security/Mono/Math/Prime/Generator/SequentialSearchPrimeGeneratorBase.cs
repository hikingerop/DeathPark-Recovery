namespace Mono.Math.Prime.Generator;

[Token(Token = "0x200004A")]
public class SequentialSearchPrimeGeneratorBase : PrimeGeneratorBase
{

	[Address(RVA = "0x1113000", Offset = "0x1113000", Length = "0x8")]
	[Token(Token = "0x60001FD")]
	public SequentialSearchPrimeGeneratorBase() { }

	[Address(RVA = "0x111436C", Offset = "0x111436C", Length = "0x10")]
	[Token(Token = "0x60001FA")]
	public virtual BigInteger GenerateNewPrime(int bits) { }

	[Address(RVA = "0x111437C", Offset = "0x111437C", Length = "0x2E4")]
	[Token(Token = "0x60001FB")]
	public override BigInteger GenerateNewPrime(int bits, object context) { }

	[Address(RVA = "0x11142F8", Offset = "0x11142F8", Length = "0x74")]
	[Token(Token = "0x60001F9")]
	protected override BigInteger GenerateSearchBase(int bits, object context) { }

	[Address(RVA = "0x1114660", Offset = "0x1114660", Length = "0x8")]
	[Token(Token = "0x60001FC")]
	protected override bool IsPrimeAcceptable(BigInteger bi, object context) { }

}

