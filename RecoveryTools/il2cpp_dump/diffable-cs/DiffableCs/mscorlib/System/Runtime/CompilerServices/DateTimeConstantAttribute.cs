namespace System.Runtime.CompilerServices;

[AttributeUsage(2304, Inherited = False)]
[Token(Token = "0x200044D")]
public sealed class DateTimeConstantAttribute : CustomConstantAttribute
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40011AC")]
	private DateTime _date; //Field offset: 0x10

	[Token(Token = "0x170003F5")]
	public virtual object Value
	{
		[Address(RVA = "0x11DA394", Offset = "0x11DA394", Length = "0x5C")]
		[Token(Token = "0x6002007")]
		 get { } //Length: 92
	}

	[Address(RVA = "0x11DA394", Offset = "0x11DA394", Length = "0x5C")]
	[Token(Token = "0x6002007")]
	public virtual object get_Value() { }

}

