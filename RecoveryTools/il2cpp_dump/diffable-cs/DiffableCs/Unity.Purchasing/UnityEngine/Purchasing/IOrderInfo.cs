namespace UnityEngine.Purchasing;

[NullableContext(1)]
[Token(Token = "0x2000056")]
public interface IOrderInfo
{

	[Token(Token = "0x1700001F")]
	public List<IPurchasedProductInfo> PurchasedProductInfo
	{
		[Token(Token = "0x60000EA")]
		 get { } //Length: 0
		[Token(Token = "0x60000EB")]
		 set { } //Length: 0
	}

	[Token(Token = "0x17000020")]
	public string Receipt
	{
		[Token(Token = "0x60000EC")]
		 get { } //Length: 0
	}

	[Token(Token = "0x17000021")]
	public string TransactionID
	{
		[Token(Token = "0x60000ED")]
		 get { } //Length: 0
	}

	[Token(Token = "0x60000EA")]
	public List<IPurchasedProductInfo> get_PurchasedProductInfo() { }

	[Token(Token = "0x60000EC")]
	public string get_Receipt() { }

	[Token(Token = "0x60000ED")]
	public string get_TransactionID() { }

	[Token(Token = "0x60000EB")]
	public void set_PurchasedProductInfo(List<IPurchasedProductInfo> value) { }

}

