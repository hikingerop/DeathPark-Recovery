namespace System.ComponentModel;

[Token(Token = "0x200013A")]
public class ReferenceConverter : TypeConverter
{
	[Token(Token = "0x200013B")]
	private class ReferenceComparer : IComparer
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400051C")]
		private ReferenceConverter _converter; //Field offset: 0x10

		[Address(RVA = "0x1725BB4", Offset = "0x1725BB4", Length = "0x28")]
		[Token(Token = "0x60007A0")]
		public ReferenceComparer(ReferenceConverter converter) { }

		[Address(RVA = "0x1725C54", Offset = "0x1725C54", Length = "0xB8")]
		[Token(Token = "0x60007A1")]
		public override int Compare(object item1, object item2) { }

	}

	[Token(Token = "0x400051A")]
	private static readonly string s_none; //Field offset: 0x0
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400051B")]
	private Type _type; //Field offset: 0x10

	[Address(RVA = "0x1725BF4", Offset = "0x1725BF4", Length = "0x60")]
	[Token(Token = "0x600079F")]
	private static ReferenceConverter() { }

	[Address(RVA = "0x1724CF4", Offset = "0x1724CF4", Length = "0x28")]
	[Token(Token = "0x6000797")]
	public ReferenceConverter(Type type) { }

	[Address(RVA = "0x1724D1C", Offset = "0x1724D1C", Length = "0x90")]
	[Token(Token = "0x6000798")]
	public virtual bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType) { }

	[Address(RVA = "0x1724DAC", Offset = "0x1724DAC", Length = "0x328")]
	[Token(Token = "0x6000799")]
	public virtual object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value) { }

	[Address(RVA = "0x17250D4", Offset = "0x17250D4", Length = "0x41C")]
	[Token(Token = "0x600079A")]
	public virtual object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType) { }

	[Address(RVA = "0x17254F0", Offset = "0x17254F0", Length = "0x6C4")]
	[Token(Token = "0x600079B")]
	public virtual StandardValuesCollection GetStandardValues(ITypeDescriptorContext context) { }

	[Address(RVA = "0x1725BDC", Offset = "0x1725BDC", Length = "0x8")]
	[Token(Token = "0x600079C")]
	public virtual bool GetStandardValuesExclusive(ITypeDescriptorContext context) { }

	[Address(RVA = "0x1725BE4", Offset = "0x1725BE4", Length = "0x8")]
	[Token(Token = "0x600079D")]
	public virtual bool GetStandardValuesSupported(ITypeDescriptorContext context) { }

	[Address(RVA = "0x1725BEC", Offset = "0x1725BEC", Length = "0x8")]
	[Token(Token = "0x600079E")]
	protected override bool IsValueAllowed(ITypeDescriptorContext context, object value) { }

}

