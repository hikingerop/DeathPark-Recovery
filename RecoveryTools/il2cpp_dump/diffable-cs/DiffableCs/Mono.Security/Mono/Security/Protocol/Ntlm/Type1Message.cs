namespace Mono.Security.Protocol.Ntlm;

[Token(Token = "0x2000023")]
public class Type1Message : MessageBase
{
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400009E")]
	private string _host; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400009F")]
	private string _domain; //Field offset: 0x20

	[Token(Token = "0x17000053")]
	public string Domain
	{
		[Address(RVA = "0x110761C", Offset = "0x110761C", Length = "0x84")]
		[Token(Token = "0x6000107")]
		 set { } //Length: 132
	}

	[Token(Token = "0x17000054")]
	public string Host
	{
		[Address(RVA = "0x11076A0", Offset = "0x11076A0", Length = "0x84")]
		[Token(Token = "0x6000108")]
		 set { } //Length: 132
	}

	[Address(RVA = "0x1107598", Offset = "0x1107598", Length = "0x84")]
	[Token(Token = "0x6000106")]
	public Type1Message() { }

	[Address(RVA = "0x1107724", Offset = "0x1107724", Length = "0xF0")]
	[Token(Token = "0x6000109")]
	protected virtual void Decode(Byte[] message) { }

	[Address(RVA = "0x1107814", Offset = "0x1107814", Length = "0x258")]
	[Token(Token = "0x600010A")]
	public virtual Byte[] GetBytes() { }

	[Address(RVA = "0x110761C", Offset = "0x110761C", Length = "0x84")]
	[Token(Token = "0x6000107")]
	public void set_Domain(string value) { }

	[Address(RVA = "0x11076A0", Offset = "0x11076A0", Length = "0x84")]
	[Token(Token = "0x6000108")]
	public void set_Host(string value) { }

}

