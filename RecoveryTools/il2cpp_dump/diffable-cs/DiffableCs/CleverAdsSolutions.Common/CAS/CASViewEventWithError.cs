namespace CAS;

[Token(Token = "0x2000012")]
public sealed class CASViewEventWithError : MulticastDelegate
{

	[Address(RVA = "0xEBE8F0", Offset = "0xEBE8F0", Length = "0x104")]
	[Token(Token = "0x600001D")]
	public CASViewEventWithError(object object, IntPtr method) { }

	[Address(RVA = "0xEBE9F4", Offset = "0xEBE9F4", Length = "0x14")]
	[Token(Token = "0x600001E")]
	public override void Invoke(IAdView view, AdError error) { }

}

