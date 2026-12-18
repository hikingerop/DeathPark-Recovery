namespace System.Security.Cryptography;

[ComVisible(True)]
[Token(Token = "0x20002F4")]
public class SignatureDescription
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000C98")]
	private string _strKey; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000C99")]
	private string _strDigest; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000C9A")]
	private string _strFormatter; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000C9B")]
	private string _strDeformatter; //Field offset: 0x28

	[Token(Token = "0x17000288")]
	public string DeformatterAlgorithm
	{
		[Address(RVA = "0x117C048", Offset = "0x117C048", Length = "0x8")]
		[Token(Token = "0x60018B7")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000286")]
	public string DigestAlgorithm
	{
		[Address(RVA = "0x117C038", Offset = "0x117C038", Length = "0x8")]
		[Token(Token = "0x60018B5")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000287")]
	public string FormatterAlgorithm
	{
		[Address(RVA = "0x117C040", Offset = "0x117C040", Length = "0x8")]
		[Token(Token = "0x60018B6")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000285")]
	public string KeyAlgorithm
	{
		[Address(RVA = "0x117C030", Offset = "0x117C030", Length = "0x8")]
		[Token(Token = "0x60018B4")]
		 set { } //Length: 8
	}

	[Address(RVA = "0x117C028", Offset = "0x117C028", Length = "0x8")]
	[Token(Token = "0x60018B3")]
	public SignatureDescription() { }

	[Address(RVA = "0x117C048", Offset = "0x117C048", Length = "0x8")]
	[Token(Token = "0x60018B7")]
	public void set_DeformatterAlgorithm(string value) { }

	[Address(RVA = "0x117C038", Offset = "0x117C038", Length = "0x8")]
	[Token(Token = "0x60018B5")]
	public void set_DigestAlgorithm(string value) { }

	[Address(RVA = "0x117C040", Offset = "0x117C040", Length = "0x8")]
	[Token(Token = "0x60018B6")]
	public void set_FormatterAlgorithm(string value) { }

	[Address(RVA = "0x117C030", Offset = "0x117C030", Length = "0x8")]
	[Token(Token = "0x60018B4")]
	public void set_KeyAlgorithm(string value) { }

}

