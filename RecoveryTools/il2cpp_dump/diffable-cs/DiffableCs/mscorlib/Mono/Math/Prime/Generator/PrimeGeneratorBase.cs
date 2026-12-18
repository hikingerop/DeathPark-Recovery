namespace Mono.Math.Prime.Generator;

[Token(Token = "0x2000055")]
internal abstract class PrimeGeneratorBase
{

	[Token(Token = "0x1700002C")]
	public override ConfidenceFactor Confidence
	{
		[Address(RVA = "0x1140918", Offset = "0x1140918", Length = "0x8")]
		[Token(Token = "0x60001D3")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700002D")]
	public override PrimalityTest PrimalityTest
	{
		[Address(RVA = "0x1140920", Offset = "0x1140920", Length = "0x6C")]
		[Token(Token = "0x60001D4")]
		 get { } //Length: 108
	}

	[Token(Token = "0x1700002E")]
	public override int TrialDivisionBounds
	{
		[Address(RVA = "0x114098C", Offset = "0x114098C", Length = "0x8")]
		[Token(Token = "0x60001D5")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x1140994", Offset = "0x1140994", Length = "0x8")]
	[Token(Token = "0x60001D7")]
	protected PrimeGeneratorBase() { }

	[Token(Token = "0x60001D6")]
	public abstract BigInteger GenerateNewPrime(int bits) { }

	[Address(RVA = "0x1140918", Offset = "0x1140918", Length = "0x8")]
	[Token(Token = "0x60001D3")]
	public override ConfidenceFactor get_Confidence() { }

	[Address(RVA = "0x1140920", Offset = "0x1140920", Length = "0x6C")]
	[Token(Token = "0x60001D4")]
	public override PrimalityTest get_PrimalityTest() { }

	[Address(RVA = "0x114098C", Offset = "0x114098C", Length = "0x8")]
	[Token(Token = "0x60001D5")]
	public override int get_TrialDivisionBounds() { }

}

