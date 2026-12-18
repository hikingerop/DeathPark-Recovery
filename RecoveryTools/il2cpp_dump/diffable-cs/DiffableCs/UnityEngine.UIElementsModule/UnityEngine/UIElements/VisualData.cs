namespace UnityEngine.UIElements;

[Token(Token = "0x20003C1")]
internal struct VisualData : IStyleDataGroup<VisualData>, IEquatable<VisualData>
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000C86")]
	public Color backgroundColor; //Field offset: 0x0
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000C87")]
	public Background backgroundImage; //Field offset: 0x10
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000C88")]
	public BackgroundPosition backgroundPositionX; //Field offset: 0x30
	[FieldOffset(Offset = "0x3C")]
	[Token(Token = "0x4000C89")]
	public BackgroundPosition backgroundPositionY; //Field offset: 0x3C
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4000C8A")]
	public BackgroundRepeat backgroundRepeat; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4000C8B")]
	public BackgroundSize backgroundSize; //Field offset: 0x50
	[FieldOffset(Offset = "0x64")]
	[Token(Token = "0x4000C8C")]
	public Color borderBottomColor; //Field offset: 0x64
	[FieldOffset(Offset = "0x74")]
	[Token(Token = "0x4000C8D")]
	public Length borderBottomLeftRadius; //Field offset: 0x74
	[FieldOffset(Offset = "0x7C")]
	[Token(Token = "0x4000C8E")]
	public Length borderBottomRightRadius; //Field offset: 0x7C
	[FieldOffset(Offset = "0x84")]
	[Token(Token = "0x4000C8F")]
	public Color borderLeftColor; //Field offset: 0x84
	[FieldOffset(Offset = "0x94")]
	[Token(Token = "0x4000C90")]
	public Color borderRightColor; //Field offset: 0x94
	[FieldOffset(Offset = "0xA4")]
	[Token(Token = "0x4000C91")]
	public Color borderTopColor; //Field offset: 0xA4
	[FieldOffset(Offset = "0xB4")]
	[Token(Token = "0x4000C92")]
	public Length borderTopLeftRadius; //Field offset: 0xB4
	[FieldOffset(Offset = "0xBC")]
	[Token(Token = "0x4000C93")]
	public Length borderTopRightRadius; //Field offset: 0xBC
	[FieldOffset(Offset = "0xC4")]
	[Token(Token = "0x4000C94")]
	public float opacity; //Field offset: 0xC4
	[FieldOffset(Offset = "0xC8")]
	[Token(Token = "0x4000C95")]
	public OverflowInternal overflow; //Field offset: 0xC8

	[Address(RVA = "0x1B7F358", Offset = "0x1B7F358", Length = "0x10")]
	[Token(Token = "0x6001C98")]
	public override VisualData Copy() { }

	[Address(RVA = "0x1B7F368", Offset = "0x1B7F368", Length = "0x8")]
	[Token(Token = "0x6001C99")]
	public override void CopyFrom(ref VisualData other) { }

	[Address(RVA = "0x1B7F674", Offset = "0x1B7F674", Length = "0x4C")]
	[Token(Token = "0x6001C9B")]
	public override bool Equals(VisualData other) { }

	[Address(RVA = "0x1B7F6C0", Offset = "0x1B7F6C0", Length = "0xA8")]
	[Token(Token = "0x6001C9C")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x1B7F768", Offset = "0x1B7F768", Length = "0x300")]
	[Token(Token = "0x6001C9D")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x1B7F370", Offset = "0x1B7F370", Length = "0x304")]
	[Token(Token = "0x6001C9A")]
	public static bool op_Equality(VisualData lhs, VisualData rhs) { }

}

