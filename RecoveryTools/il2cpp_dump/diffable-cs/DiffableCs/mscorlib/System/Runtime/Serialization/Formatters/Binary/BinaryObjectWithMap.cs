namespace System.Runtime.Serialization.Formatters.Binary;

[Token(Token = "0x20003F0")]
internal sealed class BinaryObjectWithMap
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000F87")]
	internal BinaryHeaderEnum binaryHeaderEnum; //Field offset: 0x10
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x4000F88")]
	internal int objectId; //Field offset: 0x14
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000F89")]
	internal string name; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000F8A")]
	internal int numMembers; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000F8B")]
	internal String[] memberNames; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000F8C")]
	internal int assemId; //Field offset: 0x30

	[Address(RVA = "0x11C4D2C", Offset = "0x11C4D2C", Length = "0x8")]
	[Token(Token = "0x6001E14")]
	internal BinaryObjectWithMap() { }

	[Address(RVA = "0x11C4D34", Offset = "0x11C4D34", Length = "0x28")]
	[Token(Token = "0x6001E15")]
	internal BinaryObjectWithMap(BinaryHeaderEnum binaryHeaderEnum) { }

	[Address(RVA = "0x11C4FE0", Offset = "0x11C4FE0", Length = "0x4")]
	[Token(Token = "0x6001E19")]
	public void Dump() { }

	[Address(RVA = "0x11C4E94", Offset = "0x11C4E94", Length = "0x14C")]
	[Token(Token = "0x6001E18")]
	public override void Read(__BinaryParser input) { }

	[Address(RVA = "0x11C4D5C", Offset = "0x11C4D5C", Length = "0x24")]
	[Token(Token = "0x6001E16")]
	internal void Set(int objectId, string name, int numMembers, String[] memberNames, int assemId) { }

	[Address(RVA = "0x11C4D80", Offset = "0x11C4D80", Length = "0x114")]
	[Token(Token = "0x6001E17")]
	public override void Write(__BinaryWriter sout) { }

}

