namespace System;

[Token(Token = "0x200007E")]
public class UriFormatException : FormatException, ISerializable
{

	[Address(RVA = "0x16DA51C", Offset = "0x16DA51C", Length = "0x8")]
	[Token(Token = "0x6000238")]
	public UriFormatException() { }

	[Address(RVA = "0x16D87B8", Offset = "0x16D87B8", Length = "0x8")]
	[Token(Token = "0x6000239")]
	public UriFormatException(string textString) { }

	[Address(RVA = "0x16DA524", Offset = "0x16DA524", Length = "0x8")]
	[Token(Token = "0x600023A")]
	protected UriFormatException(SerializationInfo serializationInfo, StreamingContext streamingContext) { }

	[Address(RVA = "0x16DA52C", Offset = "0x16DA52C", Length = "0x8")]
	[Token(Token = "0x600023B")]
	private override void System.Runtime.Serialization.ISerializable.GetObjectData(SerializationInfo serializationInfo, StreamingContext streamingContext) { }

}

