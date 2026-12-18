namespace Unity.Properties;

[Token(Token = "0x2000010")]
public sealed class PropertyGetter : MulticastDelegate
{

	[Address(RVA = "0x10354B4", Offset = "0x10354B4", Length = "0xA0")]
	[Token(Token = "0x6000023")]
	public PropertyGetter`2(object object, IntPtr method) { }

	[Address(RVA = "0x1035554", Offset = "0x1035554", Length = "0x14")]
	[Token(Token = "0x6000024")]
	public override TValue Invoke(ref TContainer container) { }

}

