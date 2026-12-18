namespace UnityEngine.UIElements;

[Token(Token = "0x2000127")]
public class PopupWindow : TextElement
{
	[Obsolete("UxmlFactory is deprecated and will be removed. Use UxmlElementAttribute instead.", False)]
	[Token(Token = "0x2000128")]
	internal class UxmlFactory : UxmlFactory<PopupWindow, UxmlTraits>
	{

		[Address(RVA = "0x1C4EE00", Offset = "0x1C4EE00", Length = "0x48")]
		[Token(Token = "0x6000932")]
		public UxmlFactory() { }

	}

	[Obsolete("UxmlTraits is deprecated and will be removed. Use UxmlElementAttribute instead.", False)]
	[Token(Token = "0x2000129")]
	internal class UxmlTraits : UxmlTraits
	{

		[Address(RVA = "0x1C4EE48", Offset = "0x1C4EE48", Length = "0x8")]
		[Token(Token = "0x6000933")]
		public UxmlTraits() { }

	}

	[Token(Token = "0x40005BB")]
	public static readonly string ussClassName; //Field offset: 0x0
	[Token(Token = "0x40005BC")]
	public static readonly string contentUssClassName; //Field offset: 0x8
	[FieldOffset(Offset = "0x5A8")]
	[Token(Token = "0x40005BA")]
	private VisualElement m_ContentContainer; //Field offset: 0x5A8

	[Token(Token = "0x1700018B")]
	public virtual VisualElement contentContainer
	{
		[Address(RVA = "0x1C4ED58", Offset = "0x1C4ED58", Length = "0x8")]
		[Token(Token = "0x6000930")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x1C4ED60", Offset = "0x1C4ED60", Length = "0xA0")]
	[Token(Token = "0x6000931")]
	private static PopupWindow() { }

	[Address(RVA = "0x1C4EC2C", Offset = "0x1C4EC2C", Length = "0x12C")]
	[Token(Token = "0x600092F")]
	public PopupWindow() { }

	[Address(RVA = "0x1C4ED58", Offset = "0x1C4ED58", Length = "0x8")]
	[Token(Token = "0x6000930")]
	public virtual VisualElement get_contentContainer() { }

}

