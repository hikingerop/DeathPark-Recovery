namespace UnityEngine.UIElements;

[Token(Token = "0x20003E2")]
public struct StyleTextShadow : IStyleValue<TextShadow>, IEquatable<StyleTextShadow>
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000CD6")]
	private StyleKeyword m_Keyword; //Field offset: 0x0
	[FieldOffset(Offset = "0x4")]
	[Token(Token = "0x4000CD7")]
	private TextShadow m_Value; //Field offset: 0x4

	[Token(Token = "0x17000844")]
	public override StyleKeyword keyword
	{
		[Address(RVA = "0x1B83A88", Offset = "0x1B83A88", Length = "0x8")]
		[Token(Token = "0x6001DE7")]
		 get { } //Length: 8
		[Address(RVA = "0x1B83A90", Offset = "0x1B83A90", Length = "0x8")]
		[Token(Token = "0x6001DE8")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000843")]
	public override TextShadow value
	{
		[Address(RVA = "0x1B83A1C", Offset = "0x1B83A1C", Length = "0x4C")]
		[Token(Token = "0x6001DE5")]
		 get { } //Length: 76
		[Address(RVA = "0x1B83A68", Offset = "0x1B83A68", Length = "0x20")]
		[Token(Token = "0x6001DE6")]
		 set { } //Length: 32
	}

	[Address(RVA = "0x1B83A98", Offset = "0x1B83A98", Length = "0x18")]
	[Token(Token = "0x6001DE9")]
	public StyleTextShadow(StyleKeyword keyword) { }

	[Address(RVA = "0x1B83AB0", Offset = "0x1B83AB0", Length = "0x20")]
	[Token(Token = "0x6001DEA")]
	internal StyleTextShadow(TextShadow v, StyleKeyword keyword) { }

	[Address(RVA = "0x1B83B50", Offset = "0x1B83B50", Length = "0x34")]
	[Token(Token = "0x6001DED")]
	public override bool Equals(StyleTextShadow other) { }

	[Address(RVA = "0x1B83B84", Offset = "0x1B83B84", Length = "0x90")]
	[Token(Token = "0x6001DEE")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x1B83A88", Offset = "0x1B83A88", Length = "0x8")]
	[Token(Token = "0x6001DE7")]
	public override StyleKeyword get_keyword() { }

	[Address(RVA = "0x1B83A1C", Offset = "0x1B83A1C", Length = "0x4C")]
	[Token(Token = "0x6001DE5")]
	public override TextShadow get_value() { }

	[Address(RVA = "0x1B83C14", Offset = "0x1B83C14", Length = "0x48")]
	[Token(Token = "0x6001DEF")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x1B83AD0", Offset = "0x1B83AD0", Length = "0x68")]
	[Token(Token = "0x6001DEB")]
	public static bool op_Equality(StyleTextShadow lhs, StyleTextShadow rhs) { }

	[Address(RVA = "0x1B83B38", Offset = "0x1B83B38", Length = "0x18")]
	[Token(Token = "0x6001DEC")]
	public static StyleTextShadow op_Implicit(StyleKeyword keyword) { }

	[Address(RVA = "0x1B83A90", Offset = "0x1B83A90", Length = "0x8")]
	[Token(Token = "0x6001DE8")]
	public override void set_keyword(StyleKeyword value) { }

	[Address(RVA = "0x1B83A68", Offset = "0x1B83A68", Length = "0x20")]
	[Token(Token = "0x6001DE6")]
	public override void set_value(TextShadow value) { }

	[Address(RVA = "0x1B83C5C", Offset = "0x1B83C5C", Length = "0x80")]
	[Token(Token = "0x6001DF0")]
	public virtual string ToString() { }

}

