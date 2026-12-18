namespace UnityEngine.Purchasing;

[NullableContext(1)]
[Token(Token = "0x2000082")]
public interface IRetryPolicy
{

	[Token(Token = "0x600019E")]
	public Task<Boolean> ShouldRetry(IRetryPolicyInformation info) { }

}

