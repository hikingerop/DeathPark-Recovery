namespace UnityEngine.UIElements;

[Token(Token = "0x20003D3")]
public struct StyleBackgroundSize : IStyleValue<BackgroundSize>, IEquatable<StyleBackgroundSize>
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000CB7")]
	private BackgroundSize m_Value; //Field offset: 0x0
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x4000CB8")]
	private StyleKeyword m_Keyword; //Field offset: 0x14

	[Token(Token = "0x17000829")]
	public override StyleKeyword keyword
	{
		[Address(RVA = "0x1B81CBC", Offset = "0x1B81CBC", Length = "0x8")]
		[Token(Token = "0x6001D22")]
		 get { } //Length: 8
		[Address(RVA = "0x1B81CC4", Offset = "0x1B81CC4", Length = "0x8")]
		[Token(Token = "0x6001D23")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000828")]
	public override BackgroundSize value
	{
		[Address(RVA = "0x1B81C64", Offset = "0x1B81C64", Length = "0x44")]
		[Token(Token = "0x6001D20")]
		 get { } //Length: 68
		[Address(RVA = "0x1B81CA8", Offset = "0x1B81CA8", Length = "0x14")]
		[Token(Token = "0x6001D21")]
		 set { } //Length: 20
	}

	[Address(RVA = "0x1B81CCC", Offset = "0x1B81CCC", Length = "0xC")]
	[Token(Token = "0x6001D24")]
	public StyleBackgroundSize(StyleKeyword keyword) { }

	[Address(RVA = "0x1B81CD8", Offset = "0x1B81CD8", Length = "0x18")]
	[Token(Token = "0x6001D25")]
	internal StyleBackgroundSize(BackgroundSize v, StyleKeyword keyword) { }

	[Address(RVA = "0x1B81D5C", Offset = "0x1B81D5C", Length = "0x60")]
	[Token(Token = "0x6001D28")]
	public override bool Equals(StyleBackgroundSize other) { }

	[Address(RVA = "0x1B81DBC", Offset = "0x1B81DBC", Length = "0xC0")]
	[Token(Token = "0x6001D29")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x1B81CBC", Offset = "0x1B81CBC", Length = "0x8")]
	[Token(Token = "0x6001D22")]
	public override StyleKeyword get_keyword() { }

	[Address(RVA = "0x1B81C64", Offset = "0x1B81C64", Length = "0x44")]
	[Token(Token = "0x6001D20")]
	public override BackgroundSize get_value() { }

	[Address(RVA = "0x1B81E7C", Offset = "0x1B81E7C", Length = "0x28")]
	[Token(Token = "0x6001D2A")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x1B81CF0", Offset = "0x1B81CF0", Length = "0x60")]
	[Token(Token = "0x6001D26")]
	public static bool op_Equality(StyleBackgroundSize lhs, StyleBackgroundSize rhs) { }

	[Address(RVA = "0x1B81D50", Offset = "0x1B81D50", Length = "0xC")]
	[Token(Token = "0x6001D27")]
	public static StyleBackgroundSize op_Implicit(StyleKeyword keyword) { }

	[Address(RVA = "0x1B81CC4", Offset = "0x1B81CC4", Length = "0x8")]
	[Token(Token = "0x6001D23")]
	public override void set_keyword(StyleKeyword value) { }

	[Address(RVA = "0x1B81CA8", Offset = "0x1B81CA8", Length = "0x14")]
	[Token(Token = "0x6001D21")]
	public override void set_value(BackgroundSize value) { }

	[Address(RVA = "0x1B81EA4", Offset = "0x1B81EA4", Length = "0x88")]
	[Token(Token = "0x6001D2B")]
	public virtual string ToString() { }

}

