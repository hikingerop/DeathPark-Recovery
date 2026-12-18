namespace UnityEngine.Purchasing;

[Token(Token = "0x2000081")]
internal interface IRetryableRequestFailureDescription
{

	[Token(Token = "0x17000035")]
	public bool IsRetryable
	{
		[Token(Token = "0x600019D")]
		 get { } //Length: 0
	}

	[Token(Token = "0x600019D")]
	public bool get_IsRetryable() { }

}

