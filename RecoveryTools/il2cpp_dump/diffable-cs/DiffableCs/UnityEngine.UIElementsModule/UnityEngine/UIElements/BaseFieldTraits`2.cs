namespace UnityEngine.UIElements;

[Obsolete("BaseFieldTraits<TValueType, TValueUxmlAttributeType> is deprecated and will be removed. Use UxmlElementAttribute instead.", False)]
[Token(Token = "0x20000E6")]
public class BaseFieldTraits : UxmlTraits<TValueType>
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000468")]
	private TValueUxmlAttributeType m_Value; //Field offset: 0x0

	[Address(RVA = "0xF8FE34", Offset = "0xF8FE34", Length = "0x8C")]
	[Token(Token = "0x600070B")]
	public BaseFieldTraits`2() { }

	[Address(RVA = "0xF8FBC8", Offset = "0xF8FBC8", Length = "0x26C")]
	[Token(Token = "0x600070A")]
	public virtual void Init(VisualElement ve, IUxmlAttributes bag, CreationContext cc) { }

}

