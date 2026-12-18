namespace System.ComponentModel;

[Token(Token = "0x200014F")]
public class PropertyChangingEventArgs : EventArgs
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000526")]
	private readonly string _propertyName; //Field offset: 0x10

	[Address(RVA = "0x17279F0", Offset = "0x17279F0", Length = "0x6C")]
	[Token(Token = "0x60007EB")]
	public PropertyChangingEventArgs(string propertyName) { }

}

