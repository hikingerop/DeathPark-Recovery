namespace UnityEngine.ProBuilder;

[Token(Token = "0x200006A")]
internal sealed class SemVer : IEquatable<SemVer>, IComparable<SemVer>, IComparable
{
	[Token(Token = "0x4000226")]
	public const string DefaultStringFormat = "M.m.p-t.b"; //Field offset: 0x0
	[FieldOffset(Offset = "0x10")]
	[SerializeField]
	[Token(Token = "0x400021F")]
	private int m_Major; //Field offset: 0x10
	[FieldOffset(Offset = "0x14")]
	[SerializeField]
	[Token(Token = "0x4000220")]
	private int m_Minor; //Field offset: 0x14
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	[Token(Token = "0x4000221")]
	private int m_Patch; //Field offset: 0x18
	[FieldOffset(Offset = "0x1C")]
	[SerializeField]
	[Token(Token = "0x4000222")]
	private int m_Build; //Field offset: 0x1C
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	[Token(Token = "0x4000223")]
	private string m_Type; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	[Token(Token = "0x4000224")]
	private string m_Metadata; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[SerializeField]
	[Token(Token = "0x4000225")]
	private string m_Date; //Field offset: 0x30

	[Token(Token = "0x17000088")]
	public int build
	{
		[Address(RVA = "0x182451C", Offset = "0x182451C", Length = "0x8")]
		[Token(Token = "0x6000336")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700008B")]
	public string date
	{
		[Address(RVA = "0x18245C4", Offset = "0x18245C4", Length = "0x50")]
		[Token(Token = "0x6000339")]
		 get { } //Length: 80
	}

	[Token(Token = "0x17000085")]
	public int major
	{
		[Address(RVA = "0x1824504", Offset = "0x1824504", Length = "0x8")]
		[Token(Token = "0x6000333")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700008C")]
	public SemVer MajorMinorPatch
	{
		[Address(RVA = "0x1824614", Offset = "0x1824614", Length = "0x84")]
		[Token(Token = "0x600033A")]
		 get { } //Length: 132
	}

	[Token(Token = "0x1700008A")]
	public string metadata
	{
		[Address(RVA = "0x1824574", Offset = "0x1824574", Length = "0x50")]
		[Token(Token = "0x6000338")]
		 get { } //Length: 80
	}

	[Token(Token = "0x17000086")]
	public int minor
	{
		[Address(RVA = "0x182450C", Offset = "0x182450C", Length = "0x8")]
		[Token(Token = "0x6000334")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000087")]
	public int patch
	{
		[Address(RVA = "0x1824514", Offset = "0x1824514", Length = "0x8")]
		[Token(Token = "0x6000335")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000089")]
	public string type
	{
		[Address(RVA = "0x1824524", Offset = "0x1824524", Length = "0x50")]
		[Token(Token = "0x6000337")]
		 get { } //Length: 80
	}

	[Address(RVA = "0x1824704", Offset = "0x1824704", Length = "0x34")]
	[Token(Token = "0x600033B")]
	public SemVer() { }

	[Address(RVA = "0x1824738", Offset = "0x1824738", Length = "0xA8")]
	[Token(Token = "0x600033C")]
	public SemVer(string formatted, string date = null) { }

	[Address(RVA = "0x1824698", Offset = "0x1824698", Length = "0x6C")]
	[Token(Token = "0x600033D")]
	public SemVer(int major, int minor, int patch, int build = -1, string type = null, string date = null, string metadata = null) { }

	[Address(RVA = "0x18250AC", Offset = "0x18250AC", Length = "0x1BC")]
	[Token(Token = "0x6000344")]
	public override int CompareTo(SemVer version) { }

	[Address(RVA = "0x1825048", Offset = "0x1825048", Length = "0x64")]
	[Token(Token = "0x6000342")]
	public override int CompareTo(object obj) { }

	[Address(RVA = "0x1824BF0", Offset = "0x1824BF0", Length = "0x70")]
	[Token(Token = "0x600033F")]
	public virtual bool Equals(object o) { }

	[Address(RVA = "0x1824C60", Offset = "0x1824C60", Length = "0x20C")]
	[Token(Token = "0x6000341")]
	public override bool Equals(SemVer version) { }

	[Address(RVA = "0x182451C", Offset = "0x182451C", Length = "0x8")]
	[Token(Token = "0x6000336")]
	public int get_build() { }

	[Address(RVA = "0x18245C4", Offset = "0x18245C4", Length = "0x50")]
	[Token(Token = "0x6000339")]
	public string get_date() { }

	[Address(RVA = "0x1824504", Offset = "0x1824504", Length = "0x8")]
	[Token(Token = "0x6000333")]
	public int get_major() { }

	[Address(RVA = "0x1824614", Offset = "0x1824614", Length = "0x84")]
	[Token(Token = "0x600033A")]
	public SemVer get_MajorMinorPatch() { }

	[Address(RVA = "0x1824574", Offset = "0x1824574", Length = "0x50")]
	[Token(Token = "0x6000338")]
	public string get_metadata() { }

	[Address(RVA = "0x182450C", Offset = "0x182450C", Length = "0x8")]
	[Token(Token = "0x6000334")]
	public int get_minor() { }

	[Address(RVA = "0x1824514", Offset = "0x1824514", Length = "0x8")]
	[Token(Token = "0x6000335")]
	public int get_patch() { }

	[Address(RVA = "0x1824524", Offset = "0x1824524", Length = "0x50")]
	[Token(Token = "0x6000337")]
	public string get_type() { }

	[Address(RVA = "0x18257F0", Offset = "0x18257F0", Length = "0xC8")]
	[Token(Token = "0x600034E")]
	private static int GetBuildNumber(string input) { }

	[Address(RVA = "0x1824E6C", Offset = "0x1824E6C", Length = "0x1DC")]
	[Token(Token = "0x6000340")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x1824BC0", Offset = "0x1824BC0", Length = "0x30")]
	[Token(Token = "0x600033E")]
	public bool IsValid() { }

	[Address(RVA = "0x1825278", Offset = "0x1825278", Length = "0x14")]
	[Token(Token = "0x6000345")]
	public static bool op_Equality(SemVer left, SemVer right) { }

	[Address(RVA = "0x18252D8", Offset = "0x18252D8", Length = "0x1C")]
	[Token(Token = "0x6000348")]
	public static bool op_GreaterThan(SemVer left, SemVer right) { }

	[Address(RVA = "0x182533C", Offset = "0x182533C", Length = "0x54")]
	[Token(Token = "0x600034A")]
	public static bool op_GreaterThanOrEqual(SemVer left, SemVer right) { }

	[Address(RVA = "0x182528C", Offset = "0x182528C", Length = "0x28")]
	[Token(Token = "0x6000346")]
	public static bool op_Inequality(SemVer left, SemVer right) { }

	[Address(RVA = "0x18252B4", Offset = "0x18252B4", Length = "0x24")]
	[Token(Token = "0x6000347")]
	public static bool op_LessThan(SemVer left, SemVer right) { }

	[Address(RVA = "0x18252F4", Offset = "0x18252F4", Length = "0x48")]
	[Token(Token = "0x6000349")]
	public static bool op_LessThanOrEqual(SemVer left, SemVer right) { }

	[Address(RVA = "0x1825390", Offset = "0x1825390", Length = "0x230")]
	[Token(Token = "0x600034B")]
	public string ToString(string format) { }

	[Address(RVA = "0x18255C0", Offset = "0x18255C0", Length = "0x230")]
	[Token(Token = "0x600034C")]
	public virtual string ToString() { }

	[Address(RVA = "0x18247E0", Offset = "0x18247E0", Length = "0x3E0")]
	[Token(Token = "0x600034D")]
	public static bool TryGetVersionInfo(string input, out SemVer version) { }

	[Address(RVA = "0x1825268", Offset = "0x1825268", Length = "0x10")]
	[Token(Token = "0x6000343")]
	private static int WrapNoValue(int value) { }

}

