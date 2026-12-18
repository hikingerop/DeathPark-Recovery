namespace Mono.Math.Prime.Generator;

[Token(Token = "0x2000049")]
public abstract class PrimeGeneratorBase
{

	[Token(Token = "0x17000084")]
	public override ConfidenceFactor Confidence
	{
		[Address(RVA = "0x1114274", Offset = "0x1114274", Length = "0x8")]
		[Token(Token = "0x60001F4")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000085")]
	public override PrimalityTest PrimalityTest
	{
		[Address(RVA = "0x111427C", Offset = "0x111427C", Length = "0x6C")]
		[Token(Token = "0x60001F5")]
		 get { } //Length: 108
	}

	[Token(Token = "0x17000086")]
	public override int TrialDivisionBounds
	{
		[Address(RVA = "0x11142E8", Offset = "0x11142E8", Length = "0x8")]
		[Token(Token = "0x60001F6")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x11142F0", Offset = "0x11142F0", Length = "0x8")]
	[Token(Token = "0x60001F8")]
	protected PrimeGeneratorBase() { }

	[Token(Token = "0x60001F7")]
	public abstract BigInteger GenerateNewPrime(int bits) { }

	[Address(RVA = "0x1114274", Offset = "0x1114274", Length = "0x8")]
	[Token(Token = "0x60001F4")]
	public override ConfidenceFactor get_Confidence() { }

	[Address(RVA = "0x111427C", Offset = "0x111427C", Length = "0x6C")]
	[Token(Token = "0x60001F5")]
	public override PrimalityTest get_PrimalityTest() { }

	[Address(RVA = "0x11142E8", Offset = "0x11142E8", Length = "0x8")]
	[Token(Token = "0x60001F6")]
	public override int get_TrialDivisionBounds() { }

}

