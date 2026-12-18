namespace System.Text.RegularExpressions;

[Token(Token = "0x20000B5")]
internal sealed class RegexParser
{
	[Token(Token = "0x4000347")]
	private static readonly Byte[] s_category; //Field offset: 0x0
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000334")]
	private RegexNode _stack; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000335")]
	private RegexNode _group; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000336")]
	private RegexNode _alternation; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000337")]
	private RegexNode _concatenation; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000338")]
	private RegexNode _unit; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000339")]
	private string _pattern; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x400033A")]
	private int _currentPos; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x400033B")]
	private CultureInfo _culture; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x400033C")]
	private int _autocap; //Field offset: 0x50
	[FieldOffset(Offset = "0x54")]
	[Token(Token = "0x400033D")]
	private int _capcount; //Field offset: 0x54
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x400033E")]
	private int _captop; //Field offset: 0x58
	[FieldOffset(Offset = "0x5C")]
	[Token(Token = "0x400033F")]
	private int _capsize; //Field offset: 0x5C
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x4000340")]
	private Hashtable _caps; //Field offset: 0x60
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x4000341")]
	private Hashtable _capnames; //Field offset: 0x68
	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x4000342")]
	private Int32[] _capnumlist; //Field offset: 0x70
	[FieldOffset(Offset = "0x78")]
	[Token(Token = "0x4000343")]
	private List<String> _capnamelist; //Field offset: 0x78
	[FieldOffset(Offset = "0x80")]
	[Token(Token = "0x4000344")]
	private RegexOptions _options; //Field offset: 0x80
	[FieldOffset(Offset = "0x88")]
	[Token(Token = "0x4000345")]
	private List<RegexOptions> _optionsStack; //Field offset: 0x88
	[FieldOffset(Offset = "0x90")]
	[Token(Token = "0x4000346")]
	private bool _ignoreNextParen; //Field offset: 0x90

	[Address(RVA = "0x16FB648", Offset = "0x16FB648", Length = "0x328")]
	[Token(Token = "0x6000442")]
	private static RegexParser() { }

	[Address(RVA = "0x16F63D4", Offset = "0x16F63D4", Length = "0xBC")]
	[Token(Token = "0x60003FA")]
	private RegexParser(CultureInfo culture) { }

	[Address(RVA = "0x16F8DB8", Offset = "0x16F8DB8", Length = "0xC4")]
	[Token(Token = "0x6000429")]
	private void AddAlternate() { }

	[Address(RVA = "0x16F7A10", Offset = "0x16F7A10", Length = "0x1E8")]
	[Token(Token = "0x6000424")]
	private void AddConcatenate(int pos, int cch, bool isReplacement) { }

	[Address(RVA = "0x16F9838", Offset = "0x16F9838", Length = "0x28")]
	[Token(Token = "0x600042A")]
	private void AddConcatenate() { }

	[Address(RVA = "0x16F9954", Offset = "0x16F9954", Length = "0x44")]
	[Token(Token = "0x600042B")]
	private void AddConcatenate(bool lazy, int min, int max) { }

	[Address(RVA = "0x16F8F24", Offset = "0x16F8F24", Length = "0x140")]
	[Token(Token = "0x6000432")]
	private void AddGroup() { }

	[Address(RVA = "0x16FB630", Offset = "0x16FB630", Length = "0x8")]
	[Token(Token = "0x6000430")]
	private void AddUnitNode(RegexNode node) { }

	[Address(RVA = "0x16F9778", Offset = "0x16F9778", Length = "0xB0")]
	[Token(Token = "0x600042E")]
	private void AddUnitNotone(char ch) { }

	[Address(RVA = "0x16F7C10", Offset = "0x16F7C10", Length = "0xB0")]
	[Token(Token = "0x600042D")]
	private void AddUnitOne(char ch) { }

	[Address(RVA = "0x16F8350", Offset = "0x16F8350", Length = "0x78")]
	[Token(Token = "0x600042F")]
	private void AddUnitSet(string cc) { }

