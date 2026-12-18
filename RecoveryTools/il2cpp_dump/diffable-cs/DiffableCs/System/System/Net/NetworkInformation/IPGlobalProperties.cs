namespace System.Net.NetworkInformation;

[Token(Token = "0x2000288")]
public abstract class IPGlobalProperties
{

	[Token(Token = "0x170003BE")]
	public abstract string DomainName
	{
		[Token(Token = "0x60010C8")]
		 get { } //Length: 0
	}

	[Address(RVA = "0x16C1DB0", Offset = "0x16C1DB0", Length = "0x8")]
	[Token(Token = "0x60010C9")]
	protected IPGlobalProperties() { }

	[Token(Token = "0x60010C8")]
	public abstract string get_DomainName() { }

	[Address(RVA = "0x16C1D60", Offset = "0x16C1D60", Length = "0x4")]
	[Token(Token = "0x60010C6")]
	public static IPGlobalProperties GetIPGlobalProperties() { }

	[Address(RVA = "0x16C1DAC", Offset = "0x16C1DAC", Length = "0x4")]
	[Token(Token = "0x60010C7")]
	internal static IPGlobalProperties InternalGetIPGlobalProperties() { }

}

