namespace System.Net;

[Token(Token = "0x20001FC")]
public class NetworkCredential : ICredentials
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40007D9")]
	private string m_domain; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40007DA")]
	private string m_userName; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40007DB")]
	private SecureString m_password; //Field offset: 0x20

	[Token(Token = "0x170002C4")]
	public string Domain
	{
		[Address(RVA = "0x1755F7C", Offset = "0x1755F7C", Length = "0x8")]
		[Token(Token = "0x6000D19")]
		 get { } //Length: 8
		[Address(RVA = "0x175F38C", Offset = "0x175F38C", Length = "0x20")]
		[Token(Token = "0x6000D1A")]
		 set { } //Length: 32
	}

	[Token(Token = "0x170002C3")]
	public string Password
	{
		[Address(RVA = "0x1755F84", Offset = "0x1755F84", Length = "0xC")]
		[Token(Token = "0x6000D17")]
		 get { } //Length: 12
		[Address(RVA = "0x175F36C", Offset = "0x175F36C", Length = "0x20")]
		[Token(Token = "0x6000D18")]
		 set { } //Length: 32
	}

	[Token(Token = "0x170002C2")]
	public string UserName
	{
		[Address(RVA = "0x1755F74", Offset = "0x1755F74", Length = "0x8")]
		[Token(Token = "0x6000D15")]
		 get { } //Length: 8
		[Address(RVA = "0x175F34C", Offset = "0x175F34C", Length = "0x20")]
		[Token(Token = "0x6000D16")]
		 set { } //Length: 32
	}

	[Address(RVA = "0x1759300", Offset = "0x1759300", Length = "0x18")]
	[Token(Token = "0x6000D13")]
	public NetworkCredential(string userName, string password) { }

	[Address(RVA = "0x175D904", Offset = "0x175D904", Length = "0x7C")]
	[Token(Token = "0x6000D14")]
	public NetworkCredential(string userName, string password, string domain) { }

	[Address(RVA = "0x1755F7C", Offset = "0x1755F7C", Length = "0x8")]
	[Token(Token = "0x6000D19")]
	public string get_Domain() { }

	[Address(RVA = "0x1755F84", Offset = "0x1755F84", Length = "0xC")]
	[Token(Token = "0x6000D17")]
	public string get_Password() { }

	[Address(RVA = "0x1755F74", Offset = "0x1755F74", Length = "0x8")]
	[Token(Token = "0x6000D15")]
	public string get_UserName() { }

	[Address(RVA = "0x175F3C8", Offset = "0x175F3C8", Length = "0x4")]
	[Token(Token = "0x6000D1E")]
	public override NetworkCredential GetCredential(Uri uri, string authType) { }

	[Address(RVA = "0x175F3C0", Offset = "0x175F3C0", Length = "0x8")]
	[Token(Token = "0x6000D1D")]
	internal string InternalGetDomain() { }

	[Address(RVA = "0x175F3AC", Offset = "0x175F3AC", Length = "0xC")]
	[Token(Token = "0x6000D1C")]
	internal string InternalGetPassword() { }

	[Address(RVA = "0x175F3B8", Offset = "0x175F3B8", Length = "0x8")]
	[Token(Token = "0x6000D1B")]
	internal string InternalGetUserName() { }

	[Address(RVA = "0x175F38C", Offset = "0x175F38C", Length = "0x20")]
	[Token(Token = "0x6000D1A")]
	public void set_Domain(string value) { }

	[Address(RVA = "0x175F36C", Offset = "0x175F36C", Length = "0x20")]
	[Token(Token = "0x6000D18")]
	public void set_Password(string value) { }

	[Address(RVA = "0x175F34C", Offset = "0x175F34C", Length = "0x20")]
	[Token(Token = "0x6000D16")]
	public void set_UserName(string value) { }

}

