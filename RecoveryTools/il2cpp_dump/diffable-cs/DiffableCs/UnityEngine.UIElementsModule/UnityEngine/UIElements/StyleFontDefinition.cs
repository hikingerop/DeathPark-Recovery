namespace UnityEngine.UIElements;

[Token(Token = "0x20003DB")]
public struct StyleFontDefinition : IStyleValue<FontDefinition>, IEquatable<StyleFontDefinition>
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000CC8")]
	private StyleKeyword m_Keyword; //Field offset: 0x0
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x4000CC9")]
	private FontDefinition m_Value; //Field offset: 0x8

	[Token(Token = "0x17000836")]
	public override StyleKeyword keyword
	{
		[Address(RVA = "0x1B82938", Offset = "0x1B82938", Length = "0x8")]
		[Token(Token = "0x6001D84")]
		 get { } //Length: 8
		[Address(RVA = "0x1B82940", Offset = "0x1B82940", Length = "0x8")]
		[Token(Token = "0x6001D85")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000835")]
	public override FontDefinition value
	{
		[Address(RVA = "0x1B82910", Offset = "0x1B82910", Length = "0x1C")]
		[Token(Token = "0x6001D82")]
		 get { } //Length: 28
		[Address(RVA = "0x1B8292C", Offset = "0x1B8292C", Length = "0xC")]
		[Token(Token = "0x6001D83")]
		 set { } //Length: 12
	}

	[Address(RVA = "0x1B80484", Offset = "0x1B80484", Length = "0x30")]
	[Token(Token = "0x6001D8A")]
	internal StyleFontDefinition(object obj, StyleKeyword keyword) { }

	[Address(RVA = "0x1B82954", Offset = "0x1B82954", Length = "0xC")]
	[Token(Token = "0x6001D8D")]
	internal StyleFontDefinition(FontDefinition f, StyleKeyword keyword) { }

	[Address(RVA = "0x1B82948", Offset = "0x1B82948", Length = "0xC")]
	[Token(Token = "0x6001D86")]
	public StyleFontDefinition(FontDefinition f) { }

	[Address(RVA = "0x1B82960", Offset = "0x1B82960", Length = "0x24")]
	[Token(Token = "0x6001D87")]
	public StyleFontDefinition(FontAsset f) { }

	[Address(RVA = "0x1B829B4", Offset = "0x1B829B4", Length = "0x24")]
	[Token(Token = "0x6001D88")]
	public StyleFontDefinition(Font f) { }

	[Address(RVA = "0x1B82A08", Offset = "0x1B82A08", Length = "0xC")]
	[Token(Token = "0x6001D89")]
	public StyleFontDefinition(StyleKeyword keyword) { }

	[Address(RVA = "0x1B82984", Offset = "0x1B82984", Length = "0x30")]
	[Token(Token = "0x6001D8B")]
	internal StyleFontDefinition(FontAsset f, StyleKeyword keyword) { }

	[Address(RVA = "0x1B829D8", Offset = "0x1B829D8", Length = "0x30")]
	[Token(Token = "0x6001D8C")]
	internal StyleFontDefinition(Font f, StyleKeyword keyword) { }

	[Address(RVA = "0x1B82A20", Offset = "0x1B82A20", Length = "0x2C")]
	[Token(Token = "0x6001D90")]
	public override bool Equals(StyleFontDefinition other) { }

	[Address(RVA = "0x1B82A4C", Offset = "0x1B82A4C", Length = "0x8C")]
	[Token(Token = "0x6001D91")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x1B82938", Offset = "0x1B82938", Length = "0x8")]
	[Token(Token = "0x6001D84")]
	public override StyleKeyword get_keyword() { }

	[Address(RVA = "0x1B82910", Offset = "0x1B82910", Length = "0x1C")]
	[Token(Token = "0x6001D82")]
	public override FontDefinition get_value() { }

	[Address(RVA = "0x1B82AD8", Offset = "0x1B82AD8", Length = "0x24")]
	[Token(Token = "0x6001D92")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x1B804B4", Offset = "0x1B804B4", Length = "0x14")]
	[Token(Token = "0x6001D8E")]
	public static StyleFontDefinition op_Implicit(StyleKeyword keyword) { }

	[Address(RVA = "0x1B82A14", Offset = "0x1B82A14", Length = "0xC")]
	[Token(Token = "0x6001D8F")]
	public static StyleFontDefinition op_Implicit(FontDefinition f) { }

	[Address(RVA = "0x1B82940", Offset = "0x1B82940", Length = "0x8")]
	[Token(Token = "0x6001D85")]
	public override void set_keyword(StyleKeyword value) { }

	[Address(RVA = "0x1B8292C", Offset = "0x1B8292C", Length = "0xC")]
	[Token(Token = "0x6001D83")]
	public override void set_value(FontDefinition value) { }

}

