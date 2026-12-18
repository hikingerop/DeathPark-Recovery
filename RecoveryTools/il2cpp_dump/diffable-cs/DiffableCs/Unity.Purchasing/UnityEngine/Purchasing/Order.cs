namespace UnityEngine.Purchasing;

[Nullable(0)]
[NullableContext(1)]
[Token(Token = "0x2000059")]
public abstract class Order
{
	[CompilerGenerated]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000064")]
	private ICart <CartOrdered>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000065")]
	private readonly IOrderInfo <Info>k__BackingField; //Field offset: 0x18

	[Token(Token = "0x17000024")]
	public internal ICart CartOrdered
	{
		[Address(RVA = "0x1884C70", Offset = "0x1884C70", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60000F0")]
		 get { } //Length: 8
		[Address(RVA = "0x1884C78", Offset = "0x1884C78", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60000F1")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x17000025")]
	public IOrderInfo Info
	{
		[Address(RVA = "0x1884C80", Offset = "0x1884C80", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60000F2")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x1884354", Offset = "0x1884354", Length = "0x2C")]
	[Token(Token = "0x60000F3")]
	protected Order(ICart cart, IOrderInfo info) { }

	[Address(RVA = "0x1884C70", Offset = "0x1884C70", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60000F0")]
	public ICart get_CartOrdered() { }

	[Address(RVA = "0x1884C80", Offset = "0x1884C80", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60000F2")]
	public IOrderInfo get_Info() { }

	[Address(RVA = "0x1884C78", Offset = "0x1884C78", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60000F1")]
	internal void set_CartOrdered(ICart value) { }

}

