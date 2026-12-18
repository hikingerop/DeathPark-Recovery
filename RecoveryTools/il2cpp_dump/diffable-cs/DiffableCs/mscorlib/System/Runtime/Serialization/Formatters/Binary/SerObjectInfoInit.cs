namespace System.Runtime.Serialization.Formatters.Binary;

[Token(Token = "0x20003FF")]
internal sealed class SerObjectInfoInit
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4001035")]
	internal Hashtable seenBeforeTable; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4001036")]
	internal int objectInfoIdCount; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4001037")]
	internal SerStack oiPool; //Field offset: 0x20

	[Address(RVA = "0x11CD2D0", Offset = "0x11CD2D0", Length = "0xB4")]
	[Token(Token = "0x6001EB9")]
	public SerObjectInfoInit() { }

}

