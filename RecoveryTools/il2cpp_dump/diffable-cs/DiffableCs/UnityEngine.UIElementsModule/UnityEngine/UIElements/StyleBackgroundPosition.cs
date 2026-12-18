namespace UnityEngine.UIElements;

[Token(Token = "0x20003D1")]
public struct StyleBackgroundPosition : IStyleValue<BackgroundPosition>, IEquatable<StyleBackgroundPosition>
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000CB3")]
	private BackgroundPosition m_Value; //Field offset: 0x0
	[FieldOffset(Offset = "0xC")]
	[Token(Token = "0x4000CB4")]
	private StyleKeyword m_Keyword; //Field offset: 0xC

	[Token(Token = "0x17000825")]
	public override StyleKeyword keyword
	{
		[Address(RVA = "0x1B818E4", Offset = "0x1B818E4", Length = "0x8")]
		[Token(Token = "0x6001D08")]
		 get { } //Length: 8
		[Address(RVA = "0x1B818EC", Offset = "0x1B818EC", Length = "0x8")]
		[Token(Token = "0x6001D09")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000824")]
	public override BackgroundPosition value
	{
		[Address(RVA = "0x1B818B8", Offset = "0x1B818B8", Length = "0x20")]
		[Token(Token = "0x6001D06")]
		 get { } //Length: 32
		[Address(RVA = "0x1B818D8", Offset = "0x1B818D8", Length = "0xC")]
		[Token(Token = "0x6001D07")]
		 set { } //Length: 12
	}

	[Address(RVA = "0x1B80264", Offset = "0x1B80264", Length = "0xC")]
	[Token(Token = "0x6001D0A")]
	public StyleBackgroundPosition(BackgroundPosition v) { }

	[Address(RVA = "0x1B81900", Offset = "0x1B81900", Length = "0xC")]
	[Token(Token = "0x6001D0B")]
	public StyleBackgroundPosition(StyleKeyword keyword) { }

	[Address(RVA = "0x1B818F4", Offset = "0x1B818F4", Length = "0xC")]
	[Token(Token = "0x6001D0C")]
	internal StyleBackgroundPosition(BackgroundPosition v, StyleKeyword keyword) { }

	[Address(RVA = "0x1B81930", Offset = "0x1B81930", Length = "0x38")]
	[Token(Token = "0x6001D0F")]
	public override bool Equals(StyleBackgroundPosition other) { }

	[Address(RVA = "0x1B81968", Offset = "0x1B81968", Length = "0x7C")]
	[Token(Token = "0x6001D10")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x1B818E4", Offset = "0x1B818E4", Length = "0x8")]
	[Token(Token = "0x6001D08")]
	public override StyleKeyword get_keyword() { }

	[Address(RVA = "0x1B818B8", Offset = "0x1B818B8", Length = "0x20")]
	[Token(Token = "0x6001D06")]
	public override BackgroundPosition get_value() { }

	[Address(RVA = "0x1B819E4", Offset = "0x1B819E4", Length = "0x28")]
	[Token(Token = "0x6001D11")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x1B8190C", Offset = "0x1B8190C", Length = "0x24")]
	[Token(Token = "0x6001D0D")]
	public static bool op_Equality(StyleBackgroundPosition lhs, StyleBackgroundPosition rhs) { }

	[Address(RVA = "0x1B80270", Offset = "0x1B80270", Length = "0x10")]
	[Token(Token = "0x6001D0E")]
	public static StyleBackgroundPosition op_Implicit(StyleKeyword keyword) { }

	[Address(RVA = "0x1B818EC", Offset = "0x1B818EC", Length = "0x8")]
	[Token(Token = "0x6001D09")]
	public override void set_keyword(StyleKeyword value) { }

	[Address(RVA = "0x1B818D8", Offset = "0x1B818D8", Length = "0xC")]
	[Token(Token = "0x6001D07")]
	public override void set_value(BackgroundPosition value) { }

	[Address(RVA = "0x1B81A0C", Offset = "0x1B81A0C", Length = "0x80")]
	[Token(Token = "0x6001D12")]
	public virtual string ToString() { }

}

