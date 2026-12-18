namespace UnityEngine.UIElements;

[Token(Token = "0x20003DE")]
public struct StyleList : IStyleValue<List`1<T>>, IEquatable<StyleList`1<T>>
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000CCE")]
	private StyleKeyword m_Keyword; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000CCF")]
	private List<T> m_Value; //Field offset: 0x0

	[Token(Token = "0x1700083C")]
	public override StyleKeyword keyword
	{
		[Address(RVA = "0x105FC60", Offset = "0x105FC60", Length = "0x8")]
		[Token(Token = "0x6001DB1")]
		 get { } //Length: 8
		[Address(RVA = "0x105FC68", Offset = "0x105FC68", Length = "0x8")]
		[Token(Token = "0x6001DB2")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700083B")]
	public override List<T> value
	{
		[Address(RVA = "0x105FC3C", Offset = "0x105FC3C", Length = "0x18")]
		[Token(Token = "0x6001DAF")]
		 get { } //Length: 24
		[Address(RVA = "0x105FC54", Offset = "0x105FC54", Length = "0xC")]
		[Token(Token = "0x6001DB0")]
		 set { } //Length: 12
	}

	[Address(RVA = "0x105FC70", Offset = "0x105FC70", Length = "0x3C")]
	[Token(Token = "0x6001DB3")]
	public StyleList`1(StyleKeyword keyword) { }

	[Address(RVA = "0x105FCAC", Offset = "0x105FCAC", Length = "0xC")]
	[Token(Token = "0x6001DB4")]
	internal StyleList`1(List<T> v, StyleKeyword keyword) { }

	[Address(RVA = "0x105FDC4", Offset = "0x105FDC4", Length = "0x58")]
	[Token(Token = "0x6001DB7")]
	public override bool Equals(StyleList<T> other) { }

	[Address(RVA = "0x105FE1C", Offset = "0x105FE1C", Length = "0xF8")]
	[Token(Token = "0x6001DB8")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x105FC60", Offset = "0x105FC60", Length = "0x8")]
	[Token(Token = "0x6001DB1")]
	public override StyleKeyword get_keyword() { }

	[Address(RVA = "0x105FC3C", Offset = "0x105FC3C", Length = "0x18")]
	[Token(Token = "0x6001DAF")]
	public override List<T> get_value() { }

	[Address(RVA = "0x105FF14", Offset = "0x105FF14", Length = "0x294")]
	[Token(Token = "0x6001DB9")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x105FCB8", Offset = "0x105FCB8", Length = "0xBC")]
	[Token(Token = "0x6001DB5")]
	public static bool op_Equality(StyleList<T> lhs, StyleList<T> rhs) { }

	[Address(RVA = "0x105FD74", Offset = "0x105FD74", Length = "0x50")]
	[Token(Token = "0x6001DB6")]
	public static StyleList<T> op_Implicit(StyleKeyword keyword) { }

	[Address(RVA = "0x105FC68", Offset = "0x105FC68", Length = "0x8")]
	[Token(Token = "0x6001DB2")]
	public override void set_keyword(StyleKeyword value) { }

	[Address(RVA = "0x105FC54", Offset = "0x105FC54", Length = "0xC")]
	[Token(Token = "0x6001DB0")]
	public override void set_value(List<T> value) { }

	[Address(RVA = "0x10601A8", Offset = "0x10601A8", Length = "0x74")]
	[Token(Token = "0x6001DBA")]
	public virtual string ToString() { }

}

