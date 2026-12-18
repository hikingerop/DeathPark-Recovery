namespace System.Security.Cryptography.X509Certificates;

[Token(Token = "0x20000EE")]
public struct X509ChainStatus
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000479")]
	private X509ChainStatusFlags status; //Field offset: 0x0
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x400047A")]
	private string info; //Field offset: 0x8

	[Token(Token = "0x17000122")]
	public X509ChainStatusFlags Status
	{
		[Address(RVA = "0x170EFF4", Offset = "0x170EFF4", Length = "0x8")]
		[Token(Token = "0x60005C4")]
		 get { } //Length: 8
		[Address(RVA = "0x170EFFC", Offset = "0x170EFFC", Length = "0x8")]
		[Token(Token = "0x60005C5")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000123")]
	public string StatusInformation
	{
		[Address(RVA = "0x170F004", Offset = "0x170F004", Length = "0x8")]
		[Token(Token = "0x60005C6")]
		 set { } //Length: 8
	}

	[Address(RVA = "0x170C7A4", Offset = "0x170C7A4", Length = "0x20")]
	[Token(Token = "0x60005C3")]
	internal X509ChainStatus(X509ChainStatusFlags flag) { }

	[Address(RVA = "0x170EFF4", Offset = "0x170EFF4", Length = "0x8")]
	[Token(Token = "0x60005C4")]
	public X509ChainStatusFlags get_Status() { }

	[Address(RVA = "0x170B280", Offset = "0x170B280", Length = "0x184")]
	[Token(Token = "0x60005C7")]
	internal static string GetInformation(X509ChainStatusFlags flags) { }

	[Address(RVA = "0x170EFFC", Offset = "0x170EFFC", Length = "0x8")]
	[Token(Token = "0x60005C5")]
	public void set_Status(X509ChainStatusFlags value) { }

	[Address(RVA = "0x170F004", Offset = "0x170F004", Length = "0x8")]
	[Token(Token = "0x60005C6")]
	public void set_StatusInformation(string value) { }

}

