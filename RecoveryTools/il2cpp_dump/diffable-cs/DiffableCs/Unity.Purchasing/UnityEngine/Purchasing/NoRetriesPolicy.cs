namespace UnityEngine.Purchasing;

[Token(Token = "0x2000089")]
public class NoRetriesPolicy : IRetryPolicy
{

	[Address(RVA = "0x188E478", Offset = "0x188E478", Length = "0x8")]
	[Token(Token = "0x60001AE")]
	public NoRetriesPolicy() { }

	[Address(RVA = "0x188E408", Offset = "0x188E408", Length = "0x70")]
	[Token(Token = "0x60001AD")]
	public override Task<Boolean> ShouldRetry(IRetryPolicyInformation info) { }

}

