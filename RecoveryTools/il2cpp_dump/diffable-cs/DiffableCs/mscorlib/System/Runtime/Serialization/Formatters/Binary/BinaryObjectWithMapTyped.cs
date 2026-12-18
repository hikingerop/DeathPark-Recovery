namespace System.Runtime.Serialization.Formatters.Binary;

[Token(Token = "0x20003F1")]
internal sealed class BinaryObjectWithMapTyped
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000F8D")]
	internal BinaryHeaderEnum binaryHeaderEnum; //Field offset: 0x10
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x4000F8E")]
	internal int objectId; //Field offset: 0x14
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000F8F")]
	internal string name; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000F90")]
	internal int numMembers; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000F91")]
	internal String[] memberNames; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000F92")]
	internal BinaryTypeEnum[] binaryTypeEnumA; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000F93")]
	internal Object[] typeInformationA; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000F94")]
	internal Int32[] memberAssemIds; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4000F95")]
	internal int assemId; //Field offset: 0x48

	[Address(RVA = "0x11C4FE4", Offset = "0x11C4FE4", Length = "0x8")]
	[Token(Token = "0x6001E1A")]
	internal BinaryObjectWithMapTyped() { }

	[Address(RVA = "0x11C4FEC", Offset = "0x11C4FEC", Length = "0x28")]
	[Token(Token = "0x6001E1B")]
	internal BinaryObjectWithMapTyped(BinaryHeaderEnum binaryHeaderEnum) { }

	[Address(RVA = "0x11C5218", Offset = "0x11C5218", Length = "0x2E0")]
	[Token(Token = "0x6001E1E")]
	public override void Read(__BinaryParser input) { }

	[Address(RVA = "0x11C5014", Offset = "0x11C5014", Length = "0x2C")]
	[Token(Token = "0x6001E1C")]
	internal void Set(int objectId, string name, int numMembers, String[] memberNames, BinaryTypeEnum[] binaryTypeEnumA, Object[] typeInformationA, Int32[] memberAssemIds, int assemId) { }

	[Address(RVA = "0x11C5040", Offset = "0x11C5040", Length = "0x1D8")]
	[Token(Token = "0x6001E1D")]
	public override void Write(__BinaryWriter sout) { }

}

