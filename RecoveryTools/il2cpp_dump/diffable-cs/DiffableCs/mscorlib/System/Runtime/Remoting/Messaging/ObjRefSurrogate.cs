namespace System.Runtime.Remoting.Messaging;

[Token(Token = "0x200039F")]
internal class ObjRefSurrogate : ISerializationSurrogate
{

	[Address(RVA = "0x11B5D98", Offset = "0x11B5D98", Length = "0x8")]
	[Token(Token = "0x6001CA5")]
	public ObjRefSurrogate() { }

	[Address(RVA = "0x11B5BD4", Offset = "0x11B5BD4", Length = "0x100")]
	[Token(Token = "0x6001CA3")]
	public override void GetObjectData(object obj, SerializationInfo si, StreamingContext sc) { }

	[Address(RVA = "0x11B5D4C", Offset = "0x11B5D4C", Length = "0x4C")]
	[Token(Token = "0x6001CA4")]
	public override object SetObjectData(object obj, SerializationInfo si, StreamingContext sc, ISurrogateSelector selector) { }

}

