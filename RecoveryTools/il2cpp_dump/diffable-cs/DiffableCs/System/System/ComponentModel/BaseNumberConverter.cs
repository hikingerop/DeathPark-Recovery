namespace System.ComponentModel;

[Token(Token = "0x200010D")]
public abstract class BaseNumberConverter : TypeConverter
{

	[Token(Token = "0x17000148")]
	internal override bool AllowHex
	{
		[Address(RVA = "0x1714E24", Offset = "0x1714E24", Length = "0x8")]
		[Token(Token = "0x600065E")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x17000149")]
	internal abstract Type TargetType
	{
		[Token(Token = "0x600065F")]
		internal get { } //Length: 0
	}

	[Address(RVA = "0x1714E1C", Offset = "0x1714E1C", Length = "0x8")]
	[Token(Token = "0x600065D")]
	internal BaseNumberConverter() { }

	[Address(RVA = "0x1714E2C", Offset = "0x1714E2C", Length = "0x8C")]
	[Token(Token = "0x6000663")]
	public virtual bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType) { }

	[Address(RVA = "0x1715510", Offset = "0x1715510", Length = "0x38")]
	[Token(Token = "0x6000666")]
	public virtual bool CanConvertTo(ITypeDescriptorContext context, Type destinationType) { }

	[Address(RVA = "0x1714EB8", Offset = "0x1714EB8", Length = "0x3D8")]
	[Token(Token = "0x6000664")]
	public virtual object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value) { }

	[Address(RVA = "0x1715290", Offset = "0x1715290", Length = "0x280")]
	[Token(Token = "0x6000665")]
	public virtual object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType) { }

	[Token(Token = "0x6000660")]
	internal abstract object FromString(string value, int radix) { }

	[Token(Token = "0x6000661")]
	internal abstract object FromString(string value, NumberFormatInfo formatInfo) { }

	[Address(RVA = "0x1714E24", Offset = "0x1714E24", Length = "0x8")]
	[Token(Token = "0x600065E")]
	internal override bool get_AllowHex() { }

	[Token(Token = "0x600065F")]
	internal abstract Type get_TargetType() { }

	[Token(Token = "0x6000662")]
	internal abstract string ToString(object value, NumberFormatInfo formatInfo) { }

}

