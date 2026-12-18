namespace UnityEngine.Purchasing;

[Token(Token = "0x200005B")]
public class Orders
{
	[CompilerGenerated]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000069")]
	private readonly IReadOnlyList<ConfirmedOrder> <ConfirmedOrders>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400006A")]
	private readonly IReadOnlyList<PendingOrder> <PendingOrders>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400006B")]
	private readonly IReadOnlyList<DeferredOrder> <DeferredOrders>k__BackingField; //Field offset: 0x20

	[Token(Token = "0x1700002A")]
	public IReadOnlyList<ConfirmedOrder> ConfirmedOrders
	{
		[Address(RVA = "0x1884F68", Offset = "0x1884F68", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60000FF")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700002C")]
	public IReadOnlyList<DeferredOrder> DeferredOrders
	{
		[Address(RVA = "0x1884F78", Offset = "0x1884F78", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000101")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700002B")]
	public IReadOnlyList<PendingOrder> PendingOrders
	{
		[Address(RVA = "0x1884F70", Offset = "0x1884F70", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000100")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x1884F2C", Offset = "0x1884F2C", Length = "0x3C")]
	[Token(Token = "0x60000FE")]
	public Orders(IReadOnlyList<ConfirmedOrder> confirmedOrders, IReadOnlyList<PendingOrder> pendingOrders, IReadOnlyList<DeferredOrder> deferredOrders) { }

	[Address(RVA = "0x1884F68", Offset = "0x1884F68", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60000FF")]
	public IReadOnlyList<ConfirmedOrder> get_ConfirmedOrders() { }

	[Address(RVA = "0x1884F78", Offset = "0x1884F78", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000101")]
	public IReadOnlyList<DeferredOrder> get_DeferredOrders() { }

	[Address(RVA = "0x1884F70", Offset = "0x1884F70", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000100")]
	public IReadOnlyList<PendingOrder> get_PendingOrders() { }

}

