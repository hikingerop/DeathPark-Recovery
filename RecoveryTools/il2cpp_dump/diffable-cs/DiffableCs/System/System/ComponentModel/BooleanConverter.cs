namespace System.ComponentModel;

[Token(Token = "0x200010E")]
public class BooleanConverter : TypeConverter
{
	[Token(Token = "0x40004C3")]
	private static StandardValuesCollection s_values; //Field offset: 0x0

	[Address(RVA = "0x17158F0", Offset = "0x17158F0", Length = "0x8")]
	[Token(Token = "0x600066C")]
	public BooleanConverter() { }

	[Address(RVA = "0x1715548", Offset = "0x1715548", Length = "0x8C")]
	[Token(Token = "0x6000667")]
	public virtual bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType) { }

	[Address(RVA = "0x17155D4", Offset = "0x17155D4", Length = "0x1B8")]
	[Token(Token = "0x6000668")]
	public virtual object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value) { }

	[Address(RVA = "0x171578C", Offset = "0x171578C", Length = "0x154")]
	[Token(Token = "0x6000669")]
	public virtual StandardValuesCollection GetStandardValues(ITypeDescriptorContext context) { }

	[Address(RVA = "0x17158E0", Offset = "0x17158E0", Length = "0x8")]
	[Token(Token = "0x600066A")]
	public virtual bool GetStandardValuesExclusive(ITypeDescriptorContext context) { }

	[Address(RVA = "0x17158E8", Offset = "0x17158E8", Length = "0x8")]
	[Token(Token = "0x600066B")]
	public virtual bool GetStandardValuesSupported(ITypeDescriptorContext context) { }

}

