namespace System.Runtime.Serialization.Formatters.Binary;

[Token(Token = "0x20003FE")]
internal sealed class ReadObjectInfo
{
	[Token(Token = "0x4001024")]
	internal static int readObjectInfoCounter; //Field offset: 0x0
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4001023")]
	internal int objectInfoId; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4001025")]
	internal Type objectType; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4001026")]
	internal ObjectManager objectManager; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4001027")]
	internal int count; //Field offset: 0x28
	[FieldOffset(Offset = "0x2C")]
	[Token(Token = "0x4001028")]
	internal bool isSi; //Field offset: 0x2C
	[FieldOffset(Offset = "0x2D")]
	[Token(Token = "0x4001029")]
	internal bool isNamed; //Field offset: 0x2D
	[FieldOffset(Offset = "0x2E")]
	[Token(Token = "0x400102A")]
	internal bool isTyped; //Field offset: 0x2E
	[FieldOffset(Offset = "0x2F")]
	[Token(Token = "0x400102B")]
	internal bool bSimpleAssembly; //Field offset: 0x2F
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x400102C")]
	internal SerObjectInfoCache cache; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x400102D")]
	internal String[] wireMemberNames; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x400102E")]
	internal Type[] wireMemberTypes; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x400102F")]
	private int lastPosition; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4001030")]
	internal ISerializationSurrogate serializationSurrogate; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x4001031")]
	internal StreamingContext context; //Field offset: 0x58
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x4001032")]
	internal List<Type> memberTypesList; //Field offset: 0x68
	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x4001033")]
	internal SerObjectInfoInit serObjectInfoInit; //Field offset: 0x70
	[FieldOffset(Offset = "0x78")]
	[Token(Token = "0x4001034")]
	internal IFormatterConverter formatterConverter; //Field offset: 0x78

	[Address(RVA = "0x11CC4AC", Offset = "0x11CC4AC", Length = "0x8")]
	[Token(Token = "0x6001EA4")]
	internal ReadObjectInfo() { }

	[Address(RVA = "0x11CD0F8", Offset = "0x11CD0F8", Length = "0x98")]
	[Token(Token = "0x6001EB1")]
	internal void AddValue(string name, object value, ref SerializationInfo si, ref Object[] memberData) { }

	[Address(RVA = "0x11CC4B8", Offset = "0x11CC4B8", Length = "0x88")]
	[Token(Token = "0x6001EA7")]
	internal static ReadObjectInfo Create(Type objectType, ISurrogateSelector surrogateSelector, StreamingContext context, ObjectManager objectManager, SerObjectInfoInit serObjectInfoInit, IFormatterConverter converter, bool bSimpleAssembly) { }

	[Address(RVA = "0x11CC774", Offset = "0x11CC774", Length = "0x9C")]
	[Token(Token = "0x6001EA9")]
	internal static ReadObjectInfo Create(Type objectType, String[] memberNames, Type[] memberTypes, ISurrogateSelector surrogateSelector, StreamingContext context, ObjectManager objectManager, SerObjectInfoInit serObjectInfoInit, IFormatterConverter converter, bool bSimpleAssembly) { }

	[Address(RVA = "0x11CCC98", Offset = "0x11CCC98", Length = "0x190")]
	[Token(Token = "0x6001EAF")]
	internal MemberInfo GetMemberInfo(string name) { }

	[Address(RVA = "0x11CCB28", Offset = "0x11CCB28", Length = "0x170")]
	[Token(Token = "0x6001EB7")]
	internal Type GetMemberType(MemberInfo objMember) { }

	[Address(RVA = "0x11C606C", Offset = "0x11C606C", Length = "0x4CC")]
	[Token(Token = "0x6001EB6")]
	internal Type[] GetMemberTypes(String[] inMemberNames, Type objectType) { }

	[Address(RVA = "0x11CC540", Offset = "0x11CC540", Length = "0x74")]
	[Token(Token = "0x6001EB8")]
	private static ReadObjectInfo GetObjectInfo(SerObjectInfoInit serObjectInfoInit) { }

	[Address(RVA = "0x11CCF5C", Offset = "0x11CCF5C", Length = "0x19C")]
	[Token(Token = "0x6001EB0")]
	internal Type GetType(string name) { }

	[Address(RVA = "0x11CC810", Offset = "0x11CC810", Length = "0x4C")]
	[Token(Token = "0x6001EAA")]
	internal void Init(Type objectType, String[] memberNames, Type[] memberTypes, ISurrogateSelector surrogateSelector, StreamingContext context, ObjectManager objectManager, SerObjectInfoInit serObjectInfoInit, IFormatterConverter converter, bool bSimpleAssembly) { }

	[Address(RVA = "0x11CC5B4", Offset = "0x11CC5B4", Length = "0x18")]
	[Token(Token = "0x6001EA8")]
	internal void Init(Type objectType, ISurrogateSelector surrogateSelector, StreamingContext context, ObjectManager objectManager, SerObjectInfoInit serObjectInfoInit, IFormatterConverter converter, bool bSimpleAssembly) { }

	[Address(RVA = "0x11C68A8", Offset = "0x11C68A8", Length = "0xCC")]
	[Token(Token = "0x6001EB2")]
	internal void InitDataStore(ref SerializationInfo si, ref Object[] memberData) { }

	[Address(RVA = "0x11CC930", Offset = "0x11CC930", Length = "0x1F8")]
	[Token(Token = "0x6001EAE")]
	private void InitMemberInfo() { }

	[Address(RVA = "0x11CC85C", Offset = "0x11CC85C", Length = "0x5C")]
	[Token(Token = "0x6001EAD")]
	private void InitNoMembers() { }

	[Address(RVA = "0x11CC5CC", Offset = "0x11CC5CC", Length = "0x1A8")]
	[Token(Token = "0x6001EAB")]
	private void InitReadConstructor(Type objectType, ISurrogateSelector surrogateSelector, StreamingContext context) { }

	[Address(RVA = "0x11CC8B8", Offset = "0x11CC8B8", Length = "0x78")]
	[Token(Token = "0x6001EAC")]
	private void InitSiRead() { }

	[Address(RVA = "0x11CC4B4", Offset = "0x11CC4B4", Length = "0x4")]
	[Token(Token = "0x6001EA5")]
	internal void ObjectEnd() { }

	[Address(RVA = "0x11CD234", Offset = "0x11CD234", Length = "0x9C")]
	[Token(Token = "0x6001EB4")]
	internal void PopulateObjectMembers(object obj, Object[] memberData) { }

	[Address(RVA = "0x11CCE28", Offset = "0x11CCE28", Length = "0x134")]
	[Token(Token = "0x6001EB5")]
	private int Position(string name) { }

	[Address(RVA = "0x11C6974", Offset = "0x11C6974", Length = "0x8")]
	[Token(Token = "0x6001EA6")]
	internal void PrepareForReuse() { }

	[Address(RVA = "0x11CD190", Offset = "0x11CD190", Length = "0xA4")]
	[Token(Token = "0x6001EB3")]
	internal void RecordFixup(long objectId, string name, long idRef) { }

}

