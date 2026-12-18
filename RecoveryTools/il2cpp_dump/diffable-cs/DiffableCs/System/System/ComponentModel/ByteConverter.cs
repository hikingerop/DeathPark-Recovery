namespace System.ComponentModel;

[Token(Token = "0x200010F")]
public class ByteConverter : BaseNumberConverter
{

	[Token(Token = "0x1700014A")]
	internal virtual Type TargetType
	{
		[Address(RVA = "0x17158F8", Offset = "0x17158F8", Length = "0x30")]
		[Token(Token = "0x600066D")]
		internal get { } //Length: 48
	}

	[Address(RVA = "0x1715A8C", Offset = "0x1715A8C", Length = "0x8")]
	[Token(Token = "0x6000671")]
	public ByteConverter() { }

	[Address(RVA = "0x1715928", Offset = "0x1715928", Length = "0x88")]
	[Token(Token = "0x600066E")]
	internal virtual object FromString(string value, int radix) { }

	[Address(RVA = "0x17159B0", Offset = "0x17159B0", Length = "0x38")]
	[Token(Token = "0x600066F")]
	internal virtual object FromString(string value, NumberFormatInfo formatInfo) { }

	[Address(RVA = "0x17158F8", Offset = "0x17158F8", Length = "0x30")]
	[Token(Token = "0x600066D")]
	internal virtual Type get_TargetType() { }

	[Address(RVA = "0x17159E8", Offset = "0x17159E8", Length = "0xA4")]
	[Token(Token = "0x6000670")]
	internal virtual string ToString(object value, NumberFormatInfo formatInfo) { }

}

