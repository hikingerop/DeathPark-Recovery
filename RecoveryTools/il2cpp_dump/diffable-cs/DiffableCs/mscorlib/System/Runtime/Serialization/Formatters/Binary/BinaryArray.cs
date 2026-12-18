namespace System.Runtime.Serialization.Formatters.Binary;

[Token(Token = "0x20003F2")]
internal sealed class BinaryArray
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000F96")]
	internal int objectId; //Field offset: 0x10
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x4000F97")]
	internal int rank; //Field offset: 0x14
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000F98")]
	internal Int32[] lengthA; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000F99")]
	internal Int32[] lowerBoundA; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000F9A")]
	internal BinaryTypeEnum binaryTypeEnum; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000F9B")]
	internal object typeInformation; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000F9C")]
	internal int assemId; //Field offset: 0x38
	[FieldOffset(Offset = "0x3C")]
	[Token(Token = "0x4000F9D")]
	private BinaryHeaderEnum binaryHeaderEnum; //Field offset: 0x3C
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000F9E")]
	internal BinaryArrayTypeEnum binaryArrayTypeEnum; //Field offset: 0x40

	[Address(RVA = "0x11C54F8", Offset = "0x11C54F8", Length = "0x8")]
	[Token(Token = "0x6001E1F")]
	internal BinaryArray() { }

	[Address(RVA = "0x11C5500", Offset = "0x11C5500", Length = "0x28")]
	[Token(Token = "0x6001E20")]
	internal BinaryArray(BinaryHeaderEnum binaryHeaderEnum) { }

	[Address(RVA = "0x11C5840", Offset = "0x11C5840", Length = "0x3CC")]
	[Token(Token = "0x6001E23")]
	public override void Read(__BinaryParser input) { }

	[Address(RVA = "0x11C5528", Offset = "0x11C5528", Length = "0x40")]
	[Token(Token = "0x6001E21")]
	internal void Set(int objectId, int rank, Int32[] lengthA, Int32[] lowerBoundA, BinaryTypeEnum binaryTypeEnum, object typeInformation, BinaryArrayTypeEnum binaryArrayTypeEnum, int assemId) { }

	[Address(RVA = "0x11C5568", Offset = "0x11C5568", Length = "0x2D8")]
	[Token(Token = "0x6001E22")]
	public override void Write(__BinaryWriter sout) { }

}

