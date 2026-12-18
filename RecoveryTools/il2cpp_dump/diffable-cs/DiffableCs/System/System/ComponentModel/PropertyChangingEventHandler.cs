namespace System.ComponentModel;

[Token(Token = "0x2000150")]
public sealed class PropertyChangingEventHandler : MulticastDelegate
{

	[Address(RVA = "0x1727A5C", Offset = "0x1727A5C", Length = "0x104")]
	[Token(Token = "0x60007EC")]
	public PropertyChangingEventHandler(object object, IntPtr method) { }

	[Address(RVA = "0x1727B60", Offset = "0x1727B60", Length = "0x14")]
	[Token(Token = "0x60007ED")]
	public override void Invoke(object sender, PropertyChangingEventArgs e) { }

}

