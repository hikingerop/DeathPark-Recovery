namespace System.ComponentModel;

[Token(Token = "0x2000135")]
public class NullableConverter : TypeConverter
{
	[CompilerGenerated]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000503")]
	private readonly Type <NullableType>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000504")]
	private readonly Type <UnderlyingType>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000505")]
	private readonly TypeConverter <UnderlyingTypeConverter>k__BackingField; //Field offset: 0x20

	[Token(Token = "0x17000173")]
	public Type NullableType
	{
		[Address(RVA = "0x1721C3C", Offset = "0x1721C3C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000749")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000174")]
	public Type UnderlyingType
	{
		[Address(RVA = "0x1721C44", Offset = "0x1721C44", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600074A")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000175")]
	public TypeConverter UnderlyingTypeConverter
	{
		[Address(RVA = "0x1721C4C", Offset = "0x1721C4C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600074B")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x1721290", Offset = "0x1721290", Length = "0x118")]
	[Token(Token = "0x600073C")]
	public NullableConverter(Type type) { }

	[Address(RVA = "0x17213A8", Offset = "0x17213A8", Length = "0xA4")]
	[Token(Token = "0x600073D")]
	public virtual bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType) { }

	[Address(RVA = "0x1721554", Offset = "0x1721554", Length = "0xA4")]
	[Token(Token = "0x600073F")]
	public virtual bool CanConvertTo(ITypeDescriptorContext context, Type destinationType) { }

	[Address(RVA = "0x172144C", Offset = "0x172144C", Length = "0x108")]
	[Token(Token = "0x600073E")]
	public virtual object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value) { }

	[Address(RVA = "0x17215F8", Offset = "0x17215F8", Length = "0x1AC")]
	[Token(Token = "0x6000740")]
	public virtual object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType) { }

	[Address(RVA = "0x17217A4", Offset = "0x17217A4", Length = "0x24")]
	[Token(Token = "0x6000741")]
	public virtual object CreateInstance(ITypeDescriptorContext context, IDictionary propertyValues) { }

	[Address(RVA = "0x1721C3C", Offset = "0x1721C3C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000749")]
	public Type get_NullableType() { }

	[Address(RVA = "0x1721C44", Offset = "0x1721C44", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600074A")]
	public Type get_UnderlyingType() { }

	[Address(RVA = "0x1721C4C", Offset = "0x1721C4C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600074B")]
	public TypeConverter get_UnderlyingTypeConverter() { }

	[Address(RVA = "0x17217C8", Offset = "0x17217C8", Length = "0x24")]
	[Token(Token = "0x6000742")]
	public virtual bool GetCreateInstanceSupported(ITypeDescriptorContext context) { }

	[Address(RVA = "0x17217EC", Offset = "0x17217EC", Length = "0x24")]
	[Token(Token = "0x6000743")]
	public virtual PropertyDescriptorCollection GetProperties(ITypeDescriptorContext context, object value, Attribute[] attributes) { }

	[Address(RVA = "0x1721810", Offset = "0x1721810", Length = "0x24")]
	[Token(Token = "0x6000744")]
	public virtual bool GetPropertiesSupported(ITypeDescriptorContext context) { }

	[Address(RVA = "0x1721834", Offset = "0x1721834", Length = "0x384")]
	[Token(Token = "0x6000745")]
	public virtual StandardValuesCollection GetStandardValues(ITypeDescriptorContext context) { }

	[Address(RVA = "0x1721BB8", Offset = "0x1721BB8", Length = "0x28")]
	[Token(Token = "0x6000746")]
	public virtual bool GetStandardValuesExclusive(ITypeDescriptorContext context) { }

	[Address(RVA = "0x1721BE0", Offset = "0x1721BE0", Length = "0x28")]
	[Token(Token = "0x6000747")]
	public virtual bool GetStandardValuesSupported(ITypeDescriptorContext context) { }

	[Address(RVA = "0x1721C08", Offset = "0x1721C08", Length = "0x34")]
	[Token(Token = "0x6000748")]
	public virtual bool IsValid(ITypeDescriptorContext context, object value) { }

}

