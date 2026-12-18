namespace UnityEngine.UI;

[Token(Token = "0x200001C")]
public class FontData : ISerializationCallbackReceiver
{
	[FieldOffset(Offset = "0x10")]
	[FormerlySerializedAs("font")]
	[SerializeField]
	[Token(Token = "0x4000060")]
	private Font m_Font; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[FormerlySerializedAs("fontSize")]
	[SerializeField]
	[Token(Token = "0x4000061")]
	private int m_FontSize; //Field offset: 0x18
	[FieldOffset(Offset = "0x1C")]
	[FormerlySerializedAs("fontStyle")]
	[SerializeField]
	[Token(Token = "0x4000062")]
	private FontStyle m_FontStyle; //Field offset: 0x1C
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	[Token(Token = "0x4000063")]
	private bool m_BestFit; //Field offset: 0x20
	[FieldOffset(Offset = "0x24")]
	[SerializeField]
	[Token(Token = "0x4000064")]
	private int m_MinSize; //Field offset: 0x24
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	[Token(Token = "0x4000065")]
	private int m_MaxSize; //Field offset: 0x28
	[FieldOffset(Offset = "0x2C")]
	[FormerlySerializedAs("alignment")]
	[SerializeField]
	[Token(Token = "0x4000066")]
	private TextAnchor m_Alignment; //Field offset: 0x2C
	[FieldOffset(Offset = "0x30")]
	[SerializeField]
	[Token(Token = "0x4000067")]
	private bool m_AlignByGeometry; //Field offset: 0x30
	[FieldOffset(Offset = "0x31")]
	[FormerlySerializedAs("richText")]
	[SerializeField]
	[Token(Token = "0x4000068")]
	private bool m_RichText; //Field offset: 0x31
	[FieldOffset(Offset = "0x34")]
	[SerializeField]
	[Token(Token = "0x4000069")]
	private HorizontalWrapMode m_HorizontalOverflow; //Field offset: 0x34
	[FieldOffset(Offset = "0x38")]
	[SerializeField]
	[Token(Token = "0x400006A")]
	private VerticalWrapMode m_VerticalOverflow; //Field offset: 0x38
	[FieldOffset(Offset = "0x3C")]
	[SerializeField]
	[Token(Token = "0x400006B")]
	private float m_LineSpacing; //Field offset: 0x3C

