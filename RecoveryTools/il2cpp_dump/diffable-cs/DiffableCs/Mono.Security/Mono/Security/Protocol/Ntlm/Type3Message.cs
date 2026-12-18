namespace Mono.Security.Protocol.Ntlm;

[Token(Token = "0x2000025")]
public class Type3Message : MessageBase
{
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40000A3")]
	private NtlmAuthLevel _level; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40000A4")]
	private Byte[] _challenge; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40000A5")]
	private string _host; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x40000A6")]
	private string _domain; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x40000A7")]
	private string _username; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x40000A8")]
	private string _password; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x40000A9")]
	private Type2Message _type2; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x40000AA")]
	private Byte[] _lm; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x40000AB")]
	private Byte[] _nt; //Field offset: 0x58

	[Token(Token = "0x17000058")]
	public string Domain
	{
		[Address(RVA = "0x11080B8", Offset = "0x11080B8", Length = "0x84")]
		[Token(Token = "0x6000114")]
		 set { } //Length: 132
	}

	[Token(Token = "0x17000059")]
	public string Password
	{
		[Address(RVA = "0x110813C", Offset = "0x110813C", Length = "0x8")]
		[Token(Token = "0x6000115")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700005A")]
	public string Username
	{
		[Address(RVA = "0x1108144", Offset = "0x1108144", Length = "0x8")]
		[Token(Token = "0x6000116")]
		 set { } //Length: 8
	}

	[Address(RVA = "0x1107DF0", Offset = "0x1107DF0", Length = "0x1E8")]
	[Token(Token = "0x6000112")]
	public Type3Message(Type2Message type2) { }

	[Address(RVA = "0x110814C", Offset = "0x110814C", Length = "0x220")]
	[Token(Token = "0x6000117")]
	protected virtual void Decode(Byte[] message) { }

	[Address(RVA = "0x110836C", Offset = "0x110836C", Length = "0x58")]
	[Token(Token = "0x6000118")]
	private string DecodeString(Byte[] buffer, int offset, int len) { }

	[Address(RVA = "0x11083C4", Offset = "0x11083C4", Length = "0x90")]
	[Token(Token = "0x6000119")]
	private Byte[] EncodeString(string text) { }

	[Address(RVA = "0x1107FD8", Offset = "0x1107FD8", Length = "0xE0")]
	[Token(Token = "0x6000113")]
	protected virtual void Finalize() { }

	[Address(RVA = "0x1108454", Offset = "0x1108454", Length = "0x608")]
	[Token(Token = "0x600011A")]
	public virtual Byte[] GetBytes() { }

	[Address(RVA = "0x11080B8", Offset = "0x11080B8", Length = "0x84")]
	[Token(Token = "0x6000114")]
	public void set_Domain(string value) { }

	[Address(RVA = "0x110813C", Offset = "0x110813C", Length = "0x8")]
	[Token(Token = "0x6000115")]
	public void set_Password(string value) { }

	[Address(RVA = "0x1108144", Offset = "0x1108144", Length = "0x8")]
	[Token(Token = "0x6000116")]
	public void set_Username(string value) { }

}

