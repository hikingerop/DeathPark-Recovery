namespace UnityEngine.UIElements.StyleSheets;

[Token(Token = "0x20005D6")]
internal abstract class BaseStyleMatcher
{
	[Token(Token = "0x20005D7")]
	private struct MatchContext
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4001587")]
		public int valueIndex; //Field offset: 0x0
		[FieldOffset(Offset = "0x4")]
		[Token(Token = "0x4001588")]
		public int matchedVariableCount; //Field offset: 0x4

	}

	[Token(Token = "0x4001584")]
	protected static readonly Regex s_CustomIdentRegex; //Field offset: 0x0
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4001585")]
	private Stack<MatchContext> m_ContextStack; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4001586")]
	private MatchContext m_CurrentContext; //Field offset: 0x18

	[Token(Token = "0x17000A86")]
	public int currentIndex
	{
		[Address(RVA = "0x1C08258", Offset = "0x1C08258", Length = "0x8")]
		[Token(Token = "0x60028AC")]
		 get { } //Length: 8
		[Address(RVA = "0x1C08260", Offset = "0x1C08260", Length = "0x8")]
		[Token(Token = "0x60028AD")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000A85")]
	public bool hasCurrent
	{
		[Address(RVA = "0x1C08230", Offset = "0x1C08230", Length = "0x28")]
		[Token(Token = "0x60028AB")]
		 get { } //Length: 40
	}

	[Token(Token = "0x17000A84")]
	public abstract bool isCurrentComma
	{
		[Token(Token = "0x60028AA")]
		 get { } //Length: 0
	}

	[Token(Token = "0x17000A83")]
	public abstract bool isCurrentVariable
	{
		[Token(Token = "0x60028A9")]
		 get { } //Length: 0
	}

	[Token(Token = "0x17000A87")]
	public int matchedVariableCount
	{
		[Address(RVA = "0x1C08268", Offset = "0x1C08268", Length = "0x8")]
		[Token(Token = "0x60028AE")]
		 get { } //Length: 8
		[Address(RVA = "0x1C08270", Offset = "0x1C08270", Length = "0x8")]
		[Token(Token = "0x60028AF")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000A82")]
	public abstract int valueCount
	{
		[Token(Token = "0x60028A8")]
		 get { } //Length: 0
	}

	[Address(RVA = "0x1C08F80", Offset = "0x1C08F80", Length = "0x94")]
	[Token(Token = "0x60028C2")]
	private static BaseStyleMatcher() { }

	[Address(RVA = "0x1C08F04", Offset = "0x1C08F04", Length = "0x7C")]
	[Token(Token = "0x60028C1")]
	protected BaseStyleMatcher() { }

	[Address(RVA = "0x1C083D0", Offset = "0x1C083D0", Length = "0x58")]
	[Token(Token = "0x60028B4")]
	public void DropContext() { }

	[Address(RVA = "0x1C08258", Offset = "0x1C08258", Length = "0x8")]
	[Token(Token = "0x60028AC")]
	public int get_currentIndex() { }

	[Address(RVA = "0x1C08230", Offset = "0x1C08230", Length = "0x28")]
	[Token(Token = "0x60028AB")]
	public bool get_hasCurrent() { }

	[Token(Token = "0x60028AA")]
	public abstract bool get_isCurrentComma() { }

	[Token(Token = "0x60028A9")]
	public abstract bool get_isCurrentVariable() { }

	[Address(RVA = "0x1C08268", Offset = "0x1C08268", Length = "0x8")]
	[Token(Token = "0x60028AE")]
	public int get_matchedVariableCount() { }

	[Token(Token = "0x60028A8")]
	public abstract int get_valueCount() { }

	[Address(RVA = "0x1C08278", Offset = "0x1C08278", Length = "0x54")]
	[Token(Token = "0x60028B0")]
	protected void Initialize() { }

	[Address(RVA = "0x1C08428", Offset = "0x1C08428", Length = "0xB4")]
	[Token(Token = "0x60028B5")]
	protected bool Match(Expression exp) { }

	[Address(RVA = "0x1C08B1C", Offset = "0x1C08B1C", Length = "0x30")]
	[Token(Token = "0x60028BC")]
	private bool MatchAndAnd(Expression exp) { }

	[Token(Token = "0x60028A6")]
	protected abstract bool MatchAngle() { }

	[Token(Token = "0x60028A2")]
	protected abstract bool MatchColor() { }

	[Address(RVA = "0x1C08744", Offset = "0x1C08744", Length = "0xD8")]
	[Token(Token = "0x60028B9")]
	private bool MatchCombinator(Expression exp) { }

	[Token(Token = "0x60028A7")]
	protected abstract bool MatchCustomIdent() { }

	[Address(RVA = "0x1C0881C", Offset = "0x1C0881C", Length = "0x168")]
	[Token(Token = "0x60028C0")]
	private bool MatchDataType(Expression exp) { }

	[Address(RVA = "0x1C084E4", Offset = "0x1C084E4", Length = "0x114")]
	[Token(Token = "0x60028B6")]
	private bool MatchExpression(Expression exp) { }

	[Address(RVA = "0x1C085F8", Offset = "0x1C085F8", Length = "0x14C")]
	[Token(Token = "0x60028B7")]
	private bool MatchExpressionWithMultiplier(Expression exp) { }

	[Address(RVA = "0x1C08984", Offset = "0x1C08984", Length = "0xB4")]
	[Token(Token = "0x60028B8")]
	private bool MatchGroup(Expression exp) { }

	[Token(Token = "0x600289F")]
	protected abstract bool MatchInteger() { }

	[Address(RVA = "0x1C08B4C", Offset = "0x1C08B4C", Length = "0x78")]
	[Token(Token = "0x60028BF")]
	private bool MatchJuxtaposition(Expression exp) { }

	[Token(Token = "0x600289D")]
	protected abstract bool MatchKeyword(string keyword) { }

	[Token(Token = "0x60028A0")]
	protected abstract bool MatchLength() { }

	[Address(RVA = "0x1C08BC4", Offset = "0x1C08BC4", Length = "0x194")]
	[Token(Token = "0x60028BD")]
	private int MatchMany(Expression exp) { }

	[Address(RVA = "0x1C08D58", Offset = "0x1C08D58", Length = "0x1AC")]
	[Token(Token = "0x60028BE")]
	private int MatchManyByOrder(Expression exp, Int32* matchOrder) { }

	[Token(Token = "0x600289E")]
	protected abstract bool MatchNumber() { }

	[Address(RVA = "0x1C08A38", Offset = "0x1C08A38", Length = "0xCC")]
	[Token(Token = "0x60028BA")]
	private bool MatchOr(Expression exp) { }

	[Address(RVA = "0x1C08B04", Offset = "0x1C08B04", Length = "0x18")]
	[Token(Token = "0x60028BB")]
	private bool MatchOrOr(Expression exp) { }

	[Token(Token = "0x60028A1")]
	protected abstract bool MatchPercentage() { }

	[Token(Token = "0x60028A3")]
	protected abstract bool MatchResource() { }

	[Token(Token = "0x60028A5")]
	protected abstract bool MatchTime() { }

	[Token(Token = "0x60028A4")]
	protected abstract bool MatchUrl() { }

	[Address(RVA = "0x1C082CC", Offset = "0x1C082CC", Length = "0x44")]
	[Token(Token = "0x60028B1")]
	public void MoveNext() { }

	[Address(RVA = "0x1C08370", Offset = "0x1C08370", Length = "0x60")]
	[Token(Token = "0x60028B3")]
	public void RestoreContext() { }

	[Address(RVA = "0x1C08310", Offset = "0x1C08310", Length = "0x60")]
	[Token(Token = "0x60028B2")]
	public void SaveContext() { }

	[Address(RVA = "0x1C08260", Offset = "0x1C08260", Length = "0x8")]
	[Token(Token = "0x60028AD")]
	public void set_currentIndex(int value) { }

	[Address(RVA = "0x1C08270", Offset = "0x1C08270", Length = "0x8")]
	[Token(Token = "0x60028AF")]
	public void set_matchedVariableCount(int value) { }

}

