namespace System.Runtime.CompilerServices;

[AttributeUsage(2304, Inherited = False)]
[Token(Token = "0x200044E")]
public sealed class DecimalConstantAttribute : Attribute
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40011AD")]
	private decimal _dec; //Field offset: 0x10

	[Token(Token = "0x170003F6")]
	public decimal Value
	{
		[Address(RVA = "0x11DA48C", Offset = "0x11DA48C", Length = "0xC")]
		[Token(Token = "0x6002009")]
		 get { } //Length: 12
	}

	[Address(RVA = "0x11DA3F0", Offset = "0x11DA3F0", Length = "0x9C")]
	[CLSCompliant(False)]
	[Token(Token = "0x6002008")]
	public DecimalConstantAttribute(byte scale, byte sign, uint hi, uint mid, uint low) { }

	[Address(RVA = "0x11DA48C", Offset = "0x11DA48C", Length = "0xC")]
	[Token(Token = "0x6002009")]
	public decimal get_Value() { }

}

