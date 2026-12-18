namespace System.Runtime.Serialization.Formatters.Binary;

[Token(Token = "0x20003FD")]
internal sealed class WriteObjectInfo
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4001012")]
	internal int objectInfoId; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4001013")]
	internal object obj; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4001014")]
	internal Type objectType; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4001015")]
	internal bool isSi; //Field offset: 0x28
	[FieldOffset(Offset = "0x29")]
	[Token(Token = "0x4001016")]
	internal bool isNamed; //Field offset: 0x29
	[FieldOffset(Offset = "0x2A")]
	[Token(Token = "0x4001017")]
	internal bool isTyped; //Field offset: 0x2A
	[FieldOffset(Offset = "0x2B")]
	[Token(Token = "0x4001018")]
	internal bool isArray; //Field offset: 0x2B
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4001019")]
	internal SerializationInfo si; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x400101A")]
	internal SerObjectInfoCache cache; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x400101B")]
	internal Object[] memberData; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x400101C")]
	internal ISerializationSurrogate serializationSurrogate; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x400101D")]
	internal StreamingContext context; //Field offset: 0x50
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x400101E")]
	internal SerObjectInfoInit serObjectInfoInit; //Field offset: 0x60
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x400101F")]
	internal long objectId; //Field offset: 0x68
	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x4001020")]
	internal long assemId; //Field offset: 0x70
	[FieldOffset(Offset = "0x78")]
	[Token(Token = "0x4001021")]
	private string binderTypeName; //Field offset: 0x78
	[FieldOffset(Offset = "0x80")]
	[Token(Token = "0x4001022")]
	private string binderAssemblyString; //Field offset: 0x80

	[Address(RVA = "0x11CAFA4", Offset = "0x11CAFA4", Length = "0x8")]
	[Token(Token = "0x6001E92")]
	internal WriteObjectInfo() { }

	[Address(RVA = "0x11CBA4C", Offset = "0x11CBA4C", Length = "0x158")]
	[Token(Token = "0x6001E9A")]
	private static void CheckTypeForwardedFrom(SerObjectInfoCache cache, Type objectType, string binderAssemblyString) { }

	[Address(RVA = "0x11C24D4", Offset = "0x11C24D4", Length = "0x28")]
	[Token(Token = "0x6001E9E")]
	internal string GetAssemblyString() { }

	[Address(RVA = "0x11CC40C", Offset = "0x11CC40C", Length = "0xA0")]
	[Token(Token = "0x6001EA1")]
	internal void GetMemberInfo(out String[] outMemberNames, out Type[] outMemberTypes, out Object[] outMemberData) { }

	[Address(RVA = "0x11CC29C", Offset = "0x11CC29C", Length = "0x170")]
	[Token(Token = "0x6001EA0")]
	internal Type GetMemberType(MemberInfo objMember) { }

	[Address(RVA = "0x11CB088", Offset = "0x11CB088", Length = "0xE0")]
	[Token(Token = "0x6001EA2")]
	private static WriteObjectInfo GetObjectInfo(SerObjectInfoInit serObjectInfoInit) { }

	[Address(RVA = "0x11C24FC", Offset = "0x11C24FC", Length = "0x28")]
	[Token(Token = "0x6001E9D")]
	internal string GetTypeFullName() { }

	[Address(RVA = "0x11CBBA4", Offset = "0x11CBBA4", Length = "0x2BC")]
	[Token(Token = "0x6001E9C")]
	private void InitMemberInfo() { }

	[Address(RVA = "0x11CB658", Offset = "0x11CB658", Length = "0xE0")]
	[Token(Token = "0x6001E9B")]
	private void InitNoMembers() { }

	[Address(RVA = "0x11CB168", Offset = "0x11CB168", Length = "0x4F0")]
	[Token(Token = "0x6001E96")]
	internal void InitSerialize(object obj, ISurrogateSelector surrogateSelector, StreamingContext context, SerObjectInfoInit serObjectInfoInit, IFormatterConverter converter, ObjectWriter objectWriter, SerializationBinder binder) { }

	[Address(RVA = "0x11CBEE8", Offset = "0x11CBEE8", Length = "0x2F0")]
	[Token(Token = "0x6001E98")]
	internal void InitSerialize(Type objectType, ISurrogateSelector surrogateSelector, StreamingContext context, SerObjectInfoInit serObjectInfoInit, IFormatterConverter converter, SerializationBinder binder) { }

	[Address(RVA = "0x11CB760", Offset = "0x11CB760", Length = "0x2EC")]
	[Token(Token = "0x6001E99")]
	private void InitSiWrite() { }

	[Address(RVA = "0x11CAFD8", Offset = "0x11CAFD8", Length = "0x20")]
	[Token(Token = "0x6001E94")]
	private void InternalInit() { }

	[Address(RVA = "0x11CB738", Offset = "0x11CB738", Length = "0x28")]
	[Token(Token = "0x6001E9F")]
	private void InvokeSerializationBinder(SerializationBinder binder) { }

	[Address(RVA = "0x11CAFAC", Offset = "0x11CAFAC", Length = "0xC")]
	[Token(Token = "0x6001E93")]
	internal void ObjectEnd() { }

	[Address(RVA = "0x11CAFB8", Offset = "0x11CAFB8", Length = "0x20")]
	[Token(Token = "0x6001EA3")]
	private static void PutObjectInfo(SerObjectInfoInit serObjectInfoInit, WriteObjectInfo objectInfo) { }

	[Address(RVA = "0x11CAFF8", Offset = "0x11CAFF8", Length = "0x90")]
	[Token(Token = "0x6001E95")]
	internal static WriteObjectInfo Serialize(object obj, ISurrogateSelector surrogateSelector, StreamingContext context, SerObjectInfoInit serObjectInfoInit, IFormatterConverter converter, ObjectWriter objectWriter, SerializationBinder binder) { }

	[Address(RVA = "0x11CBE60", Offset = "0x11CBE60", Length = "0x88")]
	[Token(Token = "0x6001E97")]
	internal static WriteObjectInfo Serialize(Type objectType, ISurrogateSelector surrogateSelector, StreamingContext context, SerObjectInfoInit serObjectInfoInit, IFormatterConverter converter, SerializationBinder binder) { }

}

