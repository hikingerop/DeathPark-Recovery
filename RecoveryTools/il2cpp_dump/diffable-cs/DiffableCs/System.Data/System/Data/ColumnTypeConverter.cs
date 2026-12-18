namespace System.Data;

[Token(Token = "0x2000026")]
internal sealed class ColumnTypeConverter : TypeConverter
{
	[Token(Token = "0x40000E9")]
	private static readonly Type[] s_types; //Field offset: 0x0
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40000EA")]
	private StandardValuesCollection _values; //Field offset: 0x10

	[Address(RVA = "0x146E480", Offset = "0x146E480", Length = "0xA20")]
	[Token(Token = "0x6000320")]
	private static ColumnTypeConverter() { }

	[Address(RVA = "0x146DBA4", Offset = "0x146DBA4", Length = "0x8")]
	[Token(Token = "0x6000318")]
	public ColumnTypeConverter() { }

	[Address(RVA = "0x146E0F8", Offset = "0x146E0F8", Length = "0x8C")]
	[Token(Token = "0x600031B")]
	public virtual bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType) { }

	[Address(RVA = "0x146DBAC", Offset = "0x146DBAC", Length = "0xB0")]
	[Token(Token = "0x6000319")]
	public virtual bool CanConvertTo(ITypeDescriptorContext context, Type destinationType) { }

	[Address(RVA = "0x146E184", Offset = "0x146E184", Length = "0x1D8")]
	[Token(Token = "0x600031C")]
	public virtual object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value) { }

	[Address(RVA = "0x146DC5C", Offset = "0x146DC5C", Length = "0x49C")]
	[Token(Token = "0x600031A")]
	public virtual object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType) { }

	[Address(RVA = "0x146E35C", Offset = "0x146E35C", Length = "0x114")]
	[Token(Token = "0x600031D")]
	public virtual StandardValuesCollection GetStandardValues(ITypeDescriptorContext context) { }

	[Address(RVA = "0x146E470", Offset = "0x146E470", Length = "0x8")]
	[Token(Token = "0x600031E")]
	public virtual bool GetStandardValuesExclusive(ITypeDescriptorContext context) { }

	[Address(RVA = "0x146E478", Offset = "0x146E478", Length = "0x8")]
	[Token(Token = "0x600031F")]
	public virtual bool GetStandardValuesSupported(ITypeDescriptorContext context) { }

}

