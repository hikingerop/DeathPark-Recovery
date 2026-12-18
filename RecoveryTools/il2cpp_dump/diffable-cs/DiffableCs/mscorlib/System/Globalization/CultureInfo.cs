namespace System.Globalization;

[ComVisible(True)]
[Token(Token = "0x200054E")]
public class CultureInfo : ICloneable, IFormatProvider
{
	[Token(Token = "0x200054F")]
	private struct Data
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4001696")]
		public int ansi; //Field offset: 0x0
		[FieldOffset(Offset = "0x4")]
		[Token(Token = "0x4001697")]
		public int ebcdic; //Field offset: 0x4
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4001698")]
		public int mac; //Field offset: 0x8
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4001699")]
		public int oem; //Field offset: 0xC
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400169A")]
		public bool right_to_left; //Field offset: 0x10
		[FieldOffset(Offset = "0x11")]
		[Token(Token = "0x400169B")]
		public byte list_sep; //Field offset: 0x11

	}

	[Token(Token = "0x2000550")]
	private sealed class OnCultureInfoChangedDelegate : MulticastDelegate
	{

		[Address(RVA = "0x1240970", Offset = "0x1240970", Length = "0x9C")]
		[Token(Token = "0x60027DA")]
		public OnCultureInfoChangedDelegate(object object, IntPtr method) { }

		[Address(RVA = "0x1240A0C", Offset = "0x1240A0C", Length = "0x14")]
		[Token(Token = "0x60027DB")]
		public override void Invoke(string language) { }

	}

	[Token(Token = "0x400166E")]
	private static CultureInfo invariant_culture_info; //Field offset: 0x0
	[Token(Token = "0x400168F")]
	private const string MSG_READONLY = "This instance is read only"; //Field offset: 0x0
	[Token(Token = "0x400168E")]
	internal const int LOCALE_INVARIANT = 127; //Field offset: 0x0
	[Token(Token = "0x400168D")]
	private const int CalendarTypeBits = 8; //Field offset: 0x0
	[Token(Token = "0x400168C")]
	internal const int InvariantCultureId = 127; //Field offset: 0x0
	[Token(Token = "0x400166F")]
	private static object shared_table_lock; //Field offset: 0x8
	[Token(Token = "0x4001670")]
	private static CultureInfo default_current_culture; //Field offset: 0x10
	[Token(Token = "0x4001690")]
	private static CultureInfo s_DefaultThreadCurrentUICulture; //Field offset: 0x18
	[Token(Token = "0x4001691")]
	private static CultureInfo s_DefaultThreadCurrentCulture; //Field offset: 0x20
	[Token(Token = "0x4001692")]
	private static Dictionary<Int32, CultureInfo> shared_by_number; //Field offset: 0x28
	[Token(Token = "0x4001693")]
	private static Dictionary<String, CultureInfo> shared_by_name; //Field offset: 0x30
	[Token(Token = "0x4001694")]
	private static CultureInfo s_UserPreferredCultureInfoInAppX; //Field offset: 0x38
	[Token(Token = "0x4001695")]
	internal static readonly bool IsTaiwanSku; //Field offset: 0x40
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4001671")]
	private bool m_isReadOnly; //Field offset: 0x10
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x4001672")]
	private int cultureID; //Field offset: 0x14
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4001673")]
	private int parent_lcid; //Field offset: 0x18
	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x4001674")]
	private int datetime_index; //Field offset: 0x1C
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4001675")]
	private int number_index; //Field offset: 0x20
	[FieldOffset(Offset = "0x24")]
	[Token(Token = "0x4001676")]
	private int default_calendar_type; //Field offset: 0x24
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4001677")]
	private bool m_useUserOverride; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4001678")]
	internal NumberFormatInfo numInfo; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4001679")]
	internal DateTimeFormatInfo dateTimeInfo; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x400167A")]
	private TextInfo textInfo; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x400167B")]
	internal string m_name; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x400167C")]
	private string englishname; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x400167D")]
	private string nativename; //Field offset: 0x58
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x400167E")]
	private string iso3lang; //Field offset: 0x60
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x400167F")]
	private string iso2lang; //Field offset: 0x68
	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x4001680")]
	private string win3lang; //Field offset: 0x70
	[FieldOffset(Offset = "0x78")]
	[Token(Token = "0x4001681")]
	private string territory; //Field offset: 0x78
	[FieldOffset(Offset = "0x80")]
	[Token(Token = "0x4001682")]
	private String[] native_calendar_names; //Field offset: 0x80
	[FieldOffset(Offset = "0x88")]
	[Token(Token = "0x4001683")]
	private CompareInfo compareInfo; //Field offset: 0x88
	[FieldOffset(Offset = "0x90")]
	[Token(Token = "0x4001684")]
	private readonly Void* textinfo_data; //Field offset: 0x90
	[FieldOffset(Offset = "0x98")]
	[Token(Token = "0x4001685")]
	private int m_dataItem; //Field offset: 0x98
	[FieldOffset(Offset = "0xA0")]
	[Token(Token = "0x4001686")]
	private Calendar calendar; //Field offset: 0xA0
	[FieldOffset(Offset = "0xA8")]
	[Token(Token = "0x4001687")]
	private CultureInfo parent_culture; //Field offset: 0xA8
	[FieldOffset(Offset = "0xB0")]
	[Token(Token = "0x4001688")]
	private bool constructed; //Field offset: 0xB0
	[FieldOffset(Offset = "0xB8")]
	[Token(Token = "0x4001689")]
	internal Byte[] cached_serialized_form; //Field offset: 0xB8
	[FieldOffset(Offset = "0xC0")]
	[Token(Token = "0x400168A")]
	internal CultureData m_cultureData; //Field offset: 0xC0
	[FieldOffset(Offset = "0xC8")]
	[Token(Token = "0x400168B")]
	internal bool m_isInherited; //Field offset: 0xC8

	[Token(Token = "0x170005D5")]
	internal CultureData _cultureData
	{
		[Address(RVA = "0x123B890", Offset = "0x123B890", Length = "0x8")]
		[Token(Token = "0x600279A")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x170005D6")]
	internal bool _isInherited
	{
		[Address(RVA = "0x123B898", Offset = "0x123B898", Length = "0x8")]
		[Token(Token = "0x600279B")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x170005DB")]
	internal string _name
	{
		[Address(RVA = "0x123BD9C", Offset = "0x123BD9C", Length = "0x8")]
		[Token(Token = "0x60027A2")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x170005DE")]
	public override Calendar Calendar
	{
		[Address(RVA = "0x123BDB4", Offset = "0x123BDB4", Length = "0x84")]
		[Token(Token = "0x60027A5")]
		 get { } //Length: 132
	}

	[Token(Token = "0x170005E6")]
	internal int CalendarType
	{
		[Address(RVA = "0x123C90C", Offset = "0x123C90C", Length = "0x70")]
		[Token(Token = "0x60027CC")]
		internal get { } //Length: 112
	}

	[Token(Token = "0x170005E1")]
	public override CompareInfo CompareInfo
	{
		[Address(RVA = "0x123C990", Offset = "0x123C990", Length = "0x154")]
		[Token(Token = "0x60027AE")]
		 get { } //Length: 340
	}

	[Token(Token = "0x170005D8")]
	public static CultureInfo CurrentCulture
	{
		[Address(RVA = "0x123ADC8", Offset = "0x123ADC8", Length = "0x20")]
		[Token(Token = "0x600279D")]
		 get { } //Length: 32
	}

	[Token(Token = "0x170005D9")]
	public static CultureInfo CurrentUICulture
	{
		[Address(RVA = "0x123B900", Offset = "0x123B900", Length = "0x20")]
		[Token(Token = "0x600279E")]
		 get { } //Length: 32
	}

	[Token(Token = "0x170005E4")]
	public override DateTimeFormatInfo DateTimeFormat
	{
		[Address(RVA = "0x123CC88", Offset = "0x123CC88", Length = "0x15C")]
		[Token(Token = "0x60027B3")]
		 get { } //Length: 348
		[Address(RVA = "0x123CDE4", Offset = "0x123CDE4", Length = "0xC8")]
		[Token(Token = "0x60027B4")]
		 set { } //Length: 200
	}

	[Token(Token = "0x170005E7")]
	public static CultureInfo DefaultThreadCurrentCulture
	{
		[Address(RVA = "0x1240570", Offset = "0x1240570", Length = "0x60")]
		[Token(Token = "0x60027CF")]
		 get { } //Length: 96
	}

	[Token(Token = "0x170005E8")]
	public static CultureInfo DefaultThreadCurrentUICulture
	{
		[Address(RVA = "0x12405D0", Offset = "0x12405D0", Length = "0x60")]
		[Token(Token = "0x60027D0")]
		 get { } //Length: 96
	}

	[Token(Token = "0x170005E5")]
	public override string EnglishName
	{
		[Address(RVA = "0x123CEAC", Offset = "0x123CEAC", Length = "0x30")]
		[Token(Token = "0x60027B5")]
		 get { } //Length: 48
	}

	[Token(Token = "0x170005D7")]
	public static CultureInfo InvariantCulture
	{
		[Address(RVA = "0x123B8A0", Offset = "0x123B8A0", Length = "0x60")]
		[Token(Token = "0x600279C")]
		 get { } //Length: 96
	}

	[Token(Token = "0x170005E2")]
	public override bool IsNeutralCulture
	{
		[Address(RVA = "0x123CAE4", Offset = "0x123CAE4", Length = "0x48")]
		[Token(Token = "0x60027AF")]
		 get { } //Length: 72
	}

	[Token(Token = "0x170005DC")]
	public override int LCID
	{
		[Address(RVA = "0x123BDA4", Offset = "0x123BDA4", Length = "0x8")]
		[Token(Token = "0x60027A3")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170005DD")]
	public override string Name
	{
		[Address(RVA = "0x123BDAC", Offset = "0x123BDAC", Length = "0x8")]
		[Token(Token = "0x60027A4")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170005E3")]
	public override NumberFormatInfo NumberFormat
	{
		[Address(RVA = "0x123CB30", Offset = "0x123CB30", Length = "0x90")]
		[Token(Token = "0x60027B1")]
		 get { } //Length: 144
		[Address(RVA = "0x123CBC0", Offset = "0x123CBC0", Length = "0xC8")]
		[Token(Token = "0x60027B2")]
		 set { } //Length: 200
	}

	[Token(Token = "0x170005DF")]
	public override CultureInfo Parent
	{
		[Address(RVA = "0x123C07C", Offset = "0x123C07C", Length = "0x230")]
		[Token(Token = "0x60027A6")]
		 get { } //Length: 560
	}

	[Token(Token = "0x170005E9")]
	internal string SortName
	{
		[Address(RVA = "0x1240630", Offset = "0x1240630", Length = "0x8")]
		[Token(Token = "0x60027D1")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x170005DA")]
	internal string Territory
	{
		[Address(RVA = "0x123BD94", Offset = "0x123BD94", Length = "0x8")]
		[Token(Token = "0x60027A1")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x170005E0")]
	public override TextInfo TextInfo
	{
		[Address(RVA = "0x123C2C4", Offset = "0x123C2C4", Length = "0x124")]
		[Token(Token = "0x60027A7")]
		 get { } //Length: 292
	}

	[Token(Token = "0x170005EB")]
	internal static CultureInfo UserDefaultCulture
	{
		[Address(RVA = "0x1240684", Offset = "0x1240684", Length = "0x4C")]
		[Token(Token = "0x60027D3")]
		internal get { } //Length: 76
	}

	[Token(Token = "0x170005EA")]
	internal static CultureInfo UserDefaultUICulture
	{
		[Address(RVA = "0x1240638", Offset = "0x1240638", Length = "0x4C")]
		[Token(Token = "0x60027D2")]
		internal get { } //Length: 76
	}

	[Address(RVA = "0x12408D4", Offset = "0x12408D4", Length = "0x9C")]
	[Token(Token = "0x60027D9")]
	private static CultureInfo() { }

	[Address(RVA = "0x123D77C", Offset = "0x123D77C", Length = "0x20")]
	[Token(Token = "0x60027C4")]
	private CultureInfo() { }

	[Address(RVA = "0x123D3CC", Offset = "0x123D3CC", Length = "0x248")]
	[Token(Token = "0x60027C3")]
	private CultureInfo(string name, bool useUserOverride, bool read_only) { }

	[Address(RVA = "0x1234588", Offset = "0x1234588", Length = "0x8")]
	[Token(Token = "0x60027C2")]
	public CultureInfo(string name, bool useUserOverride) { }

	[Address(RVA = "0x123C2AC", Offset = "0x123C2AC", Length = "0xC")]
	[Token(Token = "0x60027C1")]
	public CultureInfo(string name) { }

	[Address(RVA = "0x123D138", Offset = "0x123D138", Length = "0x294")]
	[Token(Token = "0x60027C0")]
	private CultureInfo(int culture, bool useUserOverride, bool read_only) { }

	[Address(RVA = "0x123D130", Offset = "0x123D130", Length = "0x8")]
	[Token(Token = "0x60027BF")]
	public CultureInfo(int culture, bool useUserOverride) { }

	[Address(RVA = "0x123C2B8", Offset = "0x123C2B8", Length = "0xC")]
	[Token(Token = "0x60027BE")]
	public CultureInfo(int culture) { }

	[Address(RVA = "0x123CB2C", Offset = "0x123CB2C", Length = "0x4")]
	[Token(Token = "0x60027B0")]
	private void CheckNeutral() { }

	[Address(RVA = "0x123C464", Offset = "0x123C464", Length = "0x19C")]
	[Token(Token = "0x60027A8")]
	public override object Clone() { }

	[Address(RVA = "0x123BE38", Offset = "0x123BE38", Length = "0x20")]
	[Token(Token = "0x60027B7")]
	private void Construct() { }

	[Address(RVA = "0x123CFE8", Offset = "0x123CFE8", Length = "0x4")]
	[Token(Token = "0x60027B8")]
	private bool construct_internal_locale_from_lcid(int lcid) { }

	[Address(RVA = "0x123CFEC", Offset = "0x123CFEC", Length = "0x4")]
	[Token(Token = "0x60027B9")]
	private bool construct_internal_locale_from_name(string name) { }

	[Address(RVA = "0x123B920", Offset = "0x123B920", Length = "0x1E4")]
	[Token(Token = "0x600279F")]
	internal static CultureInfo ConstructCurrentCulture() { }

	[Address(RVA = "0x123BD48", Offset = "0x123BD48", Length = "0x4C")]
	[Token(Token = "0x60027A0")]
	internal static CultureInfo ConstructCurrentUICulture() { }

	[Address(RVA = "0x123CFF0", Offset = "0x123CFF0", Length = "0x140")]
	[Token(Token = "0x60027BC")]
	private void ConstructInvariant(bool read_only) { }

	[Address(RVA = "0x123D614", Offset = "0x123D614", Length = "0xA0")]
	[Token(Token = "0x60027CA")]
	private bool ConstructLocaleFromName(string name) { }

	[Address(RVA = "0x123BE58", Offset = "0x123BE58", Length = "0x224")]
	[Token(Token = "0x60027CD")]
	private static Calendar CreateCalendar(int calendarType) { }

	[Address(RVA = "0x123DD4C", Offset = "0x123DD4C", Length = "0x74")]
	[Token(Token = "0x60027C8")]
	internal static CultureInfo CreateCulture(string name, bool reference) { }

	[Address(RVA = "0x123D6B4", Offset = "0x123D6B4", Length = "0xC8")]
	[Token(Token = "0x60027CE")]
	private static Exception CreateNotFoundException(string name) { }

	[Address(RVA = "0x123BB08", Offset = "0x123BB08", Length = "0x240")]
	[Token(Token = "0x60027C9")]
	public static CultureInfo CreateSpecificCulture(string name) { }

	[Address(RVA = "0x123DDC0", Offset = "0x123DDC0", Length = "0x27B0")]
	[Token(Token = "0x60027CB")]
	private static CultureInfo CreateSpecificCultureFromNeutral(string name) { }

	[Address(RVA = "0x123C3E8", Offset = "0x123C3E8", Length = "0x7C")]
	[Token(Token = "0x60027BD")]
	private TextInfo CreateTextInfo(bool readOnly) { }

	[Address(RVA = "0x123C600", Offset = "0x123C600", Length = "0xA0")]
	[Token(Token = "0x60027A9")]
	public virtual bool Equals(object value) { }

	[Address(RVA = "0x123B890", Offset = "0x123B890", Length = "0x8")]
	[Token(Token = "0x600279A")]
	internal CultureData get__cultureData() { }

	[Address(RVA = "0x123B898", Offset = "0x123B898", Length = "0x8")]
	[Token(Token = "0x600279B")]
	internal bool get__isInherited() { }

	[Address(RVA = "0x123BD9C", Offset = "0x123BD9C", Length = "0x8")]
	[Token(Token = "0x60027A2")]
	internal string get__name() { }

	[Address(RVA = "0x123BDB4", Offset = "0x123BDB4", Length = "0x84")]
	[Token(Token = "0x60027A5")]
	public override Calendar get_Calendar() { }

	[Address(RVA = "0x123C90C", Offset = "0x123C90C", Length = "0x70")]
	[Token(Token = "0x60027CC")]
	internal int get_CalendarType() { }

	[Address(RVA = "0x123C990", Offset = "0x123C990", Length = "0x154")]
	[Token(Token = "0x60027AE")]
	public override CompareInfo get_CompareInfo() { }

	[Address(RVA = "0x123BB04", Offset = "0x123BB04", Length = "0x4")]
	[Token(Token = "0x60027BA")]
	private static string get_current_locale_name() { }

	[Address(RVA = "0x123ADC8", Offset = "0x123ADC8", Length = "0x20")]
	[Token(Token = "0x600279D")]
	public static CultureInfo get_CurrentCulture() { }

	[Address(RVA = "0x123B900", Offset = "0x123B900", Length = "0x20")]
	[Token(Token = "0x600279E")]
	public static CultureInfo get_CurrentUICulture() { }

	[Address(RVA = "0x123CC88", Offset = "0x123CC88", Length = "0x15C")]
	[Token(Token = "0x60027B3")]
	public override DateTimeFormatInfo get_DateTimeFormat() { }

	[Address(RVA = "0x1240570", Offset = "0x1240570", Length = "0x60")]
	[Token(Token = "0x60027CF")]
	public static CultureInfo get_DefaultThreadCurrentCulture() { }

	[Address(RVA = "0x12405D0", Offset = "0x12405D0", Length = "0x60")]
	[Token(Token = "0x60027D0")]
	public static CultureInfo get_DefaultThreadCurrentUICulture() { }

	[Address(RVA = "0x123CEAC", Offset = "0x123CEAC", Length = "0x30")]
	[Token(Token = "0x60027B5")]
	public override string get_EnglishName() { }

	[Address(RVA = "0x123B8A0", Offset = "0x123B8A0", Length = "0x60")]
	[Token(Token = "0x600279C")]
	public static CultureInfo get_InvariantCulture() { }

	[Address(RVA = "0x123CAE4", Offset = "0x123CAE4", Length = "0x48")]
	[Token(Token = "0x60027AF")]
	public override bool get_IsNeutralCulture() { }

	[Address(RVA = "0x123BDA4", Offset = "0x123BDA4", Length = "0x8")]
	[Token(Token = "0x60027A3")]
	public override int get_LCID() { }

	[Address(RVA = "0x123BDAC", Offset = "0x123BDAC", Length = "0x8")]
	[Token(Token = "0x60027A4")]
	public override string get_Name() { }

	[Address(RVA = "0x123CB30", Offset = "0x123CB30", Length = "0x90")]
	[Token(Token = "0x60027B1")]
	public override NumberFormatInfo get_NumberFormat() { }

	[Address(RVA = "0x123C07C", Offset = "0x123C07C", Length = "0x230")]
	[Token(Token = "0x60027A6")]
	public override CultureInfo get_Parent() { }

	[Address(RVA = "0x1240630", Offset = "0x1240630", Length = "0x8")]
	[Token(Token = "0x60027D1")]
	internal string get_SortName() { }

	[Address(RVA = "0x123BD94", Offset = "0x123BD94", Length = "0x8")]
	[Token(Token = "0x60027A1")]
	internal string get_Territory() { }

	[Address(RVA = "0x123C2C4", Offset = "0x123C2C4", Length = "0x124")]
	[Token(Token = "0x60027A7")]
	public override TextInfo get_TextInfo() { }

	[Address(RVA = "0x1240684", Offset = "0x1240684", Length = "0x4C")]
	[Token(Token = "0x60027D3")]
	internal static CultureInfo get_UserDefaultCulture() { }

	[Address(RVA = "0x1240638", Offset = "0x1240638", Length = "0x4C")]
	[Token(Token = "0x60027D2")]
	internal static CultureInfo get_UserDefaultUICulture() { }

	[Address(RVA = "0x123D928", Offset = "0x123D928", Length = "0x220")]
	[Token(Token = "0x60027C6")]
	public static CultureInfo GetCultureInfo(int culture) { }

	[Address(RVA = "0x123DB48", Offset = "0x123DB48", Length = "0x204")]
	[Token(Token = "0x60027C7")]
	public static CultureInfo GetCultureInfo(string name) { }

	[Address(RVA = "0x12406F0", Offset = "0x12406F0", Length = "0xD8")]
	[Token(Token = "0x60027D7")]
	internal static CultureInfo GetCultureInfoForUserPreferredLanguageInAppX() { }

	[Address(RVA = "0x123C6A0", Offset = "0x123C6A0", Length = "0x250")]
	[Token(Token = "0x60027AA")]
	public static CultureInfo[] GetCultures(CultureTypes types) { }

	[Address(RVA = "0x123CEDC", Offset = "0x123CEDC", Length = "0x10C")]
	[Token(Token = "0x60027B6")]
	public override object GetFormat(Type formatType) { }

	[Address(RVA = "0x123C97C", Offset = "0x123C97C", Length = "0xC")]
	[Token(Token = "0x60027AC")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x123C8F4", Offset = "0x123C8F4", Length = "0x18")]
	[Token(Token = "0x60027AB")]
	private Data GetTextInfoData() { }

	[Address(RVA = "0x12406D0", Offset = "0x12406D0", Length = "0x10")]
	[Token(Token = "0x60027D4")]
	private static void InitializeUserPreferredCultureInfoInAppX(OnCultureInfoChangedDelegate onCultureInfoChangedInAppX) { }

	[Address(RVA = "0x123D79C", Offset = "0x123D79C", Length = "0x18C")]
	[Token(Token = "0x60027C5")]
	private static void insert_into_shared_tables(CultureInfo c) { }

	[Address(RVA = "0x123C8F0", Offset = "0x123C8F0", Length = "0x4")]
	[Token(Token = "0x60027BB")]
	private static CultureInfo[] internal_get_cultures(bool neutral, bool specific, bool installed) { }

	[Address(RVA = "0x123B804", Offset = "0x123B804", Length = "0x8C")]
	[MonoPInvokeCallback(typeof(OnCultureInfoChangedDelegate))]
	[Token(Token = "0x60027D6")]
	private static void OnCultureInfoChangedInAppX(string language) { }

	[Address(RVA = "0x123CDE4", Offset = "0x123CDE4", Length = "0xC8")]
	[Token(Token = "0x60027B4")]
	public override void set_DateTimeFormat(DateTimeFormatInfo value) { }

	[Address(RVA = "0x123CBC0", Offset = "0x123CBC0", Length = "0xC8")]
	[Token(Token = "0x60027B2")]
	public override void set_NumberFormat(NumberFormatInfo value) { }

	[Address(RVA = "0x12407C8", Offset = "0x12407C8", Length = "0x10C")]
	[Token(Token = "0x60027D8")]
	internal static void SetCultureInfoForUserPreferredLanguageInAppX(CultureInfo cultureInfo) { }

	[Address(RVA = "0x12406E0", Offset = "0x12406E0", Length = "0x10")]
	[Token(Token = "0x60027D5")]
	private static void SetUserPreferredCultureInfoInAppX(string name) { }

	[Address(RVA = "0x123C988", Offset = "0x123C988", Length = "0x8")]
	[Token(Token = "0x60027AD")]
	public virtual string ToString() { }

}

