namespace CAS;

[Token(Token = "0x2000018")]
public sealed class CASEventWithMeta : MulticastDelegate
{

	[Address(RVA = "0xEBEC70", Offset = "0xEBEC70", Length = "0x100")]
	[Token(Token = "0x6000038")]
	public CASEventWithMeta(object object, IntPtr method) { }

	[Address(RVA = "0xEBED70", Offset = "0xEBED70", Length = "0x14")]
	[Token(Token = "0x6000039")]
	public override void Invoke(AdMetaData meta) { }

}

