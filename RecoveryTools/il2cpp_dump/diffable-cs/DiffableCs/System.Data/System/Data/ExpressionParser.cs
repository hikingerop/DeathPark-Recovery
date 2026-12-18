namespace System.Data;

[Token(Token = "0x2000061")]
internal sealed class ExpressionParser
{
	[IsReadOnly]
	[Token(Token = "0x2000062")]
	private struct ReservedWords
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000214")]
		internal readonly string _word; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000215")]
		internal readonly Tokens _token; //Field offset: 0x8
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000216")]
		internal readonly int _op; //Field offset: 0xC

		[Address(RVA = "0x1494004", Offset = "0x1494004", Length = "0xC")]
		[Token(Token = "0x6000597")]
		internal ReservedWords(string word, Tokens token, int op) { }

	}

	[Token(Token = "0x4000202")]
	private static readonly ReservedWords[] s_reservedwords; //Field offset: 0x0
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000203")]
	private char _escape; //Field offset: 0x10
	[FieldOffset(Offset = "0x12")]
	[Token(Token = "0x4000204")]
	private char _decimalSeparator; //Field offset: 0x12
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x4000205")]
	private char _listSeparator; //Field offset: 0x14
	[FieldOffset(Offset = "0x16")]
	[Token(Token = "0x4000206")]
	private char _exponentL; //Field offset: 0x16
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000207")]
	private char _exponentU; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000208")]
	internal Char[] _text; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000209")]
	internal int _pos; //Field offset: 0x28
	[FieldOffset(Offset = "0x2C")]
	[Token(Token = "0x400020A")]
	internal int _start; //Field offset: 0x2C
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x400020B")]
	internal Tokens _token; //Field offset: 0x30
	[FieldOffset(Offset = "0x34")]
	[Token(Token = "0x400020C")]
	internal int _op; //Field offset: 0x34
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x400020D")]
	internal OperatorInfo[] _ops; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x400020E")]
	internal int _topOperator; //Field offset: 0x40
	[FieldOffset(Offset = "0x44")]
	[Token(Token = "0x400020F")]
	internal int _topNode; //Field offset: 0x44
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4000210")]
	private readonly DataTable _table; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4000211")]
	internal ExpressionNode[] _nodeStack; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x4000212")]
	internal int _prevOperand; //Field offset: 0x58
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x4000213")]
	internal ExpressionNode _expression; //Field offset: 0x60

	[Address(RVA = "0x1493D88", Offset = "0x1493D88", Length = "0x27C")]
	[Token(Token = "0x6000596")]
	private static ExpressionParser() { }

	[Address(RVA = "0x1490C54", Offset = "0x1490C54", Length = "0xA8")]
	[Token(Token = "0x600057E")]
	internal ExpressionParser(DataTable table) { }

	[Address(RVA = "0x14926FC", Offset = "0x14926FC", Length = "0x22C")]
	[Token(Token = "0x6000586")]
	private void BuildExpression(int pri) { }

	[Address(RVA = "0x1492BC8", Offset = "0x1492BC8", Length = "0x40")]
	[Token(Token = "0x6000587")]
	internal void CheckToken(Tokens token) { }

	[Address(RVA = "0x1493D00", Offset = "0x1493D00", Length = "0x24")]
	[Token(Token = "0x6000595")]
	private bool IsAlpha(char ch) { }

	[Address(RVA = "0x1493BB0", Offset = "0x1493BB0", Length = "0x44")]
	[Token(Token = "0x6000593")]
	private bool IsAlphaNumeric(char ch) { }

	[Address(RVA = "0x14939C0", Offset = "0x14939C0", Length = "0x14")]
	[Token(Token = "0x6000594")]
	private bool IsDigit(char ch) { }

	[Address(RVA = "0x1493D74", Offset = "0x1493D74", Length = "0x14")]
	[Token(Token = "0x6000592")]
	private bool IsWhiteSpace(char ch) { }

	[Address(RVA = "0x1490CFC", Offset = "0x1490CFC", Length = "0xC4")]
	[Token(Token = "0x600057F")]
	internal void LoadExpression(string data) { }

	[Address(RVA = "0x1492D68", Offset = "0x1492D68", Length = "0x44")]
	[Token(Token = "0x6000584")]
	private ExpressionNode NodePeek() { }

	[Address(RVA = "0x1492DEC", Offset = "0x1492DEC", Length = "0x3C")]
	[Token(Token = "0x6000583")]
	private ExpressionNode NodePop() { }

	[Address(RVA = "0x1492CD4", Offset = "0x1492CD4", Length = "0x94")]
	[Token(Token = "0x6000585")]
	private void NodePush(ExpressionNode node) { }

	[Address(RVA = "0x1490E34", Offset = "0x1490E34", Length = "0xD3C")]
	[Token(Token = "0x6000581")]
	internal ExpressionNode Parse() { }

	[Address(RVA = "0x1492E28", Offset = "0x1492E28", Length = "0x2E0")]
	[Token(Token = "0x6000582")]
	private ExpressionNode ParseAggregateArgument(FunctionId aggregate) { }

	[Address(RVA = "0x14922AC", Offset = "0x14922AC", Length = "0x3C4")]
	[Token(Token = "0x6000588")]
	internal Tokens Scan() { }

	[Address(RVA = "0x14939BC", Offset = "0x14939BC", Length = "0x4")]
	[Token(Token = "0x600058D")]
	private void ScanBinaryConstant() { }

	[Address(RVA = "0x1493608", Offset = "0x1493608", Length = "0xA0")]
	[Token(Token = "0x600058C")]
	private void ScanDate() { }

	[Address(RVA = "0x149377C", Offset = "0x149377C", Length = "0x110")]
	[Token(Token = "0x600058B")]
	private void ScanName(char chEnd, char esc, string charsToEscape) { }

	[Address(RVA = "0x1493BF4", Offset = "0x1493BF4", Length = "0x6C")]
	[Token(Token = "0x600058A")]
	private void ScanName() { }

	[Address(RVA = "0x149388C", Offset = "0x149388C", Length = "0x130")]
	[Token(Token = "0x6000589")]
	private void ScanNumeric() { }

	[Address(RVA = "0x14939D4", Offset = "0x14939D4", Length = "0x1DC")]
	[Token(Token = "0x600058E")]
	private void ScanReserved() { }

	[Address(RVA = "0x14936A8", Offset = "0x14936A8", Length = "0xD4")]
	[Token(Token = "0x600058F")]
	private void ScanString(char escape) { }

	[Address(RVA = "0x14929B8", Offset = "0x14929B8", Length = "0x28")]
	[Token(Token = "0x6000590")]
	internal void ScanToken(Tokens token) { }

	[Address(RVA = "0x14935A8", Offset = "0x14935A8", Length = "0x60")]
	[Token(Token = "0x6000591")]
	private void ScanWhite() { }

	[Address(RVA = "0x14921E0", Offset = "0x14921E0", Length = "0x90")]
	[Token(Token = "0x6000580")]
	internal void StartScan() { }

}

