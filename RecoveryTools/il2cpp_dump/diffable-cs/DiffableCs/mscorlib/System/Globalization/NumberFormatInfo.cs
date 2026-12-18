namespace System.Globalization;

[ComVisible(True)]
[Token(Token = "0x200053D")]
public sealed class NumberFormatInfo : ICloneable, IFormatProvider
{
	[Token(Token = "0x40015E3")]
	private static NumberFormatInfo invariantInfo; //Field offset: 0x0
	[Token(Token = "0x4001606")]
	private const NumberStyles InvalidNumberStyles = -1024; //Field offset: 0x0
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40015E4")]
	internal Int32[] numberGroupSizes; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40015E5")]
	internal Int32[] currencyGroupSizes; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40015E6")]
	internal Int32[] percentGroupSizes; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40015E7")]
	internal string positiveSign; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x40015E8")]
	internal string negativeSign; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x40015E9")]
	internal string numberDecimalSeparator; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x40015EA")]
	internal string numberGroupSeparator; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x40015EB")]
	internal string currencyGroupSeparator; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x40015EC")]
	internal string currencyDecimalSeparator; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x40015ED")]
	internal string currencySymbol; //Field offset: 0x58
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x40015EE")]
	internal string ansiCurrencySymbol; //Field offset: 0x60
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x40015EF")]
	internal string nanSymbol; //Field offset: 0x68
	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x40015F0")]
	internal string positiveInfinitySymbol; //Field offset: 0x70
	[FieldOffset(Offset = "0x78")]
	[Token(Token = "0x40015F1")]
	internal string negativeInfinitySymbol; //Field offset: 0x78
	[FieldOffset(Offset = "0x80")]
	[Token(Token = "0x40015F2")]
	internal string percentDecimalSeparator; //Field offset: 0x80
	[FieldOffset(Offset = "0x88")]
	[Token(Token = "0x40015F3")]
	internal string percentGroupSeparator; //Field offset: 0x88
	[FieldOffset(Offset = "0x90")]
	[Token(Token = "0x40015F4")]
	internal string percentSymbol; //Field offset: 0x90
	[FieldOffset(Offset = "0x98")]
	[Token(Token = "0x40015F5")]
	internal string perMilleSymbol; //Field offset: 0x98
	[FieldOffset(Offset = "0xA0")]
	[OptionalField(VersionAdded = 2)]
	[Token(Token = "0x40015F6")]
	internal String[] nativeDigits; //Field offset: 0xA0
	[FieldOffset(Offset = "0xA8")]
	[OptionalField(VersionAdded = 1)]
	[Token(Token = "0x40015F7")]
	internal int m_dataItem; //Field offset: 0xA8
	[FieldOffset(Offset = "0xAC")]
	[Token(Token = "0x40015F8")]
	internal int numberDecimalDigits; //Field offset: 0xAC
	[FieldOffset(Offset = "0xB0")]
	[Token(Token = "0x40015F9")]
	internal int currencyDecimalDigits; //Field offset: 0xB0
	[FieldOffset(Offset = "0xB4")]
	[Token(Token = "0x40015FA")]
	internal int currencyPositivePattern; //Field offset: 0xB4
	[FieldOffset(Offset = "0xB8")]
	[Token(Token = "0x40015FB")]
	internal int currencyNegativePattern; //Field offset: 0xB8
	[FieldOffset(Offset = "0xBC")]
	[Token(Token = "0x40015FC")]
	internal int numberNegativePattern; //Field offset: 0xBC
	[FieldOffset(Offset = "0xC0")]
	[Token(Token = "0x40015FD")]
	internal int percentPositivePattern; //Field offset: 0xC0
	[FieldOffset(Offset = "0xC4")]
	[Token(Token = "0x40015FE")]
	internal int percentNegativePattern; //Field offset: 0xC4
	[FieldOffset(Offset = "0xC8")]
	[Token(Token = "0x40015FF")]
	internal int percentDecimalDigits; //Field offset: 0xC8
	[FieldOffset(Offset = "0xCC")]
	[OptionalField(VersionAdded = 2)]
	[Token(Token = "0x4001600")]
	internal int digitSubstitution; //Field offset: 0xCC
	[FieldOffset(Offset = "0xD0")]
	[Token(Token = "0x4001601")]
	internal bool isReadOnly; //Field offset: 0xD0
	[FieldOffset(Offset = "0xD1")]
	[OptionalField(VersionAdded = 1)]
	[Token(Token = "0x4001602")]
	internal bool m_useUserOverride; //Field offset: 0xD1
	[FieldOffset(Offset = "0xD2")]
	[OptionalField(VersionAdded = 2)]
	[Token(Token = "0x4001603")]
	internal bool m_isInvariant; //Field offset: 0xD2
	[FieldOffset(Offset = "0xD3")]
	[OptionalField(VersionAdded = 1)]
	[Token(Token = "0x4001604")]
	internal bool validForParseAsNumber; //Field offset: 0xD3
	[FieldOffset(Offset = "0xD4")]
	[OptionalField(VersionAdded = 1)]
	[Token(Token = "0x4001605")]
	internal bool validForParseAsCurrency; //Field offset: 0xD4

