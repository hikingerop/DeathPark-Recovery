namespace UnityEngine.UIElements;

[Token(Token = "0x20003D9")]
public struct StyleFloat : IStyleValue<Single>, IEquatable<StyleFloat>
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000CC4")]
	private float m_Value; //Field offset: 0x0
	[FieldOffset(Offset = "0x4")]
	[Token(Token = "0x4000CC5")]
	private StyleKeyword m_Keyword; //Field offset: 0x4

	[Token(Token = "0x17000832")]
	public override StyleKeyword keyword
	{
		[Address(RVA = "0x1B824EC", Offset = "0x1B824EC", Length = "0x8")]
		[Token(Token = "0x6001D68")]
		 get { } //Length: 8
		[Address(RVA = "0x1B824F4", Offset = "0x1B824F4", Length = "0x8")]
		[Token(Token = "0x6001D69")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000831")]
	public override float value
	{
		[Address(RVA = "0x1B824C8", Offset = "0x1B824C8", Length = "0x18")]
		[Token(Token = "0x6001D66")]
		 get { } //Length: 24
		[Address(RVA = "0x1B824E0", Offset = "0x1B824E0", Length = "0xC")]
		[Token(Token = "0x6001D67")]
		 set { } //Length: 12
	}

	[Address(RVA = "0x1B824FC", Offset = "0x1B824FC", Length = "0xC")]
	[Token(Token = "0x6001D6A")]
	public StyleFloat(float v) { }

	[Address(RVA = "0x1B82508", Offset = "0x1B82508", Length = "0x8")]
	[Token(Token = "0x6001D6B")]
	public StyleFloat(StyleKeyword keyword) { }

	[Address(RVA = "0x1B7FDB4", Offset = "0x1B7FDB4", Length = "0xC")]
	[Token(Token = "0x6001D6C")]
	internal StyleFloat(float v, StyleKeyword keyword) { }

	[Address(RVA = "0x1B82538", Offset = "0x1B82538", Length = "0x24")]
	[Token(Token = "0x6001D70")]
	public override bool Equals(StyleFloat other) { }

	[Address(RVA = "0x1B8255C", Offset = "0x1B8255C", Length = "0x8C")]
	[Token(Token = "0x6001D71")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x1B824EC", Offset = "0x1B824EC", Length = "0x8")]
	[Token(Token = "0x6001D68")]
	public override StyleKeyword get_keyword() { }

	[Address(RVA = "0x1B824C8", Offset = "0x1B824C8", Length = "0x18")]
	[Token(Token = "0x6001D66")]
	public override float get_value() { }

	[Address(RVA = "0x1B825E8", Offset = "0x1B825E8", Length = "0x28")]
	[Token(Token = "0x6001D72")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x1B82510", Offset = "0x1B82510", Length = "0x20")]
	[Token(Token = "0x6001D6D")]
	public static bool op_Equality(StyleFloat lhs, StyleFloat rhs) { }

	[Address(RVA = "0x1B7FDC0", Offset = "0x1B7FDC0", Length = "0x8")]
	[Token(Token = "0x6001D6E")]
	public static StyleFloat op_Implicit(StyleKeyword keyword) { }

	[Address(RVA = "0x1B82530", Offset = "0x1B82530", Length = "0x8")]
	[Token(Token = "0x6001D6F")]
	public static StyleFloat op_Implicit(float v) { }

	[Address(RVA = "0x1B824F4", Offset = "0x1B824F4", Length = "0x8")]
	[Token(Token = "0x6001D69")]
	public override void set_keyword(StyleKeyword value) { }

	[Address(RVA = "0x1B824E0", Offset = "0x1B824E0", Length = "0xC")]
	[Token(Token = "0x6001D67")]
	public override void set_value(float value) { }

	[Address(RVA = "0x1B82610", Offset = "0x1B82610", Length = "0x78")]
	[Token(Token = "0x6001D73")]
	public virtual string ToString() { }

}

