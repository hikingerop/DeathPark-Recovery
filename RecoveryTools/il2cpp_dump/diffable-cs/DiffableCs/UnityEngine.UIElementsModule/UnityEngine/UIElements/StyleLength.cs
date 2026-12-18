namespace UnityEngine.UIElements;

[Token(Token = "0x20003DD")]
public struct StyleLength : IStyleValue<Length>, IEquatable<StyleLength>
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000CCC")]
	private Length m_Value; //Field offset: 0x0
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x4000CCD")]
	private StyleKeyword m_Keyword; //Field offset: 0x8

	[Token(Token = "0x1700083A")]
	public override StyleKeyword keyword
	{
		[Address(RVA = "0x1B82CA0", Offset = "0x1B82CA0", Length = "0x8")]
		[Token(Token = "0x6001DA1")]
		 get { } //Length: 8
		[Address(RVA = "0x1B82CA8", Offset = "0x1B82CA8", Length = "0x34")]
		[Token(Token = "0x6001DA2")]
		 set { } //Length: 52
	}

	[Token(Token = "0x17000839")]
	public override Length value
	{
		[Address(RVA = "0x1B82C54", Offset = "0x1B82C54", Length = "0x2C")]
		[Token(Token = "0x6001D9F")]
		 get { } //Length: 44
		[Address(RVA = "0x1B82C80", Offset = "0x1B82C80", Length = "0x20")]
		[Token(Token = "0x6001DA0")]
		 set { } //Length: 32
	}

	[Address(RVA = "0x1B82CDC", Offset = "0x1B82CDC", Length = "0x28")]
	[Token(Token = "0x6001DA3")]
	public StyleLength(float v) { }

	[Address(RVA = "0x1B82D04", Offset = "0x1B82D04", Length = "0x20")]
	[Token(Token = "0x6001DA4")]
	public StyleLength(Length v) { }

	[Address(RVA = "0x1B82D24", Offset = "0x1B82D24", Length = "0xC")]
	[Token(Token = "0x6001DA5")]
	public StyleLength(StyleKeyword keyword) { }

	[Address(RVA = "0x1B7FD2C", Offset = "0x1B7FD2C", Length = "0x20")]
	[Token(Token = "0x6001DA6")]
	internal StyleLength(Length v, StyleKeyword keyword) { }

	[Address(RVA = "0x1B82D9C", Offset = "0x1B82D9C", Length = "0x3C")]
	[Token(Token = "0x6001DAB")]
	public override bool Equals(StyleLength other) { }

	[Address(RVA = "0x1B82DD8", Offset = "0x1B82DD8", Length = "0xA0")]
	[Token(Token = "0x6001DAC")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x1B82CA0", Offset = "0x1B82CA0", Length = "0x8")]
	[Token(Token = "0x6001DA1")]
	public override StyleKeyword get_keyword() { }

	[Address(RVA = "0x1B82C54", Offset = "0x1B82C54", Length = "0x2C")]
	[Token(Token = "0x6001D9F")]
	public override Length get_value() { }

	[Address(RVA = "0x1B82E78", Offset = "0x1B82E78", Length = "0x30")]
	[Token(Token = "0x6001DAD")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x1B82D30", Offset = "0x1B82D30", Length = "0x34")]
	[Token(Token = "0x6001DA7")]
	public static bool op_Equality(StyleLength lhs, StyleLength rhs) { }

	[Address(RVA = "0x1B7FD4C", Offset = "0x1B7FD4C", Length = "0x10")]
	[Token(Token = "0x6001DA8")]
	public static StyleLength op_Implicit(StyleKeyword keyword) { }

	[Address(RVA = "0x1B82D64", Offset = "0x1B82D64", Length = "0x24")]
	[Token(Token = "0x6001DA9")]
	public static StyleLength op_Implicit(float v) { }

	[Address(RVA = "0x1B82D88", Offset = "0x1B82D88", Length = "0x14")]
	[Token(Token = "0x6001DAA")]
	public static StyleLength op_Implicit(Length v) { }

	[Address(RVA = "0x1B82CA8", Offset = "0x1B82CA8", Length = "0x34")]
	[Token(Token = "0x6001DA2")]
	public override void set_keyword(StyleKeyword value) { }

	[Address(RVA = "0x1B82C80", Offset = "0x1B82C80", Length = "0x20")]
	[Token(Token = "0x6001DA0")]
	public override void set_value(Length value) { }

	[Address(RVA = "0x1B82EA8", Offset = "0x1B82EA8", Length = "0x88")]
	[Token(Token = "0x6001DAE")]
	public virtual string ToString() { }

}

