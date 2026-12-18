namespace System.Runtime.Serialization.Formatters.Binary;

[Token(Token = "0x20003E3")]
internal static class BinaryConverter
{

	[Address(RVA = "0x11C1EC8", Offset = "0x11C1EC8", Length = "0x2E8")]
	[Token(Token = "0x6001DDF")]
	internal static BinaryTypeEnum GetBinaryTypeInfo(Type type, WriteObjectInfo objectInfo, string typeName, ObjectWriter objectWriter, out object typeInformation, out int assemId) { }

	[Address(RVA = "0x11C2524", Offset = "0x11C2524", Length = "0x1D0")]
	[Token(Token = "0x6001DE0")]
	internal static BinaryTypeEnum GetParserBinaryTypeInfo(Type type, out object typeInformation) { }

	[Address(RVA = "0x11C2AA4", Offset = "0x11C2AA4", Length = "0x1EC")]
	[Token(Token = "0x6001DE2")]
	internal static object ReadTypeInfo(BinaryTypeEnum binaryTypeEnum, __BinaryParser input, out int assemId) { }

	[Address(RVA = "0x11C2CEC", Offset = "0x11C2CEC", Length = "0x374")]
	[Token(Token = "0x6001DE3")]
	internal static void TypeFromInfo(BinaryTypeEnum binaryTypeEnum, object typeInformation, ObjectReader objectReader, BinaryAssemblyInfo assemblyInfo, out InternalPrimitiveTypeE primitiveTypeEnum, out string typeString, out Type type, out bool isVariant) { }

	[Address(RVA = "0x11C280C", Offset = "0x11C280C", Length = "0x23C")]
	[Token(Token = "0x6001DE1")]
	internal static void WriteTypeInfo(BinaryTypeEnum binaryTypeEnum, object typeInformation, int assemId, __BinaryWriter sout) { }

}

