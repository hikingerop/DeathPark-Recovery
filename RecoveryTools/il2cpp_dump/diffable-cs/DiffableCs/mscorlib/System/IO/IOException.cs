namespace System.IO;

[Token(Token = "0x2000614")]
public class IOException : SystemException
{

	[Address(RVA = "0x1257198", Offset = "0x1257198", Length = "0x5C")]
	[Token(Token = "0x6002D43")]
	public IOException() { }

	[Address(RVA = "0x1256228", Offset = "0x1256228", Length = "0x24")]
	[Token(Token = "0x6002D44")]
	public IOException(string message) { }

	[Address(RVA = "0x12571F4", Offset = "0x12571F4", Length = "0x28")]
	[Token(Token = "0x6002D45")]
	public IOException(string message, int hresult) { }

	[Address(RVA = "0x125721C", Offset = "0x125721C", Length = "0x24")]
	[Token(Token = "0x6002D46")]
	public IOException(string message, Exception innerException) { }

	[Address(RVA = "0x12565C0", Offset = "0x12565C0", Length = "0x8")]
	[Token(Token = "0x6002D47")]
	protected IOException(SerializationInfo info, StreamingContext context) { }

}

