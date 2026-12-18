namespace UnityEngine.UIElements;

[Token(Token = "0x20003D2")]
public struct StyleBackgroundRepeat : IStyleValue<BackgroundRepeat>, IEquatable<StyleBackgroundRepeat>
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000CB5")]
	private BackgroundRepeat m_Value; //Field offset: 0x0
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x4000CB6")]
	private StyleKeyword m_Keyword; //Field offset: 0x8

	[Token(Token = "0x17000827")]
	public override StyleKeyword keyword
	{
		[Address(RVA = "0x1B81ABC", Offset = "0x1B81ABC", Length = "0x8")]
		[Token(Token = "0x6001D15")]
		 get { } //Length: 8
		[Address(RVA = "0x1B81AC4", Offset = "0x1B81AC4", Length = "0x8")]
		[Token(Token = "0x6001D16")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000826")]
	public override BackgroundRepeat value
	{
		[Address(RVA = "0x1B81A8C", Offset = "0x1B81A8C", Length = "0x24")]
		[Token(Token = "0x6001D13")]
		 get { } //Length: 36
		[Address(RVA = "0x1B81AB0", Offset = "0x1B81AB0", Length = "0xC")]
		[Token(Token = "0x6001D14")]
		 set { } //Length: 12
	}

	[Address(RVA = "0x1B802DC", Offset = "0x1B802DC", Length = "0xC")]
	[Token(Token = "0x6001D17")]
	public StyleBackgroundRepeat(BackgroundRepeat v) { }

	[Address(RVA = "0x1B81AD8", Offset = "0x1B81AD8", Length = "0xC")]
	[Token(Token = "0x6001D18")]
	public StyleBackgroundRepeat(StyleKeyword keyword) { }

	[Address(RVA = "0x1B81ACC", Offset = "0x1B81ACC", Length = "0xC")]
	[Token(Token = "0x6001D19")]
	internal StyleBackgroundRepeat(BackgroundRepeat v, StyleKeyword keyword) { }

	[Address(RVA = "0x1B81B00", Offset = "0x1B81B00", Length = "0x28")]
	[Token(Token = "0x6001D1C")]
	public override bool Equals(StyleBackgroundRepeat other) { }

	[Address(RVA = "0x1B81B28", Offset = "0x1B81B28", Length = "0x8C")]
	[Token(Token = "0x6001D1D")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x1B81ABC", Offset = "0x1B81ABC", Length = "0x8")]
	[Token(Token = "0x6001D15")]
	public override StyleKeyword get_keyword() { }

	[Address(RVA = "0x1B81A8C", Offset = "0x1B81A8C", Length = "0x24")]
	[Token(Token = "0x6001D13")]
	public override BackgroundRepeat get_value() { }

	[Address(RVA = "0x1B81BB4", Offset = "0x1B81BB4", Length = "0x28")]
	[Token(Token = "0x6001D1E")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x1B81AE4", Offset = "0x1B81AE4", Length = "0x1C")]
	[Token(Token = "0x6001D1A")]
	public static bool op_Equality(StyleBackgroundRepeat lhs, StyleBackgroundRepeat rhs) { }

	[Address(RVA = "0x1B802E8", Offset = "0x1B802E8", Length = "0x10")]
	[Token(Token = "0x6001D1B")]
	public static StyleBackgroundRepeat op_Implicit(StyleKeyword keyword) { }

	[Address(RVA = "0x1B81AC4", Offset = "0x1B81AC4", Length = "0x8")]
	[Token(Token = "0x6001D16")]
	public override void set_keyword(StyleKeyword value) { }

	[Address(RVA = "0x1B81AB0", Offset = "0x1B81AB0", Length = "0xC")]
	[Token(Token = "0x6001D14")]
	public override void set_value(BackgroundRepeat value) { }

	[Address(RVA = "0x1B81BDC", Offset = "0x1B81BDC", Length = "0x88")]
	[Token(Token = "0x6001D1F")]
	public virtual string ToString() { }

}

