namespace UnityEngine.UIElements;

[Token(Token = "0x20003D4")]
public struct StyleColor : IStyleValue<Color>, IEquatable<StyleColor>
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000CB9")]
	private Color m_Value; //Field offset: 0x0
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000CBA")]
	private StyleKeyword m_Keyword; //Field offset: 0x10

	[Token(Token = "0x1700082B")]
	public override StyleKeyword keyword
	{
		[Address(RVA = "0x1B81F64", Offset = "0x1B81F64", Length = "0x8")]
		[Token(Token = "0x6001D2E")]
		 get { } //Length: 8
		[Address(RVA = "0x1B81F6C", Offset = "0x1B81F6C", Length = "0x8")]
		[Token(Token = "0x6001D2F")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700082A")]
	public override Color value
	{
		[Address(RVA = "0x1B81F2C", Offset = "0x1B81F2C", Length = "0x28")]
		[Token(Token = "0x6001D2C")]
		 get { } //Length: 40
		[Address(RVA = "0x1B81F54", Offset = "0x1B81F54", Length = "0x10")]
		[Token(Token = "0x6001D2D")]
		 set { } //Length: 16
	}

	[Address(RVA = "0x1B81F74", Offset = "0x1B81F74", Length = "0x10")]
	[Token(Token = "0x6001D30")]
	public StyleColor(Color v) { }

	[Address(RVA = "0x1B81F84", Offset = "0x1B81F84", Length = "0xC")]
	[Token(Token = "0x6001D31")]
	public StyleColor(StyleKeyword keyword) { }

	[Address(RVA = "0x1B7FEC0", Offset = "0x1B7FEC0", Length = "0x10")]
	[Token(Token = "0x6001D32")]
	internal StyleColor(Color v, StyleKeyword keyword) { }

	[Address(RVA = "0x1B81FF8", Offset = "0x1B81FF8", Length = "0x58")]
	[Token(Token = "0x6001D36")]
	public override bool Equals(StyleColor other) { }

	[Address(RVA = "0x1B82050", Offset = "0x1B82050", Length = "0x90")]
	[Token(Token = "0x6001D37")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x1B81F64", Offset = "0x1B81F64", Length = "0x8")]
	[Token(Token = "0x6001D2E")]
	public override StyleKeyword get_keyword() { }

	[Address(RVA = "0x1B81F2C", Offset = "0x1B81F2C", Length = "0x28")]
	[Token(Token = "0x6001D2C")]
	public override Color get_value() { }

	[Address(RVA = "0x1B820E0", Offset = "0x1B820E0", Length = "0x90")]
	[Token(Token = "0x6001D38")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x1B81F90", Offset = "0x1B81F90", Length = "0x58")]
	[Token(Token = "0x6001D33")]
	public static bool op_Equality(StyleColor lhs, StyleColor rhs) { }

	[Address(RVA = "0x1B7FED0", Offset = "0x1B7FED0", Length = "0xC")]
	[Token(Token = "0x6001D34")]
	public static StyleColor op_Implicit(StyleKeyword keyword) { }

	[Address(RVA = "0x1B81FE8", Offset = "0x1B81FE8", Length = "0x10")]
	[Token(Token = "0x6001D35")]
	public static StyleColor op_Implicit(Color v) { }

	[Address(RVA = "0x1B81F6C", Offset = "0x1B81F6C", Length = "0x8")]
	[Token(Token = "0x6001D2F")]
	public override void set_keyword(StyleKeyword value) { }

	[Address(RVA = "0x1B81F54", Offset = "0x1B81F54", Length = "0x10")]
	[Token(Token = "0x6001D2D")]
	public override void set_value(Color value) { }

	[Address(RVA = "0x1B82170", Offset = "0x1B82170", Length = "0x88")]
	[Token(Token = "0x6001D39")]
	public virtual string ToString() { }

}