	[Token(Token = "0x17000030")]
	public bool alignByGeometry
	{
		[Address(RVA = "0x1B157B4", Offset = "0x1B157B4", Length = "0x8")]
		[Token(Token = "0x60000D2")]
		 get { } //Length: 8
		[Address(RVA = "0x1B157BC", Offset = "0x1B157BC", Length = "0x8")]
		[Token(Token = "0x60000D3")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700002F")]
	public TextAnchor alignment
	{
		[Address(RVA = "0x1B157A4", Offset = "0x1B157A4", Length = "0x8")]
		[Token(Token = "0x60000D0")]
		 get { } //Length: 8
		[Address(RVA = "0x1B157AC", Offset = "0x1B157AC", Length = "0x8")]
		[Token(Token = "0x60000D1")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700002C")]
	public bool bestFit
	{
		[Address(RVA = "0x1B15774", Offset = "0x1B15774", Length = "0x8")]
		[Token(Token = "0x60000CA")]
		 get { } //Length: 8
		[Address(RVA = "0x1B1577C", Offset = "0x1B1577C", Length = "0x8")]
		[Token(Token = "0x60000CB")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000028")]
	public static FontData defaultFontData
	{
		[Address(RVA = "0x1B156AC", Offset = "0x1B156AC", Length = "0x90")]
		[Token(Token = "0x60000C3")]
		 get { } //Length: 144
	}

	[Token(Token = "0x17000029")]
	public Font font
	{
		[Address(RVA = "0x1B15744", Offset = "0x1B15744", Length = "0x8")]
		[Token(Token = "0x60000C4")]
		 get { } //Length: 8
		[Address(RVA = "0x1B1574C", Offset = "0x1B1574C", Length = "0x8")]
		[Token(Token = "0x60000C5")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700002A")]
	public int fontSize
	{
		[Address(RVA = "0x1B15754", Offset = "0x1B15754", Length = "0x8")]
		[Token(Token = "0x60000C6")]
		 get { } //Length: 8
		[Address(RVA = "0x1B1575C", Offset = "0x1B1575C", Length = "0x8")]
		[Token(Token = "0x60000C7")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700002B")]
	public FontStyle fontStyle
	{
		[Address(RVA = "0x1B15764", Offset = "0x1B15764", Length = "0x8")]
		[Token(Token = "0x60000C8")]
		 get { } //Length: 8
		[Address(RVA = "0x1B1576C", Offset = "0x1B1576C", Length = "0x8")]
		[Token(Token = "0x60000C9")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000032")]
	public HorizontalWrapMode horizontalOverflow
	{
		[Address(RVA = "0x1B157D4", Offset = "0x1B157D4", Length = "0x8")]
		[Token(Token = "0x60000D6")]
		 get { } //Length: 8
		[Address(RVA = "0x1B157DC", Offset = "0x1B157DC", Length = "0x8")]
		[Token(Token = "0x60000D7")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000034")]
	public float lineSpacing
	{
		[Address(RVA = "0x1B157F4", Offset = "0x1B157F4", Length = "0x8")]
		[Token(Token = "0x60000DA")]
		 get { } //Length: 8
		[Address(RVA = "0x1B157FC", Offset = "0x1B157FC", Length = "0x8")]
		[Token(Token = "0x60000DB")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700002E")]
	public int maxSize
	{
		[Address(RVA = "0x1B15794", Offset = "0x1B15794", Length = "0x8")]
		[Token(Token = "0x60000CE")]
		 get { } //Length: 8
		[Address(RVA = "0x1B1579C", Offset = "0x1B1579C", Length = "0x8")]
		[Token(Token = "0x60000CF")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700002D")]
	public int minSize
	{
		[Address(RVA = "0x1B15784", Offset = "0x1B15784", Length = "0x8")]
		[Token(Token = "0x60000CC")]
		 get { } //Length: 8
		[Address(RVA = "0x1B1578C", Offset = "0x1B1578C", Length = "0x8")]
		[Token(Token = "0x60000CD")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000031")]
	public bool richText
	{
		[Address(RVA = "0x1B157C4", Offset = "0x1B157C4", Length = "0x8")]
		[Token(Token = "0x60000D4")]
		 get { } //Length: 8
		[Address(RVA = "0x1B157CC", Offset = "0x1B157CC", Length = "0x8")]
		[Token(Token = "0x60000D5")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000033")]
	public VerticalWrapMode verticalOverflow
	{
		[Address(RVA = "0x1B157E4", Offset = "0x1B157E4", Length = "0x8")]
		[Token(Token = "0x60000D8")]
		 get { } //Length: 8
		[Address(RVA = "0x1B157EC", Offset = "0x1B157EC", Length = "0x8")]
		[Token(Token = "0x60000D9")]
		 set { } //Length: 8
	}

	[Address(RVA = "0x1B1573C", Offset = "0x1B1573C", Length = "0x8")]
	[Token(Token = "0x60000DE")]
	public FontData() { }

	[Address(RVA = "0x1B157B4", Offset = "0x1B157B4", Length = "0x8")]
	[Token(Token = "0x60000D2")]
	public bool get_alignByGeometry() { }

	[Address(RVA = "0x1B157A4", Offset = "0x1B157A4", Length = "0x8")]
	[Token(Token = "0x60000D0")]
	public TextAnchor get_alignment() { }

	[Address(RVA = "0x1B15774", Offset = "0x1B15774", Length = "0x8")]
	[Token(Token = "0x60000CA")]
	public bool get_bestFit() { }

	[Address(RVA = "0x1B156AC", Offset = "0x1B156AC", Length = "0x90")]
	[Token(Token = "0x60000C3")]
	public static FontData get_defaultFontData() { }

	[Address(RVA = "0x1B15744", Offset = "0x1B15744", Length = "0x8")]
	[Token(Token = "0x60000C4")]
	public Font get_font() { }

	[Address(RVA = "0x1B15754", Offset = "0x1B15754", Length = "0x8")]
	[Token(Token = "0x60000C6")]
	public int get_fontSize() { }

	[Address(RVA = "0x1B15764", Offset = "0x1B15764", Length = "0x8")]
	[Token(Token = "0x60000C8")]
	public FontStyle get_fontStyle() { }

	[Address(RVA = "0x1B157D4", Offset = "0x1B157D4", Length = "0x8")]
	[Token(Token = "0x60000D6")]
	public HorizontalWrapMode get_horizontalOverflow() { }

	[Address(RVA = "0x1B157F4", Offset = "0x1B157F4", Length = "0x8")]
	[Token(Token = "0x60000DA")]
	public float get_lineSpacing() { }

	[Address(RVA = "0x1B15794", Offset = "0x1B15794", Length = "0x8")]
	[Token(Token = "0x60000CE")]
	public int get_maxSize() { }

	[Address(RVA = "0x1B15784", Offset = "0x1B15784", Length = "0x8")]
	[Token(Token = "0x60000CC")]
	public int get_minSize() { }

	[Address(RVA = "0x1B157C4", Offset = "0x1B157C4", Length = "0x8")]
	[Token(Token = "0x60000D4")]
	public bool get_richText() { }

	[Address(RVA = "0x1B157E4", Offset = "0x1B157E4", Length = "0x8")]
	[Token(Token = "0x60000D8")]
	public VerticalWrapMode get_verticalOverflow() { }

	[Address(RVA = "0x1B157BC", Offset = "0x1B157BC", Length = "0x8")]
	[Token(Token = "0x60000D3")]
	public void set_alignByGeometry(bool value) { }

	[Address(RVA = "0x1B157AC", Offset = "0x1B157AC", Length = "0x8")]
	[Token(Token = "0x60000D1")]
	public void set_alignment(TextAnchor value) { }

	[Address(RVA = "0x1B1577C", Offset = "0x1B1577C", Length = "0x8")]
	[Token(Token = "0x60000CB")]
	public void set_bestFit(bool value) { }

	[Address(RVA = "0x1B1574C", Offset = "0x1B1574C", Length = "0x8")]
	[Token(Token = "0x60000C5")]
	public void set_font(Font value) { }

	[Address(RVA = "0x1B1575C", Offset = "0x1B1575C", Length = "0x8")]
	[Token(Token = "0x60000C7")]
	public void set_fontSize(int value) { }

	[Address(RVA = "0x1B1576C", Offset = "0x1B1576C", Length = "0x8")]
	[Token(Token = "0x60000C9")]
	public void set_fontStyle(FontStyle value) { }

	[Address(RVA = "0x1B157DC", Offset = "0x1B157DC", Length = "0x8")]
	[Token(Token = "0x60000D7")]
	public void set_horizontalOverflow(HorizontalWrapMode value) { }

	[Address(RVA = "0x1B157FC", Offset = "0x1B157FC", Length = "0x8")]
	[Token(Token = "0x60000DB")]
	public void set_lineSpacing(float value) { }

	[Address(RVA = "0x1B1579C", Offset = "0x1B1579C", Length = "0x8")]
	[Token(Token = "0x60000CF")]
	public void set_maxSize(int value) { }

	[Address(RVA = "0x1B1578C", Offset = "0x1B1578C", Length = "0x8")]
	[Token(Token = "0x60000CD")]
	public void set_minSize(int value) { }

	[Address(RVA = "0x1B157CC", Offset = "0x1B157CC", Length = "0x8")]
	[Token(Token = "0x60000D5")]
	public void set_richText(bool value) { }

	[Address(RVA = "0x1B157EC", Offset = "0x1B157EC", Length = "0x8")]
	[Token(Token = "0x60000D9")]
	public void set_verticalOverflow(VerticalWrapMode value) { }

	[Address(RVA = "0x1B15808", Offset = "0x1B15808", Length = "0x40")]
	[Token(Token = "0x60000DD")]
	private override void UnityEngine.ISerializationCallbackReceiver.OnAfterDeserialize() { }

	[Address(RVA = "0x1B15804", Offset = "0x1B15804", Length = "0x4")]
	[Token(Token = "0x60000DC")]
	private override void UnityEngine.ISerializationCallbackReceiver.OnBeforeSerialize() { }

}

