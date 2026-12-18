namespace UnityEngine.UIElements;

[Token(Token = "0x2000150")]
internal class TabDragLocationPreview : VisualElement
{
	[Token(Token = "0x40006A9")]
	public static readonly string ussClassName; //Field offset: 0x0
	[Token(Token = "0x40006AA")]
	public static readonly string visualUssClassName; //Field offset: 0x8
	[Token(Token = "0x40006AB")]
	public static readonly string verticalUssClassName; //Field offset: 0x10
	[Token(Token = "0x40006AC")]
	public static readonly string horizontalUssClassName; //Field offset: 0x18
	[FieldOffset(Offset = "0x4A8")]
	[Token(Token = "0x40006AD")]
	private VisualElement m_Preview; //Field offset: 0x4A8

	[Token(Token = "0x170001BE")]
	internal VisualElement preview
	{
		[Address(RVA = "0x1C606AC", Offset = "0x1C606AC", Length = "0x8")]
		[Token(Token = "0x6000A38")]
		internal get { } //Length: 8
	}

	[Address(RVA = "0x1C607B4", Offset = "0x1C607B4", Length = "0x148")]
	[Token(Token = "0x6000A3A")]
	private static TabDragLocationPreview() { }

	[Address(RVA = "0x1C606B4", Offset = "0x1C606B4", Length = "0x100")]
	[Token(Token = "0x6000A39")]
	public TabDragLocationPreview() { }

	[Address(RVA = "0x1C606AC", Offset = "0x1C606AC", Length = "0x8")]
	[Token(Token = "0x6000A38")]
	internal VisualElement get_preview() { }

}

