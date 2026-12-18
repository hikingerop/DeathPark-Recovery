namespace System.ComponentModel;

[Token(Token = "0x200013F")]
public class SingleConverter : BaseNumberConverter
{

	[Token(Token = "0x1700018E")]
	internal virtual bool AllowHex
	{
		[Address(RVA = "0x1726028", Offset = "0x1726028", Length = "0x8")]
		[Token(Token = "0x60007AA")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x1700018F")]
	internal virtual Type TargetType
	{
		[Address(RVA = "0x1726030", Offset = "0x1726030", Length = "0x30")]
		[Token(Token = "0x60007AB")]
		internal get { } //Length: 48
	}

	[Address(RVA = "0x17261EC", Offset = "0x17261EC", Length = "0x8")]
	[Token(Token = "0x60007AF")]
	public SingleConverter() { }

	[Address(RVA = "0x1726060", Offset = "0x1726060", Length = "0xB4")]
	[Token(Token = "0x60007AC")]
	internal virtual object FromString(string value, int radix) { }

	[Address(RVA = "0x1726114", Offset = "0x1726114", Length = "0x34")]
	[Token(Token = "0x60007AD")]
	internal virtual object FromString(string value, NumberFormatInfo formatInfo) { }

	[Address(RVA = "0x1726028", Offset = "0x1726028", Length = "0x8")]
	[Token(Token = "0x60007AA")]
	internal virtual bool get_AllowHex() { }

	[Address(RVA = "0x1726030", Offset = "0x1726030", Length = "0x30")]
	[Token(Token = "0x60007AB")]
	internal virtual Type get_TargetType() { }

	[Address(RVA = "0x1726148", Offset = "0x1726148", Length = "0xA4")]
	[Token(Token = "0x60007AE")]
	internal virtual string ToString(object value, NumberFormatInfo formatInfo) { }

}