	[Address(RVA = "0x16F96FC", Offset = "0x16F96FC", Length = "0x70")]
	[Token(Token = "0x6000431")]
	private void AddUnitType(int type) { }

	[Address(RVA = "0x16FB054", Offset = "0x16FB054", Length = "0x5D4")]
	[Token(Token = "0x6000415")]
	private void AssignNameSlots() { }

	[Address(RVA = "0x16FA2A8", Offset = "0x16FA2A8", Length = "0x58")]
	[Token(Token = "0x6000416")]
	private int CaptureSlotFromName(string capname) { }

	[Address(RVA = "0x16F7BF8", Offset = "0x16F7BF8", Length = "0x18")]
	[Token(Token = "0x600043E")]
	private char CharAt(int i) { }

	[Address(RVA = "0x16F766C", Offset = "0x16F766C", Length = "0x20")]
	[Token(Token = "0x6000441")]
	private int CharsRight() { }

	[Address(RVA = "0x16F64B4", Offset = "0x16F64B4", Length = "0x344")]
	[Token(Token = "0x6000411")]
	private void CountCaptures() { }

	[Address(RVA = "0x16FAECC", Offset = "0x16FAECC", Length = "0x50")]
	[Token(Token = "0x6000435")]
	private bool EmptyOptionsStack() { }

	[Address(RVA = "0x16F8E7C", Offset = "0x16F8E7C", Length = "0x10")]
	[Token(Token = "0x6000427")]
	private bool EmptyStack() { }

	[Address(RVA = "0x16FAC94", Offset = "0x16FAC94", Length = "0x34")]
	[Token(Token = "0x6000409")]
	private static int HexDigit(char ch) { }

	[Address(RVA = "0x16FA28C", Offset = "0x16FA28C", Length = "0x1C")]
	[Token(Token = "0x6000418")]
	private bool IsCaptureName(string capname) { }

	[Address(RVA = "0x16FA220", Offset = "0x16FA220", Length = "0x6C")]
	[Token(Token = "0x6000417")]
	private bool IsCaptureSlot(int i) { }

	[Address(RVA = "0x16FAD64", Offset = "0x16FAD64", Length = "0x24")]
	[Token(Token = "0x600040B")]
	private bool IsOnlyTopOption(RegexOptions option) { }

	[Address(RVA = "0x16F7978", Offset = "0x16F7978", Length = "0x98")]
	[Token(Token = "0x6000421")]
	private static bool IsQuantifier(char ch) { }

	[Address(RVA = "0x16FA3F8", Offset = "0x16FA3F8", Length = "0x98")]
	[Token(Token = "0x6000423")]
	private static bool IsSpace(char ch) { }

	[Address(RVA = "0x16F78E0", Offset = "0x16F78E0", Length = "0x98")]
	[Token(Token = "0x600041F")]
	private static bool IsSpecial(char ch) { }

	[Address(RVA = "0x16F76AC", Offset = "0x16F76AC", Length = "0x98")]
	[Token(Token = "0x6000420")]
	private static bool IsStopperX(char ch) { }

	[Address(RVA = "0x16F7744", Offset = "0x16F7744", Length = "0x19C")]
	[Token(Token = "0x6000422")]
	private bool IsTrueQuantifier() { }

	[Address(RVA = "0x16F8E8C", Offset = "0x16F8E8C", Length = "0x98")]
	[Token(Token = "0x6000437")]
	private ArgumentException MakeException(string message) { }

	[Address(RVA = "0x16F9828", Offset = "0x16F9828", Length = "0x10")]
	[Token(Token = "0x600043D")]
	private void MoveLeft() { }

	[Address(RVA = "0x16F765C", Offset = "0x16F765C", Length = "0x10")]
	[Token(Token = "0x600043B")]
	private void MoveRight() { }

	[Address(RVA = "0x16FA204", Offset = "0x16FA204", Length = "0x10")]
	[Token(Token = "0x600043C")]
	private void MoveRight(int i) { }

	[Address(RVA = "0x16FAF1C", Offset = "0x16FAF1C", Length = "0x138")]
	[Token(Token = "0x6000413")]
	private void NoteCaptureName(string name, int pos) { }