	[Token(Token = "0x17000592")]
	public int CurrencyDecimalDigits
	{
		[Address(RVA = "0x1213AEC", Offset = "0x1213AEC", Length = "0x8")]
		[Token(Token = "0x60026C0")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000593")]
	public string CurrencyDecimalSeparator
	{
		[Address(RVA = "0x1213AF4", Offset = "0x1213AF4", Length = "0x8")]
		[Token(Token = "0x60026C1")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000598")]
	public string CurrencyGroupSeparator
	{
		[Address(RVA = "0x1213C6C", Offset = "0x1213C6C", Length = "0x8")]
		[Token(Token = "0x60026C6")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000595")]
	public Int32[] CurrencyGroupSizes
	{
		[Address(RVA = "0x1213B04", Offset = "0x1213B04", Length = "0x78")]
		[Token(Token = "0x60026C3")]
		 get { } //Length: 120
	}

	[Token(Token = "0x1700059C")]
	public int CurrencyNegativePattern
	{
		[Address(RVA = "0x1213D10", Offset = "0x1213D10", Length = "0x8")]
		[Token(Token = "0x60026CB")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170005A5")]
	public int CurrencyPositivePattern
	{
		[Address(RVA = "0x1213D58", Offset = "0x1213D58", Length = "0x8")]
		[Token(Token = "0x60026D4")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000599")]
	public string CurrencySymbol
	{
		[Address(RVA = "0x1213C74", Offset = "0x1213C74", Length = "0x8")]
		[Token(Token = "0x60026C7")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700059A")]
	public static NumberFormatInfo CurrentInfo
	{
		[Address(RVA = "0x1213998", Offset = "0x1213998", Length = "0xE8")]
		[Token(Token = "0x60026C8")]
		 get { } //Length: 232
	}

	[Token(Token = "0x17000591")]
	public static NumberFormatInfo InvariantInfo
	{
		[Address(RVA = "0x1213684", Offset = "0x1213684", Length = "0xA4")]
		[Token(Token = "0x60026BD")]
		 get { } //Length: 164
	}

	[Token(Token = "0x17000594")]
	public bool IsReadOnly
	{
		[Address(RVA = "0x1213AFC", Offset = "0x1213AFC", Length = "0x8")]
		[Token(Token = "0x60026C2")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700059B")]
	public string NaNSymbol
	{
		[Address(RVA = "0x1213C7C", Offset = "0x1213C7C", Length = "0x8")]
		[Token(Token = "0x60026C9")]
		 get { } //Length: 8
		[Address(RVA = "0x1213C84", Offset = "0x1213C84", Length = "0x8C")]
		[Token(Token = "0x60026CA")]
		 set { } //Length: 140
	}

	[Token(Token = "0x170005A0")]
	public string NegativeInfinitySymbol
	{
		[Address(RVA = "0x1213D30", Offset = "0x1213D30", Length = "0x8")]
		[Token(Token = "0x60026CF")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170005A1")]
	public string NegativeSign
	{
		[Address(RVA = "0x1213D38", Offset = "0x1213D38", Length = "0x8")]
		[Token(Token = "0x60026D0")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170005A2")]
	public int NumberDecimalDigits
	{
		[Address(RVA = "0x1213D40", Offset = "0x1213D40", Length = "0x8")]
		[Token(Token = "0x60026D1")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170005A3")]
	public string NumberDecimalSeparator
	{
		[Address(RVA = "0x1213D48", Offset = "0x1213D48", Length = "0x8")]
		[Token(Token = "0x60026D2")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170005A4")]
	public string NumberGroupSeparator
	{
		[Address(RVA = "0x1213D50", Offset = "0x1213D50", Length = "0x8")]
		[Token(Token = "0x60026D3")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000596")]
	public Int32[] NumberGroupSizes
	{
		[Address(RVA = "0x1213B7C", Offset = "0x1213B7C", Length = "0x78")]
		[Token(Token = "0x60026C4")]
		 get { } //Length: 120
	}

	[Token(Token = "0x1700059D")]
	public int NumberNegativePattern
	{
		[Address(RVA = "0x1213D18", Offset = "0x1213D18", Length = "0x8")]
		[Token(Token = "0x60026CC")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170005A8")]
	public int PercentDecimalDigits
	{
		[Address(RVA = "0x1213D70", Offset = "0x1213D70", Length = "0x8")]
		[Token(Token = "0x60026D7")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170005A9")]
	public string PercentDecimalSeparator
	{
		[Address(RVA = "0x1213D78", Offset = "0x1213D78", Length = "0x8")]
		[Token(Token = "0x60026D8")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170005AA")]
	public string PercentGroupSeparator
	{
		[Address(RVA = "0x1213D80", Offset = "0x1213D80", Length = "0x8")]
		[Token(Token = "0x60026D9")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000597")]
	public Int32[] PercentGroupSizes
	{
		[Address(RVA = "0x1213BF4", Offset = "0x1213BF4", Length = "0x78")]
		[Token(Token = "0x60026C5")]
		 get { } //Length: 120
	}

	[Token(Token = "0x1700059F")]
	public int PercentNegativePattern
	{
		[Address(RVA = "0x1213D28", Offset = "0x1213D28", Length = "0x8")]
		[Token(Token = "0x60026CE")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700059E")]
	public int PercentPositivePattern
	{
		[Address(RVA = "0x1213D20", Offset = "0x1213D20", Length = "0x8")]
		[Token(Token = "0x60026CD")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170005AB")]
	public string PercentSymbol
	{
		[Address(RVA = "0x1213D88", Offset = "0x1213D88", Length = "0x8")]
		[Token(Token = "0x60026DA")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170005AC")]
	public string PerMilleSymbol
	{
		[Address(RVA = "0x1213D90", Offset = "0x1213D90", Length = "0x8")]
		[Token(Token = "0x60026DB")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170005A6")]
	public string PositiveInfinitySymbol
	{
		[Address(RVA = "0x1213D60", Offset = "0x1213D60", Length = "0x8")]
		[Token(Token = "0x60026D5")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170005A7")]
	public string PositiveSign
	{
		[Address(RVA = "0x1213D68", Offset = "0x1213D68", Length = "0x8")]
		[Token(Token = "0x60026D6")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x121315C", Offset = "0x121315C", Length = "0x8")]
	[Token(Token = "0x60026B7")]
	public NumberFormatInfo() { }

	[Address(RVA = "0x1213164", Offset = "0x1213164", Length = "0x430")]
	[Token(Token = "0x60026BB")]
	internal NumberFormatInfo(CultureData cultureData) { }

	[Address(RVA = "0x1213A80", Offset = "0x1213A80", Length = "0x6C")]
	[Token(Token = "0x60026BF")]
	public override object Clone() { }

	[Address(RVA = "0x1213AEC", Offset = "0x1213AEC", Length = "0x8")]
	[Token(Token = "0x60026C0")]
	public int get_CurrencyDecimalDigits() { }

	[Address(RVA = "0x1213AF4", Offset = "0x1213AF4", Length = "0x8")]
	[Token(Token = "0x60026C1")]
	public string get_CurrencyDecimalSeparator() { }

	[Address(RVA = "0x1213C6C", Offset = "0x1213C6C", Length = "0x8")]
	[Token(Token = "0x60026C6")]
	public string get_CurrencyGroupSeparator() { }

	[Address(RVA = "0x1213B04", Offset = "0x1213B04", Length = "0x78")]
	[Token(Token = "0x60026C3")]
	public Int32[] get_CurrencyGroupSizes() { }

	[Address(RVA = "0x1213D10", Offset = "0x1213D10", Length = "0x8")]
	[Token(Token = "0x60026CB")]
	public int get_CurrencyNegativePattern() { }

	[Address(RVA = "0x1213D58", Offset = "0x1213D58", Length = "0x8")]
	[Token(Token = "0x60026D4")]
	public int get_CurrencyPositivePattern() { }

	[Address(RVA = "0x1213C74", Offset = "0x1213C74", Length = "0x8")]
	[Token(Token = "0x60026C7")]
	public string get_CurrencySymbol() { }

	[Address(RVA = "0x1213998", Offset = "0x1213998", Length = "0xE8")]
	[Token(Token = "0x60026C8")]
	public static NumberFormatInfo get_CurrentInfo() { }

	[Address(RVA = "0x1213684", Offset = "0x1213684", Length = "0xA4")]
	[Token(Token = "0x60026BD")]
	public static NumberFormatInfo get_InvariantInfo() { }

	[Address(RVA = "0x1213AFC", Offset = "0x1213AFC", Length = "0x8")]
	[Token(Token = "0x60026C2")]
	public bool get_IsReadOnly() { }

	[Address(RVA = "0x1213C7C", Offset = "0x1213C7C", Length = "0x8")]
	[Token(Token = "0x60026C9")]
	public string get_NaNSymbol() { }

	[Address(RVA = "0x1213D30", Offset = "0x1213D30", Length = "0x8")]
	[Token(Token = "0x60026CF")]
	public string get_NegativeInfinitySymbol() { }

	[Address(RVA = "0x1213D38", Offset = "0x1213D38", Length = "0x8")]
	[Token(Token = "0x60026D0")]
	public string get_NegativeSign() { }

	[Address(RVA = "0x1213D40", Offset = "0x1213D40", Length = "0x8")]
	[Token(Token = "0x60026D1")]
	public int get_NumberDecimalDigits() { }

	[Address(RVA = "0x1213D48", Offset = "0x1213D48", Length = "0x8")]
	[Token(Token = "0x60026D2")]
	public string get_NumberDecimalSeparator() { }

	[Address(RVA = "0x1213D50", Offset = "0x1213D50", Length = "0x8")]
	[Token(Token = "0x60026D3")]
	public string get_NumberGroupSeparator() { }

	[Address(RVA = "0x1213B7C", Offset = "0x1213B7C", Length = "0x78")]
	[Token(Token = "0x60026C4")]
	public Int32[] get_NumberGroupSizes() { }

	[Address(RVA = "0x1213D18", Offset = "0x1213D18", Length = "0x8")]
	[Token(Token = "0x60026CC")]
	public int get_NumberNegativePattern() { }

	[Address(RVA = "0x1213D70", Offset = "0x1213D70", Length = "0x8")]
	[Token(Token = "0x60026D7")]
	public int get_PercentDecimalDigits() { }

	[Address(RVA = "0x1213D78", Offset = "0x1213D78", Length = "0x8")]
	[Token(Token = "0x60026D8")]
	public string get_PercentDecimalSeparator() { }

	[Address(RVA = "0x1213D80", Offset = "0x1213D80", Length = "0x8")]
	[Token(Token = "0x60026D9")]
	public string get_PercentGroupSeparator() { }

	[Address(RVA = "0x1213BF4", Offset = "0x1213BF4", Length = "0x78")]
	[Token(Token = "0x60026C5")]
	public Int32[] get_PercentGroupSizes() { }

	[Address(RVA = "0x1213D28", Offset = "0x1213D28", Length = "0x8")]
	[Token(Token = "0x60026CE")]
	public int get_PercentNegativePattern() { }

	[Address(RVA = "0x1213D20", Offset = "0x1213D20", Length = "0x8")]
	[Token(Token = "0x60026CD")]
	public int get_PercentPositivePattern() { }

	[Address(RVA = "0x1213D88", Offset = "0x1213D88", Length = "0x8")]
	[Token(Token = "0x60026DA")]
	public string get_PercentSymbol() { }

	[Address(RVA = "0x1213D90", Offset = "0x1213D90", Length = "0x8")]
	[Token(Token = "0x60026DB")]
	public string get_PerMilleSymbol() { }

	[Address(RVA = "0x1213D60", Offset = "0x1213D60", Length = "0x8")]
	[Token(Token = "0x60026D5")]
	public string get_PositiveInfinitySymbol() { }

	[Address(RVA = "0x1213D68", Offset = "0x1213D68", Length = "0x8")]
	[Token(Token = "0x60026D6")]
	public string get_PositiveSign() { }

	[Address(RVA = "0x1213D98", Offset = "0x1213D98", Length = "0x8C")]
	[Token(Token = "0x60026DC")]
	public override object GetFormat(Type formatType) { }

	[Address(RVA = "0x12137F8", Offset = "0x12137F8", Length = "0x1A0")]
	[Token(Token = "0x60026BE")]
	public static NumberFormatInfo GetInstance(IFormatProvider formatProvider) { }

	[Address(RVA = "0x121361C", Offset = "0x121361C", Length = "0x4")]
	[OnDeserialized]
	[Token(Token = "0x60026BA")]
	private void OnDeserialized(StreamingContext ctx) { }

	[Address(RVA = "0x1213618", Offset = "0x1213618", Length = "0x4")]
	[OnDeserializing]
	[Token(Token = "0x60026B9")]
	private void OnDeserializing(StreamingContext ctx) { }

	[Address(RVA = "0x1213594", Offset = "0x1213594", Length = "0x84")]
	[OnSerializing]
	[Token(Token = "0x60026B8")]
	private void OnSerializing(StreamingContext ctx) { }

	[Address(RVA = "0x1213728", Offset = "0x1213728", Length = "0xD0")]
	[Token(Token = "0x60026DD")]
	public static NumberFormatInfo ReadOnly(NumberFormatInfo nfi) { }

	[Address(RVA = "0x1213C84", Offset = "0x1213C84", Length = "0x8C")]
	[Token(Token = "0x60026CA")]
	public void set_NaNSymbol(string value) { }

	[Address(RVA = "0x1213EF0", Offset = "0x1213EF0", Length = "0xC4")]
	[Token(Token = "0x60026DF")]
	internal static void ValidateParseStyleFloatingPoint(NumberStyles style) { }

	[Address(RVA = "0x1213E24", Offset = "0x1213E24", Length = "0xCC")]
	[Token(Token = "0x60026DE")]
	internal static void ValidateParseStyleInteger(NumberStyles style) { }

	[Address(RVA = "0x1213620", Offset = "0x1213620", Length = "0x64")]
	[Token(Token = "0x60026BC")]
	private void VerifyWritable() { }

}

