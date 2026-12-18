namespace UnityEngine.UIElements;

[Token(Token = "0x2000465")]
public interface ITextSelection
{

	[Token(Token = "0x170008F9")]
	public int cursorIndex
	{
		[Token(Token = "0x6002151")]
		 get { } //Length: 0
		[Token(Token = "0x6002152")]
		 set { } //Length: 0
	}

	[Token(Token = "0x170008FF")]
	public Vector2 cursorPosition
	{
		[Token(Token = "0x6002160")]
		 get { } //Length: 0
	}

	[Token(Token = "0x17000901")]
	internal float cursorWidth
	{
		[Token(Token = "0x6002162")]
		internal get { } //Length: 0
	}

	[Token(Token = "0x170008FA")]
	public bool doubleClickSelectsWord
	{
		[Token(Token = "0x6002153")]
		 get { } //Length: 0
		[Token(Token = "0x6002154")]
		 set { } //Length: 0
	}

	[Token(Token = "0x170008F8")]
	public bool isSelectable
	{
		[Token(Token = "0x600214F")]
		 get { } //Length: 0
		[Token(Token = "0x6002150")]
		 set { } //Length: 0
	}

	[Token(Token = "0x17000900")]
	internal float lineHeightAtCursorPosition
	{
		[Token(Token = "0x6002161")]
		internal get { } //Length: 0
	}

	[Token(Token = "0x170008FD")]
	public bool selectAllOnFocus
	{
		[Token(Token = "0x600215C")]
		 get { } //Length: 0
		[Token(Token = "0x600215D")]
		 set { } //Length: 0
	}

	[Token(Token = "0x170008FE")]
	public bool selectAllOnMouseUp
	{
		[Token(Token = "0x600215E")]
		 get { } //Length: 0
		[Token(Token = "0x600215F")]
		 set { } //Length: 0
	}

	[Token(Token = "0x170008FB")]
	public int selectIndex
	{
		[Token(Token = "0x6002155")]
		 get { } //Length: 0
		[Token(Token = "0x6002156")]
		 set { } //Length: 0
	}

	[Token(Token = "0x170008FC")]
	public bool tripleClickSelectsLine
	{
		[Token(Token = "0x6002157")]
		 get { } //Length: 0
		[Token(Token = "0x6002158")]
		 set { } //Length: 0
	}

	[Token(Token = "0x6002151")]
	public int get_cursorIndex() { }

	[Token(Token = "0x6002160")]
	public Vector2 get_cursorPosition() { }

	[Token(Token = "0x6002162")]
	internal float get_cursorWidth() { }

	[Token(Token = "0x6002153")]
	public bool get_doubleClickSelectsWord() { }

	[Token(Token = "0x600214F")]
	public bool get_isSelectable() { }

	[Token(Token = "0x6002161")]
	internal float get_lineHeightAtCursorPosition() { }

	[Token(Token = "0x600215C")]
	public bool get_selectAllOnFocus() { }

	[Token(Token = "0x600215E")]
	public bool get_selectAllOnMouseUp() { }

	[Token(Token = "0x6002155")]
	public int get_selectIndex() { }

	[Token(Token = "0x6002157")]
	public bool get_tripleClickSelectsLine() { }

	[Token(Token = "0x6002159")]
	public bool HasSelection() { }

	[Token(Token = "0x600215A")]
	public void SelectAll() { }

	[Token(Token = "0x600215B")]
	public void SelectNone() { }

	[Token(Token = "0x6002152")]
	public void set_cursorIndex(int value) { }

	[Token(Token = "0x6002154")]
	public void set_doubleClickSelectsWord(bool value) { }

	[Token(Token = "0x6002150")]
	public void set_isSelectable(bool value) { }

	[Token(Token = "0x600215D")]
	public void set_selectAllOnFocus(bool value) { }

	[Token(Token = "0x600215F")]
	public void set_selectAllOnMouseUp(bool value) { }

	[Token(Token = "0x6002156")]
	public void set_selectIndex(int value) { }

	[Token(Token = "0x6002158")]
	public void set_tripleClickSelectsLine(bool value) { }

}

