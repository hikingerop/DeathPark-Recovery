namespace UnityEngine;

[Token(Token = "0x2000030")]
public class TextEditor
{
	[Token(Token = "0x2000031")]
	internal enum DblClickSnapping
	{
		WORDS = 0,
		PARAGRAPHS = 1,
	}

	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000155")]
	private readonly GUIContent m_Content; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000156")]
	private TextSelectingUtilities m_TextSelecting; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000157")]
	internal TextEditingUtilities m_TextEditing; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000158")]
	internal IMGUITextHandle m_TextHandle; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000159")]
	public TouchScreenKeyboard keyboardOnScreen; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x400015A")]
	public int controlID; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x400015B")]
	public GUIStyle style; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Obsolete("'hasHorizontalCursorPos' has been deprecated. Changes to this member will not be observed. Use 'hasHorizontalCursor' instead.", True)]
	[Token(Token = "0x400015C")]
	public bool hasHorizontalCursorPos; //Field offset: 0x48
	[FieldOffset(Offset = "0x49")]
	[Token(Token = "0x400015D")]
	public bool isPasswordField; //Field offset: 0x49
	[FieldOffset(Offset = "0x4C")]
	[Token(Token = "0x400015E")]
	public Vector2 scrollOffset; //Field offset: 0x4C
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x400015F")]
	private string m_TextWithWhitespace; //Field offset: 0x58
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x4000160")]
	private Rect <position>k__BackingField; //Field offset: 0x60
	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x4000161")]
	public Vector2 graphicalCursorPos; //Field offset: 0x70
	[FieldOffset(Offset = "0x78")]
	[Token(Token = "0x4000162")]
	private Vector2 lastCursorPos; //Field offset: 0x78
	[FieldOffset(Offset = "0x80")]
	[Token(Token = "0x4000163")]
	private Vector2 previousContentSize; //Field offset: 0x80

	[Token(Token = "0x1700008A")]
	public Rect position
	{
		[Address(RVA = "0x1A967D4", Offset = "0x1A967D4", Length = "0xC")]
		[CompilerGenerated]
		[Token(Token = "0x6000267")]
		 get { } //Length: 12
	}

	[Token(Token = "0x17000087")]
	public bool showCursor
	{
		[Address(RVA = "0x1A964E0", Offset = "0x1A964E0", Length = "0x18")]
		[Token(Token = "0x6000262")]
		 get { } //Length: 24
	}

	[Token(Token = "0x17000088")]
	public string text
	{
		[Address(RVA = "0x1A964F8", Offset = "0x1A964F8", Length = "0x18")]
		[Token(Token = "0x6000263")]
		 get { } //Length: 24
		[Address(RVA = "0x1A96510", Offset = "0x1A96510", Length = "0xB8")]
		[Token(Token = "0x6000264")]
		 set { } //Length: 184
	}

	[Token(Token = "0x17000089")]
	internal string textWithWhitespace
	{
		[Address(RVA = "0x1A96764", Offset = "0x1A96764", Length = "0x70")]
		[Token(Token = "0x6000265")]
		internal get { } //Length: 112
		[Address(RVA = "0x1A965C8", Offset = "0x1A965C8", Length = "0x78")]
		[Token(Token = "0x6000266")]
		internal set { } //Length: 120
	}

	[Address(RVA = "0x1A967E0", Offset = "0x1A967E0", Length = "0x3F4")]
	[RequiredByNativeCode]
	[Token(Token = "0x6000268")]
	public TextEditor() { }

	[Address(RVA = "0x1A967D4", Offset = "0x1A967D4", Length = "0xC")]
	[CompilerGenerated]
	[Token(Token = "0x6000267")]
	public Rect get_position() { }

	[Address(RVA = "0x1A964E0", Offset = "0x1A964E0", Length = "0x18")]
	[Token(Token = "0x6000262")]
	public bool get_showCursor() { }

	[Address(RVA = "0x1A964F8", Offset = "0x1A964F8", Length = "0x18")]
	[Token(Token = "0x6000263")]
	public string get_text() { }

	[Address(RVA = "0x1A96764", Offset = "0x1A96764", Length = "0x70")]
	[Token(Token = "0x6000265")]
	internal string get_textWithWhitespace() { }

	[Address(RVA = "0x1A96C64", Offset = "0x1A96C64", Length = "0x40")]
	[Token(Token = "0x600026A")]
	private void OnContentTextChangedHandle() { }

	[Address(RVA = "0x1A9709C", Offset = "0x1A9709C", Length = "0x4")]
	[Token(Token = "0x600026D")]
	internal override void OnCursorIndexChange() { }

	[Address(RVA = "0x1A970A0", Offset = "0x1A970A0", Length = "0x4")]
	[Token(Token = "0x600026E")]
	internal override void OnSelectIndexChange() { }

	[Address(RVA = "0x1A96C1C", Offset = "0x1A96C1C", Length = "0x48")]
	[Token(Token = "0x6000269")]
	private void OnTextChangedHandle() { }

	[Address(RVA = "0x1A96510", Offset = "0x1A96510", Length = "0xB8")]
	[Token(Token = "0x6000264")]
	public void set_text(string value) { }

	[Address(RVA = "0x1A965C8", Offset = "0x1A965C8", Length = "0x78")]
	[Token(Token = "0x6000266")]
	internal void set_textWithWhitespace(string value) { }

	[Address(RVA = "0x1A96CA4", Offset = "0x1A96CA4", Length = "0x3F8")]
	[Token(Token = "0x600026C")]
	[VisibleToOtherModules]
	internal void UpdateScrollOffset() { }

	[Address(RVA = "0x1A96640", Offset = "0x1A96640", Length = "0x124")]
	[Token(Token = "0x600026B")]
	internal void UpdateTextHandle() { }

}

