namespace System.Runtime.Serialization.Formatters.Binary;

[Token(Token = "0x2000400")]
internal sealed class SerObjectInfoCache
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4001038")]
	internal string fullTypeName; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4001039")]
	internal string assemblyString; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400103A")]
	internal bool hasTypeForwardedFrom; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x400103B")]
	internal MemberInfo[] memberInfos; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x400103C")]
	internal String[] memberNames; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x400103D")]
	internal Type[] memberTypes; //Field offset: 0x38

	[Address(RVA = "0x11CC260", Offset = "0x11CC260", Length = "0x3C")]
	[Token(Token = "0x6001EBA")]
	internal SerObjectInfoCache(string typeName, string assemblyName, bool hasTypeForwardedFrom) { }

	[Address(RVA = "0x11CC1D8", Offset = "0x11CC1D8", Length = "0x88")]
	[Token(Token = "0x6001EBB")]
	internal SerObjectInfoCache(Type type) { }

}

