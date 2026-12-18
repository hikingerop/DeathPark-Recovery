namespace System.Data;

[Token(Token = "0x2000082")]
internal sealed class RelationshipConverter : ExpandableObjectConverter
{

	[Address(RVA = "0x149D6A4", Offset = "0x149D6A4", Length = "0x8")]
	[Token(Token = "0x60006B7")]
	public RelationshipConverter() { }

	[Address(RVA = "0x149D6AC", Offset = "0x149D6AC", Length = "0xB0")]
	[Token(Token = "0x60006B8")]
	public virtual bool CanConvertTo(ITypeDescriptorContext context, Type destinationType) { }

	[Address(RVA = "0x149D75C", Offset = "0x149D75C", Length = "0xA94")]
	[Token(Token = "0x60006B9")]
	public virtual object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType) { }

}

