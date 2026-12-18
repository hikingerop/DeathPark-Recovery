namespace CAS;

[Token(Token = "0x2000016")]
public sealed class CASEventWithError : MulticastDelegate
{

	[Address(RVA = "0xEBEB20", Offset = "0xEBEB20", Length = "0x9C")]
	[Token(Token = "0x6000034")]
	public CASEventWithError(object object, IntPtr method) { }

	[Address(RVA = "0xEBEBBC", Offset = "0xEBEBBC", Length = "0x14")]
	[Token(Token = "0x6000035")]
	public override void Invoke(string error) { }

}

