namespace UnityEngine.UIElements;

[Token(Token = "0x20000F5")]
public class Label : TextElement
{
	[Obsolete("UxmlFactory is deprecated and will be removed. Use UxmlElementAttribute instead.", False)]
	[Token(Token = "0x20000F6")]
	internal class UxmlFactory : UxmlFactory<Label, UxmlTraits>
	{

		[Address(RVA = "0x1C3BBAC", Offset = "0x1C3BBAC", Length = "0x48")]
		[Token(Token = "0x60007AF")]
		public UxmlFactory() { }

	}

	[Obsolete("UxmlTraits is deprecated and will be removed. Use UxmlElementAttribute instead.", False)]
	[Token(Token = "0x20000F7")]
	internal class UxmlTraits : UxmlTraits
	{

		[Address(RVA = "0x1C3BBF4", Offset = "0x1C3BBF4", Length = "0x8")]
		[Token(Token = "0x60007B0")]
		public UxmlTraits() { }

	}

	[Token(Token = "0x40004BF")]
	public static readonly string ussClassName; //Field offset: 0x0

	[Address(RVA = "0x1C3BB4C", Offset = "0x1C3BB4C", Length = "0x60")]
	[Token(Token = "0x60007AE")]
	private static Label() { }

	[Address(RVA = "0x1C330AC", Offset = "0x1C330AC", Length = "0xB8")]
	[Token(Token = "0x60007AD")]
	public Label(string text) { }

	[Address(RVA = "0x1C3BB34", Offset = "0x1C3BB34", Length = "0x18")]
	[Token(Token = "0x60007AC")]
	public Label() { }

}