	[Address(RVA = "0x16F71A8", Offset = "0x16F71A8", Length = "0xC")]
	[Token(Token = "0x6000414")]
	private void NoteCaptures(Hashtable caps, int capsize, Hashtable capnames) { }

	[Address(RVA = "0x16FADE8", Offset = "0x16FADE8", Length = "0xE4")]
	[Token(Token = "0x6000412")]
	private void NoteCaptureSlot(int i, int pos) { }

	[Address(RVA = "0x16FAD88", Offset = "0x16FAD88", Length = "0x60")]
	[Token(Token = "0x6000410")]
	private static RegexOptions OptionFromCode(char ch) { }

	[Address(RVA = "0x16F6240", Offset = "0x16F6240", Length = "0x194")]
	[Token(Token = "0x60003F8")]
	public static RegexTree Parse(string re, RegexOptions op) { }

	[Address(RVA = "0x16F9DD0", Offset = "0x16F9DD0", Length = "0x16C")]
	[Token(Token = "0x600040E")]
	private string ParseProperty() { }

	[Address(RVA = "0x16F706C", Offset = "0x16F706C", Length = "0x13C")]
	[Token(Token = "0x60003F9")]
	public static RegexReplacement ParseReplacement(string rep, Hashtable caps, int capsize, Hashtable capnames, RegexOptions op) { }

	[Address(RVA = "0x16F9064", Offset = "0x16F9064", Length = "0xD0")]
	[Token(Token = "0x6000426")]
	private void PopGroup() { }

	[Address(RVA = "0x16F8D18", Offset = "0x16F8D18", Length = "0x64")]
	[Token(Token = "0x6000436")]
	private void PopKeepOptions() { }

	[Address(RVA = "0x16F9134", Offset = "0x16F9134", Length = "0xA0")]
	[Token(Token = "0x6000434")]
	private void PopOptions() { }

	[Address(RVA = "0x16F8D7C", Offset = "0x16F8D7C", Length = "0x3C")]
	[Token(Token = "0x6000425")]
	private void PushGroup() { }

	[Address(RVA = "0x16F83C8", Offset = "0x16F83C8", Length = "0x60")]
	[Token(Token = "0x6000433")]
	private void PushOptions() { }

	[Address(RVA = "0x16F67F8", Offset = "0x16F67F8", Length = "0x8C")]
	[Token(Token = "0x60003FC")]
	private void Reset(RegexOptions topopts) { }

	[Address(RVA = "0x16FA1E0", Offset = "0x16FA1E0", Length = "0x24")]
	[Token(Token = "0x6000440")]
	private char RightChar(int i) { }

	[Address(RVA = "0x16F768C", Offset = "0x16F768C", Length = "0x20")]
	[Token(Token = "0x600043F")]
	internal char RightChar() { }

	[Address(RVA = "0x16F9860", Offset = "0x16F9860", Length = "0x28")]
	[Token(Token = "0x600043A")]
	private char RightCharMoveRight() { }

	[Address(RVA = "0x16F91D4", Offset = "0x16F91D4", Length = "0x51C")]
	[Token(Token = "0x6000402")]
	private RegexNode ScanBackslash(bool scanOnly) { }

	[Address(RVA = "0x16FA520", Offset = "0x16FA520", Length = "0x5A4")]
	[Token(Token = "0x6000403")]
	private RegexNode ScanBasicBackslash(bool scanOnly) { }

	[Address(RVA = "0x16F7374", Offset = "0x16F7374", Length = "0x2DC")]
	[Token(Token = "0x6000401")]
	private void ScanBlank() { }

	[Address(RVA = "0x16FA128", Offset = "0x16FA128", Length = "0xB8")]
	[Token(Token = "0x6000405")]
	private string ScanCapname() { }

	[Address(RVA = "0x16F7CCC", Offset = "0x16F7CCC", Length = "0x684")]
	[Token(Token = "0x60003FF")]
	private RegexCharClass ScanCharClass(bool caseInsensitive, bool scanOnly) { }

