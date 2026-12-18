namespace UnityEngine.Purchasing;

[Token(Token = "0x200003E")]
public interface ICart
{

	[Token(Token = "0x60000A0")]
	public IReadOnlyList<CartItem> Items() { }

}

