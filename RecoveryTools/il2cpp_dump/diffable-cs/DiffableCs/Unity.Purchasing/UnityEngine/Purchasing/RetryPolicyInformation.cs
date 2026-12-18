namespace UnityEngine.Purchasing;

[Token(Token = "0x200008A")]
public struct RetryPolicyInformation : IRetryPolicyInformation
{
	[CompilerGenerated]
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40000D6")]
	private readonly int <NumberOfAttempts>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	[FieldOffset(Offset = "0x4")]
	[Token(Token = "0x40000D7")]
	private readonly float <TimeSinceFirstAttempt>k__BackingField; //Field offset: 0x4

	[Token(Token = "0x17000037")]
	public override int NumberOfAttempts
	{
		[Address(RVA = "0x188E480", Offset = "0x188E480", Length = "0x8")]
		[CompilerGenerated]
		[IsReadOnly]
		[Token(Token = "0x60001AF")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x188E488", Offset = "0x188E488", Length = "0xC")]
	[Token(Token = "0x60001B0")]
	internal RetryPolicyInformation(int numberOfAttempts, float timeSinceFirstAttempt) { }

	[Address(RVA = "0x188E480", Offset = "0x188E480", Length = "0x8")]
	[CompilerGenerated]
	[IsReadOnly]
	[Token(Token = "0x60001AF")]
	public override int get_NumberOfAttempts() { }

}

