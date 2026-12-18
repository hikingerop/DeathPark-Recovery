namespace UnityEngine.UIElements;

[IsReadOnly]
[Token(Token = "0x200001D")]
public struct BindingActivationContext
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000039")]
	private readonly VisualElement m_TargetElement; //Field offset: 0x0
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x400003A")]
	private readonly BindingId m_BindingId; //Field offset: 0x8

	[Address(RVA = "0x1B22970", Offset = "0x1B22970", Length = "0x10")]
	[Token(Token = "0x6000087")]
	internal BindingActivationContext(VisualElement element, in BindingId property) { }

}

