namespace UnityEngine.Purchasing;

[Token(Token = "0x2000088")]
public class MaximumNumberOfAttemptsRetryPolicy : IRetryPolicy
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40000D5")]
	private readonly int m_MaximumNumberOfAttempts; //Field offset: 0x10

	[Address(RVA = "0x188E2D8", Offset = "0x188E2D8", Length = "0x28")]
	[Token(Token = "0x60001AB")]
	public MaximumNumberOfAttemptsRetryPolicy(int maximumNumberOfAttempts) { }

	[Address(RVA = "0x188E300", Offset = "0x188E300", Length = "0x108")]
	[NullableContext(1)]
	[Token(Token = "0x60001AC")]
	public override Task<Boolean> ShouldRetry(IRetryPolicyInformation info) { }

}

