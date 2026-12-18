namespace System.IO;

[Token(Token = "0x2000624")]
public class DriveNotFoundException : IOException
{

	[Address(RVA = "0x126029C", Offset = "0x126029C", Length = "0x5C")]
	[Token(Token = "0x6002E19")]
	public DriveNotFoundException() { }

	[Address(RVA = "0x12602F8", Offset = "0x12602F8", Length = "0x24")]
	[Token(Token = "0x6002E1A")]
	public DriveNotFoundException(string message) { }

	[Address(RVA = "0x126031C", Offset = "0x126031C", Length = "0x8")]
	[Token(Token = "0x6002E1B")]
	protected DriveNotFoundException(SerializationInfo info, StreamingContext context) { }

}

