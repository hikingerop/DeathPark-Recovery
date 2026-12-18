namespace Unity.Properties;

[Token(Token = "0x2000011")]
public sealed class PropertySetter : MulticastDelegate
{

	[Address(RVA = "0x1035568", Offset = "0x1035568", Length = "0xA4")]
	[Token(Token = "0x6000025")]
	public PropertySetter`2(object object, IntPtr method) { }

	[Address(RVA = "0x103560C", Offset = "0x103560C", Length = "0x14")]
	[Token(Token = "0x6000026")]
	public override void Invoke(ref TContainer container, TValue value) { }

}

