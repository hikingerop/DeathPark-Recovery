namespace System.Runtime.Remoting.Messaging;

[Token(Token = "0x200039E")]
internal class RemotingSurrogate : ISerializationSurrogate
{

	[Address(RVA = "0x11B5BCC", Offset = "0x11B5BCC", Length = "0x8")]
	[Token(Token = "0x6001CA2")]
	public RemotingSurrogate() { }

	[Address(RVA = "0x11B5A7C", Offset = "0x11B5A7C", Length = "0x118")]
	[Token(Token = "0x6001CA0")]
	public override void GetObjectData(object obj, SerializationInfo si, StreamingContext sc) { }

	[Address(RVA = "0x11B5B94", Offset = "0x11B5B94", Length = "0x38")]
	[Token(Token = "0x6001CA1")]
	public override object SetObjectData(object obj, SerializationInfo si, StreamingContext sc, ISurrogateSelector selector) { }

}

