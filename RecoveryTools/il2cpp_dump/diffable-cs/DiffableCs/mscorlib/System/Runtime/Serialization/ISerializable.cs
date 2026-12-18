namespace System.Runtime.Serialization;

[Token(Token = "0x20003AC")]
public interface ISerializable
{

	[Token(Token = "0x6001CD8")]
	public void GetObjectData(SerializationInfo info, StreamingContext context) { }

}

