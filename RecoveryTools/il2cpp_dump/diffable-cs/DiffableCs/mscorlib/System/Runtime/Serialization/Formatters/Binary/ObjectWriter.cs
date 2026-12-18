namespace System.Runtime.Serialization.Formatters.Binary;

[Token(Token = "0x2000405")]
internal sealed class ObjectWriter
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400105C")]
	private Queue m_objectQueue; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400105D")]
	private ObjectIDGenerator m_idGenerator; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400105E")]
	private int m_currentId; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x400105F")]
	private ISurrogateSelector m_surrogates; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4001060")]
	private StreamingContext m_context; //Field offset: 0x30
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4001061")]
	private __BinaryWriter serWriter; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4001062")]
	private SerializationObjectManager m_objectManager; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4001063")]
	private long topId; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x4001064")]
	private string topName; //Field offset: 0x58
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x4001065")]
	private Header[] headers; //Field offset: 0x60
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x4001066")]
	private InternalFE formatterEnums; //Field offset: 0x68
	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x4001067")]
	private SerializationBinder m_binder; //Field offset: 0x70
	[FieldOffset(Offset = "0x78")]
	[Token(Token = "0x4001068")]
	private SerObjectInfoInit serObjectInfoInit; //Field offset: 0x78
	[FieldOffset(Offset = "0x80")]
	[Token(Token = "0x4001069")]
	private IFormatterConverter m_formatterConverter; //Field offset: 0x80
	[FieldOffset(Offset = "0x88")]
	[Token(Token = "0x400106A")]
	internal Object[] crossAppDomainArray; //Field offset: 0x88
	[FieldOffset(Offset = "0x90")]
	[Token(Token = "0x400106B")]
	private object previousObj; //Field offset: 0x90
	[FieldOffset(Offset = "0x98")]
	[Token(Token = "0x400106C")]
	private long previousId; //Field offset: 0x98
	[FieldOffset(Offset = "0xA0")]
	[Token(Token = "0x400106D")]
	private Type previousType; //Field offset: 0xA0
	[FieldOffset(Offset = "0xA8")]
	[Token(Token = "0x400106E")]
	private InternalPrimitiveTypeE previousCode; //Field offset: 0xA8
	[FieldOffset(Offset = "0xB0")]
	[Token(Token = "0x400106F")]
	private Hashtable assemblyToIdTable; //Field offset: 0xB0
	[FieldOffset(Offset = "0xB8")]
	[Token(Token = "0x4001070")]
	private SerStack niPool; //Field offset: 0xB8

	[Token(Token = "0x170003E1")]
	internal SerializationObjectManager ObjectManager
	{
		[Address(RVA = "0x11D0C34", Offset = "0x11D0C34", Length = "0x8")]
		[Token(Token = "0x6001EE6")]
		internal get { } //Length: 8
	}

	[Address(RVA = "0x11C8ECC", Offset = "0x11C8ECC", Length = "0xF8")]
	[Token(Token = "0x6001EE4")]
	internal ObjectWriter(ISurrogateSelector selector, StreamingContext context, InternalFE formatterEnums, SerializationBinder binder) { }

	[Address(RVA = "0x11D1A20", Offset = "0x11D1A20", Length = "0xC0")]
	[Token(Token = "0x6001EF5")]
	private bool CheckForNull(WriteObjectInfo objectInfo, NameInfo memberNameInfo, NameInfo typeNameInfo, object data) { }

	[Address(RVA = "0x11D1338", Offset = "0x11D1338", Length = "0xC")]
	[Token(Token = "0x6001F01")]
	private bool CheckTypeFormat(FormatterTypeStyle test, FormatterTypeStyle want) { }

	[Address(RVA = "0x11D0C34", Offset = "0x11D0C34", Length = "0x8")]
	[Token(Token = "0x6001EE6")]
	internal SerializationObjectManager get_ObjectManager() { }

	[Address(RVA = "0x11D04D8", Offset = "0x11D04D8", Length = "0x200")]
	[Token(Token = "0x6001EFE")]
	private long GetAssemblyId(WriteObjectInfo objectInfo) { }

	[Address(RVA = "0x11D2320", Offset = "0x11D2320", Length = "0xB8")]
	[Token(Token = "0x6001F00")]
	private NameInfo GetNameInfo() { }

	[Address(RVA = "0x11D0AC4", Offset = "0x11D0AC4", Length = "0x170")]
	[Token(Token = "0x6001EEE")]
	private object GetNext(out long objID) { }

	[Address(RVA = "0x11D1344", Offset = "0x11D1344", Length = "0x18")]
	[Token(Token = "0x6001EFF")]
	private Type GetType(object obj) { }

	[Address(RVA = "0x11D0414", Offset = "0x11D0414", Length = "0xC4")]
	[Token(Token = "0x6001EEF")]
	private long InternalGetId(object obj, bool assignUniqueIdToValueType, Type type, out bool isNew) { }

	[Address(RVA = "0x11D15A8", Offset = "0x11D15A8", Length = "0x20")]
	[Token(Token = "0x6001EFC")]
	private NameInfo MemberToNameInfo(string name) { }

	[Address(RVA = "0x11D0AAC", Offset = "0x11D0AAC", Length = "0x18")]
	[Token(Token = "0x6001F02")]
	private void PutNameInfo(NameInfo nameInfo) { }

	[Address(RVA = "0x11D21BC", Offset = "0x11D21BC", Length = "0x8")]
	[Token(Token = "0x6001EF0")]
	private long Schedule(object obj, bool assignUniqueIdToValueType, Type type) { }

	[Address(RVA = "0x11D1B68", Offset = "0x11D1B68", Length = "0x88")]
	[Token(Token = "0x6001EF1")]
	private long Schedule(object obj, bool assignUniqueIdToValueType, Type type, WriteObjectInfo objectInfo) { }

	[Address(RVA = "0x11C9074", Offset = "0x11C9074", Length = "0x3C4")]
	[Token(Token = "0x6001EE5")]
	internal void Serialize(object graph, Header[] inHeaders, __BinaryWriter serWriter, bool fCheck) { }

	[Address(RVA = "0x11C2458", Offset = "0x11C2458", Length = "0x7C")]
	[Token(Token = "0x6001EFD")]
	internal InternalPrimitiveTypeE ToCode(Type type) { }

	[Address(RVA = "0x11D16AC", Offset = "0x11D16AC", Length = "0x3C")]
	[Token(Token = "0x6001EF8")]
	private NameInfo TypeToNameInfo(Type type) { }

	[Address(RVA = "0x11D2290", Offset = "0x11D2290", Length = "0x90")]
	[Token(Token = "0x6001EF7")]
	private NameInfo TypeToNameInfo(Type type, WriteObjectInfo objectInfo, InternalPrimitiveTypeE code, NameInfo nameInfo) { }

	[Address(RVA = "0x11D1AE0", Offset = "0x11D1AE0", Length = "0x38")]
	[Token(Token = "0x6001EFB")]
	private void TypeToNameInfo(Type type, NameInfo nameInfo) { }

	[Address(RVA = "0x11D06D8", Offset = "0x11D06D8", Length = "0x44")]
	[Token(Token = "0x6001EF9")]
	private NameInfo TypeToNameInfo(WriteObjectInfo objectInfo) { }

	[Address(RVA = "0x11D1B18", Offset = "0x11D1B18", Length = "0x50")]
	[Token(Token = "0x6001EFA")]
	private NameInfo TypeToNameInfo(WriteObjectInfo objectInfo, NameInfo nameInfo) { }

	[Address(RVA = "0x11D071C", Offset = "0x11D071C", Length = "0x390")]
	[Token(Token = "0x6001EE7")]
	private void Write(WriteObjectInfo objectInfo, NameInfo memberNameInfo, NameInfo typeNameInfo) { }

	[Address(RVA = "0x11D135C", Offset = "0x11D135C", Length = "0x24C")]
	[Token(Token = "0x6001EE8")]
	private void Write(WriteObjectInfo objectInfo, NameInfo memberNameInfo, NameInfo typeNameInfo, String[] memberNames, Type[] memberTypes, Object[] memberData, WriteObjectInfo[] memberObjectInfos) { }

	[Address(RVA = "0x11D0C3C", Offset = "0x11D0C3C", Length = "0x6FC")]
	[Token(Token = "0x6001EEB")]
	private void WriteArray(WriteObjectInfo objectInfo, NameInfo memberNameInfo, WriteObjectInfo memberObjectInfo) { }

	[Address(RVA = "0x11D1CF0", Offset = "0x11D1CF0", Length = "0x284")]
	[Token(Token = "0x6001EEC")]
	private void WriteArrayMember(WriteObjectInfo objectInfo, NameInfo arrayElemTypeNameInfo, object data) { }

	[Address(RVA = "0x11D1C04", Offset = "0x11D1C04", Length = "0xEC")]
	[Token(Token = "0x6001EF2")]
	private bool WriteKnownValueClass(NameInfo memberNameInfo, NameInfo typeNameInfo, object data) { }

	[Address(RVA = "0x11D16E8", Offset = "0x11D16E8", Length = "0x338")]
	[Token(Token = "0x6001EEA")]
	private void WriteMembers(NameInfo memberNameInfo, NameInfo memberTypeNameInfo, object memberData, WriteObjectInfo objectInfo, NameInfo typeNameInfo, WriteObjectInfo memberObjectInfo) { }

	[Address(RVA = "0x11D15C8", Offset = "0x11D15C8", Length = "0xE4")]
	[Token(Token = "0x6001EE9")]
	private void WriteMemberSetup(WriteObjectInfo objectInfo, NameInfo memberNameInfo, NameInfo typeNameInfo, string memberName, Type memberType, object memberData, WriteObjectInfo memberObjectInfo) { }

	[Address(RVA = "0x11D1BF0", Offset = "0x11D1BF0", Length = "0x14")]
	[Token(Token = "0x6001EF3")]
	private void WriteObjectRef(NameInfo nameInfo, long objectId) { }

	[Address(RVA = "0x11D1F74", Offset = "0x11D1F74", Length = "0x248")]
	[Token(Token = "0x6001EED")]
	private void WriteRectangle(WriteObjectInfo objectInfo, int rank, Int32[] maxA, Array array, NameInfo arrayElemNameTypeInfo, Int32[] lowerBoundA) { }

	[Address(RVA = "0x11D03F8", Offset = "0x11D03F8", Length = "0x1C")]
	[Token(Token = "0x6001EF6")]
	private void WriteSerializedStreamHeader(long topId, long headerId) { }

	[Address(RVA = "0x11D21C4", Offset = "0x11D21C4", Length = "0xCC")]
	[Token(Token = "0x6001EF4")]
	private void WriteString(NameInfo memberNameInfo, NameInfo typeNameInfo, object stringObject) { }

}

