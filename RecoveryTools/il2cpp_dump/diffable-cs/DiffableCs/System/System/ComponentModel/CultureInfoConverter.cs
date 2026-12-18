namespace System.ComponentModel;

[Token(Token = "0x2000114")]
public class CultureInfoConverter : TypeConverter
{
	[Token(Token = "0x2000115")]
	private class CultureComparer : IComparer
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40004CC")]
		private CultureInfoConverter _converter; //Field offset: 0x10

		[Address(RVA = "0x1717000", Offset = "0x1717000", Length = "0x28")]
		[Token(Token = "0x6000685")]
		public CultureComparer(CultureInfoConverter cultureConverter) { }

		[Address(RVA = "0x1717040", Offset = "0x1717040", Length = "0x16C")]
		[Token(Token = "0x6000686")]
		public override int Compare(object item1, object item2) { }

	}

	[Token(Token = "0x2000116")]
	private static class CultureInfoMapper
	{
		[Token(Token = "0x40004CD")]
		private static readonly Dictionary<String, String> s_cultureInfoNameMap; //Field offset: 0x0

		[Address(RVA = "0x171B28C", Offset = "0x171B28C", Length = "0x4C")]
		[Token(Token = "0x6000689")]
		private static CultureInfoMapper() { }

		[Address(RVA = "0x17171AC", Offset = "0x17171AC", Length = "0x40E0")]
		[Token(Token = "0x6000687")]
		private static Dictionary<String, String> CreateMap() { }

		[Address(RVA = "0x1716924", Offset = "0x1716924", Length = "0xA0")]
		[Token(Token = "0x6000688")]
		public static string GetCultureInfoName(string cultureInfoDisplayName) { }

	}

	[Token(Token = "0x40004CB")]
	private const string DefaultInvariantCultureString = "(Default)"; //Field offset: 0x0
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40004CA")]
	private StandardValuesCollection _values; //Field offset: 0x10

	[Token(Token = "0x1700014D")]
	private string DefaultCultureString
	{
		[Address(RVA = "0x1715ECC", Offset = "0x1715ECC", Length = "0x40")]
		[Token(Token = "0x600067B")]
		private get { } //Length: 64
	}

	[Address(RVA = "0x1717038", Offset = "0x1717038", Length = "0x8")]
	[Token(Token = "0x6000684")]
	public CultureInfoConverter() { }

	[Address(RVA = "0x1715F2C", Offset = "0x1715F2C", Length = "0x8C")]
	[Token(Token = "0x600067D")]
	public virtual bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType) { }

	[Address(RVA = "0x1715FB8", Offset = "0x1715FB8", Length = "0xB0")]
	[Token(Token = "0x600067E")]
	public virtual bool CanConvertTo(ITypeDescriptorContext context, Type destinationType) { }

	[Address(RVA = "0x1716068", Offset = "0x1716068", Length = "0x8BC")]
	[Token(Token = "0x600067F")]
	public virtual object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value) { }

	[Address(RVA = "0x17169C4", Offset = "0x17169C4", Length = "0x458")]
	[Token(Token = "0x6000680")]
	public virtual object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType) { }

	[Address(RVA = "0x1715ECC", Offset = "0x1715ECC", Length = "0x40")]
	[Token(Token = "0x600067B")]
	private string get_DefaultCultureString() { }

	[Address(RVA = "0x1715F0C", Offset = "0x1715F0C", Length = "0x20")]
	[Token(Token = "0x600067C")]
	protected override string GetCultureName(CultureInfo culture) { }

	[Address(RVA = "0x1716E1C", Offset = "0x1716E1C", Length = "0x1E4")]
	[Token(Token = "0x6000681")]
	public virtual StandardValuesCollection GetStandardValues(ITypeDescriptorContext context) { }

	[Address(RVA = "0x1717028", Offset = "0x1717028", Length = "0x8")]
	[Token(Token = "0x6000682")]
	public virtual bool GetStandardValuesExclusive(ITypeDescriptorContext context) { }

	[Address(RVA = "0x1717030", Offset = "0x1717030", Length = "0x8")]
	[Token(Token = "0x6000683")]
	public virtual bool GetStandardValuesSupported(ITypeDescriptorContext context) { }

}

