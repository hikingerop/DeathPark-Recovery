namespace System.Net.NetworkInformation;

[Token(Token = "0x200028E")]
internal sealed class UnixNoLibCIPGlobalProperties : UnixIPGlobalProperties
{

	[Token(Token = "0x170003C0")]
	public virtual string DomainName
	{
		[Address(RVA = "0x16C20EC", Offset = "0x16C20EC", Length = "0x18")]
		[Token(Token = "0x60010D1")]
		 get { } //Length: 24
	}

	[Address(RVA = "0x16C2104", Offset = "0x16C2104", Length = "0x8")]
	[Token(Token = "0x60010D2")]
	public UnixNoLibCIPGlobalProperties() { }

	[Address(RVA = "0x16C20EC", Offset = "0x16C20EC", Length = "0x18")]
	[Token(Token = "0x60010D1")]
	public virtual string get_DomainName() { }

}

