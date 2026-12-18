namespace System;

[Token(Token = "0x2000093")]
public class UriTypeConverter : TypeConverter
{

	[Address(RVA = "0x16DE39C", Offset = "0x16DE39C", Length = "0x8")]
	[Token(Token = "0x6000282")]
	public UriTypeConverter() { }

	[Address(RVA = "0x16DE3A4", Offset = "0x16DE3A4", Length = "0xB8")]
	[Token(Token = "0x6000283")]
	private bool CanConvert(Type type) { }

	[Address(RVA = "0x16DE45C", Offset = "0x16DE45C", Length = "0x88")]
	[Token(Token = "0x6000284")]
	public virtual bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType) { }

	[Address(RVA = "0x16DE4E4", Offset = "0x16DE4E4", Length = "0x4C")]
	[Token(Token = "0x6000285")]
	public virtual bool CanConvertTo(ITypeDescriptorContext context, Type destinationType) { }

	[Address(RVA = "0x16DE530", Offset = "0x16DE530", Length = "0x188")]
	[Token(Token = "0x6000286")]
	public virtual object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value) { }

	[Address(RVA = "0x16DE6B8", Offset = "0x16DE6B8", Length = "0x1C4")]
	[Token(Token = "0x6000287")]
	public virtual object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType) { }

}

