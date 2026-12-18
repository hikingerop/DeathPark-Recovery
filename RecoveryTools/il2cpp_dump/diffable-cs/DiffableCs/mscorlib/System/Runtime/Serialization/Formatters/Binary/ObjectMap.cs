namespace System.Runtime.Serialization.Formatters.Binary;

[Token(Token = "0x20003F7")]
internal sealed class ObjectMap
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000FA3")]
	internal string objectName; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000FA4")]
	internal Type objectType; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000FA5")]
	internal BinaryTypeEnum[] binaryTypeEnumA; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000FA6")]
	internal Object[] typeInformationA; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000FA7")]
	internal Type[] memberTypes; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000FA8")]
	internal String[] memberNames; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000FA9")]
	internal ReadObjectInfo objectInfo; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4000FAA")]
	internal bool isInitObjectInfo; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4000FAB")]
	internal ObjectReader objectReader; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x4000FAC")]
	internal int objectId; //Field offset: 0x58
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x4000FAD")]
	internal BinaryAssemblyInfo assemblyInfo; //Field offset: 0x60

	[Address(RVA = "0x11C5E8C", Offset = "0x11C5E8C", Length = "0x1B0")]
	[Token(Token = "0x6001E39")]
	internal ObjectMap(string objectName, Type objectType, String[] memberNames, ObjectReader objectReader, int objectId, BinaryAssemblyInfo assemblyInfo) { }

	[Address(RVA = "0x11C6538", Offset = "0x11C6538", Length = "0x2F0")]
	[Token(Token = "0x6001E3A")]
	internal ObjectMap(string objectName, String[] memberNames, BinaryTypeEnum[] binaryTypeEnumA, Object[] typeInformationA, Int32[] memberAssemIds, ObjectReader objectReader, int objectId, BinaryAssemblyInfo assemblyInfo, SizedArray assemIdToAssemblyTable) { }

	[Address(RVA = "0x11C697C", Offset = "0x11C697C", Length = "0x98")]
	[Token(Token = "0x6001E3C")]
	internal static ObjectMap Create(string name, Type objectType, String[] memberNames, ObjectReader objectReader, int objectId, BinaryAssemblyInfo assemblyInfo) { }

	[Address(RVA = "0x11C6A14", Offset = "0x11C6A14", Length = "0xBC")]
	[Token(Token = "0x6001E3D")]
	internal static ObjectMap Create(string name, String[] memberNames, BinaryTypeEnum[] binaryTypeEnumA, Object[] typeInformationA, Int32[] memberAssemIds, ObjectReader objectReader, int objectId, BinaryAssemblyInfo assemblyInfo, SizedArray assemIdToAssemblyTable) { }

	[Address(RVA = "0x11C6868", Offset = "0x11C6868", Length = "0x40")]
	[Token(Token = "0x6001E3B")]
	internal ReadObjectInfo CreateObjectInfo(ref SerializationInfo si, ref Object[] memberData) { }

}

