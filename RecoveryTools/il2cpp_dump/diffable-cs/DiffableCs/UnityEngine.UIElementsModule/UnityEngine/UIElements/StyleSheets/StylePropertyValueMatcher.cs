namespace UnityEngine.UIElements.StyleSheets;

[Token(Token = "0x20005D8")]
internal class StylePropertyValueMatcher : BaseStyleMatcher
{
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4001589")]
	private List<StylePropertyValue> m_Values; //Field offset: 0x20

	[Token(Token = "0x17000A88")]
	private StylePropertyValue current
	{
		[Address(RVA = "0x1C09014", Offset = "0x1C09014", Length = "0x94")]
		[Token(Token = "0x60028C3")]
		private get { } //Length: 148
	}

	[Token(Token = "0x17000A8B")]
	public virtual bool isCurrentComma
	{
		[Address(RVA = "0x1C090F8", Offset = "0x1C090F8", Length = "0xB0")]
		[Token(Token = "0x60028C6")]
		 get { } //Length: 176
	}

	[Token(Token = "0x17000A8A")]
	public virtual bool isCurrentVariable
	{
		[Address(RVA = "0x1C090F0", Offset = "0x1C090F0", Length = "0x8")]
		[Token(Token = "0x60028C5")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000A89")]
	public virtual int valueCount
	{
		[Address(RVA = "0x1C090A8", Offset = "0x1C090A8", Length = "0x48")]
		[Token(Token = "0x60028C4")]
		 get { } //Length: 72
	}

	[Address(RVA = "0x1C099A8", Offset = "0x1C099A8", Length = "0x54")]
	[Token(Token = "0x60028D3")]
	public StylePropertyValueMatcher() { }

	[Address(RVA = "0x1C09014", Offset = "0x1C09014", Length = "0x94")]
	[Token(Token = "0x60028C3")]
	private StylePropertyValue get_current() { }

	[Address(RVA = "0x1C090F8", Offset = "0x1C090F8", Length = "0xB0")]
	[Token(Token = "0x60028C6")]
	public virtual bool get_isCurrentComma() { }

	[Address(RVA = "0x1C090F0", Offset = "0x1C090F0", Length = "0x8")]
	[Token(Token = "0x60028C5")]
	public virtual bool get_isCurrentVariable() { }

	[Address(RVA = "0x1C090A8", Offset = "0x1C090A8", Length = "0x48")]
	[Token(Token = "0x60028C4")]
	public virtual int get_valueCount() { }

	[Address(RVA = "0x1C091A8", Offset = "0x1C091A8", Length = "0x168")]
	[Token(Token = "0x60028C7")]
	public MatchResult Match(Expression exp, List<StylePropertyValue> values) { }

	[Address(RVA = "0x1C098AC", Offset = "0x1C098AC", Length = "0xFC")]
	[Token(Token = "0x60028D2")]
	protected virtual bool MatchAngle() { }

	[Address(RVA = "0x1C0961C", Offset = "0x1C0961C", Length = "0xD8")]
	[Token(Token = "0x60028CD")]
	protected virtual bool MatchColor() { }

	[Address(RVA = "0x1C097CC", Offset = "0x1C097CC", Length = "0xE0")]
	[Token(Token = "0x60028D1")]
	protected virtual bool MatchCustomIdent() { }

	[Address(RVA = "0x1C093FC", Offset = "0x1C093FC", Length = "0x38")]
	[Token(Token = "0x60028CA")]
	protected virtual bool MatchInteger() { }

	[Address(RVA = "0x1C09310", Offset = "0x1C09310", Length = "0xB4")]
	[Token(Token = "0x60028C8")]
	protected virtual bool MatchKeyword(string keyword) { }

	[Address(RVA = "0x1C09434", Offset = "0x1C09434", Length = "0xF4")]
	[Token(Token = "0x60028CB")]
	protected virtual bool MatchLength() { }

	[Address(RVA = "0x1C093C4", Offset = "0x1C093C4", Length = "0x38")]
	[Token(Token = "0x60028C9")]
	protected virtual bool MatchNumber() { }

	[Address(RVA = "0x1C09528", Offset = "0x1C09528", Length = "0xF4")]
	[Token(Token = "0x60028CC")]
	protected virtual bool MatchPercentage() { }

	[Address(RVA = "0x1C096F4", Offset = "0x1C096F4", Length = "0x38")]
	[Token(Token = "0x60028CE")]
	protected virtual bool MatchResource() { }

	[Address(RVA = "0x1C09768", Offset = "0x1C09768", Length = "0x64")]
	[Token(Token = "0x60028D0")]
	protected virtual bool MatchTime() { }

	[Address(RVA = "0x1C0972C", Offset = "0x1C0972C", Length = "0x3C")]
	[Token(Token = "0x60028CF")]
	protected virtual bool MatchUrl() { }

}

