namespace UnityEngine.UIElements;

[IsReadOnly]
[Token(Token = "0x2000021")]
internal struct BindingTarget
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000045")]
	public readonly VisualElement element; //Field offset: 0x0
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x4000046")]
	public readonly BindingId bindingId; //Field offset: 0x8

	[Address(RVA = "0x1B22A10", Offset = "0x1B22A10", Length = "0x10")]
	[Token(Token = "0x6000090")]
	public BindingTarget(VisualElement element, in BindingId bindingId) { }

}

