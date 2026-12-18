namespace UnityEngine.UIElements;

[Token(Token = "0x20003DC")]
public struct StyleInt : IStyleValue<Int32>, IEquatable<StyleInt>
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000CCA")]
	private int m_Value; //Field offset: 0x0
	[FieldOffset(Offset = "0x4")]
	[Token(Token = "0x4000CCB")]
	private StyleKeyword m_Keyword; //Field offset: 0x4

	[Token(Token = "0x17000838")]
	public override StyleKeyword keyword
	{
		[Address(RVA = "0x1B82B1C", Offset = "0x1B82B1C", Length = "0x8")]
		[Token(Token = "0x6001D95")]
		 get { } //Length: 8
		[Address(RVA = "0x1B82B24", Offset = "0x1B82B24", Length = "0x8")]
		[Token(Token = "0x6001D96")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000837")]
	public override int value
	{
		[Address(RVA = "0x1B82AFC", Offset = "0x1B82AFC", Length = "0x18")]
		[Token(Token = "0x6001D93")]
		 get { } //Length: 24
		[Address(RVA = "0x1B82B14", Offset = "0x1B82B14", Length = "0x8")]
		[Token(Token = "0x6001D94")]
		 set { } //Length: 8
	}

	[Address(RVA = "0x1B82B2C", Offset = "0x1B82B2C", Length = "0x8")]
	[Token(Token = "0x6001D97")]
	public StyleInt(StyleKeyword keyword) { }

	[Address(RVA = "0x1B7FE3C", Offset = "0x1B7FE3C", Length = "0x8")]
	[Token(Token = "0x6001D98")]
	internal StyleInt(int v, StyleKeyword keyword) { }

	[Address(RVA = "0x1B82B40", Offset = "0x1B82B40", Length = "0x10")]
	[Token(Token = "0x6001D9B")]
	public override bool Equals(StyleInt other) { }

	[Address(RVA = "0x1B82B50", Offset = "0x1B82B50", Length = "0x78")]
	[Token(Token = "0x6001D9C")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x1B82B1C", Offset = "0x1B82B1C", Length = "0x8")]
	[Token(Token = "0x6001D95")]
	public override StyleKeyword get_keyword() { }

	[Address(RVA = "0x1B82AFC", Offset = "0x1B82AFC", Length = "0x18")]
	[Token(Token = "0x6001D93")]
	public override int get_value() { }

	[Address(RVA = "0x1B82BC8", Offset = "0x1B82BC8", Length = "0x14")]
	[Token(Token = "0x6001D9D")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x1B82B34", Offset = "0x1B82B34", Length = "0xC")]
	[Token(Token = "0x6001D99")]
	public static bool op_Equality(StyleInt lhs, StyleInt rhs) { }

	[Address(RVA = "0x1B7FE44", Offset = "0x1B7FE44", Length = "0x8")]
	[Token(Token = "0x6001D9A")]
	public static StyleInt op_Implicit(StyleKeyword keyword) { }

	[Address(RVA = "0x1B82B24", Offset = "0x1B82B24", Length = "0x8")]
	[Token(Token = "0x6001D96")]
	public override void set_keyword(StyleKeyword value) { }

	[Address(RVA = "0x1B82B14", Offset = "0x1B82B14", Length = "0x8")]
	[Token(Token = "0x6001D94")]
	public override void set_value(int value) { }

	[Address(RVA = "0x1B82BDC", Offset = "0x1B82BDC", Length = "0x78")]
	[Token(Token = "0x6001D9E")]
	public virtual string ToString() { }

}

