namespace System.Net.NetworkInformation;

[Token(Token = "0x200028C")]
internal abstract class CommonUnixIPGlobalProperties : IPGlobalProperties
{

	[Token(Token = "0x170003BF")]
	public virtual string DomainName
	{
		[Address(RVA = "0x16C1F50", Offset = "0x16C1F50", Length = "0x18C")]
		[Token(Token = "0x60010CE")]
		 get { } //Length: 396
	}

	[Address(RVA = "0x16C20DC", Offset = "0x16C20DC", Length = "0x8")]
	[Token(Token = "0x60010CF")]
	protected CommonUnixIPGlobalProperties() { }

	[Address(RVA = "0x16C1F50", Offset = "0x16C1F50", Length = "0x18C")]
	[Token(Token = "0x60010CE")]
	public virtual string get_DomainName() { }

	[Address(RVA = "0x16C1EC4", Offset = "0x16C1EC4", Length = "0x8C")]
	[Token(Token = "0x60010CD")]
	private static int getdomainname(Byte[] name, int len) { }

}

