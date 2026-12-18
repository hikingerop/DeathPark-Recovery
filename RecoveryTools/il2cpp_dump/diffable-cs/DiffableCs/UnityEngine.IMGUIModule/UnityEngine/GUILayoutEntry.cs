namespace UnityEngine;

[Token(Token = "0x2000023")]
[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule"})]
internal class GUILayoutEntry
{
	[Token(Token = "0x40000D7")]
	internal static Rect kDummyRect; //Field offset: 0x0
	[Token(Token = "0x40000D8")]
	protected static int indent; //Field offset: 0x10
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40000CE")]
	public float minWidth; //Field offset: 0x10
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x40000CF")]
	public float maxWidth; //Field offset: 0x14
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40000D0")]
	public float minHeight; //Field offset: 0x18
	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x40000D1")]
	public float maxHeight; //Field offset: 0x1C
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40000D2")]
	public Rect rect; //Field offset: 0x20
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x40000D3")]
	public int stretchWidth; //Field offset: 0x30
	[FieldOffset(Offset = "0x34")]
	[Token(Token = "0x40000D4")]
	public int stretchHeight; //Field offset: 0x34
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x40000D5")]
	public bool consideredForMargin; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x40000D6")]
	private GUIStyle m_Style; //Field offset: 0x40

	[Token(Token = "0x17000076")]
	public override int marginBottom
	{
		[Address(RVA = "0x1A8DD94", Offset = "0x1A8DD94", Length = "0x24")]
		[Token(Token = "0x60001ED")]
		 get { } //Length: 36
	}

	[Token(Token = "0x17000077")]
	public int marginHorizontal
	{
		[Address(RVA = "0x1A8DDB8", Offset = "0x1A8DDB8", Length = "0x3C")]
		[Token(Token = "0x60001EE")]
		 get { } //Length: 60
	}

	[Token(Token = "0x17000073")]
	public override int marginLeft
	{
		[Address(RVA = "0x1A8DD28", Offset = "0x1A8DD28", Length = "0x24")]
		[Token(Token = "0x60001EA")]
		 get { } //Length: 36
	}

	[Token(Token = "0x17000074")]
	public override int marginRight
	{
		[Address(RVA = "0x1A8DD4C", Offset = "0x1A8DD4C", Length = "0x24")]
		[Token(Token = "0x60001EB")]
		 get { } //Length: 36
	}

	[Token(Token = "0x17000075")]
	public override int marginTop
	{
		[Address(RVA = "0x1A8DD70", Offset = "0x1A8DD70", Length = "0x24")]
		[Token(Token = "0x60001EC")]
		 get { } //Length: 36
	}

	[Token(Token = "0x17000078")]
	public int marginVertical
	{
		[Address(RVA = "0x1A8DDF4", Offset = "0x1A8DDF4", Length = "0x3C")]
		[Token(Token = "0x60001EF")]
		 get { } //Length: 60
	}

	[Token(Token = "0x17000072")]
	public GUIStyle style
	{
		[Address(RVA = "0x1A8DD20", Offset = "0x1A8DD20", Length = "0x8")]
		[Token(Token = "0x60001E8")]
		 get { } //Length: 8
		[Address(RVA = "0x1A864DC", Offset = "0x1A864DC", Length = "0x10")]
		[Token(Token = "0x60001E9")]
		 set { } //Length: 16
	}

	[Address(RVA = "0x1A8E6E0", Offset = "0x1A8E6E0", Length = "0x5C")]
	[Token(Token = "0x60001F9")]
	private static GUILayoutEntry() { }

	[Address(RVA = "0x1A87234", Offset = "0x1A87234", Length = "0xD4")]
	[Token(Token = "0x60001F1")]
	public GUILayoutEntry(float _minWidth, float _maxWidth, float _minHeight, float _maxHeight, GUIStyle _style, GUILayoutOption[] options) { }

	[Address(RVA = "0x1A8DE30", Offset = "0x1A8DE30", Length = "0xD4")]
	[Token(Token = "0x60001F0")]
	public GUILayoutEntry(float _minWidth, float _maxWidth, float _minHeight, float _maxHeight, GUIStyle _style) { }

	[Address(RVA = "0x1A8DFA0", Offset = "0x1A8DFA0", Length = "0x2CC")]
	[Token(Token = "0x60001F7")]
	public override void ApplyOptions(GUILayoutOption[] options) { }

	[Address(RVA = "0x1A8DF24", Offset = "0x1A8DF24", Length = "0x7C")]
	[Token(Token = "0x60001F6")]
	protected override void ApplyStyleSettings(GUIStyle style) { }

	[Address(RVA = "0x1A8DF08", Offset = "0x1A8DF08", Length = "0x4")]
	[Token(Token = "0x60001F3")]
	public override void CalcHeight() { }

	[Address(RVA = "0x1A8DF04", Offset = "0x1A8DF04", Length = "0x4")]
	[Token(Token = "0x60001F2")]
	public override void CalcWidth() { }

	[Address(RVA = "0x1A8DD94", Offset = "0x1A8DD94", Length = "0x24")]
	[Token(Token = "0x60001ED")]
	public override int get_marginBottom() { }

	[Address(RVA = "0x1A8DDB8", Offset = "0x1A8DDB8", Length = "0x3C")]
	[Token(Token = "0x60001EE")]
	public int get_marginHorizontal() { }

	[Address(RVA = "0x1A8DD28", Offset = "0x1A8DD28", Length = "0x24")]
	[Token(Token = "0x60001EA")]
	public override int get_marginLeft() { }

	[Address(RVA = "0x1A8DD4C", Offset = "0x1A8DD4C", Length = "0x24")]
	[Token(Token = "0x60001EB")]
	public override int get_marginRight() { }

	[Address(RVA = "0x1A8DD70", Offset = "0x1A8DD70", Length = "0x24")]
	[Token(Token = "0x60001EC")]
	public override int get_marginTop() { }

	[Address(RVA = "0x1A8DDF4", Offset = "0x1A8DDF4", Length = "0x3C")]
	[Token(Token = "0x60001EF")]
	public int get_marginVertical() { }

	[Address(RVA = "0x1A8DD20", Offset = "0x1A8DD20", Length = "0x8")]
	[Token(Token = "0x60001E8")]
	public GUIStyle get_style() { }

	[Address(RVA = "0x1A864DC", Offset = "0x1A864DC", Length = "0x10")]
	[Token(Token = "0x60001E9")]
	public void set_style(GUIStyle value) { }

	[Address(RVA = "0x1A8DF0C", Offset = "0x1A8DF0C", Length = "0xC")]
	[Token(Token = "0x60001F4")]
	public override void SetHorizontal(float x, float width) { }

	[Address(RVA = "0x1A8DF18", Offset = "0x1A8DF18", Length = "0xC")]
	[Token(Token = "0x60001F5")]
	public override void SetVertical(float y, float height) { }

	[Address(RVA = "0x1A8E26C", Offset = "0x1A8E26C", Length = "0x474")]
	[Token(Token = "0x60001F8")]
	public virtual string ToString() { }

}

