namespace System.Data;

[Token(Token = "0x2000016")]
public class VersionNotFoundException : DataException
{

	[Address(RVA = "0x145825C", Offset = "0x145825C", Length = "0x8")]
	[Token(Token = "0x60000BE")]
	protected VersionNotFoundException(SerializationInfo info, StreamingContext context) { }

	[Address(RVA = "0x1458264", Offset = "0x1458264", Length = "0x5C")]
	[Token(Token = "0x60000BF")]
	public VersionNotFoundException() { }

	[Address(RVA = "0x14582C0", Offset = "0x14582C0", Length = "0x24")]
	[Token(Token = "0x60000C0")]
	public VersionNotFoundException(string s) { }

}

