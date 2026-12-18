namespace System.Globalization;

[ComVisible(True)]
[Token(Token = "0x2000554")]
public class RegionInfo
{
	[Token(Token = "0x40016A7")]
	private static RegionInfo currentRegion; //Field offset: 0x0
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40016A8")]
	private int regionId; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40016A9")]
	private string iso2Name; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40016AA")]
	private string iso3Name; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40016AB")]
	private string win3Name; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x40016AC")]
	private string englishName; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x40016AD")]
	private string nativeName; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x40016AE")]
	private string currencySymbol; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x40016AF")]
	private string isoCurrencySymbol; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x40016B0")]
	private string currencyEnglishName; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x40016B1")]
	private string currencyNativeName; //Field offset: 0x58

	[ComVisible(False)]
	[Token(Token = "0x170005ED")]
	public override string CurrencyEnglishName
	{
		[Address(RVA = "0x12425F0", Offset = "0x12425F0", Length = "0x8")]
		[Token(Token = "0x60027F7")]
		 get { } //Length: 8
	}

	[ComVisible(False)]
	[Token(Token = "0x170005F5")]
	public override string CurrencyNativeName
	{
		[Address(RVA = "0x12426B4", Offset = "0x12426B4", Length = "0x8")]
		[Token(Token = "0x60027FF")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170005EE")]
	public override string CurrencySymbol
	{
		[Address(RVA = "0x12425F8", Offset = "0x12425F8", Length = "0x8")]
		[Token(Token = "0x60027F8")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170005EC")]
	public static RegionInfo CurrentRegion
	{
		[Address(RVA = "0x12420B4", Offset = "0x12420B4", Length = "0xC4")]
		[Token(Token = "0x60027F1")]
		 get { } //Length: 196
	}

	[MonoTODO("DisplayName currently only returns the EnglishName")]
	[Token(Token = "0x170005EF")]
	public override string DisplayName
	{
		[Address(RVA = "0x1242600", Offset = "0x1242600", Length = "0x8")]
		[Token(Token = "0x60027F9")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170005F0")]
	public override string EnglishName
	{
		[Address(RVA = "0x1242608", Offset = "0x1242608", Length = "0x8")]
		[Token(Token = "0x60027FA")]
		 get { } //Length: 8
	}

	[ComVisible(False)]
	[Token(Token = "0x170005F1")]
	public override int GeoId
	{
		[Address(RVA = "0x1242610", Offset = "0x1242610", Length = "0x8")]
		[Token(Token = "0x60027FB")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170005F2")]
	public override bool IsMetric
	{
		[Address(RVA = "0x1242618", Offset = "0x1242618", Length = "0x8C")]
		[Token(Token = "0x60027FC")]
		 get { } //Length: 140
	}

	[Token(Token = "0x170005F3")]
	public override string ISOCurrencySymbol
	{
		[Address(RVA = "0x12426A4", Offset = "0x12426A4", Length = "0x8")]
		[Token(Token = "0x60027FD")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170005F6")]
	public override string Name
	{
		[Address(RVA = "0x12426BC", Offset = "0x12426BC", Length = "0x8")]
		[Token(Token = "0x6002800")]
		 get { } //Length: 8
	}

	[ComVisible(False)]
	[Token(Token = "0x170005F4")]
	public override string NativeName
	{
		[Address(RVA = "0x12426AC", Offset = "0x12426AC", Length = "0x8")]
		[Token(Token = "0x60027FE")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170005F7")]
	public override string ThreeLetterISORegionName
	{
		[Address(RVA = "0x12426C4", Offset = "0x12426C4", Length = "0x8")]
		[Token(Token = "0x6002801")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170005F8")]
	public override string ThreeLetterWindowsRegionName
	{
		[Address(RVA = "0x12426CC", Offset = "0x12426CC", Length = "0x8")]
		[Token(Token = "0x6002802")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170005F9")]
	public override string TwoLetterISORegionName
	{
		[Address(RVA = "0x12426D4", Offset = "0x12426D4", Length = "0x8")]
		[Token(Token = "0x6002803")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x1242304", Offset = "0x1242304", Length = "0x108")]
	[Token(Token = "0x60027F2")]
	public RegionInfo(int culture) { }

	[Address(RVA = "0x12424B4", Offset = "0x12424B4", Length = "0x138")]
	[Token(Token = "0x60027F3")]
	public RegionInfo(string name) { }

	[Address(RVA = "0x1242178", Offset = "0x1242178", Length = "0x18C")]
	[Token(Token = "0x60027F4")]
	private RegionInfo(CultureInfo ci) { }

	[Address(RVA = "0x12427D4", Offset = "0x12427D4", Length = "0x48")]
	[Token(Token = "0x6002807")]
	internal static void ClearCachedData() { }

	[Address(RVA = "0x12425EC", Offset = "0x12425EC", Length = "0x4")]
	[Token(Token = "0x60027F6")]
	private bool construct_internal_region_from_name(string name) { }

	[Address(RVA = "0x12426DC", Offset = "0x12426DC", Length = "0xBC")]
	[Token(Token = "0x6002804")]
	public virtual bool Equals(object value) { }

	[Address(RVA = "0x12425F0", Offset = "0x12425F0", Length = "0x8")]
	[Token(Token = "0x60027F7")]
	public override string get_CurrencyEnglishName() { }

	[Address(RVA = "0x12426B4", Offset = "0x12426B4", Length = "0x8")]
	[Token(Token = "0x60027FF")]
	public override string get_CurrencyNativeName() { }

	[Address(RVA = "0x12425F8", Offset = "0x12425F8", Length = "0x8")]
	[Token(Token = "0x60027F8")]
	public override string get_CurrencySymbol() { }

	[Address(RVA = "0x12420B4", Offset = "0x12420B4", Length = "0xC4")]
	[Token(Token = "0x60027F1")]
	public static RegionInfo get_CurrentRegion() { }

	[Address(RVA = "0x1242600", Offset = "0x1242600", Length = "0x8")]
	[Token(Token = "0x60027F9")]
	public override string get_DisplayName() { }

	[Address(RVA = "0x1242608", Offset = "0x1242608", Length = "0x8")]
	[Token(Token = "0x60027FA")]
	public override string get_EnglishName() { }

	[Address(RVA = "0x1242610", Offset = "0x1242610", Length = "0x8")]
	[Token(Token = "0x60027FB")]
	public override int get_GeoId() { }

	[Address(RVA = "0x1242618", Offset = "0x1242618", Length = "0x8C")]
	[Token(Token = "0x60027FC")]
	public override bool get_IsMetric() { }

	[Address(RVA = "0x12426A4", Offset = "0x12426A4", Length = "0x8")]
	[Token(Token = "0x60027FD")]
	public override string get_ISOCurrencySymbol() { }

	[Address(RVA = "0x12426BC", Offset = "0x12426BC", Length = "0x8")]
	[Token(Token = "0x6002800")]
	public override string get_Name() { }

	[Address(RVA = "0x12426AC", Offset = "0x12426AC", Length = "0x8")]
	[Token(Token = "0x60027FE")]
	public override string get_NativeName() { }

	[Address(RVA = "0x12426C4", Offset = "0x12426C4", Length = "0x8")]
	[Token(Token = "0x6002801")]
	public override string get_ThreeLetterISORegionName() { }

	[Address(RVA = "0x12426CC", Offset = "0x12426CC", Length = "0x8")]
	[Token(Token = "0x6002802")]
	public override string get_ThreeLetterWindowsRegionName() { }

	[Address(RVA = "0x12426D4", Offset = "0x12426D4", Length = "0x8")]
	[Token(Token = "0x6002803")]
	public override string get_TwoLetterISORegionName() { }

	[Address(RVA = "0x124240C", Offset = "0x124240C", Length = "0xA8")]
	[Token(Token = "0x60027F5")]
	private bool GetByTerritory(CultureInfo ci) { }

	[Address(RVA = "0x1242798", Offset = "0x1242798", Length = "0x2C")]
	[Token(Token = "0x6002805")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x12427C4", Offset = "0x12427C4", Length = "0x10")]
	[Token(Token = "0x6002806")]
	public virtual string ToString() { }

}

