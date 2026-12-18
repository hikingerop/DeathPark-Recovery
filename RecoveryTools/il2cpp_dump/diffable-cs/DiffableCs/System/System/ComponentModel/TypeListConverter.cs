namespace System.ComponentModel;

[Token(Token = "0x2000146")]
public abstract class TypeListConverter : TypeConverter
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000523")]
	private readonly Type[] _types; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000524")]
	private StandardValuesCollection _values; //Field offset: 0x18

	[Address(RVA = "0x1726EDC", Offset = "0x1726EDC", Length = "0x28")]
	[Token(Token = "0x60007CC")]
	protected TypeListConverter(Type[] types) { }

	[Address(RVA = "0x1726F04", Offset = "0x1726F04", Length = "0x8C")]
	[Token(Token = "0x60007CD")]
	public virtual bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType) { }

	[Address(RVA = "0x1726F90", Offset = "0x1726F90", Length = "0xB0")]
	[Token(Token = "0x60007CE")]
	public virtual bool CanConvertTo(ITypeDescriptorContext context, Type destinationType) { }

	[Address(RVA = "0x1727040", Offset = "0x1727040", Length = "0xFC")]
	[Token(Token = "0x60007CF")]
	public virtual object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value) { }

	[Address(RVA = "0x172713C", Offset = "0x172713C", Length = "0x190")]
	[Token(Token = "0x60007D0")]
	public virtual object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType) { }

	[Address(RVA = "0x17272CC", Offset = "0x17272CC", Length = "0xBC")]
	[Token(Token = "0x60007D1")]
	public virtual StandardValuesCollection GetStandardValues(ITypeDescriptorContext context) { }

	[Address(RVA = "0x1727388", Offset = "0x1727388", Length = "0x8")]
	[Token(Token = "0x60007D2")]
	public virtual bool GetStandardValuesExclusive(ITypeDescriptorContext context) { }

	[Address(RVA = "0x1727390", Offset = "0x1727390", Length = "0x8")]
	[Token(Token = "0x60007D3")]
	public virtual bool GetStandardValuesSupported(ITypeDescriptorContext context) { }

}

