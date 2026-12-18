namespace UnityEngine.Purchasing;

[Nullable(0)]
[NullableContext(1)]
[Token(Token = "0x20000D2")]
public class PurchaseFailureDescription
{
	[CompilerGenerated]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40001C1")]
	private CartItem <item>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40001C2")]
	private PurchaseFailureReason <reason>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40001C3")]
	private string <message>k__BackingField; //Field offset: 0x20

	[Token(Token = "0x17000062")]
	public private CartItem item
	{
		[Address(RVA = "0x18964BC", Offset = "0x18964BC", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60002BA")]
		 get { } //Length: 8
		[Address(RVA = "0x18964C4", Offset = "0x18964C4", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60002BB")]
		private set { } //Length: 8
	}

	[Token(Token = "0x17000064")]
	public private string message
	{
		[Address(RVA = "0x18964DC", Offset = "0x18964DC", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60002BE")]
		 get { } //Length: 8
		[Address(RVA = "0x18964E4", Offset = "0x18964E4", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60002BF")]
		private set { } //Length: 8
	}

	[Token(Token = "0x17000063")]
	public private PurchaseFailureReason reason
	{
		[Address(RVA = "0x18964CC", Offset = "0x18964CC", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60002BC")]
		 get { } //Length: 8
		[Address(RVA = "0x18964D4", Offset = "0x18964D4", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60002BD")]
		private set { } //Length: 8
	}

	[Address(RVA = "0x189647C", Offset = "0x189647C", Length = "0x40")]
	[Token(Token = "0x60002B9")]
	public PurchaseFailureDescription(CartItem item, PurchaseFailureReason reason, string message) { }

	[Address(RVA = "0x18964EC", Offset = "0x18964EC", Length = "0x118")]
	[Token(Token = "0x60002C0")]
	internal FailedOrder ConvertToFailedOrder(string transactionId = "") { }

	[Address(RVA = "0x18964BC", Offset = "0x18964BC", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60002BA")]
	public CartItem get_item() { }

	[Address(RVA = "0x18964DC", Offset = "0x18964DC", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60002BE")]
	public string get_message() { }

	[Address(RVA = "0x18964CC", Offset = "0x18964CC", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60002BC")]
	public PurchaseFailureReason get_reason() { }

	[Address(RVA = "0x18964C4", Offset = "0x18964C4", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60002BB")]
	private void set_item(CartItem value) { }

	[Address(RVA = "0x18964E4", Offset = "0x18964E4", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60002BF")]
	private void set_message(string value) { }

	[Address(RVA = "0x18964D4", Offset = "0x18964D4", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60002BD")]
	private void set_reason(PurchaseFailureReason value) { }

}

