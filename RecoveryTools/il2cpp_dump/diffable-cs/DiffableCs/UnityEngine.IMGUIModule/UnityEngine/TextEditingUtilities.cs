namespace UnityEngine;

[Token(Token = "0x200002F")]
[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule"})]
internal class TextEditingUtilities
{
	[Token(Token = "0x4000153")]
	private static Dictionary<Event, TextEditOp> s_KeyEditOps; //Field offset: 0x0
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400014B")]
	private TextSelectingUtilities m_TextSelectingUtility; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400014C")]
	internal TextHandle textHandle; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400014D")]
	private int m_CursorIndexSavedState; //Field offset: 0x20
	[FieldOffset(Offset = "0x24")]
	[Token(Token = "0x400014E")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule"})]
	internal bool isCompositionActive; //Field offset: 0x24
	[FieldOffset(Offset = "0x25")]
	[Token(Token = "0x400014F")]
	private bool m_UpdateImeWindowPosition; //Field offset: 0x25
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000150")]
	internal Action OnTextChanged; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000151")]
	public bool multiline; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000152")]
	private string m_Text; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000154")]
	private char m_HighSurrogate; //Field offset: 0x40

	[Token(Token = "0x17000081")]
	private int cursorIndex
	{
		[Address(RVA = "0x1A93140", Offset = "0x1A93140", Length = "0x14")]
		[Token(Token = "0x600023E")]
		private get { } //Length: 20
		[Address(RVA = "0x1A931AC", Offset = "0x1A931AC", Length = "0x3C")]
		[Token(Token = "0x600023F")]
		private set { } //Length: 60
	}

	[Token(Token = "0x17000082")]
	private int cursorIndexNoValidation
	{
		[Address(RVA = "0x1A93214", Offset = "0x1A93214", Length = "0x18")]
		[Token(Token = "0x6000240")]
		private get { } //Length: 24
		[Address(RVA = "0x1A93234", Offset = "0x1A93234", Length = "0x3C")]
		[Token(Token = "0x6000241")]
		private set { } //Length: 60
	}

	[Token(Token = "0x1700007E")]
	private bool hasSelection
	{
		[Address(RVA = "0x1A93030", Offset = "0x1A93030", Length = "0x3C")]
		[Token(Token = "0x600023B")]
		private get { } //Length: 60
	}

	[Token(Token = "0x1700007F")]
	internal bool revealCursor
	{
		[Address(RVA = "0x1A9309C", Offset = "0x1A9309C", Length = "0x40")]
		[Token(Token = "0x600023C")]
		internal set { } //Length: 64
	}

	[Token(Token = "0x17000085")]
	private int selectIndex
	{
		[Address(RVA = "0x1A93338", Offset = "0x1A93338", Length = "0x14")]
		[Token(Token = "0x6000244")]
		private get { } //Length: 20
		[Address(RVA = "0x1A933A4", Offset = "0x1A933A4", Length = "0x3C")]
		[Token(Token = "0x6000245")]
		private set { } //Length: 60
	}

	[Token(Token = "0x17000083")]
	private int selectIndexNoValidation
	{
		[Address(RVA = "0x1A9329C", Offset = "0x1A9329C", Length = "0x3C")]
		[Token(Token = "0x6000242")]
		private set { } //Length: 60
	}

	[Token(Token = "0x17000080")]
	internal int stringCursorIndex
	{
		[Address(RVA = "0x1A9310C", Offset = "0x1A9310C", Length = "0x34")]
		[Token(Token = "0x600023D")]
		internal get { } //Length: 52
	}

	[Token(Token = "0x17000084")]
	internal int stringSelectIndex
	{
		[Address(RVA = "0x1A93304", Offset = "0x1A93304", Length = "0x34")]
		[Token(Token = "0x6000243")]
		internal get { } //Length: 52
	}

	[Token(Token = "0x17000086")]
	public string text
	{
		[Address(RVA = "0x1A9340C", Offset = "0x1A9340C", Length = "0x8")]
		[Token(Token = "0x6000246")]
		 get { } //Length: 8
		[Address(RVA = "0x1A93414", Offset = "0x1A93414", Length = "0x70")]
		[Token(Token = "0x6000247")]
		 set { } //Length: 112
	}

	[Address(RVA = "0x1A9348C", Offset = "0x1A9348C", Length = "0x48")]
	[Token(Token = "0x6000249")]
	public TextEditingUtilities(TextSelectingUtilities selectingUtilities, TextHandle textHandle, string text) { }

	[Address(RVA = "0x1A954E8", Offset = "0x1A954E8", Length = "0x264")]
	[Token(Token = "0x6000258")]
	public bool Backspace() { }

	[Address(RVA = "0x1A96254", Offset = "0x1A96254", Length = "0x68")]
	[Token(Token = "0x600025C")]
	public bool CanPaste() { }

	[Address(RVA = "0x1A9574C", Offset = "0x1A9574C", Length = "0x24")]
	[Token(Token = "0x600025D")]
	public bool Cut() { }

	[Address(RVA = "0x1A95370", Offset = "0x1A95370", Length = "0x178")]
	[Token(Token = "0x6000257")]
	public bool Delete() { }

	[Address(RVA = "0x1A95904", Offset = "0x1A95904", Length = "0x164")]
	[Token(Token = "0x6000254")]
	public bool DeleteLineBack() { }

	[Address(RVA = "0x1A95BE4", Offset = "0x1A95BE4", Length = "0x1CC")]
	[Token(Token = "0x6000259")]
	public bool DeleteSelection() { }

	[Address(RVA = "0x1A95820", Offset = "0x1A95820", Length = "0xE4")]
	[Token(Token = "0x6000255")]
	public bool DeleteWordBack() { }

	[Address(RVA = "0x1A95A68", Offset = "0x1A95A68", Length = "0xE4")]
	[Token(Token = "0x6000256")]
	public bool DeleteWordForward() { }

	[Address(RVA = "0x1A93880", Offset = "0x1A93880", Length = "0xA0")]
	[Token(Token = "0x600024E")]
	public void EnableCursorPreviewState() { }

	[Address(RVA = "0x1A93740", Offset = "0x1A93740", Length = "0x100")]
	[Token(Token = "0x600024D")]
	public string GeneratePreviewString(bool richText) { }

	[Address(RVA = "0x1A93140", Offset = "0x1A93140", Length = "0x14")]
	[Token(Token = "0x600023E")]
	private int get_cursorIndex() { }

	[Address(RVA = "0x1A93214", Offset = "0x1A93214", Length = "0x18")]
	[Token(Token = "0x6000240")]
	private int get_cursorIndexNoValidation() { }

	[Address(RVA = "0x1A93030", Offset = "0x1A93030", Length = "0x3C")]
	[Token(Token = "0x600023B")]
	private bool get_hasSelection() { }

	[Address(RVA = "0x1A93338", Offset = "0x1A93338", Length = "0x14")]
	[Token(Token = "0x6000244")]
	private int get_selectIndex() { }

	[Address(RVA = "0x1A9310C", Offset = "0x1A9310C", Length = "0x34")]
	[Token(Token = "0x600023D")]
	internal int get_stringCursorIndex() { }

	[Address(RVA = "0x1A93304", Offset = "0x1A93304", Length = "0x34")]
	[Token(Token = "0x6000243")]
	internal int get_stringSelectIndex() { }

	[Address(RVA = "0x1A9340C", Offset = "0x1A9340C", Length = "0x8")]
	[Token(Token = "0x6000246")]
	public string get_text() { }

	[Address(RVA = "0x1A93920", Offset = "0x1A93920", Length = "0x120")]
	[Token(Token = "0x6000250")]
	[VisibleToOtherModules]
	internal bool HandleKeyEvent(Event e) { }

	[Address(RVA = "0x1A93A40", Offset = "0x1A93A40", Length = "0x660")]
	[Token(Token = "0x6000253")]
	private void InitKeyActions() { }

	[Address(RVA = "0x1A96128", Offset = "0x1A96128", Length = "0x12C")]
	[Token(Token = "0x600025B")]
	public bool Insert(char c) { }

	[Address(RVA = "0x1A95B4C", Offset = "0x1A95B4C", Length = "0x98")]
	[Token(Token = "0x6000252")]
	private static void MapKey(string key, TextEditOp action) { }

	[Address(RVA = "0x1A963E0", Offset = "0x1A963E0", Length = "0x30")]
	[Token(Token = "0x6000260")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule"})]
	internal void OnBlur() { }

	[Address(RVA = "0x1A95770", Offset = "0x1A95770", Length = "0xB0")]
	[Token(Token = "0x600025E")]
	public bool Paste() { }

	[Address(RVA = "0x1A940A0", Offset = "0x1A940A0", Length = "0x308")]
	[Token(Token = "0x6000251")]
	private void PerformOperation(TextEditOp operation) { }

	[Address(RVA = "0x1A9634C", Offset = "0x1A9634C", Length = "0x94")]
	[Token(Token = "0x600025F")]
	private static string ReplaceNewlinesWithSpaces(string value) { }

	[Address(RVA = "0x1A93580", Offset = "0x1A93580", Length = "0x10C")]
	[Token(Token = "0x600025A")]
	public void ReplaceSelection(string replace) { }

	[Address(RVA = "0x1A93840", Offset = "0x1A93840", Length = "0x40")]
	[Token(Token = "0x600024F")]
	public void RestoreCursorState() { }

	[Address(RVA = "0x1A931AC", Offset = "0x1A931AC", Length = "0x3C")]
	[Token(Token = "0x600023F")]
	private void set_cursorIndex(int value) { }

	[Address(RVA = "0x1A93234", Offset = "0x1A93234", Length = "0x3C")]
	[Token(Token = "0x6000241")]
	private void set_cursorIndexNoValidation(int value) { }

	[Address(RVA = "0x1A9309C", Offset = "0x1A9309C", Length = "0x40")]
	[Token(Token = "0x600023C")]
	internal void set_revealCursor(bool value) { }

	[Address(RVA = "0x1A933A4", Offset = "0x1A933A4", Length = "0x3C")]
	[Token(Token = "0x6000245")]
	private void set_selectIndex(int value) { }

	[Address(RVA = "0x1A9329C", Offset = "0x1A9329C", Length = "0x3C")]
	[Token(Token = "0x6000242")]
	private void set_selectIndexNoValidation(int value) { }

	[Address(RVA = "0x1A93414", Offset = "0x1A93414", Length = "0x70")]
	[Token(Token = "0x6000247")]
	public void set_text(string value) { }

	[Address(RVA = "0x1A93694", Offset = "0x1A93694", Length = "0xAC")]
	[Token(Token = "0x600024C")]
	public void SetImeWindowPosition(Vector2 worldPosition) { }

	[Address(RVA = "0x1A93484", Offset = "0x1A93484", Length = "0x8")]
	[Token(Token = "0x6000248")]
	internal void SetTextWithoutNotify(string value) { }

	[Address(RVA = "0x1A9368C", Offset = "0x1A9368C", Length = "0x8")]
	[Token(Token = "0x600024B")]
	public bool ShouldUpdateImeWindowPosition() { }

	[Address(RVA = "0x1A96458", Offset = "0x1A96458", Length = "0x88")]
	[Token(Token = "0x6000261")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule"})]
	internal bool TouchScreenKeyboardShouldBeUsed() { }

	[Address(RVA = "0x1A934D4", Offset = "0x1A934D4", Length = "0xAC")]
	[Token(Token = "0x600024A")]
	public bool UpdateImeState() { }

}

