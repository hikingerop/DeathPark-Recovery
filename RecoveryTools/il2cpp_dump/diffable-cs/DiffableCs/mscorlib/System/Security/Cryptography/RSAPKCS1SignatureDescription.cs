namespace System.Security.Cryptography;

[Token(Token = "0x20002F5")]
internal abstract class RSAPKCS1SignatureDescription : SignatureDescription
{
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000C9C")]
	private string _hashAlgorithm; //Field offset: 0x30

	[Address(RVA = "0x117C050", Offset = "0x117C050", Length = "0xA4")]
	[Token(Token = "0x60018B8")]
	protected RSAPKCS1SignatureDescription(string hashAlgorithm, string digestAlgorithm) { }

}

