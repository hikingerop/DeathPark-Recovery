namespace UnityEngine.UIElements;

[IsReadOnly]
[Token(Token = "0x2000041")]
public struct DataSourceContextChanged
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000142")]
	private readonly VisualElement m_TargetElement; //Field offset: 0x0
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x4000143")]
	private readonly BindingId m_BindingId; //Field offset: 0x8
	[FieldOffset(Offset = "0xA0")]
	[Token(Token = "0x4000144")]
	private readonly DataSourceContext m_PreviousContext; //Field offset: 0xA0
	[FieldOffset(Offset = "0x138")]
	[Token(Token = "0x4000145")]
	private readonly DataSourceContext m_NewContext; //Field offset: 0x138

	[Address(RVA = "0x1B36FEC", Offset = "0x1B36FEC", Length = "0x5C")]
	[Token(Token = "0x60001FC")]
	internal DataSourceContextChanged(VisualElement element, in BindingId bindingId, in DataSourceContext previousContext, in DataSourceContext newContext) { }

}

