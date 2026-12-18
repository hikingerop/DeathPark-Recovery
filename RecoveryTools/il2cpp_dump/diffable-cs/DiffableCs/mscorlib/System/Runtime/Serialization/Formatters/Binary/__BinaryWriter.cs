namespace System.Runtime.Serialization.Formatters.Binary;

[Token(Token = "0x20003FB")]
internal sealed class __BinaryWriter
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000FF9")]
	internal Stream sout; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000FFA")]
	internal FormatterTypeStyle formatterTypeStyle; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000FFB")]
	internal Hashtable objectMapTable; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000FFC")]
	internal ObjectWriter objectWriter; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000FFD")]
	internal BinaryWriter dataWriter; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000FFE")]
	internal int m_nestedObjectCount; //Field offset: 0x38
	[FieldOffset(Offset = "0x3C")]
	[Token(Token = "0x4000FFF")]
	private int nullCount; //Field offset: 0x3C
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4001000")]
	internal BinaryMethodCall binaryMethodCall; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4001001")]
	internal BinaryMethodReturn binaryMethodReturn; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4001002")]
	internal BinaryObject binaryObject; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x4001003")]
	internal BinaryObjectWithMap binaryObjectWithMap; //Field offset: 0x58
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x4001004")]
	internal BinaryObjectWithMapTyped binaryObjectWithMapTyped; //Field offset: 0x60
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x4001005")]
	internal BinaryObjectString binaryObjectString; //Field offset: 0x68
	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x4001006")]
	internal BinaryArray binaryArray; //Field offset: 0x70
	[FieldOffset(Offset = "0x78")]
	[Token(Token = "0x4001007")]
	private Byte[] byteBuffer; //Field offset: 0x78
	[FieldOffset(Offset = "0x80")]
	[Token(Token = "0x4001008")]
	private int chunkSize; //Field offset: 0x80
	[FieldOffset(Offset = "0x88")]
	[Token(Token = "0x4001009")]
	internal MemberPrimitiveUnTyped memberPrimitiveUnTyped; //Field offset: 0x88
	[FieldOffset(Offset = "0x90")]
	[Token(Token = "0x400100A")]
	internal MemberPrimitiveTyped memberPrimitiveTyped; //Field offset: 0x90
	[FieldOffset(Offset = "0x98")]
	[Token(Token = "0x400100B")]
	internal ObjectNull objectNull; //Field offset: 0x98
	[FieldOffset(Offset = "0xA0")]
	[Token(Token = "0x400100C")]
	internal MemberReference memberReference; //Field offset: 0xA0
	[FieldOffset(Offset = "0xA8")]
	[Token(Token = "0x400100D")]
	internal BinaryAssembly binaryAssembly; //Field offset: 0xA8

	[Address(RVA = "0x11C8FC4", Offset = "0x11C8FC4", Length = "0xB0")]
	[Token(Token = "0x6001E61")]
	internal __BinaryWriter(Stream sout, ObjectWriter objectWriter, FormatterTypeStyle formatterTypeStyle) { }

	[Address(RVA = "0x11CA1BC", Offset = "0x11CA1BC", Length = "0x8C")]
	[Token(Token = "0x6001E8C")]
	private void InternalWriteItemNull() { }

	[Address(RVA = "0x11CA738", Offset = "0x11CA738", Length = "0x140")]
	[Token(Token = "0x6001E7F")]
	private void WriteArrayAsBytes(Array array, int typeLength) { }

	[Address(RVA = "0x11CAEE0", Offset = "0x11CAEE0", Length = "0xC4")]
	[Token(Token = "0x6001E8E")]
	internal void WriteAssembly(Type type, string assemblyString, int assemId, bool isNew) { }

	[Address(RVA = "0x11C9754", Offset = "0x11C9754", Length = "0x4")]
	[Token(Token = "0x6001E62")]
	internal void WriteBegin() { }

	[Address(RVA = "0x11C9774", Offset = "0x11C9774", Length = "0x20")]
	[Token(Token = "0x6001E64")]
	internal void WriteBoolean(bool value) { }

	[Address(RVA = "0x11C2A48", Offset = "0x11C2A48", Length = "0x1C")]
	[Token(Token = "0x6001E65")]
	internal void WriteByte(byte value) { }

	[Address(RVA = "0x11C9794", Offset = "0x11C9794", Length = "0x1C")]
	[Token(Token = "0x6001E66")]
	private void WriteBytes(Byte[] value) { }

	[Address(RVA = "0x11C97B0", Offset = "0x11C97B0", Length = "0x1C")]
	[Token(Token = "0x6001E67")]
	private void WriteBytes(Byte[] byteA, int offset, int size) { }

	[Address(RVA = "0x11C97CC", Offset = "0x11C97CC", Length = "0x1C")]
	[Token(Token = "0x6001E68")]
	internal void WriteChar(char value) { }

	[Address(RVA = "0x11C97E8", Offset = "0x11C97E8", Length = "0x1C")]
	[Token(Token = "0x6001E69")]
	internal void WriteChars(Char[] value) { }

	[Address(RVA = "0x11C9A14", Offset = "0x11C9A14", Length = "0x78")]
	[Token(Token = "0x6001E73")]
	internal void WriteDateTime(DateTime value) { }

	[Address(RVA = "0x11C9804", Offset = "0x11C9804", Length = "0xFC")]
	[Token(Token = "0x6001E6A")]
	internal void WriteDecimal(decimal value) { }

	[Address(RVA = "0x11CAE9C", Offset = "0x11CAE9C", Length = "0x10")]
	[Token(Token = "0x6001E8A")]
	internal void WriteDelayedNullItem() { }

	[Address(RVA = "0x11C9920", Offset = "0x11C9920", Length = "0x20")]
	[Token(Token = "0x6001E6C")]
	internal void WriteDouble(double value) { }

	[Address(RVA = "0x11C9758", Offset = "0x11C9758", Length = "0x1C")]
	[Token(Token = "0x6001E63")]
	internal void WriteEnd() { }

	[Address(RVA = "0x11C9940", Offset = "0x11C9940", Length = "0x20")]
	[Token(Token = "0x6001E6D")]
	internal void WriteInt16(short value) { }

	[Address(RVA = "0x11C2A84", Offset = "0x11C2A84", Length = "0x20")]
	[Token(Token = "0x6001E6E")]
	internal void WriteInt32(int value) { }

	[Address(RVA = "0x11C9960", Offset = "0x11C9960", Length = "0x20")]
	[Token(Token = "0x6001E6F")]
	internal void WriteInt64(long value) { }

	[Address(RVA = "0x11CAE4C", Offset = "0x11CAE4C", Length = "0x40")]
	[Token(Token = "0x6001E88")]
	internal void WriteItem(NameInfo itemNameInfo, NameInfo typeNameInfo, object value) { }

	[Address(RVA = "0x11CAEAC", Offset = "0x11CAEAC", Length = "0x4")]
	[Token(Token = "0x6001E8B")]
	internal void WriteItemEnd() { }

	[Address(RVA = "0x11CAEB0", Offset = "0x11CAEB0", Length = "0x30")]
	[Token(Token = "0x6001E8D")]
	internal void WriteItemObjectRef(NameInfo nameInfo, int idRef) { }

	[Address(RVA = "0x11CA878", Offset = "0x11CA878", Length = "0x188")]
	[Token(Token = "0x6001E80")]
	internal void WriteJaggedArray(NameInfo memberNameInfo, NameInfo arrayNameInfo, WriteObjectInfo objectInfo, NameInfo arrayElemTypeNameInfo, int length, int lowerBound) { }

	[Address(RVA = "0x11CABC0", Offset = "0x11CABC0", Length = "0x100")]
	[Token(Token = "0x6001E83")]
	internal void WriteMember(NameInfo memberNameInfo, NameInfo typeNameInfo, object value) { }

	[Address(RVA = "0x11CADE8", Offset = "0x11CADE8", Length = "0x1C")]
	[Token(Token = "0x6001E86")]
	internal void WriteMemberNested(NameInfo memberNameInfo) { }

	[Address(RVA = "0x11CAD58", Offset = "0x11CAD58", Length = "0x90")]
	[Token(Token = "0x6001E85")]
	internal void WriteMemberObjectRef(NameInfo memberNameInfo, int idRef) { }

	[Address(RVA = "0x11CAE04", Offset = "0x11CAE04", Length = "0x48")]
	[Token(Token = "0x6001E87")]
	internal void WriteMemberString(NameInfo memberNameInfo, NameInfo typeNameInfo, string value) { }

	[Address(RVA = "0x11C9BE0", Offset = "0x11C9BE0", Length = "0x70")]
	[Token(Token = "0x6001E7A")]
	internal void WriteMethodCall() { }

	[Address(RVA = "0x11C9C50", Offset = "0x11C9C50", Length = "0x70")]
	[Token(Token = "0x6001E7B")]
	internal void WriteMethodReturn() { }

	[Address(RVA = "0x11CAE8C", Offset = "0x11CAE8C", Length = "0x10")]
	[Token(Token = "0x6001E89")]
	internal void WriteNullItem(NameInfo itemNameInfo, NameInfo typeNameInfo) { }

	[Address(RVA = "0x11CACC0", Offset = "0x11CACC0", Length = "0x98")]
	[Token(Token = "0x6001E84")]
	internal void WriteNullMember(NameInfo memberNameInfo, NameInfo typeNameInfo) { }

	[Address(RVA = "0x11C9CC0", Offset = "0x11C9CC0", Length = "0x4FC")]
	[Token(Token = "0x6001E7C")]
	internal void WriteObject(NameInfo nameInfo, NameInfo typeNameInfo, int numMembers, String[] memberNames, Type[] memberTypes, WriteObjectInfo[] memberObjectInfos) { }

	[Address(RVA = "0x11CAB60", Offset = "0x11CAB60", Length = "0x60")]
	[Token(Token = "0x6001E82")]
	internal void WriteObjectByteArray(NameInfo memberNameInfo, NameInfo arrayNameInfo, WriteObjectInfo objectInfo, NameInfo arrayElemTypeNameInfo, int length, int lowerBound, Byte[] byteA) { }

	[Address(RVA = "0x11C9AEC", Offset = "0x11C9AEC", Length = "0x4")]
	[Token(Token = "0x6001E77")]
	internal void WriteObjectEnd(NameInfo memberNameInfo, NameInfo typeNameInfo) { }

	[Address(RVA = "0x11CA3A8", Offset = "0x11CA3A8", Length = "0x90")]
	[Token(Token = "0x6001E7D")]
	internal void WriteObjectString(int objectId, string value) { }

	[Address(RVA = "0x11CAA00", Offset = "0x11CAA00", Length = "0x160")]
	[Token(Token = "0x6001E81")]
	internal void WriteRectangleArray(NameInfo memberNameInfo, NameInfo arrayNameInfo, WriteObjectInfo objectInfo, NameInfo arrayElemTypeNameInfo, int rank, Int32[] lengthA, Int32[] lowerBoundA) { }

	[Address(RVA = "0x11C9980", Offset = "0x11C9980", Length = "0x1C")]
	[Token(Token = "0x6001E70")]
	internal void WriteSByte(sbyte value) { }

	[Address(RVA = "0x11C9B50", Offset = "0x11C9B50", Length = "0x90")]
	[Token(Token = "0x6001E79")]
	internal void WriteSerializationHeader(int topId, int headerId, int minorVersion, int majorVersion) { }

	[Address(RVA = "0x11C9AF0", Offset = "0x11C9AF0", Length = "0x60")]
	[Token(Token = "0x6001E78")]
	internal void WriteSerializationHeaderEnd() { }

	[Address(RVA = "0x11C9900", Offset = "0x11C9900", Length = "0x20")]
	[Token(Token = "0x6001E6B")]
	internal void WriteSingle(float value) { }

	[Address(RVA = "0x11CA438", Offset = "0x11CA438", Length = "0x300")]
	[Token(Token = "0x6001E7E")]
	internal void WriteSingleArray(NameInfo memberNameInfo, NameInfo arrayNameInfo, WriteObjectInfo objectInfo, NameInfo arrayElemTypeNameInfo, int length, int lowerBound, Array array) { }

	[Address(RVA = "0x11C2A64", Offset = "0x11C2A64", Length = "0x20")]
	[Token(Token = "0x6001E71")]
	internal void WriteString(string value) { }

	[Address(RVA = "0x11C999C", Offset = "0x11C999C", Length = "0x78")]
	[Token(Token = "0x6001E72")]
	internal void WriteTimeSpan(TimeSpan value) { }

	[Address(RVA = "0x11C9A8C", Offset = "0x11C9A8C", Length = "0x20")]
	[Token(Token = "0x6001E74")]
	internal void WriteUInt16(ushort value) { }

	[Address(RVA = "0x11C9AAC", Offset = "0x11C9AAC", Length = "0x20")]
	[Token(Token = "0x6001E75")]
	internal void WriteUInt32(uint value) { }

	[Address(RVA = "0x11C9ACC", Offset = "0x11C9ACC", Length = "0x20")]
	[Token(Token = "0x6001E76")]
	internal void WriteUInt64(ulong value) { }

	[Address(RVA = "0x11C35D0", Offset = "0x11C35D0", Length = "0x760")]
	[Token(Token = "0x6001E8F")]
	internal void WriteValue(InternalPrimitiveTypeE code, object value) { }

}

