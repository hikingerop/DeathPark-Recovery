namespace UnityEngine;

[Token(Token = "0x2000032")]
[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule", "UnityEditor.UIBuilderModule"})]
internal class TextSelectingUtilities
{
	[Token(Token = "0x2000033")]
	private enum CharacterType
	{
		LetterLike = 0,
		Symbol = 1,
		Symbol2 = 2,
		WhiteSpace = 3,
		NewLine = 4,
	}

	[Token(Token = "0x2000034")]
	private enum Direction
	{
		Forward = 0,
		Backward = 1,
	}

	[Token(Token = "0x400016F")]
	private const int kMoveDownHeight = 5; //Field offset: 0x0
	[Token(Token = "0x4000174")]
	private static Dictionary<Event, TextSelectOp> s_KeySelectOps; //Field offset: 0x0
	[Token(Token = "0x4000170")]
	private const char kNewLineChar = '\uA'; //Field offset: 0x0
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000167")]
	public DblClickSnapping dblClickSnap; //Field offset: 0x10
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x4000168")]
	public int iAltCursorPos; //Field offset: 0x14
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000169")]
	public bool hasHorizontalCursorPos; //Field offset: 0x18
	[FieldOffset(Offset = "0x19")]
	[Token(Token = "0x400016A")]
	private bool m_bJustSelected; //Field offset: 0x19
	[FieldOffset(Offset = "0x1A")]
	[Token(Token = "0x400016B")]
	private bool m_MouseDragSelectsWholeWords; //Field offset: 0x1A
	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x400016C")]
	private int m_DblClickInitPosStart; //Field offset: 0x1C
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400016D")]
	private int m_DblClickInitPosEnd; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x400016E")]
	public TextHandle textHandle; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000171")]
	private bool m_RevealCursor; //Field offset: 0x30
	[FieldOffset(Offset = "0x34")]
	[Token(Token = "0x4000172")]
	private int m_CursorIndex; //Field offset: 0x34
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000173")]
	internal int m_SelectIndex; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000175")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule"})]
	internal Action OnCursorIndexChange; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4000176")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule"})]
	internal Action OnSelectIndexChange; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4000177")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule"})]
	internal Action OnRevealCursorChange; //Field offset: 0x50

	[Token(Token = "0x1700008E")]
	private int characterCount
	{
		[Address(RVA = "0x1A970C4", Offset = "0x1A970C4", Length = "0xD0")]
		[Token(Token = "0x6000273")]
		private get { } //Length: 208
	}

	[Token(Token = "0x17000090")]
	public int cursorIndex
	{
		[Address(RVA = "0x1A93154", Offset = "0x1A93154", Length = "0x58")]
		[Token(Token = "0x6000275")]
		 get { } //Length: 88
		[Address(RVA = "0x1A931E8", Offset = "0x1A931E8", Length = "0x2C")]
		[Token(Token = "0x6000276")]
		 set { } //Length: 44
	}

	[Token(Token = "0x17000091")]
	internal int cursorIndexNoValidation
	{
		[Address(RVA = "0x1A9322C", Offset = "0x1A9322C", Length = "0x8")]
		[Token(Token = "0x6000277")]
		internal get { } //Length: 8
		[Address(RVA = "0x1A93270", Offset = "0x1A93270", Length = "0x2C")]
		[Token(Token = "0x6000278")]
		internal set { } //Length: 44
	}

	[Token(Token = "0x1700008B")]
	public bool hasSelection
	{
		[Address(RVA = "0x1A9306C", Offset = "0x1A9306C", Length = "0x30")]
		[Token(Token = "0x600026F")]
		 get { } //Length: 48
	}

	[Token(Token = "0x1700008D")]
	private int m_CharacterCount
	{
		[Address(RVA = "0x1A970AC", Offset = "0x1A970AC", Length = "0x18")]
		[Token(Token = "0x6000272")]
		private get { } //Length: 24
	}

	[Token(Token = "0x1700008F")]
	private TextElementInfo[] m_TextElementInfos
	{
		[Address(RVA = "0x1A97194", Offset = "0x1A97194", Length = "0x28")]
		[Token(Token = "0x6000274")]
		private get { } //Length: 40
	}

	[Token(Token = "0x1700008C")]
	public bool revealCursor
	{
		[Address(RVA = "0x1A970A4", Offset = "0x1A970A4", Length = "0x8")]
		[Token(Token = "0x6000270")]
		 get { } //Length: 8
		[Address(RVA = "0x1A930DC", Offset = "0x1A930DC", Length = "0x30")]
		[Token(Token = "0x6000271")]
		 set { } //Length: 48
	}

	[Token(Token = "0x17000094")]
	public string selectedText
	{
		[Address(RVA = "0x1A971F0", Offset = "0x1A971F0", Length = "0xF4")]
		[Token(Token = "0x600027E")]
		 get { } //Length: 244
	}

	[Token(Token = "0x17000092")]
	public int selectIndex
	{
		[Address(RVA = "0x1A9334C", Offset = "0x1A9334C", Length = "0x58")]
		[Token(Token = "0x600027A")]
		 get { } //Length: 88
		[Address(RVA = "0x1A933E0", Offset = "0x1A933E0", Length = "0x2C")]
		[Token(Token = "0x600027B")]
		 set { } //Length: 44
	}

	[Token(Token = "0x17000093")]
	internal int selectIndexNoValidation
	{
		[Address(RVA = "0x1A932D8", Offset = "0x1A932D8", Length = "0x2C")]
		[Token(Token = "0x600027C")]
		internal set { } //Length: 44
	}

	[Address(RVA = "0x1A96BD4", Offset = "0x1A96BD4", Length = "0x48")]
	[Token(Token = "0x600027F")]
	public TextSelectingUtilities(TextHandle textHandle) { }

	[Address(RVA = "0x1A971BC", Offset = "0x1A971BC", Length = "0x24")]
	[Token(Token = "0x60002B3")]
	private int ClampTextIndex(int index) { }

	[Address(RVA = "0x1A995F8", Offset = "0x1A995F8", Length = "0xE4")]
	[Token(Token = "0x60002BA")]
	private CharacterType ClassifyChar(int index) { }

	[Address(RVA = "0x1A96118", Offset = "0x1A96118", Length = "0x10")]
	[Token(Token = "0x6000284")]
	public void ClearCursorPos() { }

	[Address(RVA = "0x1A962BC", Offset = "0x1A962BC", Length = "0x90")]
	[Token(Token = "0x60002B9")]
	public void Copy() { }

	[Address(RVA = "0x1A9900C", Offset = "0x1A9900C", Length = "0x8")]
	[Token(Token = "0x60002AB")]
	public void DblClickSnap(DblClickSnapping snapping) { }

	[Address(RVA = "0x1A9814C", Offset = "0x1A9814C", Length = "0xDC")]
	[Token(Token = "0x60002AA")]
	public void ExpandSelectGraphicalLineEnd() { }

	[Address(RVA = "0x1A98070", Offset = "0x1A98070", Length = "0xDC")]
	[Token(Token = "0x60002A9")]
	public void ExpandSelectGraphicalLineStart() { }

	[Address(RVA = "0x1A98B98", Offset = "0x1A98B98", Length = "0x140")]
	[Token(Token = "0x60002B2")]
	private int FindEndOfClassification(int p, Direction dir) { }

	[Address(RVA = "0x1A95DB0", Offset = "0x1A95DB0", Length = "0x110")]
	[Token(Token = "0x60002B1")]
	public int FindEndOfPreviousWord(int p) { }

	[Address(RVA = "0x1A98E6C", Offset = "0x1A98E6C", Length = "0x84")]
	[Token(Token = "0x60002AE")]
	private int FindNextSeperator(int startPos) { }

	[Address(RVA = "0x1A98EF0", Offset = "0x1A98EF0", Length = "0x9C")]
	[Token(Token = "0x60002AF")]
	private int FindPrevSeperator(int startPos) { }

	[Address(RVA = "0x1A95EC0", Offset = "0x1A95EC0", Length = "0x1FC")]
	[Token(Token = "0x60002B0")]
	public int FindStartOfNextWord(int p) { }

	[Address(RVA = "0x1A970C4", Offset = "0x1A970C4", Length = "0xD0")]
	[Token(Token = "0x6000273")]
	private int get_characterCount() { }

	[Address(RVA = "0x1A93154", Offset = "0x1A93154", Length = "0x58")]
	[Token(Token = "0x6000275")]
	public int get_cursorIndex() { }

	[Address(RVA = "0x1A9322C", Offset = "0x1A9322C", Length = "0x8")]
	[Token(Token = "0x6000277")]
	internal int get_cursorIndexNoValidation() { }

	[Address(RVA = "0x1A9306C", Offset = "0x1A9306C", Length = "0x30")]
	[Token(Token = "0x600026F")]
	public bool get_hasSelection() { }

	[Address(RVA = "0x1A970AC", Offset = "0x1A970AC", Length = "0x18")]
	[Token(Token = "0x6000272")]
	private int get_m_CharacterCount() { }

	[Address(RVA = "0x1A97194", Offset = "0x1A97194", Length = "0x28")]
	[Token(Token = "0x6000274")]
	private TextElementInfo[] get_m_TextElementInfos() { }

	[Address(RVA = "0x1A970A4", Offset = "0x1A970A4", Length = "0x8")]
	[Token(Token = "0x6000270")]
	public bool get_revealCursor() { }

	[Address(RVA = "0x1A971F0", Offset = "0x1A971F0", Length = "0xF4")]
	[Token(Token = "0x600027E")]
	public string get_selectedText() { }

	[Address(RVA = "0x1A9334C", Offset = "0x1A9334C", Length = "0x58")]
	[Token(Token = "0x600027A")]
	public int get_selectIndex() { }

	[Address(RVA = "0x1A9887C", Offset = "0x1A9887C", Length = "0xE8")]
	[Token(Token = "0x60002B8")]
	private int GetGraphicalLineEnd(int p) { }

	[Address(RVA = "0x1A987A0", Offset = "0x1A987A0", Length = "0xDC")]
	[Token(Token = "0x60002B7")]
	private int GetGraphicalLineStart(int p) { }

	[Address(RVA = "0x1A972E4", Offset = "0x1A972E4", Length = "0x118")]
	[Token(Token = "0x6000280")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule"})]
	internal bool HandleKeyEvent(Event e) { }

	[Address(RVA = "0x1A98964", Offset = "0x1A98964", Length = "0x40")]
	[Token(Token = "0x60002B4")]
	private int IndexOfEndOfLine(int startIndex) { }

	[Address(RVA = "0x1A973FC", Offset = "0x1A973FC", Length = "0x40C")]
	[Token(Token = "0x6000283")]
	private void InitKeyActions() { }

	[Address(RVA = "0x1A98660", Offset = "0x1A98660", Length = "0x98")]
	[Token(Token = "0x6000282")]
	private static void MapKey(string key, TextSelectOp action) { }

	[Address(RVA = "0x1A98F8C", Offset = "0x1A98F8C", Length = "0x80")]
	[Token(Token = "0x60002A8")]
	public void MouseDragSelectsWholeWords(bool on) { }

	[Address(RVA = "0x1A99014", Offset = "0x1A99014", Length = "0x98")]
	[Token(Token = "0x60002AC")]
	protected private void MoveCursorToPosition_Internal(Vector2 cursorPosition, bool shift) { }

	[Address(RVA = "0x1A946A0", Offset = "0x1A946A0", Length = "0x124")]
	[Token(Token = "0x600029B")]
	public void MoveDown() { }

	[Address(RVA = "0x1A952BC", Offset = "0x1A952BC", Length = "0xB4")]
	[Token(Token = "0x600029F")]
	public void MoveGraphicalLineEnd() { }

	[Address(RVA = "0x1A95208", Offset = "0x1A95208", Length = "0xB4")]
	[Token(Token = "0x600029E")]
	public void MoveGraphicalLineStart() { }

	[Address(RVA = "0x1A943A8", Offset = "0x1A943A8", Length = "0xEC")]
	[Token(Token = "0x6000299")]
	public void MoveLeft() { }

	[Address(RVA = "0x1A948F0", Offset = "0x1A948F0", Length = "0x14C")]
	[Token(Token = "0x600029D")]
	public void MoveLineEnd() { }

	[Address(RVA = "0x1A947C4", Offset = "0x1A947C4", Length = "0x12C")]
	[Token(Token = "0x600029C")]
	public void MoveLineStart() { }

	[Address(RVA = "0x1A95030", Offset = "0x1A95030", Length = "0x1D8")]
	[Token(Token = "0x60002A3")]
	public void MoveParagraphBackward() { }

	[Address(RVA = "0x1A94E98", Offset = "0x1A94E98", Length = "0x198")]
	[Token(Token = "0x60002A2")]
	public void MoveParagraphForward() { }

	[Address(RVA = "0x1A94494", Offset = "0x1A94494", Length = "0xF4")]
	[Token(Token = "0x6000298")]
	public void MoveRight() { }

	[Address(RVA = "0x1A94E20", Offset = "0x1A94E20", Length = "0x78")]
	[Token(Token = "0x60002A1")]
	public void MoveTextEnd() { }

	[Address(RVA = "0x1A94DC4", Offset = "0x1A94DC4", Length = "0x5C")]
	[Token(Token = "0x60002A0")]
	public void MoveTextStart() { }

	[Address(RVA = "0x1A94C00", Offset = "0x1A94C00", Length = "0xBC")]
	[Token(Token = "0x60002A6")]
	public void MoveToEndOfPreviousWord() { }

	[Address(RVA = "0x1A94B44", Offset = "0x1A94B44", Length = "0xBC")]
	[Token(Token = "0x60002A5")]
	public void MoveToStartOfNextWord() { }

	[Address(RVA = "0x1A94588", Offset = "0x1A94588", Length = "0x118")]
	[Token(Token = "0x600029A")]
	public void MoveUp() { }

	[Address(RVA = "0x1A94CBC", Offset = "0x1A94CBC", Length = "0x108")]
	[Token(Token = "0x60002A7")]
	public void MoveWordLeft() { }

	[Address(RVA = "0x1A94A3C", Offset = "0x1A94A3C", Length = "0x108")]
	[Token(Token = "0x60002A4")]
	public void MoveWordRight() { }

	[Address(RVA = "0x1A98740", Offset = "0x1A98740", Length = "0x60")]
	[Token(Token = "0x60002B6")]
	public int NextCodePointIndex(int index) { }

	[Address(RVA = "0x1A986F8", Offset = "0x1A986F8", Length = "0x48")]
	[Token(Token = "0x6000285")]
	public void OnFocus(bool selectAll = true) { }

	[Address(RVA = "0x1A97808", Offset = "0x1A97808", Length = "0x1F0")]
	[Token(Token = "0x6000281")]
	private bool PerformOperation(TextSelectOp operation) { }

	[Address(RVA = "0x1A960BC", Offset = "0x1A960BC", Length = "0x5C")]
	[Token(Token = "0x60002B5")]
	public int PreviousCodePointIndex(int index) { }

	[Address(RVA = "0x1A985F4", Offset = "0x1A985F4", Length = "0x6C")]
	[Token(Token = "0x6000286")]
	public void SelectAll() { }

	[Address(RVA = "0x1A98CD8", Offset = "0x1A98CD8", Length = "0x194")]
	[Token(Token = "0x6000297")]
	public void SelectCurrentParagraph() { }

	[Address(RVA = "0x1A989A4", Offset = "0x1A989A4", Length = "0x1F4")]
	[Token(Token = "0x6000296")]
	public void SelectCurrentWord() { }

	[Address(RVA = "0x1A97C30", Offset = "0x1A97C30", Length = "0x68")]
	[Token(Token = "0x600028B")]
	public void SelectDown() { }

	[Address(RVA = "0x1A9859C", Offset = "0x1A9859C", Length = "0x58")]
	[Token(Token = "0x6000293")]
	public void SelectGraphicalLineEnd() { }

	[Address(RVA = "0x1A98544", Offset = "0x1A98544", Length = "0x58")]
	[Token(Token = "0x6000292")]
	public void SelectGraphicalLineStart() { }

	[Address(RVA = "0x1A979F8", Offset = "0x1A979F8", Length = "0xE8")]
	[Token(Token = "0x6000288")]
	public void SelectLeft() { }

	[Address(RVA = "0x1A96410", Offset = "0x1A96410", Length = "0x48")]
	[Token(Token = "0x6000287")]
	public void SelectNone() { }

	[Address(RVA = "0x1A98398", Offset = "0x1A98398", Length = "0x1AC")]
	[Token(Token = "0x6000295")]
	public void SelectParagraphBackward() { }

	[Address(RVA = "0x1A98228", Offset = "0x1A98228", Length = "0x170")]
	[Token(Token = "0x6000294")]
	public void SelectParagraphForward() { }

	[Address(RVA = "0x1A97AE0", Offset = "0x1A97AE0", Length = "0xE8")]
	[Token(Token = "0x6000289")]
	public void SelectRight() { }

	[Address(RVA = "0x1A98030", Offset = "0x1A98030", Length = "0x40")]
	[Token(Token = "0x600028C")]
	public void SelectTextEnd() { }

	[Address(RVA = "0x1A98008", Offset = "0x1A98008", Length = "0x28")]
	[Token(Token = "0x600028D")]
	public void SelectTextStart() { }

	[Address(RVA = "0x1A97F58", Offset = "0x1A97F58", Length = "0x58")]
	[Token(Token = "0x600028F")]
	public void SelectToEndOfPreviousWord() { }

	[Address(RVA = "0x1A990AC", Offset = "0x1A990AC", Length = "0x54C")]
	[Token(Token = "0x60002AD")]
	public void SelectToPosition(Vector2 cursorPosition) { }

	[Address(RVA = "0x1A97FB0", Offset = "0x1A97FB0", Length = "0x58")]
	[Token(Token = "0x600028E")]
	public void SelectToStartOfNextWord() { }

	[Address(RVA = "0x1A97BC8", Offset = "0x1A97BC8", Length = "0x68")]
	[Token(Token = "0x600028A")]
	public void SelectUp() { }

	[Address(RVA = "0x1A97DF8", Offset = "0x1A97DF8", Length = "0x160")]
	[Token(Token = "0x6000291")]
	public void SelectWordLeft() { }

	[Address(RVA = "0x1A97C98", Offset = "0x1A97C98", Length = "0x160")]
	[Token(Token = "0x6000290")]
	public void SelectWordRight() { }

	[Address(RVA = "0x1A931E8", Offset = "0x1A931E8", Length = "0x2C")]
	[Token(Token = "0x6000276")]
	public void set_cursorIndex(int value) { }

	[Address(RVA = "0x1A93270", Offset = "0x1A93270", Length = "0x2C")]
	[Token(Token = "0x6000278")]
	internal void set_cursorIndexNoValidation(int value) { }

	[Address(RVA = "0x1A930DC", Offset = "0x1A930DC", Length = "0x30")]
	[Token(Token = "0x6000271")]
	public void set_revealCursor(bool value) { }

	[Address(RVA = "0x1A933E0", Offset = "0x1A933E0", Length = "0x2C")]
	[Token(Token = "0x600027B")]
	public void set_selectIndex(int value) { }

	[Address(RVA = "0x1A932D8", Offset = "0x1A932D8", Length = "0x2C")]
	[Token(Token = "0x600027C")]
	internal void set_selectIndexNoValidation(int value) { }

	[Address(RVA = "0x1A971E0", Offset = "0x1A971E0", Length = "0x8")]
	[Token(Token = "0x6000279")]
	internal void SetCursorIndexWithoutNotify(int index) { }

	[Address(RVA = "0x1A971E8", Offset = "0x1A971E8", Length = "0x8")]
	[Token(Token = "0x600027D")]
	internal void SetSelectIndexWithoutNotify(int index) { }

}

