namespace UnityEngine.UIElements;

[Token(Token = "0x20003E0")]
public struct StyleScale : IStyleValue<Scale>, IEquatable<StyleScale>
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000CD2")]
	private Scale m_Value; //Field offset: 0x0
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000CD3")]
	private StyleKeyword m_Keyword; //Field offset: 0x10

	[Token(Token = "0x17000840")]
	public override StyleKeyword keyword
	{
		[Address(RVA = "0x1B83398", Offset = "0x1B83398", Length = "0x8")]
		[Token(Token = "0x6001DCB")]
		 get { } //Length: 8
		[Address(RVA = "0x1B833A0", Offset = "0x1B833A0", Length = "0x8")]
		[Token(Token = "0x6001DCC")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700083F")]
	public override Scale value
	{
		[Address(RVA = "0x1B832FC", Offset = "0x1B832FC", Length = "0x90")]
		[Token(Token = "0x6001DC9")]
		 get { } //Length: 144
		[Address(RVA = "0x1B8338C", Offset = "0x1B8338C", Length = "0xC")]
		[Token(Token = "0x6001DCA")]
		 set { } //Length: 12
	}

	[Address(RVA = "0x1B833A8", Offset = "0x1B833A8", Length = "0xC")]
	[Token(Token = "0x6001DCD")]
	public StyleScale(Scale v) { }

	[Address(RVA = "0x1B833C0", Offset = "0x1B833C0", Length = "0xC")]
	[Token(Token = "0x6001DCE")]
	public StyleScale(StyleKeyword keyword) { }

	[Address(RVA = "0x1B833B4", Offset = "0x1B833B4", Length = "0xC")]
	[Token(Token = "0x6001DCF")]
	internal StyleScale(Scale v, StyleKeyword keyword) { }

	[Address(RVA = "0x1B83448", Offset = "0x1B83448", Length = "0x64")]
	[Token(Token = "0x6001DD3")]
	public override bool Equals(StyleScale other) { }

	[Address(RVA = "0x1B834AC", Offset = "0x1B834AC", Length = "0xC0")]
	[Token(Token = "0x6001DD4")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x1B83398", Offset = "0x1B83398", Length = "0x8")]
	[Token(Token = "0x6001DCB")]
	public override StyleKeyword get_keyword() { }

	[Address(RVA = "0x1B832FC", Offset = "0x1B832FC", Length = "0x90")]
	[Token(Token = "0x6001DC9")]
	public override Scale get_value() { }

	[Address(RVA = "0x1B8356C", Offset = "0x1B8356C", Length = "0x24")]
	[Token(Token = "0x6001DD5")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x1B833CC", Offset = "0x1B833CC", Length = "0x64")]
	[Token(Token = "0x6001DD0")]
	public static bool op_Equality(StyleScale lhs, StyleScale rhs) { }

	[Address(RVA = "0x1B83430", Offset = "0x1B83430", Length = "0xC")]
	[Token(Token = "0x6001DD1")]
	public static StyleScale op_Implicit(StyleKeyword keyword) { }

	[Address(RVA = "0x1B8343C", Offset = "0x1B8343C", Length = "0xC")]
	[Token(Token = "0x6001DD2")]
	public static StyleScale op_Implicit(Scale v) { }

	[Address(RVA = "0x1B833A0", Offset = "0x1B833A0", Length = "0x8")]
	[Token(Token = "0x6001DCC")]
	public override void set_keyword(StyleKeyword value) { }

	[Address(RVA = "0x1B8338C", Offset = "0x1B8338C", Length = "0xC")]
	[Token(Token = "0x6001DCA")]
	public override void set_value(Scale value) { }

	[Address(RVA = "0x1B83590", Offset = "0x1B83590", Length = "0x88")]
	[Token(Token = "0x6001DD6")]
	public virtual string ToString() { }

}

