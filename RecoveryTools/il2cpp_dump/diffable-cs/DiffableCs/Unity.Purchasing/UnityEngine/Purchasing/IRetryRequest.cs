namespace UnityEngine.Purchasing;

[NullableContext(1)]
[Token(Token = "0x2000084")]
internal interface IRetryRequest
{

	[Token(Token = "0x60001A0")]
	public Task<Boolean> Invoke() { }

	[Token(Token = "0x60001A1")]
	public Task<Boolean> Retry(IRetryableRequestFailureDescription requestFailureDescription) { }

}

