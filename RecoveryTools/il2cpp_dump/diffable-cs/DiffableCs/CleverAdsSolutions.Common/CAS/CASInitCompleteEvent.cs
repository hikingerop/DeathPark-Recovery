namespace CAS;

[Token(Token = "0x2000019")]
public sealed class CASInitCompleteEvent : MulticastDelegate
{

	[Address(RVA = "0xEBED84", Offset = "0xEBED84", Length = "0x100")]
	[Token(Token = "0x600003A")]
	public CASInitCompleteEvent(object object, IntPtr method) { }

	[Address(RVA = "0xEBEE84", Offset = "0xEBEE84", Length = "0x14")]
	[Token(Token = "0x600003B")]
	public override void Invoke(InitialConfiguration config) { }

}

