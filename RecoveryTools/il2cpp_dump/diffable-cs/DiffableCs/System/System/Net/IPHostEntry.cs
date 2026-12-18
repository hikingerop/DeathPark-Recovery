namespace System.Net;

[Token(Token = "0x20001F3")]
public class IPHostEntry
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40007C8")]
	private string hostName; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40007C9")]
	private String[] aliases; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40007CA")]
	private IPAddress[] addressList; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40007CB")]
	internal bool isTrustedHost; //Field offset: 0x28

	[Token(Token = "0x170002B9")]
	public IPAddress[] AddressList
	{
		[Address(RVA = "0x175E834", Offset = "0x175E834", Length = "0x8")]
		[Token(Token = "0x6000CFB")]
		 get { } //Length: 8
		[Address(RVA = "0x175E83C", Offset = "0x175E83C", Length = "0x8")]
		[Token(Token = "0x6000CFC")]
		 set { } //Length: 8
	}

	[Token(Token = "0x170002B8")]
	public String[] Aliases
	{
		[Address(RVA = "0x175E82C", Offset = "0x175E82C", Length = "0x8")]
		[Token(Token = "0x6000CFA")]
		 set { } //Length: 8
	}

	[Token(Token = "0x170002B7")]
	public string HostName
	{
		[Address(RVA = "0x175E81C", Offset = "0x175E81C", Length = "0x8")]
		[Token(Token = "0x6000CF8")]
		 get { } //Length: 8
		[Address(RVA = "0x175E824", Offset = "0x175E824", Length = "0x8")]
		[Token(Token = "0x6000CF9")]
		 set { } //Length: 8
	}

	[Address(RVA = "0x175E844", Offset = "0x175E844", Length = "0x10")]
	[Token(Token = "0x6000CFD")]
	public IPHostEntry() { }

	[Address(RVA = "0x175E834", Offset = "0x175E834", Length = "0x8")]
	[Token(Token = "0x6000CFB")]
	public IPAddress[] get_AddressList() { }

	[Address(RVA = "0x175E81C", Offset = "0x175E81C", Length = "0x8")]
	[Token(Token = "0x6000CF8")]
	public string get_HostName() { }

	[Address(RVA = "0x175E83C", Offset = "0x175E83C", Length = "0x8")]
	[Token(Token = "0x6000CFC")]
	public void set_AddressList(IPAddress[] value) { }

	[Address(RVA = "0x175E82C", Offset = "0x175E82C", Length = "0x8")]
	[Token(Token = "0x6000CFA")]
	public void set_Aliases(String[] value) { }

	[Address(RVA = "0x175E824", Offset = "0x175E824", Length = "0x8")]
	[Token(Token = "0x6000CF9")]
	public void set_HostName(string value) { }

}

