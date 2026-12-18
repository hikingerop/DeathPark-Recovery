namespace System.Runtime.Serialization.Formatters.Binary;

[Token(Token = "0x2000407")]
internal sealed class ParseRecord
{
	[Token(Token = "0x400108A")]
	internal static int parseRecordIdCount; //Field offset: 0x0
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400108B")]
	internal InternalParseTypeE PRparseTypeEnum; //Field offset: 0x10
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x400108C")]
	internal InternalObjectTypeE PRobjectTypeEnum; //Field offset: 0x14
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400108D")]
	internal InternalArrayTypeE PRarrayTypeEnum; //Field offset: 0x18
	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x400108E")]
	internal InternalMemberTypeE PRmemberTypeEnum; //Field offset: 0x1C
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400108F")]
	internal InternalMemberValueE PRmemberValueEnum; //Field offset: 0x20
	[FieldOffset(Offset = "0x24")]
	[Token(Token = "0x4001090")]
	internal InternalObjectPositionE PRobjectPositionEnum; //Field offset: 0x24
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4001091")]
	internal string PRname; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4001092")]
	internal string PRvalue; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4001093")]
	internal object PRvarValue; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4001094")]
	internal string PRkeyDt; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4001095")]
	internal Type PRdtType; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4001096")]
	internal InternalPrimitiveTypeE PRdtTypeCode; //Field offset: 0x50
	[FieldOffset(Offset = "0x54")]
	[Token(Token = "0x4001097")]
	internal bool PRisEnum; //Field offset: 0x54
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x4001098")]
	internal long PRobjectId; //Field offset: 0x58
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x4001099")]
	internal long PRidRef; //Field offset: 0x60
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x400109A")]
	internal string PRarrayElementTypeString; //Field offset: 0x68
	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x400109B")]
	internal Type PRarrayElementType; //Field offset: 0x70
	[FieldOffset(Offset = "0x78")]
	[Token(Token = "0x400109C")]
	internal bool PRisArrayVariant; //Field offset: 0x78
	[FieldOffset(Offset = "0x7C")]
	[Token(Token = "0x400109D")]
	internal InternalPrimitiveTypeE PRarrayElementTypeCode; //Field offset: 0x7C
	[FieldOffset(Offset = "0x80")]
	[Token(Token = "0x400109E")]
	internal int PRrank; //Field offset: 0x80
	[FieldOffset(Offset = "0x88")]
	[Token(Token = "0x400109F")]
	internal Int32[] PRlengthA; //Field offset: 0x88
	[FieldOffset(Offset = "0x90")]
	[Token(Token = "0x40010A0")]
	internal Int32[] PRpositionA; //Field offset: 0x90
	[FieldOffset(Offset = "0x98")]
	[Token(Token = "0x40010A1")]
	internal Int32[] PRlowerBoundA; //Field offset: 0x98
	[FieldOffset(Offset = "0xA0")]
	[Token(Token = "0x40010A2")]
	internal Int32[] PRupperBoundA; //Field offset: 0xA0
	[FieldOffset(Offset = "0xA8")]
	[Token(Token = "0x40010A3")]
	internal Int32[] PRindexMap; //Field offset: 0xA8
	[FieldOffset(Offset = "0xB0")]
	[Token(Token = "0x40010A4")]
	internal int PRmemberIndex; //Field offset: 0xB0
	[FieldOffset(Offset = "0xB4")]
	[Token(Token = "0x40010A5")]
	internal int PRlinearlength; //Field offset: 0xB4
	[FieldOffset(Offset = "0xB8")]
	[Token(Token = "0x40010A6")]
	internal Int32[] PRrectangularMap; //Field offset: 0xB8
	[FieldOffset(Offset = "0xC0")]
	[Token(Token = "0x40010A7")]
	internal bool PRisLowerBound; //Field offset: 0xC0
	[FieldOffset(Offset = "0xC8")]
	[Token(Token = "0x40010A8")]
	internal long PRtopId; //Field offset: 0xC8
	[FieldOffset(Offset = "0xD0")]
	[Token(Token = "0x40010A9")]
	internal long PRheaderId; //Field offset: 0xD0
	[FieldOffset(Offset = "0xD8")]
	[Token(Token = "0x40010AA")]
	internal ReadObjectInfo PRobjectInfo; //Field offset: 0xD8
	[FieldOffset(Offset = "0xE0")]
	[Token(Token = "0x40010AB")]
	internal bool PRisValueTypeFixup; //Field offset: 0xE0
	[FieldOffset(Offset = "0xE8")]
	[Token(Token = "0x40010AC")]
	internal object PRnewObj; //Field offset: 0xE8
	[FieldOffset(Offset = "0xF0")]
	[Token(Token = "0x40010AD")]
	internal Object[] PRobjectA; //Field offset: 0xF0
	[FieldOffset(Offset = "0xF8")]
	[Token(Token = "0x40010AE")]
	internal PrimitiveArray PRprimitiveArray; //Field offset: 0xF8
	[FieldOffset(Offset = "0x100")]
	[Token(Token = "0x40010AF")]
	internal bool PRisRegistered; //Field offset: 0x100
	[FieldOffset(Offset = "0x108")]
	[Token(Token = "0x40010B0")]
	internal Object[] PRmemberData; //Field offset: 0x108
	[FieldOffset(Offset = "0x110")]
	[Token(Token = "0x40010B1")]
	internal SerializationInfo PRsi; //Field offset: 0x110
	[FieldOffset(Offset = "0x118")]
	[Token(Token = "0x40010B2")]
	internal int PRnullCount; //Field offset: 0x118

	[Address(RVA = "0x11D52CC", Offset = "0x11D52CC", Length = "0x4C")]
	[Token(Token = "0x6001F34")]
	private static ParseRecord() { }

	[Address(RVA = "0x11D526C", Offset = "0x11D526C", Length = "0x8")]
	[Token(Token = "0x6001F32")]
	internal ParseRecord() { }

	[Address(RVA = "0x11D5274", Offset = "0x11D5274", Length = "0x58")]
	[Token(Token = "0x6001F33")]
	internal void Init() { }

}

