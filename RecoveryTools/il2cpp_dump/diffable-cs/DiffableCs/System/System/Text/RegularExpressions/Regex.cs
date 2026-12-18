namespace System.Text.RegularExpressions;

[Token(Token = "0x20000A5")]
public class Regex : ISerializable
{
	[Token(Token = "0x20000A7")]
	public sealed class CachedCodeEntry
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40002AA")]
		public CachedCodeEntry Next; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40002AB")]
		public CachedCodeEntry Previous; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x40002AC")]
		public readonly CachedCodeEntryKey Key; //Field offset: 0x20
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x40002AD")]
		public RegexCode Code; //Field offset: 0x38
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x40002AE")]
		public readonly Hashtable Caps; //Field offset: 0x40
		[FieldOffset(Offset = "0x48")]
		[Token(Token = "0x40002AF")]
		public readonly Hashtable Capnames; //Field offset: 0x48
		[FieldOffset(Offset = "0x50")]
		[Token(Token = "0x40002B0")]
		public readonly String[] Capslist; //Field offset: 0x50
		[FieldOffset(Offset = "0x58")]
		[Token(Token = "0x40002B1")]
		public readonly int Capsize; //Field offset: 0x58
		[FieldOffset(Offset = "0x60")]
		[Token(Token = "0x40002B2")]
		public readonly ExclusiveReference Runnerref; //Field offset: 0x60
		[FieldOffset(Offset = "0x68")]
		[Token(Token = "0x40002B3")]
		public readonly WeakReference<RegexReplacement> ReplRef; //Field offset: 0x68

