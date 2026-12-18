namespace UnityEngine.UIElements;

[Token(Token = "0x20003D5")]
public struct StyleCursor : IStyleValue<Cursor>, IEquatable<StyleCursor>
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000CBB")]
	private Cursor m_Value; //Field offset: 0x0
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000CBC")]
	private StyleKeyword m_Keyword; //Field offset: 0x18

	[Token(Token = "0x1700082D")]
	public override StyleKeyword keyword
	{
		[Address(RVA = "0x1B82254", Offset = "0x1B82254", Length = "0x8")]
		[Token(Token = "0x6001D3C")]
		 get { } //Length: 8
		[Address(RVA = "0x1B8225C", Offset = "0x1B8225C", Length = "0x8")]
		[Token(Token = "0x6001D3D")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700082C")]
	public override Cursor value
	{
		[Address(RVA = "0x1B821F8", Offset = "0x1B821F8", Length = "0x44")]
		[Token(Token = "0x6001D3A")]
		 get { } //Length: 68
		[Address(RVA = "0x1B8223C", Offset = "0x1B8223C", Length = "0x18")]
		[Token(Token = "0x6001D3B")]
		 set { } //Length: 24
	}

	[Address(RVA = "0x1B82264", Offset = "0x1B82264", Length = "0x10")]
	[Token(Token = "0x6001D3E")]
	public StyleCursor(StyleKeyword keyword) { }

	[Address(RVA = "0x1B82274", Offset = "0x1B82274", Length = "0x18")]
	[Token(Token = "0x6001D3F")]
	internal StyleCursor(Cursor v, StyleKeyword keyword) { }

	[Address(RVA = "0x1B822FC", Offset = "0x1B822FC", Length = "0x60")]
	[Token(Token = "0x6001D42")]
	public override bool Equals(StyleCursor other) { }

	[Address(RVA = "0x1B8235C", Offset = "0x1B8235C", Length = "0xC4")]
	[Token(Token = "0x6001D43")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x1B82254", Offset = "0x1B82254", Length = "0x8")]
	[Token(Token = "0x6001D3C")]
	public override StyleKeyword get_keyword() { }

	[Address(RVA = "0x1B821F8", Offset = "0x1B821F8", Length = "0x44")]
	[Token(Token = "0x6001D3A")]
	public override Cursor get_value() { }

	[Address(RVA = "0x1B82420", Offset = "0x1B82420", Length = "0x28")]
	[Token(Token = "0x6001D44")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x1B8228C", Offset = "0x1B8228C", Length = "0x60")]
	[Token(Token = "0x6001D40")]
	public static bool op_Equality(StyleCursor lhs, StyleCursor rhs) { }

	[Address(RVA = "0x1B822EC", Offset = "0x1B822EC", Length = "0x10")]
	[Token(Token = "0x6001D41")]
	public static StyleCursor op_Implicit(StyleKeyword keyword) { }

	[Address(RVA = "0x1B8225C", Offset = "0x1B8225C", Length = "0x8")]
	[Token(Token = "0x6001D3D")]
	public override void set_keyword(StyleKeyword value) { }

	[Address(RVA = "0x1B8223C", Offset = "0x1B8223C", Length = "0x18")]
	[Token(Token = "0x6001D3B")]
	public override void set_value(Cursor value) { }

	[Address(RVA = "0x1B82448", Offset = "0x1B82448", Length = "0x80")]
	[Token(Token = "0x6001D45")]
	public virtual string ToString() { }

}

