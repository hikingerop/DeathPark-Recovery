namespace UnityEngine.UIElements.Internal;

[Token(Token = "0x2000608")]
internal class MultiColumnHeaderColumnSortIndicator : VisualElement
{
	[Token(Token = "0x400163F")]
	public static readonly string ussClassName; //Field offset: 0x0
	[Token(Token = "0x4001640")]
	public static readonly string arrowUssClassName; //Field offset: 0x8
	[Token(Token = "0x4001641")]
	public static readonly string indexLabelUssClassName; //Field offset: 0x10
	[FieldOffset(Offset = "0x4A8")]
	[Token(Token = "0x4001642")]
	private Label m_IndexLabel; //Field offset: 0x4A8

	[Token(Token = "0x17000AD8")]
	public string sortOrderLabel
	{
		[Address(RVA = "0x1C178CC", Offset = "0x1C178CC", Length = "0x20")]
		[Token(Token = "0x6002A24")]
		 set { } //Length: 32
	}

	[Address(RVA = "0x1C17A54", Offset = "0x1C17A54", Length = "0x10C")]
	[Token(Token = "0x6002A26")]
	private static MultiColumnHeaderColumnSortIndicator() { }

	[Address(RVA = "0x1C178EC", Offset = "0x1C178EC", Length = "0x168")]
	[Token(Token = "0x6002A25")]
	public MultiColumnHeaderColumnSortIndicator() { }

	[Address(RVA = "0x1C178CC", Offset = "0x1C178CC", Length = "0x20")]
	[Token(Token = "0x6002A24")]
	public void set_sortOrderLabel(string value) { }

}

