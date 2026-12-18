namespace UnityEngine.Purchasing;

[NullableContext(1)]
[Token(Token = "0x2000085")]
internal interface IRetryService
{

	[Token(Token = "0x60001A2")]
	public IRetryRequest CreateRequest(Action request, IRetryPolicy retryPolicy) { }

}

