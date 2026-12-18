namespace Mono.Security.Protocol.Ntlm;

[Token(Token = "0x2000024")]
public class Type2Message : MessageBase
{
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40000A0")]
	private Byte[] _nonce; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40000A1")]
	private string _targetName; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40000A2")]
	private Byte[] _targetInfo; //Field offset: 0x28

	[Token(Token = "0x17000055")]
	public Byte[] Nonce
	{
		[Address(RVA = "0x1106B48", Offset = "0x1106B48", Length = "0x78")]
		[Token(Token = "0x600010D")]
		 get { } //Length: 120
	}

	[Token(Token = "0x17000057")]
	public Byte[] TargetInfo
	{
		[Address(RVA = "0x1106AD0", Offset = "0x1106AD0", Length = "0x78")]
		[Token(Token = "0x600010F")]
		 get { } //Length: 120
	}

	[Token(Token = "0x17000056")]
	public string TargetName
	{
		[Address(RVA = "0x1107BB0", Offset = "0x1107BB0", Length = "0x8")]
		[Token(Token = "0x600010E")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x1107A6C", Offset = "0x1107A6C", Length = "0xA8")]
	[Token(Token = "0x600010B")]
	public Type2Message(Byte[] message) { }

	[Address(RVA = "0x1107BB8", Offset = "0x1107BB8", Length = "0x180")]
	[Token(Token = "0x6000110")]
	protected virtual void Decode(Byte[] message) { }

	[Address(RVA = "0x1107B14", Offset = "0x1107B14", Length = "0x9C")]
	[Token(Token = "0x600010C")]
	protected virtual void Finalize() { }

	[Address(RVA = "0x1106B48", Offset = "0x1106B48", Length = "0x78")]
	[Token(Token = "0x600010D")]
	public Byte[] get_Nonce() { }

	[Address(RVA = "0x1106AD0", Offset = "0x1106AD0", Length = "0x78")]
	[Token(Token = "0x600010F")]
	public Byte[] get_TargetInfo() { }

	[Address(RVA = "0x1107BB0", Offset = "0x1107BB0", Length = "0x8")]
	[Token(Token = "0x600010E")]
	public string get_TargetName() { }

	[Address(RVA = "0x1107D38", Offset = "0x1107D38", Length = "0xB8")]
	[Token(Token = "0x6000111")]
	public virtual Byte[] GetBytes() { }

}

