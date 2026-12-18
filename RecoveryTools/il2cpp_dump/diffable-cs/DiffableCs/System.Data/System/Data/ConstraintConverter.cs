namespace System.Data;

[Token(Token = "0x200002A")]
internal sealed class ConstraintConverter : ExpandableObjectConverter
{

	[Address(RVA = "0x14713DC", Offset = "0x14713DC", Length = "0x8")]
	[Token(Token = "0x6000366")]
	public ConstraintConverter() { }

	[Address(RVA = "0x14713E4", Offset = "0x14713E4", Length = "0xB0")]
	[Token(Token = "0x6000367")]
	public virtual bool CanConvertTo(ITypeDescriptorContext context, Type destinationType) { }

	[Address(RVA = "0x1471494", Offset = "0x1471494", Length = "0x944")]
	[Token(Token = "0x6000368")]
	public virtual object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType) { }

}

