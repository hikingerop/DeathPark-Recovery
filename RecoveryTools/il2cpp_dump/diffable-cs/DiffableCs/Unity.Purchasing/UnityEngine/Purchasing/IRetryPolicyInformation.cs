namespace UnityEngine.Purchasing;

[Token(Token = "0x2000083")]
public interface IRetryPolicyInformation
{

	[Token(Token = "0x17000036")]
	public int NumberOfAttempts
	{
		[Token(Token = "0x600019F")]
		 get { } //Length: 0
	}

	[Token(Token = "0x600019F")]
	public int get_NumberOfAttempts() { }

}

