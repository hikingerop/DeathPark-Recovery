namespace System.Xml.Serialization;

[Token(Token = "0x20000FE")]
internal abstract class SerializationSource
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40005ED")]
	private Type[] includedTypes; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40005EE")]
	private string namspace; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40005EF")]
	private bool canBeGenerated; //Field offset: 0x20

	[Address(RVA = "0x1661858", Offset = "0x1661858", Length = "0x34")]
	[Token(Token = "0x6000BFF")]
	public SerializationSource(string namspace, Type[] includedTypes) { }

	[Address(RVA = "0x166188C", Offset = "0x166188C", Length = "0xE8")]
	[Token(Token = "0x6000C00")]
	protected bool BaseEquals(SerializationSource other) { }

}

