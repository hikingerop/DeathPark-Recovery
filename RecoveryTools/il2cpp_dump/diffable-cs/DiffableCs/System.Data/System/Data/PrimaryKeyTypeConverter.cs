namespace System.Data;

[Token(Token = "0x2000075")]
internal sealed class PrimaryKeyTypeConverter : ReferenceConverter
{

	[Address(RVA = "0x149C06C", Offset = "0x149C06C", Length = "0xA0")]
	[Token(Token = "0x6000646")]
	public PrimaryKeyTypeConverter() { }

	[Address(RVA = "0x149C114", Offset = "0x149C114", Length = "0x8C")]
	[Token(Token = "0x6000648")]
	public virtual bool CanConvertTo(ITypeDescriptorContext context, Type destinationType) { }

	[Address(RVA = "0x149C1A0", Offset = "0x149C1A0", Length = "0x1A8")]
	[Token(Token = "0x6000649")]
	public virtual object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType) { }

	[Address(RVA = "0x149C10C", Offset = "0x149C10C", Length = "0x8")]
	[Token(Token = "0x6000647")]
	public virtual bool GetPropertiesSupported(ITypeDescriptorContext context) { }

}

