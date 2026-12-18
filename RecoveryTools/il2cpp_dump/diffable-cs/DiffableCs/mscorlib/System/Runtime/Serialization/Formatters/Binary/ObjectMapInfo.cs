namespace System.Runtime.Serialization.Formatters.Binary;

[Token(Token = "0x20003FC")]
internal sealed class ObjectMapInfo
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400100E")]
	internal int objectId; //Field offset: 0x10
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x400100F")]
	private int numMembers; //Field offset: 0x14
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4001010")]
	private String[] memberNames; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4001011")]
	private Type[] memberTypes; //Field offset: 0x20

	[Address(RVA = "0x11CA368", Offset = "0x11CA368", Length = "0x40")]
	[Token(Token = "0x6001E90")]
	internal ObjectMapInfo(int objectId, int numMembers, String[] memberNames, Type[] memberTypes) { }

	[Address(RVA = "0x11CA248", Offset = "0x11CA248", Length = "0x120")]
	[Token(Token = "0x6001E91")]
	internal bool isCompatible(int numMembers, String[] memberNames, Type[] memberTypes) { }

}

