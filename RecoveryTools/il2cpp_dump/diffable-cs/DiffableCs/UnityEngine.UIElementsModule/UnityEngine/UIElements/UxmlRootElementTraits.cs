namespace UnityEngine.UIElements;

[Obsolete("UxmlRootElementTraits is deprecated and will be removed. Use UxmlElementAttribute instead.", False)]
[Token(Token = "0x2000485")]
public class UxmlRootElementTraits : UxmlTraits
{
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000F21")]
	protected UxmlStringAttributeDescription m_Name; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000F22")]
	private UxmlStringAttributeDescription m_Class; //Field offset: 0x20

	[Address(RVA = "0x1BAB3E8", Offset = "0x1BAB3E8", Length = "0xC0")]
	[Token(Token = "0x600222C")]
	public UxmlRootElementTraits() { }

}

