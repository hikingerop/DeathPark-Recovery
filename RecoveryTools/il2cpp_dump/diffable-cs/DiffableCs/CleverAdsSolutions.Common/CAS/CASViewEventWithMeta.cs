namespace CAS;

[Token(Token = "0x2000013")]
public sealed class CASViewEventWithMeta : MulticastDelegate
{

	[Address(RVA = "0xEBEA08", Offset = "0xEBEA08", Length = "0x104")]
	[Token(Token = "0x600001F")]
	public CASViewEventWithMeta(object object, IntPtr method) { }

	[Address(RVA = "0xEBEB0C", Offset = "0xEBEB0C", Length = "0x14")]
	[Token(Token = "0x6000020")]
	public override void Invoke(IAdView view, AdMetaData data) { }

}

