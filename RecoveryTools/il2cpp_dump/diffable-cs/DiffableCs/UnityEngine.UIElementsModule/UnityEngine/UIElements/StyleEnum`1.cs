namespace UnityEngine.UIElements;

[Token(Token = "0x20003D8")]
public struct StyleEnum : IStyleValue<T>, IEquatable<StyleEnum`1<T>>
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000CC2")]
	private T m_Value; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000CC3")]
	private StyleKeyword m_Keyword; //Field offset: 0x0

	[Token(Token = "0x17000830")]
	public override StyleKeyword keyword
	{
		[Address(RVA = "0x105EE04", Offset = "0x105EE04", Length = "0x48")]
		[Token(Token = "0x6001D59")]
		 get { } //Length: 72
		[Address(RVA = "0x105EE4C", Offset = "0x105EE4C", Length = "0x60")]
		[Token(Token = "0x6001D5A")]
		 set { } //Length: 96
	}

	[Token(Token = "0x1700082F")]
	public override T value
	{
		[Address(RVA = "0x105EB90", Offset = "0x105EB90", Length = "0x14C")]
		[Token(Token = "0x6001D57")]
		 get { } //Length: 332
		[Address(RVA = "0x105ECDC", Offset = "0x105ECDC", Length = "0x128")]
		[Token(Token = "0x6001D58")]
		 set { } //Length: 296
	}

	[Address(RVA = "0x105EEAC", Offset = "0x105EEAC", Length = "0xDC")]
	[Token(Token = "0x6001D5B")]
	public StyleEnum`1(T v) { }

	[Address(RVA = "0x105EF88", Offset = "0x105EF88", Length = "0xDC")]
	[Token(Token = "0x6001D5C")]
	public StyleEnum`1(StyleKeyword keyword) { }

	[Address(RVA = "0x105F064", Offset = "0x105F064", Length = "0x12C")]
	[Token(Token = "0x6001D5D")]
	internal StyleEnum`1(T v, StyleKeyword keyword) { }

	[Address(RVA = "0x105F76C", Offset = "0x105F76C", Length = "0x104")]
	[Token(Token = "0x6001D62")]
	public override bool Equals(StyleEnum<T> other) { }

	[Address(RVA = "0x105F870", Offset = "0x105F870", Length = "0x18C")]
	[Token(Token = "0x6001D63")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x105EE04", Offset = "0x105EE04", Length = "0x48")]
	[Token(Token = "0x6001D59")]
	public override StyleKeyword get_keyword() { }

	[Address(RVA = "0x105EB90", Offset = "0x105EB90", Length = "0x14C")]
	[Token(Token = "0x6001D57")]
	public override T get_value() { }

	[Address(RVA = "0x105F9FC", Offset = "0x105F9FC", Length = "0x140")]
	[Token(Token = "0x6001D64")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x105F190", Offset = "0x105F190", Length = "0x29C")]
	[Token(Token = "0x6001D5E")]
	public static bool op_Equality(StyleEnum<T> lhs, StyleEnum<T> rhs) { }

	[Address(RVA = "0x105F534", Offset = "0x105F534", Length = "0xF4")]
	[Token(Token = "0x6001D60")]
	public static StyleEnum<T> op_Implicit(StyleKeyword keyword) { }

	[Address(RVA = "0x105F628", Offset = "0x105F628", Length = "0x144")]
	[Token(Token = "0x6001D61")]
	public static StyleEnum<T> op_Implicit(T v) { }

	[Address(RVA = "0x105F42C", Offset = "0x105F42C", Length = "0x108")]
	[Token(Token = "0x6001D5F")]
	public static bool op_Inequality(StyleEnum<T> lhs, StyleEnum<T> rhs) { }

	[Address(RVA = "0x105EE4C", Offset = "0x105EE4C", Length = "0x60")]
	[Token(Token = "0x6001D5A")]
	public override void set_keyword(StyleKeyword value) { }

	[Address(RVA = "0x105ECDC", Offset = "0x105ECDC", Length = "0x128")]
	[Token(Token = "0x6001D58")]
	public override void set_value(T value) { }

	[Address(RVA = "0x105FB3C", Offset = "0x105FB3C", Length = "0x100")]
	[Token(Token = "0x6001D65")]
	public virtual string ToString() { }

}

