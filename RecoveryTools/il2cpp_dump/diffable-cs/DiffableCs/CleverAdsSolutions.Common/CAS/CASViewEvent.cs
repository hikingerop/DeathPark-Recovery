namespace CAS;

[Token(Token = "0x2000011")]
public sealed class CASViewEvent : MulticastDelegate
{

	[Address(RVA = "0xEBE7DC", Offset = "0xEBE7DC", Length = "0x100")]
	[Token(Token = "0x600001B")]
	public CASViewEvent(object object, IntPtr method) { }

	[Address(RVA = "0xEBE8DC", Offset = "0xEBE8DC", Length = "0x14")]
	[Token(Token = "0x600001C")]
	public override void Invoke(IAdView view) { }

}

