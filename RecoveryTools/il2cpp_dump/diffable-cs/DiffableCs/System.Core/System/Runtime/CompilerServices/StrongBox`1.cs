namespace System.Runtime.CompilerServices;

[Token(Token = "0x2000254")]
public class StrongBox : IStrongBox
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000432")]
	public T Value; //Field offset: 0x0

	[Token(Token = "0x17000256")]
	private override object System.Runtime.CompilerServices.IStrongBox.Value
	{
		[Address(RVA = "0x105D634", Offset = "0x105D634", Length = "0x9C")]
		[Token(Token = "0x6000B7A")]
		private get { } //Length: 156
		[Address(RVA = "0x105D6D0", Offset = "0x105D6D0", Length = "0xC4")]
		[Token(Token = "0x6000B7B")]
		private set { } //Length: 196
	}

	[Address(RVA = "0x105D560", Offset = "0x105D560", Length = "0x8")]
	[Token(Token = "0x6000B78")]
	public StrongBox`1() { }

	[Address(RVA = "0x105D568", Offset = "0x105D568", Length = "0xCC")]
	[Token(Token = "0x6000B79")]
	public StrongBox`1(T value) { }

	[Address(RVA = "0x105D634", Offset = "0x105D634", Length = "0x9C")]
	[Token(Token = "0x6000B7A")]
	private override object System.Runtime.CompilerServices.IStrongBox.get_Value() { }

	[Address(RVA = "0x105D6D0", Offset = "0x105D6D0", Length = "0xC4")]
	[Token(Token = "0x6000B7B")]
	private override void System.Runtime.CompilerServices.IStrongBox.set_Value(object value) { }

}

