namespace UnityEngine.UIElements;

[Token(Token = "0x20003E1")]
public struct StyleTranslate : IStyleValue<Translate>, IEquatable<StyleTranslate>
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000CD4")]
	private Translate m_Value; //Field offset: 0x0
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000CD5")]
	private StyleKeyword m_Keyword; //Field offset: 0x18

	[Token(Token = "0x17000842")]
	public override StyleKeyword keyword
	{
		[Address(RVA = "0x1B83734", Offset = "0x1B83734", Length = "0x8")]
		[Token(Token = "0x6001DD9")]
		 get { } //Length: 8
		[Address(RVA = "0x1B8373C", Offset = "0x1B8373C", Length = "0x8")]
		[Token(Token = "0x6001DDA")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000841")]
	public override Translate value
	{
		[Address(RVA = "0x1B83618", Offset = "0x1B83618", Length = "0xE8")]
		[Token(Token = "0x6001DD7")]
		 get { } //Length: 232
		[Address(RVA = "0x1B8371C", Offset = "0x1B8371C", Length = "0x18")]
		[Token(Token = "0x6001DD8")]
		 set { } //Length: 24
	}

	[Address(RVA = "0x1B83744", Offset = "0x1B83744", Length = "0x24")]
	[Token(Token = "0x6001DDB")]
	public StyleTranslate(Translate v) { }

	[Address(RVA = "0x1B83780", Offset = "0x1B83780", Length = "0x10")]
	[Token(Token = "0x6001DDC")]
	public StyleTranslate(StyleKeyword keyword) { }

	[Address(RVA = "0x1B83768", Offset = "0x1B83768", Length = "0x18")]
	[Token(Token = "0x6001DDD")]
	internal StyleTranslate(Translate v, StyleKeyword keyword) { }

	[Address(RVA = "0x1B8384C", Offset = "0x1B8384C", Length = "0x94")]
	[Token(Token = "0x6001DE1")]
	public override bool Equals(StyleTranslate other) { }

	[Address(RVA = "0x1B838E0", Offset = "0x1B838E0", Length = "0x90")]
	[Token(Token = "0x6001DE2")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x1B83734", Offset = "0x1B83734", Length = "0x8")]
	[Token(Token = "0x6001DD9")]
	public override StyleKeyword get_keyword() { }

	[Address(RVA = "0x1B83618", Offset = "0x1B83618", Length = "0xE8")]
	[Token(Token = "0x6001DD7")]
	public override Translate get_value() { }

	[Address(RVA = "0x1B83970", Offset = "0x1B83970", Length = "0x24")]
	[Token(Token = "0x6001DE3")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x1B83790", Offset = "0x1B83790", Length = "0x94")]
	[Token(Token = "0x6001DDE")]
	public static bool op_Equality(StyleTranslate lhs, StyleTranslate rhs) { }

	[Address(RVA = "0x1B83824", Offset = "0x1B83824", Length = "0x10")]
	[Token(Token = "0x6001DDF")]
	public static StyleTranslate op_Implicit(StyleKeyword keyword) { }

	[Address(RVA = "0x1B83834", Offset = "0x1B83834", Length = "0x18")]
	[Token(Token = "0x6001DE0")]
	public static StyleTranslate op_Implicit(Translate v) { }

	[Address(RVA = "0x1B8373C", Offset = "0x1B8373C", Length = "0x8")]
	[Token(Token = "0x6001DDA")]
	public override void set_keyword(StyleKeyword value) { }

	[Address(RVA = "0x1B8371C", Offset = "0x1B8371C", Length = "0x18")]
	[Token(Token = "0x6001DD8")]
	public override void set_value(Translate value) { }

	[Address(RVA = "0x1B83994", Offset = "0x1B83994", Length = "0x88")]
	[Token(Token = "0x6001DE4")]
	public virtual string ToString() { }

}