		[Address(RVA = "0x16EA990", Offset = "0x16EA990", Length = "0x78")]
		[Token(Token = "0x6000369")]
		public CachedCodeEntry(CachedCodeEntryKey key, Hashtable capnames, String[] capslist, RegexCode code, Hashtable caps, int capsize, ExclusiveReference runner, WeakReference<RegexReplacement> replref) { }

	}

	[IsReadOnly]
	[Token(Token = "0x20000A6")]
	public struct CachedCodeEntryKey : IEquatable<CachedCodeEntryKey>
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40002A7")]
		private readonly RegexOptions _options; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40002A8")]
		private readonly string _cultureKey; //Field offset: 0x8
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40002A9")]
		private readonly string _pattern; //Field offset: 0x10

		[Address(RVA = "0x16EA804", Offset = "0x16EA804", Length = "0xC")]
		[Token(Token = "0x6000364")]
		public CachedCodeEntryKey(RegexOptions options, string cultureKey, string pattern) { }

		[Address(RVA = "0x16EA810", Offset = "0x16EA810", Length = "0x90")]
		[Token(Token = "0x6000365")]
		public virtual bool Equals(object obj) { }

		[Address(RVA = "0x16EA8A0", Offset = "0x16EA8A0", Length = "0x68")]
		[Token(Token = "0x6000366")]
		public override bool Equals(CachedCodeEntryKey other) { }

		[Address(RVA = "0x16EA938", Offset = "0x16EA938", Length = "0x58")]
		[Token(Token = "0x6000368")]
		public virtual int GetHashCode() { }

		[Address(RVA = "0x16EA908", Offset = "0x16EA908", Length = "0x30")]
		[Token(Token = "0x6000367")]
		public static bool op_Equality(CachedCodeEntryKey left, CachedCodeEntryKey right) { }

	}

	[Token(Token = "0x4000290")]
	private const int CacheDictionarySwitchLimit = 10; //Field offset: 0x0
	[Token(Token = "0x4000297")]
	private const string DefaultMatchTimeout_ConfigKeyName = "REGEX_DEFAULT_MATCH_TIMEOUT"; //Field offset: 0x0
	[Token(Token = "0x400029B")]
	internal const int MaxOptionShift = 10; //Field offset: 0x0
	[Token(Token = "0x4000291")]
	private static int s_cacheSize; //Field offset: 0x0
	[Token(Token = "0x4000292")]
	private static readonly Dictionary<CachedCodeEntryKey, CachedCodeEntry> s_cache; //Field offset: 0x8
	[Token(Token = "0x4000293")]
	private static int s_cacheCount; //Field offset: 0x10
	[Token(Token = "0x4000294")]
	private static CachedCodeEntry s_cacheFirst; //Field offset: 0x18
	[Token(Token = "0x4000295")]
	private static CachedCodeEntry s_cacheLast; //Field offset: 0x20
	[Token(Token = "0x4000296")]
	private static readonly TimeSpan s_maximumMatchTimeout; //Field offset: 0x28
	[Token(Token = "0x4000298")]
	internal static readonly TimeSpan s_defaultMatchTimeout; //Field offset: 0x30
	[Token(Token = "0x4000299")]
	public static readonly TimeSpan InfiniteMatchTimeout; //Field offset: 0x38
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400029A")]
	protected private TimeSpan internalMatchTimeout; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400029C")]
	protected private string pattern; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400029D")]
	protected private RegexOptions roptions; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x400029E")]
	protected private RegexRunnerFactory factory; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x400029F")]
	protected private Hashtable caps; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x40002A0")]
	protected private Hashtable capnames; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x40002A1")]
	protected private String[] capslist; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x40002A2")]
	protected private int capsize; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x40002A3")]
	internal ExclusiveReference _runnerref; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x40002A4")]
	internal WeakReference<RegexReplacement> _replref; //Field offset: 0x58
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x40002A5")]
	internal RegexCode _code; //Field offset: 0x60
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x40002A6")]
	internal bool _refsInitialized; //Field offset: 0x68

	[Token(Token = "0x170000AD")]
	public RegexOptions Options
	{
		[Address(RVA = "0x16EA6F4", Offset = "0x16EA6F4", Length = "0x8")]
		[Token(Token = "0x600035B")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170000AE")]
	public bool RightToLeft
	{
		[Address(RVA = "0x16E9F98", Offset = "0x16E9F98", Length = "0xC")]
		[Token(Token = "0x600035C")]
		 get { } //Length: 12
	}

	[Address(RVA = "0x16E9FA4", Offset = "0x16E9FA4", Length = "0x134")]
	[Token(Token = "0x6000353")]
	private static Regex() { }

	[Address(RVA = "0x16EA460", Offset = "0x16EA460", Length = "0x6C")]
	[Token(Token = "0x6000356")]
	protected Regex() { }

	[Address(RVA = "0x16EA4CC", Offset = "0x16EA4CC", Length = "0x78")]
	[Token(Token = "0x6000357")]
	public Regex(string pattern) { }

	[Address(RVA = "0x16EA544", Offset = "0x16EA544", Length = "0x7C")]
	[Token(Token = "0x6000358")]
	public Regex(string pattern, RegexOptions options) { }

	[Address(RVA = "0x16E9194", Offset = "0x16E9194", Length = "0x3DC")]
	[Token(Token = "0x600035A")]
	private Regex(string pattern, RegexOptions options, TimeSpan matchTimeout, bool addToCache) { }

	[Address(RVA = "0x16E8CD4", Offset = "0x16E8CD4", Length = "0xF0")]
	[Token(Token = "0x600033E")]
	private void FillCacheDictionary() { }

	[Address(RVA = "0x16EA6F4", Offset = "0x16EA6F4", Length = "0x8")]
	[Token(Token = "0x600035B")]
	public RegexOptions get_Options() { }

	[Address(RVA = "0x16E9F98", Offset = "0x16E9F98", Length = "0xC")]
	[Token(Token = "0x600035C")]
	public bool get_RightToLeft() { }

	[Address(RVA = "0x16E85C4", Offset = "0x16E85C4", Length = "0xFC")]
	[Token(Token = "0x600033C")]
	private CachedCodeEntry GetCachedCode(CachedCodeEntryKey key, bool isToAdd) { }

	[Address(RVA = "0x16E86C0", Offset = "0x16E86C0", Length = "0x44C")]
	[Token(Token = "0x600033D")]
	private CachedCodeEntry GetCachedCodeEntryInternal(CachedCodeEntryKey key, bool isToAdd) { }

	[Address(RVA = "0x16E5DB8", Offset = "0x16E5DB8", Length = "0x128")]
	[Token(Token = "0x600035E")]
	public string GroupNameFromNumber(int i) { }

	[Address(RVA = "0x16E59B0", Offset = "0x16E59B0", Length = "0x154")]
	[Token(Token = "0x600035F")]
	public int GroupNumberFromName(string name) { }

	[Address(RVA = "0x16EA0D8", Offset = "0x16EA0D8", Length = "0x230")]
	[Token(Token = "0x6000355")]
	private static TimeSpan InitDefaultMatchTimeout() { }

	[Address(RVA = "0x16EA5F8", Offset = "0x16EA5F8", Length = "0xFC")]
	[Token(Token = "0x6000360")]
	protected void InitializeReferences() { }

	[Address(RVA = "0x16E9018", Offset = "0x16E9018", Length = "0x7C")]
	[Token(Token = "0x6000343")]
	public bool IsMatch(string input, int startat) { }

	[Address(RVA = "0x16E8FA4", Offset = "0x16E8FA4", Length = "0x68")]
	[Token(Token = "0x6000342")]
	public bool IsMatch(string input) { }

	[Address(RVA = "0x16E8B0C", Offset = "0x16E8B0C", Length = "0x1C8")]
	[Token(Token = "0x6000341")]
	private static CachedCodeEntry LookupCachedAndPromote(CachedCodeEntryKey key) { }

	[Address(RVA = "0x16E9108", Offset = "0x16E9108", Length = "0x8C")]
	[Token(Token = "0x6000345")]
	public static Match Match(string input, string pattern, RegexOptions options, TimeSpan matchTimeout) { }

	[Address(RVA = "0x16E95D8", Offset = "0x16E95D8", Length = "0x6C")]
	[Token(Token = "0x6000347")]
	public Match Match(string input, int startat) { }

	[Address(RVA = "0x16E9094", Offset = "0x16E9094", Length = "0x74")]
	[Token(Token = "0x6000344")]
	public static Match Match(string input, string pattern) { }

	[Address(RVA = "0x16E9570", Offset = "0x16E9570", Length = "0x68")]
	[Token(Token = "0x6000346")]
	public Match Match(string input) { }

	[Address(RVA = "0x16E9644", Offset = "0x16E9644", Length = "0xC8")]
	[Token(Token = "0x6000348")]
	public MatchCollection Matches(string input, int startat) { }

	[Address(RVA = "0x16E9A44", Offset = "0x16E9A44", Length = "0x94")]
	[Token(Token = "0x600034F")]
	public static string Replace(string input, string pattern, MatchEvaluator evaluator, RegexOptions options, TimeSpan matchTimeout) { }

	[Address(RVA = "0x16E9B44", Offset = "0x16E9B44", Length = "0xD0")]
	[Token(Token = "0x6000351")]
	public string Replace(string input, MatchEvaluator evaluator, int count, int startat) { }

	[Address(RVA = "0x16E970C", Offset = "0x16E970C", Length = "0x7C")]
	[Token(Token = "0x6000349")]
	public static string Replace(string input, string pattern, string replacement) { }

	[Address(RVA = "0x16E9788", Offset = "0x16E9788", Length = "0x94")]
	[Token(Token = "0x600034A")]
	public static string Replace(string input, string pattern, string replacement, RegexOptions options, TimeSpan matchTimeout) { }

	[Address(RVA = "0x16E9C14", Offset = "0x16E9C14", Length = "0x384")]
	[Token(Token = "0x6000352")]
	private static string Replace(MatchEvaluator evaluator, Regex regex, string input, int count, int startat) { }

	[Address(RVA = "0x16E9960", Offset = "0x16E9960", Length = "0x68")]
	[Token(Token = "0x600034C")]
	public string Replace(string input, string replacement, int count) { }

	[Address(RVA = "0x16E981C", Offset = "0x16E981C", Length = "0x6C")]
	[Token(Token = "0x600034B")]
	public string Replace(string input, string replacement) { }

	[Address(RVA = "0x16E99C8", Offset = "0x16E99C8", Length = "0x7C")]
	[Token(Token = "0x600034E")]
	public static string Replace(string input, string pattern, MatchEvaluator evaluator) { }

	[Address(RVA = "0x16E9AD8", Offset = "0x16E9AD8", Length = "0x6C")]
	[Token(Token = "0x6000350")]
	public string Replace(string input, MatchEvaluator evaluator) { }

	[Address(RVA = "0x16E9888", Offset = "0x16E9888", Length = "0xD8")]
	[Token(Token = "0x600034D")]
	public string Replace(string input, string replacement, int count, int startat) { }

	[Address(RVA = "0x16E6BC8", Offset = "0x16E6BC8", Length = "0x2A8")]
	[Token(Token = "0x6000361")]
	internal Match Run(bool quick, int prevlen, string input, int beginning, int length, int startat) { }

	[Address(RVA = "0x16EA5C0", Offset = "0x16EA5C0", Length = "0x38")]
	[Token(Token = "0x6000359")]
	private override void System.Runtime.Serialization.ISerializable.GetObjectData(SerializationInfo si, StreamingContext context) { }

	[Address(RVA = "0x16EA6FC", Offset = "0x16EA6FC", Length = "0x8")]
	[Token(Token = "0x600035D")]
	public virtual string ToString() { }

	[Address(RVA = "0x16E8DC4", Offset = "0x16E8DC4", Length = "0xFC")]
	[Token(Token = "0x600033F")]
	private static bool TryGetCacheValue(CachedCodeEntryKey key, out CachedCodeEntry entry) { }

	[Address(RVA = "0x16E8EC0", Offset = "0x16E8EC0", Length = "0xE4")]
	[Token(Token = "0x6000340")]
	private static bool TryGetCacheValueSmall(CachedCodeEntryKey key, out CachedCodeEntry entry) { }

	[Address(RVA = "0x16EA704", Offset = "0x16EA704", Length = "0x100")]
	[Token(Token = "0x6000363")]
	internal bool UseOptionInvariant() { }

	[Address(RVA = "0x16E900C", Offset = "0x16E900C", Length = "0xC")]
	[Token(Token = "0x6000362")]
	protected private bool UseOptionR() { }

	[Address(RVA = "0x16EA308", Offset = "0x16EA308", Length = "0x158")]
	[Token(Token = "0x6000354")]
	protected private static void ValidateMatchTimeout(TimeSpan matchTimeout) { }

}

