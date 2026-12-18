namespace System.Security.Cryptography;

[ComVisible(True)]
[Token(Token = "0x20002D3")]
public class DSASignatureFormatter : AsymmetricSignatureFormatter
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000C3C")]
	private string _oid; //Field offset: 0x10

	[Address(RVA = "0x117040C", Offset = "0x117040C", Length = "0x80")]
	[Token(Token = "0x60017E1")]
	public DSASignatureFormatter() { }

}

