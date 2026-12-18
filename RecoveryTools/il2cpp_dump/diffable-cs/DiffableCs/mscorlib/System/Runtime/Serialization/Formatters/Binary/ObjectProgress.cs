namespace System.Runtime.Serialization.Formatters.Binary;

[Token(Token = "0x20003F8")]
internal sealed class ObjectProgress
{
	[Token(Token = "0x4000FAE")]
	internal static int opRecordIdCount; //Field offset: 0x0
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000FAF")]
	internal bool isInitial; //Field offset: 0x10
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x4000FB0")]
	internal int count; //Field offset: 0x14
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000FB1")]
	internal BinaryTypeEnum expectedType; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000FB2")]
	internal object expectedTypeInformation; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000FB3")]
	internal string name; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000FB4")]
	internal InternalObjectTypeE objectTypeEnum; //Field offset: 0x30
	[FieldOffset(Offset = "0x34")]
	[Token(Token = "0x4000FB5")]
	internal InternalMemberTypeE memberTypeEnum; //Field offset: 0x34
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000FB6")]
	internal InternalMemberValueE memberValueEnum; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000FB7")]
	internal Type dtType; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4000FB8")]
	internal int numItems; //Field offset: 0x48
	[FieldOffset(Offset = "0x4C")]
	[Token(Token = "0x4000FB9")]
	internal BinaryTypeEnum binaryTypeEnum; //Field offset: 0x4C
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4000FBA")]
	internal object typeInformation; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x4000FBB")]
	internal int nullCount; //Field offset: 0x58
	[FieldOffset(Offset = "0x5C")]
	[Token(Token = "0x4000FBC")]
	internal int memberLength; //Field offset: 0x5C
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x4000FBD")]
	internal BinaryTypeEnum[] binaryTypeEnumA; //Field offset: 0x60
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x4000FBE")]
	internal Object[] typeInformationA; //Field offset: 0x68
	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x4000FBF")]
	internal String[] memberNames; //Field offset: 0x70
	[FieldOffset(Offset = "0x78")]
	[Token(Token = "0x4000FC0")]
	internal Type[] memberTypes; //Field offset: 0x78
	[FieldOffset(Offset = "0x80")]
	[Token(Token = "0x4000FC1")]
	internal ParseRecord pr; //Field offset: 0x80

	[Address(RVA = "0x11C6CA4", Offset = "0x11C6CA4", Length = "0x4C")]
	[Token(Token = "0x6001E42")]
	private static ObjectProgress() { }

	[Address(RVA = "0x11C6AD0", Offset = "0x11C6AD0", Length = "0x68")]
	[Token(Token = "0x6001E3E")]
	internal ObjectProgress() { }

	[Address(RVA = "0x11C6B84", Offset = "0x11C6B84", Length = "0x10")]
	[Token(Token = "0x6001E40")]
	internal void ArrayCountIncrement(int value) { }

	[Address(RVA = "0x11C6B94", Offset = "0x11C6B94", Length = "0x110")]
	[Token(Token = "0x6001E41")]
	internal bool GetNext(out BinaryTypeEnum outBinaryTypeEnum, out object outTypeInformation) { }

	[Address(RVA = "0x11C6B38", Offset = "0x11C6B38", Length = "0x4C")]
	[Token(Token = "0x6001E3F")]
	internal void Init() { }

}

