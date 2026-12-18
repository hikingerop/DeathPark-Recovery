namespace UnityEngine.Purchasing.Models;

[Token(Token = "0x2000119")]
internal interface IGoogleBillingResult
{

	[Token(Token = "0x17000070")]
	public string debugMessage
	{
		[Token(Token = "0x6000352")]
		 get { } //Length: 0
	}

	[Token(Token = "0x1700006F")]
	public GoogleBillingResponseCode responseCode
	{
		[Token(Token = "0x6000351")]
		 get { } //Length: 0
	}

	[Token(Token = "0x6000352")]
	public string get_debugMessage() { }

	[Token(Token = "0x6000351")]
	public GoogleBillingResponseCode get_responseCode() { }

}

