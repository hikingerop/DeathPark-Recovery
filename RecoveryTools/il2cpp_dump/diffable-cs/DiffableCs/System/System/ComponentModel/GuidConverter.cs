namespace System.ComponentModel;

[Token(Token = "0x2000127")]
public class GuidConverter : TypeConverter
{

	[Address(RVA = "0x172022C", Offset = "0x172022C", Length = "0x8")]
	[Token(Token = "0x600070A")]
	public GuidConverter() { }

	[Address(RVA = "0x171FD1C", Offset = "0x171FD1C", Length = "0x8C")]
	[Token(Token = "0x6000706")]
	public virtual bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType) { }

	[Address(RVA = "0x171FDA8", Offset = "0x171FDA8", Length = "0xB0")]
	[Token(Token = "0x6000707")]
	public virtual bool CanConvertTo(ITypeDescriptorContext context, Type destinationType) { }

	[Address(RVA = "0x171FE58", Offset = "0x171FE58", Length = "0xD4")]
	[Token(Token = "0x6000708")]
	public virtual object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value) { }

	[Address(RVA = "0x171FF2C", Offset = "0x171FF2C", Length = "0x300")]
	[Token(Token = "0x6000709")]
	public virtual object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType) { }

}

