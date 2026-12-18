namespace UnityEngine.Purchasing;

[Nullable(0)]
[NullableContext(1)]
[Token(Token = "0x200004A")]
public class Cart : ICart
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000046")]
	private readonly HashSet<CartItem> m_CartItems; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	[Token(Token = "0x4000047")]
	private IReadOnlyList<CartItem> m_CachedItemsList; //Field offset: 0x18

	[Address(RVA = "0x1882D08", Offset = "0x1882D08", Length = "0xAC")]
	[Token(Token = "0x60000C9")]
	public Cart(CartItem cartItem) { }

	[Address(RVA = "0x1883E58", Offset = "0x1883E58", Length = "0xBC")]
	[Token(Token = "0x60000CB")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x1883F14", Offset = "0x1883F14", Length = "0x1B8")]
	[Token(Token = "0x60000CC")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x1883E00", Offset = "0x1883E00", Length = "0x58")]
	[Token(Token = "0x60000CA")]
	public override IReadOnlyList<CartItem> Items() { }

}

