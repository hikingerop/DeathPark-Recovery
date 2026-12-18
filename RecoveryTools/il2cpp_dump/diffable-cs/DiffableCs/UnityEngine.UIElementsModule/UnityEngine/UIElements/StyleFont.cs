namespace UnityEngine.UIElements;

[Token(Token = "0x20003DA")]
public struct StyleFont : IStyleValue<Font>, IEquatable<StyleFont>
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000CC6")]
	private Font m_Value; //Field offset: 0x0
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x4000CC7")]
	private StyleKeyword m_Keyword; //Field offset: 0x8

	[Token(Token = "0x17000834")]
	public override StyleKeyword keyword
	{
		[Address(RVA = "0x1B826AC", Offset = "0x1B826AC", Length = "0x8")]
		[Token(Token = "0x6001D76")]
		 get { } //Length: 8
		[Address(RVA = "0x1B826B4", Offset = "0x1B826B4", Length = "0x8")]
		[Token(Token = "0x6001D77")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000833")]
	public override Font value
	{
		[Address(RVA = "0x1B82688", Offset = "0x1B82688", Length = "0x18")]
		[Token(Token = "0x6001D74")]
		 get { } //Length: 24
		[Address(RVA = "0x1B826A0", Offset = "0x1B826A0", Length = "0xC")]
		[Token(Token = "0x6001D75")]
		 set { } //Length: 12
	}

	[Address(RVA = "0x1B826BC", Offset = "0x1B826BC", Length = "0xC")]
	[Token(Token = "0x6001D78")]
	public StyleFont(Font v) { }

	[Address(RVA = "0x1B826C8", Offset = "0x1B826C8", Length = "0xC")]
	[Token(Token = "0x6001D79")]
	public StyleFont(StyleKeyword keyword) { }

	[Address(RVA = "0x1B803D0", Offset = "0x1B803D0", Length = "0xC")]
	[Token(Token = "0x6001D7A")]
	internal StyleFont(Font v, StyleKeyword keyword) { }

	[Address(RVA = "0x1B82768", Offset = "0x1B82768", Length = "0x14")]
	[Token(Token = "0x6001D7E")]
	public override bool Equals(StyleFont other) { }

	[Address(RVA = "0x1B8277C", Offset = "0x1B8277C", Length = "0x7C")]
	[Token(Token = "0x6001D7F")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x1B826AC", Offset = "0x1B826AC", Length = "0x8")]
	[Token(Token = "0x6001D76")]
	public override StyleKeyword get_keyword() { }

	[Address(RVA = "0x1B82688", Offset = "0x1B82688", Length = "0x18")]
	[Token(Token = "0x6001D74")]
	public override Font get_value() { }

	[Address(RVA = "0x1B827F8", Offset = "0x1B827F8", Length = "0x98")]
	[Token(Token = "0x6001D80")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x1B826D4", Offset = "0x1B826D4", Length = "0x8C")]
	[Token(Token = "0x6001D7B")]
	public static bool op_Equality(StyleFont lhs, StyleFont rhs) { }

	[Address(RVA = "0x1B803DC", Offset = "0x1B803DC", Length = "0x10")]
	[Token(Token = "0x6001D7C")]
	public static StyleFont op_Implicit(StyleKeyword keyword) { }

	[Address(RVA = "0x1B82760", Offset = "0x1B82760", Length = "0x8")]
	[Token(Token = "0x6001D7D")]
	public static StyleFont op_Implicit(Font v) { }

	[Address(RVA = "0x1B826B4", Offset = "0x1B826B4", Length = "0x8")]
	[Token(Token = "0x6001D77")]
	public override void set_keyword(StyleKeyword value) { }

	[Address(RVA = "0x1B826A0", Offset = "0x1B826A0", Length = "0xC")]
	[Token(Token = "0x6001D75")]
	public override void set_value(Font value) { }

	[Address(RVA = "0x1B82890", Offset = "0x1B82890", Length = "0x80")]
	[Token(Token = "0x6001D81")]
	public virtual string ToString() { }

}

