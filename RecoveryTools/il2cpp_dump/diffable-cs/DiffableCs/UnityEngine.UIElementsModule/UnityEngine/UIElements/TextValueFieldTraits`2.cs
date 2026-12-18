namespace UnityEngine.UIElements;

[MovedFrom(True, "UnityEditor.UIElements", "UnityEditor.UIElementsModule", null)]
[Obsolete("TextValueFieldTraits<TValueType, TValueUxmlAttributeType> is deprecated and will be removed. Use UxmlElementAttribute instead.", False)]
[Token(Token = "0x200015C")]
public class TextValueFieldTraits : BaseFieldTraits<TValueType, TValueUxmlAttributeType>
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40006E0")]
	private UxmlStringAttributeDescription m_PlaceholderText; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40006E1")]
	private UxmlBoolAttributeDescription m_HidePlaceholderOnFocus; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40006E2")]
	private UxmlBoolAttributeDescription m_IsReadOnly; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40006E3")]
	private UxmlBoolAttributeDescription m_IsDelayed; //Field offset: 0x0

	[Address(RVA = "0x106F254", Offset = "0x106F254", Length = "0x154")]
	[Token(Token = "0x6000A9C")]
	public TextValueFieldTraits`2() { }

	[Address(RVA = "0x106EF34", Offset = "0x106EF34", Length = "0x320")]
	[Token(Token = "0x6000A9B")]
	public virtual void Init(VisualElement ve, IUxmlAttributes bag, CreationContext cc) { }

}

