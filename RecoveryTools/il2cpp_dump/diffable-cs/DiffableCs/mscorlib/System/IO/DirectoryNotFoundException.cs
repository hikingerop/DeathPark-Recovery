namespace System.IO;

[Token(Token = "0x200060B")]
public class DirectoryNotFoundException : IOException
{

	[Address(RVA = "0x1256538", Offset = "0x1256538", Length = "0x5C")]
	[Token(Token = "0x6002D26")]
	public DirectoryNotFoundException() { }

	[Address(RVA = "0x1256594", Offset = "0x1256594", Length = "0x24")]
	[Token(Token = "0x6002D27")]
	public DirectoryNotFoundException(string message) { }

	[Address(RVA = "0x12565B8", Offset = "0x12565B8", Length = "0x8")]
	[Token(Token = "0x6002D28")]
	protected DirectoryNotFoundException(SerializationInfo info, StreamingContext context) { }

}

