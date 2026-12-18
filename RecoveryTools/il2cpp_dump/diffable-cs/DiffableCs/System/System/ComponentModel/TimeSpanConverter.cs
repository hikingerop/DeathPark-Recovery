namespace System.ComponentModel;

[Token(Token = "0x2000141")]
public class TimeSpanConverter : TypeConverter
{

	[Address(RVA = "0x17268E0", Offset = "0x17268E0", Length = "0x8")]
	[Token(Token = "0x60007B7")]
	public TimeSpanConverter() { }

	[Address(RVA = "0x17262BC", Offset = "0x17262BC", Length = "0x8C")]
	[Token(Token = "0x60007B3")]
	public virtual bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType) { }

	[Address(RVA = "0x1726348", Offset = "0x1726348", Length = "0xB0")]
	[Token(Token = "0x60007B4")]
	public virtual bool CanConvertTo(ITypeDescriptorContext context, Type destinationType) { }

	[Address(RVA = "0x17263F8", Offset = "0x17263F8", Length = "0x1FC")]
	[Token(Token = "0x60007B5")]
	public virtual object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value) { }

	[Address(RVA = "0x17265F4", Offset = "0x17265F4", Length = "0x2EC")]
	[Token(Token = "0x60007B6")]
	public virtual object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType) { }

}

