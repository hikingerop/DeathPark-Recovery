namespace UnityEngine.UIElements;

[Token(Token = "0x20003BE")]
internal struct RareData : IStyleDataGroup<RareData>, IEquatable<RareData>
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000C73")]
	public Cursor cursor; //Field offset: 0x0
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000C74")]
	public TextOverflow textOverflow; //Field offset: 0x18
	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x4000C75")]
	public Color unityBackgroundImageTintColor; //Field offset: 0x1C
	[FieldOffset(Offset = "0x2C")]
	[Token(Token = "0x4000C76")]
	public OverflowClipBox unityOverflowClipBox; //Field offset: 0x2C
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000C77")]
	public int unitySliceBottom; //Field offset: 0x30
	[FieldOffset(Offset = "0x34")]
	[Token(Token = "0x4000C78")]
	public int unitySliceLeft; //Field offset: 0x34
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000C79")]
	public int unitySliceRight; //Field offset: 0x38
	[FieldOffset(Offset = "0x3C")]
	[Token(Token = "0x4000C7A")]
	public float unitySliceScale; //Field offset: 0x3C
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000C7B")]
	public int unitySliceTop; //Field offset: 0x40
	[FieldOffset(Offset = "0x44")]
	[Token(Token = "0x4000C7C")]
	public SliceType unitySliceType; //Field offset: 0x44
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4000C7D")]
	public TextOverflowPosition unityTextOverflowPosition; //Field offset: 0x48

	[Address(RVA = "0x1B7E400", Offset = "0x1B7E400", Length = "0x10")]
	[Token(Token = "0x6001C86")]
	public override RareData Copy() { }

	[Address(RVA = "0x1B7E410", Offset = "0x1B7E410", Length = "0x8")]
	[Token(Token = "0x6001C87")]
	public override void CopyFrom(ref RareData other) { }

	[Address(RVA = "0x1B7E54C", Offset = "0x1B7E54C", Length = "0x44")]
	[Token(Token = "0x6001C89")]
	public override bool Equals(RareData other) { }

	[Address(RVA = "0x1B7E590", Offset = "0x1B7E590", Length = "0xA0")]
	[Token(Token = "0x6001C8A")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x1B7E630", Offset = "0x1B7E630", Length = "0x104")]
	[Token(Token = "0x6001C8B")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x1B7E418", Offset = "0x1B7E418", Length = "0x134")]
	[Token(Token = "0x6001C88")]
	public static bool op_Equality(RareData lhs, RareData rhs) { }

}

