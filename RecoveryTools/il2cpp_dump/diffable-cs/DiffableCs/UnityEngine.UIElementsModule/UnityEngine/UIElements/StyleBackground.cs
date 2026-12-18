namespace UnityEngine.UIElements;

[Token(Token = "0x20003D0")]
public struct StyleBackground : IStyleValue<Background>, IEquatable<StyleBackground>
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000CB1")]
	private Background m_Value; //Field offset: 0x0
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000CB2")]
	private StyleKeyword m_Keyword; //Field offset: 0x20

	[Token(Token = "0x17000823")]
	public override StyleKeyword keyword
	{
		[Address(RVA = "0x1B815D8", Offset = "0x1B815D8", Length = "0x8")]
		[Token(Token = "0x6001CF5")]
		 get { } //Length: 8
		[Address(RVA = "0x1B815E0", Offset = "0x1B815E0", Length = "0x8")]
		[Token(Token = "0x6001CF6")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000822")]
	public override Background value
	{
		[Address(RVA = "0x1B81598", Offset = "0x1B81598", Length = "0x30")]
		[Token(Token = "0x6001CF3")]
		 get { } //Length: 48
		[Address(RVA = "0x1B815C8", Offset = "0x1B815C8", Length = "0x10")]
		[Token(Token = "0x6001CF4")]
		 set { } //Length: 16
	}

	[Address(RVA = "0x1B80138", Offset = "0x1B80138", Length = "0x40")]
	[Token(Token = "0x6001CFC")]
	internal StyleBackground(Texture2D v, StyleKeyword keyword) { }

	[Address(RVA = "0x1B815E8", Offset = "0x1B815E8", Length = "0x18")]
	[Token(Token = "0x6001CF7")]
	public StyleBackground(Background v) { }

	[Address(RVA = "0x1B81610", Offset = "0x1B81610", Length = "0x34")]
	[Token(Token = "0x6001CF8")]
	public StyleBackground(Texture2D v) { }

	[Address(RVA = "0x1B81644", Offset = "0x1B81644", Length = "0x34")]
	[Token(Token = "0x6001CF9")]
	public StyleBackground(Sprite v) { }

	[Address(RVA = "0x1B81678", Offset = "0x1B81678", Length = "0x34")]
	[Token(Token = "0x6001CFA")]
	public StyleBackground(VectorImage v) { }

	[Address(RVA = "0x1B816AC", Offset = "0x1B816AC", Length = "0x10")]
	[Token(Token = "0x6001CFB")]
	public StyleBackground(StyleKeyword keyword) { }

	[Address(RVA = "0x1B81600", Offset = "0x1B81600", Length = "0x10")]
	[Token(Token = "0x6001CFF")]
	internal StyleBackground(Background v, StyleKeyword keyword) { }

	[Address(RVA = "0x1B80178", Offset = "0x1B80178", Length = "0x40")]
	[Token(Token = "0x6001CFD")]
	internal StyleBackground(Sprite v, StyleKeyword keyword) { }

	[Address(RVA = "0x1B801B8", Offset = "0x1B801B8", Length = "0x40")]
	[Token(Token = "0x6001CFE")]
	internal StyleBackground(VectorImage v, StyleKeyword keyword) { }

	[Address(RVA = "0x1B8175C", Offset = "0x1B8175C", Length = "0xAC")]
	[Token(Token = "0x6001D03")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x1B8170C", Offset = "0x1B8170C", Length = "0x50")]
	[Token(Token = "0x6001D02")]
	public override bool Equals(StyleBackground other) { }

	[Address(RVA = "0x1B815D8", Offset = "0x1B815D8", Length = "0x8")]
	[Token(Token = "0x6001CF5")]
	public override StyleKeyword get_keyword() { }

	[Address(RVA = "0x1B81598", Offset = "0x1B81598", Length = "0x30")]
	[Token(Token = "0x6001CF3")]
	public override Background get_value() { }

	[Address(RVA = "0x1B81808", Offset = "0x1B81808", Length = "0x28")]
	[Token(Token = "0x6001D04")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x1B816BC", Offset = "0x1B816BC", Length = "0x50")]
	[Token(Token = "0x6001D00")]
	public static bool op_Equality(StyleBackground lhs, StyleBackground rhs) { }

	[Address(RVA = "0x1B801F8", Offset = "0x1B801F8", Length = "0x10")]
	[Token(Token = "0x6001D01")]
	public static StyleBackground op_Implicit(StyleKeyword keyword) { }

	[Address(RVA = "0x1B815E0", Offset = "0x1B815E0", Length = "0x8")]
	[Token(Token = "0x6001CF6")]
	public override void set_keyword(StyleKeyword value) { }

	[Address(RVA = "0x1B815C8", Offset = "0x1B815C8", Length = "0x10")]
	[Token(Token = "0x6001CF4")]
	public override void set_value(Background value) { }

	[Address(RVA = "0x1B81830", Offset = "0x1B81830", Length = "0x88")]
	[Token(Token = "0x6001D05")]
	public virtual string ToString() { }

}

