namespace UnityEngine.Purchasing;

[Nullable(0)]
[NullableContext(1)]
[Token(Token = "0x2000053")]
public class FailedOrder : Order
{
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400005A")]
	private PurchaseFailureReason m_FailureReason; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x400005B")]
	private string m_Details; //Field offset: 0x28

	[Token(Token = "0x1700001A")]
	public string Details
	{
		[Address(RVA = "0x1884BE0", Offset = "0x1884BE0", Length = "0x8")]
		[Token(Token = "0x60000E2")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000019")]
	public PurchaseFailureReason FailureReason
	{
		[Address(RVA = "0x1884BD8", Offset = "0x1884BD8", Length = "0x8")]
		[Token(Token = "0x60000E1")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x1882DB4", Offset = "0x1882DB4", Length = "0xA4")]
	[Token(Token = "0x60000E3")]
	public FailedOrder(ICart cart, PurchaseFailureReason reason, string details) { }

	[Address(RVA = "0x1884BE8", Offset = "0x1884BE8", Length = "0x50")]
	[Token(Token = "0x60000E4")]
	public FailedOrder(Order order, PurchaseFailureReason reason, string details) { }

	[Address(RVA = "0x1884BE0", Offset = "0x1884BE0", Length = "0x8")]
	[Token(Token = "0x60000E2")]
	public string get_Details() { }

	[Address(RVA = "0x1884BD8", Offset = "0x1884BD8", Length = "0x8")]
	[Token(Token = "0x60000E1")]
	public PurchaseFailureReason get_FailureReason() { }

}

