namespace UnityEngine.Purchasing;

[Token(Token = "0x200004E")]
internal class ConfirmOrderRequest
{
	[CompilerGenerated]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400004C")]
	private readonly PendingOrder <OrderToConfirm>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400004D")]
	private readonly Action<PendingOrder, Order> <Action>k__BackingField; //Field offset: 0x18

	[Token(Token = "0x17000017")]
	internal Action<PendingOrder, Order> Action
	{
		[Address(RVA = "0x1884B2C", Offset = "0x1884B2C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60000DB")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x17000016")]
	internal PendingOrder OrderToConfirm
	{
		[Address(RVA = "0x1884B24", Offset = "0x1884B24", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60000DA")]
		internal get { } //Length: 8
	}

	[Address(RVA = "0x1884B34", Offset = "0x1884B34", Length = "0x2C")]
	[Token(Token = "0x60000DC")]
	internal ConfirmOrderRequest(PendingOrder order, Action<PendingOrder, Order> purchaseSuccessAction) { }

	[Address(RVA = "0x1884B2C", Offset = "0x1884B2C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60000DB")]
	internal Action<PendingOrder, Order> get_Action() { }

	[Address(RVA = "0x1884B24", Offset = "0x1884B24", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60000DA")]
	internal PendingOrder get_OrderToConfirm() { }

}

