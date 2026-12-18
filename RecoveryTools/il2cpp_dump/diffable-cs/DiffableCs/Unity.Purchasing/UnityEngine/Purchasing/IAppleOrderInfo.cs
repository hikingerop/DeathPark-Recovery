namespace UnityEngine.Purchasing;

[NullableContext(2)]
[Token(Token = "0x2000055")]
public interface IAppleOrderInfo
{

	[Token(Token = "0x1700001D")]
	public string AppReceipt
	{
		[Token(Token = "0x60000E8")]
		 get { } //Length: 0
	}

	[Nullable(1)]
	[Token(Token = "0x1700001E")]
	public string StoreName
	{
		[NullableContext(1)]
		[Token(Token = "0x60000E9")]
		 get { } //Length: 0
	}

	[Token(Token = "0x60000E8")]
	public string get_AppReceipt() { }

	[NullableContext(1)]
	[Token(Token = "0x60000E9")]
	public string get_StoreName() { }

}

