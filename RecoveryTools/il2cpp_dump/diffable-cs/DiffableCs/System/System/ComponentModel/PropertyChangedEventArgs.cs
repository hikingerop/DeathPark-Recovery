namespace System.ComponentModel;

[Token(Token = "0x200014D")]
public class PropertyChangedEventArgs : EventArgs
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000525")]
	private readonly string _propertyName; //Field offset: 0x10

	[Address(RVA = "0x172786C", Offset = "0x172786C", Length = "0x6C")]
	[Token(Token = "0x60007E8")]
	public PropertyChangedEventArgs(string propertyName) { }

}

