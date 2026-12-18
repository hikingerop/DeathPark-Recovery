namespace UnityEngine.Purchasing;

[NullableContext(2)]
[Token(Token = "0x200002D")]
public interface IAppleStoreExtendedPurchaseService
{

	[Obsolete]
	[Token(Token = "0x1700000A")]
	public string appReceipt
	{
		[Token(Token = "0x600007E")]
		 get { } //Length: 0
	}

	[Token(Token = "0x600007E")]
	public string get_appReceipt() { }

}

