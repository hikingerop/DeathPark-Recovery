namespace UnityEngine.UIElements;

[Token(Token = "0x20003E3")]
public struct StyleTransformOrigin : IStyleValue<TransformOrigin>, IEquatable<StyleTransformOrigin>
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000CD8")]
	private TransformOrigin m_Value; //Field offset: 0x0
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x4000CD9")]
	private StyleKeyword m_Keyword; //Field offset: 0x14

	[Token(Token = "0x17000846")]
	public override StyleKeyword keyword
	{
		[Address(RVA = "0x1B83D80", Offset = "0x1B83D80", Length = "0x8")]
		[Token(Token = "0x6001DF3")]
		 get { } //Length: 8
		[Address(RVA = "0x1B83D88", Offset = "0x1B83D88", Length = "0x8")]
		[Token(Token = "0x6001DF4")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000845")]
	public override TransformOrigin value
	{
		[Address(RVA = "0x1B83CDC", Offset = "0x1B83CDC", Length = "0x78")]
		[Token(Token = "0x6001DF1")]
		 get { } //Length: 120
		[Address(RVA = "0x1B83D6C", Offset = "0x1B83D6C", Length = "0x14")]
		[Token(Token = "0x6001DF2")]
		 set { } //Length: 20
	}

	[Address(RVA = "0x1B83D90", Offset = "0x1B83D90", Length = "0x20")]
	[Token(Token = "0x6001DF5")]
	public StyleTransformOrigin(TransformOrigin v) { }

	[Address(RVA = "0x1B83DC8", Offset = "0x1B83DC8", Length = "0xC")]
	[Token(Token = "0x6001DF6")]
	public StyleTransformOrigin(StyleKeyword keyword) { }

	[Address(RVA = "0x1B83DB0", Offset = "0x1B83DB0", Length = "0x18")]
	[Token(Token = "0x6001DF7")]
	internal StyleTransformOrigin(TransformOrigin v, StyleKeyword keyword) { }

	[Address(RVA = "0x1B83E74", Offset = "0x1B83E74", Length = "0x80")]
	[Token(Token = "0x6001DFB")]
	public override bool Equals(StyleTransformOrigin other) { }

	[Address(RVA = "0x1B83EF4", Offset = "0x1B83EF4", Length = "0xDC")]
	[Token(Token = "0x6001DFC")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x1B83D80", Offset = "0x1B83D80", Length = "0x8")]
	[Token(Token = "0x6001DF3")]
	public override StyleKeyword get_keyword() { }

	[Address(RVA = "0x1B83CDC", Offset = "0x1B83CDC", Length = "0x78")]
	[Token(Token = "0x6001DF1")]
	public override TransformOrigin get_value() { }

	[Address(RVA = "0x1B83FD0", Offset = "0x1B83FD0", Length = "0x24")]
	[Token(Token = "0x6001DFD")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x1B83DD4", Offset = "0x1B83DD4", Length = "0x80")]
	[Token(Token = "0x6001DF8")]
	public static bool op_Equality(StyleTransformOrigin lhs, StyleTransformOrigin rhs) { }

	[Address(RVA = "0x1B83E54", Offset = "0x1B83E54", Length = "0xC")]
	[Token(Token = "0x6001DF9")]
	public static StyleTransformOrigin op_Implicit(StyleKeyword keyword) { }

	[Address(RVA = "0x1B83E60", Offset = "0x1B83E60", Length = "0x14")]
	[Token(Token = "0x6001DFA")]
	public static StyleTransformOrigin op_Implicit(TransformOrigin v) { }

	[Address(RVA = "0x1B83D88", Offset = "0x1B83D88", Length = "0x8")]
	[Token(Token = "0x6001DF4")]
	public override void set_keyword(StyleKeyword value) { }

	[Address(RVA = "0x1B83D6C", Offset = "0x1B83D6C", Length = "0x14")]
	[Token(Token = "0x6001DF2")]
	public override void set_value(TransformOrigin value) { }

	[Address(RVA = "0x1B83FF4", Offset = "0x1B83FF4", Length = "0x88")]
	[Token(Token = "0x6001DFE")]
	public virtual string ToString() { }

}

