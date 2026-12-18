namespace CAS;

[Token(Token = "0x2000017")]
public sealed class CASEventWithAdError : MulticastDelegate
{

	[Address(RVA = "0xEBEBD0", Offset = "0xEBEBD0", Length = "0x8C")]
	[Token(Token = "0x6000036")]
	public CASEventWithAdError(object object, IntPtr method) { }

	[Address(RVA = "0xEBEC5C", Offset = "0xEBEC5C", Length = "0x14")]
	[Token(Token = "0x6000037")]
	public override void Invoke(AdError error) { }

}

