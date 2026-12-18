namespace UnityEngine.UIElements;

[Token(Token = "0x20003BD")]
internal struct LayoutData : IStyleDataGroup<LayoutData>, IEquatable<LayoutData>
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000C52")]
	public Align alignContent; //Field offset: 0x0
	[FieldOffset(Offset = "0x4")]
	[Token(Token = "0x4000C53")]
	public Align alignItems; //Field offset: 0x4
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x4000C54")]
	public Align alignSelf; //Field offset: 0x8
	[FieldOffset(Offset = "0xC")]
	[Token(Token = "0x4000C55")]
	public float borderBottomWidth; //Field offset: 0xC
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000C56")]
	public float borderLeftWidth; //Field offset: 0x10
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x4000C57")]
	public float borderRightWidth; //Field offset: 0x14
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000C58")]
	public float borderTopWidth; //Field offset: 0x18
	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x4000C59")]
	public Length bottom; //Field offset: 0x1C
	[FieldOffset(Offset = "0x24")]
	[Token(Token = "0x4000C5A")]
	public DisplayStyle display; //Field offset: 0x24
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000C5B")]
	public Length flexBasis; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000C5C")]
	public FlexDirection flexDirection; //Field offset: 0x30
	[FieldOffset(Offset = "0x34")]
	[Token(Token = "0x4000C5D")]
	public float flexGrow; //Field offset: 0x34
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000C5E")]
	public float flexShrink; //Field offset: 0x38
	[FieldOffset(Offset = "0x3C")]
	[Token(Token = "0x4000C5F")]
	public Wrap flexWrap; //Field offset: 0x3C
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000C60")]
	public Length height; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4000C61")]
	public Justify justifyContent; //Field offset: 0x48
	[FieldOffset(Offset = "0x4C")]
	[Token(Token = "0x4000C62")]
	public Length left; //Field offset: 0x4C
	[FieldOffset(Offset = "0x54")]
	[Token(Token = "0x4000C63")]
	public Length marginBottom; //Field offset: 0x54
	[FieldOffset(Offset = "0x5C")]
	[Token(Token = "0x4000C64")]
	public Length marginLeft; //Field offset: 0x5C
	[FieldOffset(Offset = "0x64")]
	[Token(Token = "0x4000C65")]
	public Length marginRight; //Field offset: 0x64
	[FieldOffset(Offset = "0x6C")]
	[Token(Token = "0x4000C66")]
	public Length marginTop; //Field offset: 0x6C
	[FieldOffset(Offset = "0x74")]
	[Token(Token = "0x4000C67")]
	public Length maxHeight; //Field offset: 0x74
	[FieldOffset(Offset = "0x7C")]
	[Token(Token = "0x4000C68")]
	public Length maxWidth; //Field offset: 0x7C
	[FieldOffset(Offset = "0x84")]
	[Token(Token = "0x4000C69")]
	public Length minHeight; //Field offset: 0x84
	[FieldOffset(Offset = "0x8C")]
	[Token(Token = "0x4000C6A")]
	public Length minWidth; //Field offset: 0x8C
	[FieldOffset(Offset = "0x94")]
	[Token(Token = "0x4000C6B")]
	public Length paddingBottom; //Field offset: 0x94
	[FieldOffset(Offset = "0x9C")]
	[Token(Token = "0x4000C6C")]
	public Length paddingLeft; //Field offset: 0x9C
	[FieldOffset(Offset = "0xA4")]
	[Token(Token = "0x4000C6D")]
	public Length paddingRight; //Field offset: 0xA4
	[FieldOffset(Offset = "0xAC")]
	[Token(Token = "0x4000C6E")]
	public Length paddingTop; //Field offset: 0xAC
	[FieldOffset(Offset = "0xB4")]
	[Token(Token = "0x4000C6F")]
	public Position position; //Field offset: 0xB4
	[FieldOffset(Offset = "0xB8")]
	[Token(Token = "0x4000C70")]
	public Length right; //Field offset: 0xB8
	[FieldOffset(Offset = "0xC0")]
	[Token(Token = "0x4000C71")]
	public Length top; //Field offset: 0xC0
	[FieldOffset(Offset = "0xC8")]
	[Token(Token = "0x4000C72")]
	public Length width; //Field offset: 0xC8

	[Address(RVA = "0x1B7DBD8", Offset = "0x1B7DBD8", Length = "0x10")]
	[Token(Token = "0x6001C80")]
	public override LayoutData Copy() { }

	[Address(RVA = "0x1B7DBE8", Offset = "0x1B7DBE8", Length = "0x8")]
	[Token(Token = "0x6001C81")]
	public override void CopyFrom(ref LayoutData other) { }

	[Address(RVA = "0x1B7DFD4", Offset = "0x1B7DFD4", Length = "0x4C")]
	[Token(Token = "0x6001C83")]
	public override bool Equals(LayoutData other) { }

	[Address(RVA = "0x1B7E020", Offset = "0x1B7E020", Length = "0xA8")]
	[Token(Token = "0x6001C84")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x1B7E0C8", Offset = "0x1B7E0C8", Length = "0x338")]
	[Token(Token = "0x6001C85")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x1B7DBF0", Offset = "0x1B7DBF0", Length = "0x3E4")]
	[Token(Token = "0x6001C82")]
	public static bool op_Equality(LayoutData lhs, LayoutData rhs) { }

}

