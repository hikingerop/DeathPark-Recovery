namespace UnityEngine.UIElements;

[Token(Token = "0x20003BC")]
internal struct InheritedData : IStyleDataGroup<InheritedData>, IEquatable<InheritedData>
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000C42")]
	public Color color; //Field offset: 0x0
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000C43")]
	public Length fontSize; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000C44")]
	public Length letterSpacing; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000C45")]
	public TextShadow textShadow; //Field offset: 0x20
	[FieldOffset(Offset = "0x3C")]
	[Token(Token = "0x4000C46")]
	public EditorTextRenderingMode unityEditorTextRenderingMode; //Field offset: 0x3C
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000C47")]
	public Font unityFont; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4000C48")]
	public FontDefinition unityFontDefinition; //Field offset: 0x48
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x4000C49")]
	public FontStyle unityFontStyleAndWeight; //Field offset: 0x58
	[FieldOffset(Offset = "0x5C")]
	[Token(Token = "0x4000C4A")]
	public Length unityParagraphSpacing; //Field offset: 0x5C
	[FieldOffset(Offset = "0x64")]
	[Token(Token = "0x4000C4B")]
	public TextAnchor unityTextAlign; //Field offset: 0x64
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x4000C4C")]
	public TextGeneratorType unityTextGenerator; //Field offset: 0x68
	[FieldOffset(Offset = "0x6C")]
	[Token(Token = "0x4000C4D")]
	public Color unityTextOutlineColor; //Field offset: 0x6C
	[FieldOffset(Offset = "0x7C")]
	[Token(Token = "0x4000C4E")]
	public float unityTextOutlineWidth; //Field offset: 0x7C
	[FieldOffset(Offset = "0x80")]
	[Token(Token = "0x4000C4F")]
	public Visibility visibility; //Field offset: 0x80
	[FieldOffset(Offset = "0x84")]
	[Token(Token = "0x4000C50")]
	public WhiteSpace whiteSpace; //Field offset: 0x84
	[FieldOffset(Offset = "0x88")]
	[Token(Token = "0x4000C51")]
	public Length wordSpacing; //Field offset: 0x88

	[Address(RVA = "0x1B7D57C", Offset = "0x1B7D57C", Length = "0x10")]
	[Token(Token = "0x6001C7A")]
	public override InheritedData Copy() { }

	[Address(RVA = "0x1B7D58C", Offset = "0x1B7D58C", Length = "0x8")]
	[Token(Token = "0x6001C7B")]
	public override void CopyFrom(ref InheritedData other) { }

	[Address(RVA = "0x1B7D834", Offset = "0x1B7D834", Length = "0x4C")]
	[Token(Token = "0x6001C7D")]
	public override bool Equals(InheritedData other) { }

	[Address(RVA = "0x1B7D880", Offset = "0x1B7D880", Length = "0xA8")]
	[Token(Token = "0x6001C7E")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x1B7D928", Offset = "0x1B7D928", Length = "0x288")]
	[Token(Token = "0x6001C7F")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x1B7D594", Offset = "0x1B7D594", Length = "0x280")]
	[Token(Token = "0x6001C7C")]
	public static bool op_Equality(InheritedData lhs, InheritedData rhs) { }

}

