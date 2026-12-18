namespace UnityEngine.UIElements;

[Token(Token = "0x20003DF")]
public struct StyleRotate : IStyleValue<Rotate>, IEquatable<StyleRotate>
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000CD0")]
	private Rotate m_Value; //Field offset: 0x0
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000CD1")]
	private StyleKeyword m_Keyword; //Field offset: 0x18

	[Token(Token = "0x1700083E")]
	public override StyleKeyword keyword
	{
		[Address(RVA = "0x1B83064", Offset = "0x1B83064", Length = "0x8")]
		[Token(Token = "0x6001DBD")]
		 get { } //Length: 8
		[Address(RVA = "0x1B8306C", Offset = "0x1B8306C", Length = "0x8")]
		[Token(Token = "0x6001DBE")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700083D")]
	public override Rotate value
	{
		[Address(RVA = "0x1B82F30", Offset = "0x1B82F30", Length = "0x11C")]
		[Token(Token = "0x6001DBB")]
		 get { } //Length: 284
		[Address(RVA = "0x1B8304C", Offset = "0x1B8304C", Length = "0x18")]
		[Token(Token = "0x6001DBC")]
		 set { } //Length: 24
	}

	[Address(RVA = "0x1B83074", Offset = "0x1B83074", Length = "0x24")]
	[Token(Token = "0x6001DBF")]
	public StyleRotate(Rotate v) { }

	[Address(RVA = "0x1B830B0", Offset = "0x1B830B0", Length = "0x10")]
	[Token(Token = "0x6001DC0")]
	public StyleRotate(StyleKeyword keyword) { }

	[Address(RVA = "0x1B83098", Offset = "0x1B83098", Length = "0x18")]
	[Token(Token = "0x6001DC1")]
	internal StyleRotate(Rotate v, StyleKeyword keyword) { }

	[Address(RVA = "0x1B83144", Offset = "0x1B83144", Length = "0x5C")]
	[Token(Token = "0x6001DC5")]
	public override bool Equals(StyleRotate other) { }

	[Address(RVA = "0x1B831A0", Offset = "0x1B831A0", Length = "0xB0")]
	[Token(Token = "0x6001DC6")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x1B83064", Offset = "0x1B83064", Length = "0x8")]
	[Token(Token = "0x6001DBD")]
	public override StyleKeyword get_keyword() { }

	[Address(RVA = "0x1B82F30", Offset = "0x1B82F30", Length = "0x11C")]
	[Token(Token = "0x6001DBB")]
	public override Rotate get_value() { }

	[Address(RVA = "0x1B83250", Offset = "0x1B83250", Length = "0x24")]
	[Token(Token = "0x6001DC7")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x1B830C0", Offset = "0x1B830C0", Length = "0x5C")]
	[Token(Token = "0x6001DC2")]
	public static bool op_Equality(StyleRotate lhs, StyleRotate rhs) { }

	[Address(RVA = "0x1B8311C", Offset = "0x1B8311C", Length = "0x10")]
	[Token(Token = "0x6001DC3")]
	public static StyleRotate op_Implicit(StyleKeyword keyword) { }

	[Address(RVA = "0x1B8312C", Offset = "0x1B8312C", Length = "0x18")]
	[Token(Token = "0x6001DC4")]
	public static StyleRotate op_Implicit(Rotate v) { }

	[Address(RVA = "0x1B8306C", Offset = "0x1B8306C", Length = "0x8")]
	[Token(Token = "0x6001DBE")]
	public override void set_keyword(StyleKeyword value) { }

	[Address(RVA = "0x1B8304C", Offset = "0x1B8304C", Length = "0x18")]
	[Token(Token = "0x6001DBC")]
	public override void set_value(Rotate value) { }

	[Address(RVA = "0x1B83274", Offset = "0x1B83274", Length = "0x88")]
	[Token(Token = "0x6001DC8")]
	public virtual string ToString() { }

}

