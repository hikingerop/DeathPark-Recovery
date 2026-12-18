namespace System.Net;

[Token(Token = "0x200022B")]
public class CookieException : FormatException, ISerializable
{

	[Address(RVA = "0x1771420", Offset = "0x1771420", Length = "0x8")]
	[Token(Token = "0x6000E4A")]
	public CookieException() { }

	[Address(RVA = "0x176A3D0", Offset = "0x176A3D0", Length = "0x8")]
	[Token(Token = "0x6000E4B")]
	internal CookieException(string message) { }

	[Address(RVA = "0x176F594", Offset = "0x176F594", Length = "0x8")]
	[Token(Token = "0x6000E4C")]
	internal CookieException(string message, Exception inner) { }

	[Address(RVA = "0x1771428", Offset = "0x1771428", Length = "0x8")]
	[Token(Token = "0x6000E4D")]
	protected CookieException(SerializationInfo serializationInfo, StreamingContext streamingContext) { }

	[Address(RVA = "0x1771438", Offset = "0x1771438", Length = "0x8")]
	[Token(Token = "0x6000E4F")]
	public virtual void GetObjectData(SerializationInfo serializationInfo, StreamingContext streamingContext) { }

	[Address(RVA = "0x1771430", Offset = "0x1771430", Length = "0x8")]
	[Token(Token = "0x6000E4E")]
	private override void System.Runtime.Serialization.ISerializable.GetObjectData(SerializationInfo serializationInfo, StreamingContext streamingContext) { }

}

