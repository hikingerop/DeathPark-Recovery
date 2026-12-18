namespace System.Reflection;

[ComVisible(True)]
[Token(Token = "0x20004F8")]
public class StrongNameKeyPair : ISerializable, IDeserializationCallback
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40013F4")]
	private Byte[] _publicKey; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40013F5")]
	private string _keyPairContainer; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40013F6")]
	private bool _keyPairExported; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40013F7")]
	private Byte[] _keyPairArray; //Field offset: 0x28

	[Address(RVA = "0x11F5FB8", Offset = "0x11F5FB8", Length = "0x1D8")]
	[Token(Token = "0x600244C")]
	protected StrongNameKeyPair(SerializationInfo info, StreamingContext context) { }

	[Address(RVA = "0x11F62CC", Offset = "0x11F62CC", Length = "0x4")]
	[Token(Token = "0x600244E")]
	private override void System.Runtime.Serialization.IDeserializationCallback.OnDeserialization(object sender) { }

	[Address(RVA = "0x11F6190", Offset = "0x11F6190", Length = "0x13C")]
	[Token(Token = "0x600244D")]
	private override void System.Runtime.Serialization.ISerializable.GetObjectData(SerializationInfo info, StreamingContext context) { }

}

