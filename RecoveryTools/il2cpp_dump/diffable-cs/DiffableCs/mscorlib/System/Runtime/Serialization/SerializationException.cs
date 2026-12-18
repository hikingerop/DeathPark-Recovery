namespace System.Runtime.Serialization;

[Token(Token = "0x20003AD")]
public class SerializationException : SystemException
{
	[Token(Token = "0x4000E7F")]
	private static string s_nullMessage; //Field offset: 0x0

	[Address(RVA = "0x11B7748", Offset = "0x11B7748", Length = "0x60")]
	[Token(Token = "0x6001CDD")]
	private static SerializationException() { }

	[Address(RVA = "0x11B7684", Offset = "0x11B7684", Length = "0x74")]
	[Token(Token = "0x6001CD9")]
	public SerializationException() { }

	[Address(RVA = "0x11B76F8", Offset = "0x11B76F8", Length = "0x24")]
	[Token(Token = "0x6001CDA")]
	public SerializationException(string message) { }

	[Address(RVA = "0x11B771C", Offset = "0x11B771C", Length = "0x24")]
	[Token(Token = "0x6001CDB")]
	public SerializationException(string message, Exception innerException) { }

	[Address(RVA = "0x11B7740", Offset = "0x11B7740", Length = "0x8")]
	[Token(Token = "0x6001CDC")]
	protected SerializationException(SerializationInfo info, StreamingContext context) { }

}