	[Address(RVA = "0x16F9F3C", Offset = "0x16F9F3C", Length = "0x1EC")]
	[Token(Token = "0x600040D")]
	private char ScanCharEscape() { }

	[Address(RVA = "0x16FACC8", Offset = "0x16FACC8", Length = "0x9C")]
	[Token(Token = "0x600040A")]
	private char ScanControl() { }

	[Address(RVA = "0x16F9888", Offset = "0x16F9888", Length = "0xCC")]
	[Token(Token = "0x6000407")]
	private int ScanDecimal() { }

	[Address(RVA = "0x16F9998", Offset = "0x16F9998", Length = "0x42C")]
	[Token(Token = "0x6000404")]
	private RegexNode ScanDollar() { }

	[Address(RVA = "0x16F8428", Offset = "0x16F8428", Length = "0x8F0")]
	[Token(Token = "0x6000400")]
	private RegexNode ScanGroupOpen() { }

	[Address(RVA = "0x16FAB60", Offset = "0x16FAB60", Length = "0x134")]
	[Token(Token = "0x6000408")]
	private char ScanHex(int c) { }

	[Address(RVA = "0x16FAAC4", Offset = "0x16FAAC4", Length = "0x9C")]
	[Token(Token = "0x6000406")]
	private char ScanOctal() { }

	[Address(RVA = "0x16FA300", Offset = "0x16FA300", Length = "0xF8")]
	[Token(Token = "0x600040C")]
	private void ScanOptions() { }

	[Address(RVA = "0x16F6884", Offset = "0x16F6884", Length = "0x7E8")]
	[Token(Token = "0x60003FD")]
	private RegexNode ScanRegex() { }

	[Address(RVA = "0x16F71B4", Offset = "0x16F71B4", Length = "0x120")]
	[Token(Token = "0x60003FE")]
	private RegexNode ScanReplacement() { }

	[Address(RVA = "0x16F6490", Offset = "0x16F6490", Length = "0x24")]
	[Token(Token = "0x60003FB")]
	private void SetPattern(string Re) { }

	[Address(RVA = "0x16F72D4", Offset = "0x16F72D4", Length = "0xA0")]
	[Token(Token = "0x6000428")]
	private void StartGroup(RegexNode openGroup) { }

	[Address(RVA = "0x16FB638", Offset = "0x16FB638", Length = "0x8")]
	[Token(Token = "0x6000438")]
	private int Textpos() { }

	[Address(RVA = "0x16FB640", Offset = "0x16FB640", Length = "0x8")]
	[Token(Token = "0x6000439")]
	private void Textto(int pos) { }

	[Address(RVA = "0x16FA490", Offset = "0x16FA490", Length = "0x90")]
	[Token(Token = "0x600040F")]
	private int TypeFromCode(char ch) { }

	[Address(RVA = "0x16FB628", Offset = "0x16FB628", Length = "0x8")]
	[Token(Token = "0x600042C")]
	private RegexNode Unit() { }

	[Address(RVA = "0x16F9DC4", Offset = "0x16F9DC4", Length = "0xC")]
	[Token(Token = "0x600041E")]
	private bool UseOptionE() { }

	[Address(RVA = "0x16F7CC0", Offset = "0x16F7CC0", Length = "0xC")]
	[Token(Token = "0x600041A")]
	private bool UseOptionI() { }

	[Address(RVA = "0x16F96F0", Offset = "0x16F96F0", Length = "0xC")]
	[Token(Token = "0x600041B")]
	private bool UseOptionM() { }

	[Address(RVA = "0x16FA214", Offset = "0x16FA214", Length = "0xC")]
	[Token(Token = "0x6000419")]
	private bool UseOptionN() { }

	[Address(RVA = "0x16F976C", Offset = "0x16F976C", Length = "0xC")]
	[Token(Token = "0x600041C")]
	private bool UseOptionS() { }

	[Address(RVA = "0x16F7650", Offset = "0x16F7650", Length = "0xC")]
	[Token(Token = "0x600041D")]
	private bool UseOptionX() { }

}

