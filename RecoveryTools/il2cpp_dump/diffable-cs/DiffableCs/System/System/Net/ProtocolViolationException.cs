namespace System.Net;

[Token(Token = "0x20001FD")]
public class ProtocolViolationException : InvalidOperationException, ISerializable
{

	[Address(RVA = "0x175F3CC", Offset = "0x175F3CC", Length = "0x8")]
	[Token(Token = "0x6000D1F")]
	public ProtocolViolationException() { }

	[Address(RVA = "0x175F3D4", Offset = "0x175F3D4", Length = "0x8")]
	[Token(Token = "0x6000D20")]
	public ProtocolViolationException(string message) { }

	[Address(RVA = "0x175F3DC", Offset = "0x175F3DC", Length = "0x8")]
	[Token(Token = "0x6000D21")]
	protected ProtocolViolationException(SerializationInfo serializationInfo, StreamingContext streamingContext) { }

	[Address(RVA = "0x175F3EC", Offset = "0x175F3EC", Length = "0x8")]
	[Token(Token = "0x6000D23")]
	public virtual void GetObjectData(SerializationInfo serializationInfo, StreamingContext streamingContext) { }

	[Address(RVA = "0x175F3E4", Offset = "0x175F3E4", Length = "0x8")]
	[Token(Token = "0x6000D22")]
	private override void System.Runtime.Serialization.ISerializable.GetObjectData(SerializationInfo serializationInfo, StreamingContext streamingContext) { }

}

