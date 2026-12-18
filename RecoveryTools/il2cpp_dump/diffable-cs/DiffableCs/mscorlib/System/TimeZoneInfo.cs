namespace System;

[Token(Token = "0x2000068")]
[TypeForwardedFrom("System.Core, Version=2.0.5.0, Culture=Neutral, PublicKeyToken=7cec85d7bea7798e")]
public sealed class TimeZoneInfo : IEquatable<TimeZoneInfo>, ISerializable, IDeserializationCallback
{
	[CompilerGenerated]
	[Token(Token = "0x2000070")]
	private sealed class <>c
	{
		[Token(Token = "0x40001D3")]
		public static readonly <>c <>9; //Field offset: 0x0
		[Token(Token = "0x40001D4")]
		public static Func<Char, Boolean> <>9__34_1; //Field offset: 0x8
		[Token(Token = "0x40001D5")]
		public static Func<Char, Boolean> <>9__34_0; //Field offset: 0x10
		[Token(Token = "0x40001D6")]
		public static Func<Char, Boolean> <>9__35_0; //Field offset: 0x18
		[Token(Token = "0x40001D7")]
		public static Func<Char, Boolean> <>9__37_0; //Field offset: 0x20
		[Token(Token = "0x40001D8")]
		public static Func<Char, Boolean> <>9__38_0; //Field offset: 0x28
		[Token(Token = "0x40001D9")]
		public static Comparison<AdjustmentRule> <>9__161_0; //Field offset: 0x30

		[Address(RVA = "0x12241B8", Offset = "0x12241B8", Length = "0x5C")]
		[Token(Token = "0x6000357")]
		private static <>c() { }

		[Address(RVA = "0x1224214", Offset = "0x1224214", Length = "0x8")]
		[Token(Token = "0x6000358")]
		public <>c() { }

		[Address(RVA = "0x122435C", Offset = "0x122435C", Length = "0x88")]
		[Token(Token = "0x600035E")]
		internal int <CreateLocalUnity>b__161_0(AdjustmentRule rule1, AdjustmentRule rule2) { }

		[Address(RVA = "0x1224334", Offset = "0x1224334", Length = "0x18")]
		[Token(Token = "0x600035C")]
		internal bool <TZif_ParsePosixDate>b__37_0(char c) { }

		[Address(RVA = "0x122422C", Offset = "0x122422C", Length = "0x48")]
		[Token(Token = "0x600035A")]
		internal bool <TZif_ParsePosixName>b__34_0(char c) { }

		[Address(RVA = "0x122421C", Offset = "0x122421C", Length = "0x10")]
		[Token(Token = "0x6000359")]
		internal bool <TZif_ParsePosixName>b__34_1(char c) { }

		[Address(RVA = "0x12242D4", Offset = "0x12242D4", Length = "0x60")]
		[Token(Token = "0x600035B")]
		internal bool <TZif_ParsePosixOffset>b__35_0(char c) { }

		[Address(RVA = "0x122434C", Offset = "0x122434C", Length = "0x10")]
		[Token(Token = "0x600035D")]
		internal bool <TZif_ParsePosixTime>b__38_0(char c) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x200006F")]
	private sealed class <>c__DisplayClass16_0
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40001CD")]
		public string localtimeFilePath; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40001CE")]
		public string posixrulesFilePath; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x40001CF")]
		public Byte[] buffer; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x40001D0")]
		public Byte[] rawData; //Field offset: 0x28
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x40001D1")]
		public string id; //Field offset: 0x30
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x40001D2")]
		public string timeZoneDirectory; //Field offset: 0x38

		[Address(RVA = "0x1219DDC", Offset = "0x1219DDC", Length = "0x8")]
		[Token(Token = "0x6000355")]
		public <>c__DisplayClass16_0() { }

		[Address(RVA = "0x12240B8", Offset = "0x12240B8", Length = "0x100")]
		[Token(Token = "0x6000356")]
		internal bool <FindTimeZoneId>b__0(string filePath) { }

	}

	[Token(Token = "0x200006C")]
	internal sealed class AdjustmentRule : IEquatable<AdjustmentRule>, ISerializable, IDeserializationCallback
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40001BF")]
		private readonly DateTime _dateStart; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40001C0")]
		private readonly DateTime _dateEnd; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x40001C1")]
		private readonly TimeSpan _daylightDelta; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x40001C2")]
		private readonly TransitionTime _daylightTransitionStart; //Field offset: 0x28
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x40001C3")]
		private readonly TransitionTime _daylightTransitionEnd; //Field offset: 0x40
		[FieldOffset(Offset = "0x58")]
		[Token(Token = "0x40001C4")]
		private readonly TimeSpan _baseUtcOffsetDelta; //Field offset: 0x58
		[FieldOffset(Offset = "0x60")]
		[Token(Token = "0x40001C5")]
		private readonly bool _noDaylightTransitions; //Field offset: 0x60

		[Token(Token = "0x17000043")]
		internal TimeSpan BaseUtcOffsetDelta
		{
			[Address(RVA = "0x12226B4", Offset = "0x12226B4", Length = "0x8")]
			[Token(Token = "0x6000331")]
			internal get { } //Length: 8
		}

		[Token(Token = "0x1700003F")]
		public DateTime DateEnd
		{
			[Address(RVA = "0x122267C", Offset = "0x122267C", Length = "0x8")]
			[Token(Token = "0x600032D")]
			 get { } //Length: 8
		}

		[Token(Token = "0x1700003E")]
		public DateTime DateStart
		{
			[Address(RVA = "0x1222674", Offset = "0x1222674", Length = "0x8")]
			[Token(Token = "0x600032C")]
			 get { } //Length: 8
		}

		[Token(Token = "0x17000040")]
		public TimeSpan DaylightDelta
		{
			[Address(RVA = "0x1222684", Offset = "0x1222684", Length = "0x8")]
			[Token(Token = "0x600032E")]
			 get { } //Length: 8
		}

		[Token(Token = "0x17000042")]
		public TransitionTime DaylightTransitionEnd
		{
			[Address(RVA = "0x12226A0", Offset = "0x12226A0", Length = "0x14")]
			[Token(Token = "0x6000330")]
			 get { } //Length: 20
		}

		[Token(Token = "0x17000041")]
		public TransitionTime DaylightTransitionStart
		{
			[Address(RVA = "0x122268C", Offset = "0x122268C", Length = "0x14")]
			[Token(Token = "0x600032F")]
			 get { } //Length: 20
		}

		[Token(Token = "0x17000045")]
		internal bool HasDaylightSaving
		{
			[Address(RVA = "0x121E35C", Offset = "0x121E35C", Length = "0x164")]
			[Token(Token = "0x6000333")]
			internal get { } //Length: 356
		}

		[Token(Token = "0x17000044")]
		internal bool NoDaylightTransitions
		{
			[Address(RVA = "0x12226BC", Offset = "0x12226BC", Length = "0x8")]
			[Token(Token = "0x6000332")]
			internal get { } //Length: 8
		}

		[Address(RVA = "0x122354C", Offset = "0x122354C", Length = "0x38")]
		[Token(Token = "0x600033F")]
		internal AdjustmentRule() { }

		[Address(RVA = "0x1222828", Offset = "0x1222828", Length = "0xC4")]
		[Token(Token = "0x6000336")]
		private AdjustmentRule(DateTime dateStart, DateTime dateEnd, TimeSpan daylightDelta, TransitionTime daylightTransitionStart, TransitionTime daylightTransitionEnd, TimeSpan baseUtcOffsetDelta, bool noDaylightTransitions) { }

		[Address(RVA = "0x1223164", Offset = "0x1223164", Length = "0x3E8")]
		[Token(Token = "0x600033E")]
		private AdjustmentRule(SerializationInfo info, StreamingContext context) { }

		[Address(RVA = "0x121B410", Offset = "0x121B410", Length = "0xC8")]
		[Token(Token = "0x6000338")]
		internal static AdjustmentRule CreateAdjustmentRule(DateTime dateStart, DateTime dateEnd, TimeSpan daylightDelta, TransitionTime daylightTransitionStart, TransitionTime daylightTransitionEnd, TimeSpan baseUtcOffsetDelta, bool noDaylightTransitions) { }

		[Address(RVA = "0x12223E0", Offset = "0x12223E0", Length = "0xE8")]
		[Token(Token = "0x6000337")]
		public static AdjustmentRule CreateAdjustmentRule(DateTime dateStart, DateTime dateEnd, TimeSpan daylightDelta, TransitionTime daylightTransitionStart, TransitionTime daylightTransitionEnd) { }

		[Address(RVA = "0x121F3A4", Offset = "0x121F3A4", Length = "0x164")]
		[Token(Token = "0x6000334")]
		public override bool Equals(AdjustmentRule other) { }

		[Address(RVA = "0x12226B4", Offset = "0x12226B4", Length = "0x8")]
		[Token(Token = "0x6000331")]
		internal TimeSpan get_BaseUtcOffsetDelta() { }

		[Address(RVA = "0x122267C", Offset = "0x122267C", Length = "0x8")]
		[Token(Token = "0x600032D")]
		public DateTime get_DateEnd() { }

		[Address(RVA = "0x1222674", Offset = "0x1222674", Length = "0x8")]
		[Token(Token = "0x600032C")]
		public DateTime get_DateStart() { }

		[Address(RVA = "0x1222684", Offset = "0x1222684", Length = "0x8")]
		[Token(Token = "0x600032E")]
		public TimeSpan get_DaylightDelta() { }

		[Address(RVA = "0x12226A0", Offset = "0x12226A0", Length = "0x14")]
		[Token(Token = "0x6000330")]
		public TransitionTime get_DaylightTransitionEnd() { }

		[Address(RVA = "0x122268C", Offset = "0x122268C", Length = "0x14")]
		[Token(Token = "0x600032F")]
		public TransitionTime get_DaylightTransitionStart() { }

		[Address(RVA = "0x121E35C", Offset = "0x121E35C", Length = "0x164")]
		[Token(Token = "0x6000333")]
		internal bool get_HasDaylightSaving() { }

		[Address(RVA = "0x12226BC", Offset = "0x12226BC", Length = "0x8")]
		[Token(Token = "0x6000332")]
		internal bool get_NoDaylightTransitions() { }

		[Address(RVA = "0x12227D0", Offset = "0x12227D0", Length = "0x58")]
		[Token(Token = "0x6000335")]
		public virtual int GetHashCode() { }

		[Address(RVA = "0x12208F8", Offset = "0x12208F8", Length = "0x118")]
		[Token(Token = "0x600033A")]
		internal bool IsEndDateMarkerForEndOfYear() { }

		[Address(RVA = "0x12207E0", Offset = "0x12207E0", Length = "0x118")]
		[Token(Token = "0x6000339")]
		internal bool IsStartDateMarkerForBeginningOfYear() { }

		[Address(RVA = "0x1222E10", Offset = "0x1222E10", Length = "0x114")]
		[Token(Token = "0x600033C")]
		private override void System.Runtime.Serialization.IDeserializationCallback.OnDeserialization(object sender) { }

		[Address(RVA = "0x1222F24", Offset = "0x1222F24", Length = "0x240")]
		[Token(Token = "0x600033D")]
		private override void System.Runtime.Serialization.ISerializable.GetObjectData(SerializationInfo info, StreamingContext context) { }

		[Address(RVA = "0x12228EC", Offset = "0x12228EC", Length = "0x4E8")]
		[Token(Token = "0x600033B")]
		private static void ValidateAdjustmentRule(DateTime dateStart, DateTime dateEnd, TimeSpan daylightDelta, TransitionTime daylightTransitionStart, TransitionTime daylightTransitionEnd, bool noDaylightTransitions) { }

	}

	[Token(Token = "0x200006E")]
	private sealed class CachedData
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40001CC")]
		private TimeZoneInfo _localTimeZone; //Field offset: 0x10

		[Token(Token = "0x1700004C")]
		public TimeZoneInfo Local
		{
			[Address(RVA = "0x121DA6C", Offset = "0x121DA6C", Length = "0x38")]
			[Token(Token = "0x6000352")]
			 get { } //Length: 56
		}

		[Address(RVA = "0x1222634", Offset = "0x1222634", Length = "0x8")]
		[Token(Token = "0x6000354")]
		public CachedData() { }

		[Address(RVA = "0x1223F2C", Offset = "0x1223F2C", Length = "0x18C")]
		[Token(Token = "0x6000351")]
		private TimeZoneInfo CreateLocal() { }

		[Address(RVA = "0x121DA6C", Offset = "0x121DA6C", Length = "0x38")]
		[Token(Token = "0x6000352")]
		public TimeZoneInfo get_Local() { }

		[Address(RVA = "0x121DB1C", Offset = "0x121DB1C", Length = "0x8C")]
		[Token(Token = "0x6000353")]
		public DateTimeKind GetCorrespondingKind(TimeZoneInfo timeZone) { }

	}

	[IsReadOnly]
	[Token(Token = "0x200006D")]
	internal struct TransitionTime : IEquatable<TransitionTime>, ISerializable, IDeserializationCallback
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40001C6")]
		private readonly DateTime _timeOfDay; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40001C7")]
		private readonly byte _month; //Field offset: 0x8
		[FieldOffset(Offset = "0x9")]
		[Token(Token = "0x40001C8")]
		private readonly byte _week; //Field offset: 0x9
		[FieldOffset(Offset = "0xA")]
		[Token(Token = "0x40001C9")]
		private readonly byte _day; //Field offset: 0xA
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40001CA")]
		private readonly DayOfWeek _dayOfWeek; //Field offset: 0xC
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40001CB")]
		private readonly bool _isFixedDateRule; //Field offset: 0x10

		[Token(Token = "0x17000049")]
		public int Day
		{
			[Address(RVA = "0x122359C", Offset = "0x122359C", Length = "0x8")]
			[Token(Token = "0x6000343")]
			 get { } //Length: 8
		}

		[Token(Token = "0x1700004A")]
		public DayOfWeek DayOfWeek
		{
			[Address(RVA = "0x12235A4", Offset = "0x12235A4", Length = "0x8")]
			[Token(Token = "0x6000344")]
			 get { } //Length: 8
		}

		[Token(Token = "0x1700004B")]
		public bool IsFixedDateRule
		{
			[Address(RVA = "0x12235AC", Offset = "0x12235AC", Length = "0x8")]
			[Token(Token = "0x6000345")]
			 get { } //Length: 8
		}

		[Token(Token = "0x17000047")]
		public int Month
		{
			[Address(RVA = "0x122358C", Offset = "0x122358C", Length = "0x8")]
			[Token(Token = "0x6000341")]
			 get { } //Length: 8
		}

		[Token(Token = "0x17000046")]
		public DateTime TimeOfDay
		{
			[Address(RVA = "0x1223584", Offset = "0x1223584", Length = "0x8")]
			[Token(Token = "0x6000340")]
			 get { } //Length: 8
		}

		[Token(Token = "0x17000048")]
		public int Week
		{
			[Address(RVA = "0x1223594", Offset = "0x1223594", Length = "0x8")]
			[Token(Token = "0x6000342")]
			 get { } //Length: 8
		}

		[Address(RVA = "0x1223C00", Offset = "0x1223C00", Length = "0x32C")]
		[Token(Token = "0x6000350")]
		private TransitionTime(SerializationInfo info, StreamingContext context) { }

		[Address(RVA = "0x122364C", Offset = "0x122364C", Length = "0x70")]
		[Token(Token = "0x600034A")]
		private TransitionTime(DateTime timeOfDay, int month, int week, int day, DayOfWeek dayOfWeek, bool isFixedDateRule) { }

		[Address(RVA = "0x121B79C", Offset = "0x121B79C", Length = "0x60")]
		[Token(Token = "0x600034B")]
		public static TransitionTime CreateFixedDateRule(DateTime timeOfDay, int month, int day) { }

		[Address(RVA = "0x121C7DC", Offset = "0x121C7DC", Length = "0x68")]
		[Token(Token = "0x600034C")]
		public static TransitionTime CreateFloatingDateRule(DateTime timeOfDay, int month, int week, DayOfWeek dayOfWeek) { }

		[Address(RVA = "0x12235B4", Offset = "0x12235B4", Length = "0x90")]
		[Token(Token = "0x6000346")]
		public virtual bool Equals(object obj) { }

		[Address(RVA = "0x12226F8", Offset = "0x12226F8", Length = "0xD8")]
		[Token(Token = "0x6000348")]
		public override bool Equals(TransitionTime other) { }

		[Address(RVA = "0x122359C", Offset = "0x122359C", Length = "0x8")]
		[Token(Token = "0x6000343")]
		public int get_Day() { }

		[Address(RVA = "0x12235A4", Offset = "0x12235A4", Length = "0x8")]
		[Token(Token = "0x6000344")]
		public DayOfWeek get_DayOfWeek() { }

		[Address(RVA = "0x12235AC", Offset = "0x12235AC", Length = "0x8")]
		[Token(Token = "0x6000345")]
		public bool get_IsFixedDateRule() { }

		[Address(RVA = "0x122358C", Offset = "0x122358C", Length = "0x8")]
		[Token(Token = "0x6000341")]
		public int get_Month() { }

		[Address(RVA = "0x1223584", Offset = "0x1223584", Length = "0x8")]
		[Token(Token = "0x6000340")]
		public DateTime get_TimeOfDay() { }

		[Address(RVA = "0x1223594", Offset = "0x1223594", Length = "0x8")]
		[Token(Token = "0x6000342")]
		public int get_Week() { }

		[Address(RVA = "0x1223644", Offset = "0x1223644", Length = "0x8")]
		[Token(Token = "0x6000349")]
		public virtual int GetHashCode() { }

		[Address(RVA = "0x12226C4", Offset = "0x12226C4", Length = "0x34")]
		[Token(Token = "0x6000347")]
		public static bool op_Inequality(TransitionTime t1, TransitionTime t2) { }

		[Address(RVA = "0x122396C", Offset = "0x122396C", Length = "0xEC")]
		[Token(Token = "0x600034E")]
		private override void System.Runtime.Serialization.IDeserializationCallback.OnDeserialization(object sender) { }

		[Address(RVA = "0x1223A58", Offset = "0x1223A58", Length = "0x1A8")]
		[Token(Token = "0x600034F")]
		private override void System.Runtime.Serialization.ISerializable.GetObjectData(SerializationInfo info, StreamingContext context) { }

		[Address(RVA = "0x12236BC", Offset = "0x12236BC", Length = "0x2B0")]
		[Token(Token = "0x600034D")]
		private static void ValidateTransitionTime(DateTime timeOfDay, int month, int week, int day, DayOfWeek dayOfWeek) { }

	}

	[Token(Token = "0x200006A")]
	private struct TZifHead
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40001B3")]
		public readonly uint Magic; //Field offset: 0x0
		[FieldOffset(Offset = "0x4")]
		[Token(Token = "0x40001B4")]
		public readonly TZVersion Version; //Field offset: 0x4
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40001B5")]
		public readonly uint IsGmtCount; //Field offset: 0x8
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40001B6")]
		public readonly uint IsStdCount; //Field offset: 0xC
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40001B7")]
		public readonly uint LeapCount; //Field offset: 0x10
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x40001B8")]
		public readonly uint TimeCount; //Field offset: 0x14
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40001B9")]
		public readonly uint TypeCount; //Field offset: 0x18
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x40001BA")]
		public readonly uint CharCount; //Field offset: 0x1C

		[Address(RVA = "0x121D2F0", Offset = "0x121D2F0", Length = "0x1AC")]
		[Token(Token = "0x600032B")]
		public TZifHead(Byte[] data, int index) { }

	}

	[Token(Token = "0x2000069")]
	private struct TZifType
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40001B0")]
		public readonly TimeSpan UtcOffset; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40001B1")]
		public readonly bool IsDst; //Field offset: 0x8
		[FieldOffset(Offset = "0x9")]
		[Token(Token = "0x40001B2")]
		public readonly byte AbbreviationIndex; //Field offset: 0x9

		[Address(RVA = "0x121D49C", Offset = "0x121D49C", Length = "0x13C")]
		[Token(Token = "0x600032A")]
		public TZifType(Byte[] data, int index) { }

	}

	[Token(Token = "0x200006B")]
	private enum TZVersion
	{
		V1 = 0,
		V2 = 1,
		V3 = 2,
	}

	[Token(Token = "0x40001AA")]
	private static readonly TimeZoneInfo s_utcTimeZone; //Field offset: 0x0
	[Token(Token = "0x40001AB")]
	private static CachedData s_cachedData; //Field offset: 0x8
	[Token(Token = "0x40001AC")]
	private static readonly DateTime s_maxDateOnly; //Field offset: 0x10
	[Token(Token = "0x40001AD")]
	private static readonly DateTime s_minDateOnly; //Field offset: 0x18
	[Token(Token = "0x40001AE")]
	private static readonly TimeSpan MaxOffset; //Field offset: 0x20
	[Token(Token = "0x40001AF")]
	private static readonly TimeSpan MinOffset; //Field offset: 0x28
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40001A3")]
	private readonly string _id; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40001A4")]
	private readonly string _displayName; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40001A5")]
	private readonly string _standardDisplayName; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40001A6")]
	private readonly string _daylightDisplayName; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x40001A7")]
	private readonly TimeSpan _baseUtcOffset; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x40001A8")]
	private readonly bool _supportsDaylightSavingTime; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x40001A9")]
	private readonly AdjustmentRule[] _adjustmentRules; //Field offset: 0x40

	[Token(Token = "0x1700003B")]
	public TimeSpan BaseUtcOffset
	{
		[Address(RVA = "0x121D644", Offset = "0x121D644", Length = "0x8")]
		[Token(Token = "0x60002F6")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700003A")]
	public string DaylightName
	{
		[Address(RVA = "0x121D620", Offset = "0x121D620", Length = "0x24")]
		[Token(Token = "0x60002F5")]
		 get { } //Length: 36
	}

	[Token(Token = "0x17000038")]
	public string DisplayName
	{
		[Address(RVA = "0x121D5D8", Offset = "0x121D5D8", Length = "0x24")]
		[Token(Token = "0x60002F3")]
		 get { } //Length: 36
	}

	[Token(Token = "0x1700003C")]
	public static TimeZoneInfo Local
	{
		[Address(RVA = "0x121A894", Offset = "0x121A894", Length = "0x80")]
		[Token(Token = "0x6000303")]
		 get { } //Length: 128
	}

	[Token(Token = "0x17000039")]
	public string StandardName
	{
		[Address(RVA = "0x121D5FC", Offset = "0x121D5FC", Length = "0x24")]
		[Token(Token = "0x60002F4")]
		 get { } //Length: 36
	}

	[Token(Token = "0x1700003D")]
	public static TimeZoneInfo Utc
	{
		[Address(RVA = "0x121F52C", Offset = "0x121F52C", Length = "0x58")]
		[Token(Token = "0x6000305")]
		 get { } //Length: 88
	}

	[Address(RVA = "0x12224C8", Offset = "0x12224C8", Length = "0x16C")]
	[Token(Token = "0x6000328")]
	private static TimeZoneInfo() { }

	[Address(RVA = "0x1217DF8", Offset = "0x1217DF8", Length = "0x480")]
	[Token(Token = "0x60002CE")]
	private TimeZoneInfo(Byte[] data, string id, bool dstDisabled) { }

	[Address(RVA = "0x121FBA8", Offset = "0x121FBA8", Length = "0x3B8")]
	[Token(Token = "0x600030B")]
	private TimeZoneInfo(SerializationInfo info, StreamingContext context) { }

	[Address(RVA = "0x121F584", Offset = "0x121F584", Length = "0xE0")]
	[Token(Token = "0x6000306")]
	private TimeZoneInfo(string id, TimeSpan baseUtcOffset, string displayName, string standardDisplayName, string daylightDisplayName, AdjustmentRule[] adjustmentRules, bool disableDaylightSavingTime) { }

	[Address(RVA = "0x122263C", Offset = "0x122263C", Length = "0x38")]
	[Token(Token = "0x6000329")]
	internal TimeZoneInfo() { }

	[Address(RVA = "0x1220A10", Offset = "0x1220A10", Length = "0x240")]
	[Token(Token = "0x6000318")]
	private static bool CheckIsDst(DateTime startTime, DateTime time, DateTime endTime, bool ignoreYearAdjustment, AdjustmentRule rule) { }

	[Address(RVA = "0x122011C", Offset = "0x122011C", Length = "0x1B0")]
	[Token(Token = "0x600030E")]
	private int CompareAdjustmentRuleToDateTime(AdjustmentRule rule, AdjustmentRule previousRule, DateTime dateTime, DateTime dateOnly, bool dateTimeisUtc) { }

	[Address(RVA = "0x1219DE4", Offset = "0x1219DE4", Length = "0x398")]
	[Token(Token = "0x60002D7")]
	private static bool CompareTimeZoneFile(string filePath, Byte[] buffer, Byte[] rawData) { }

	[Address(RVA = "0x1220488", Offset = "0x1220488", Length = "0x8")]
	[Token(Token = "0x6000310")]
	private DateTime ConvertFromUtc(DateTime dateTime, TimeSpan daylightDelta, TimeSpan baseUtcOffsetDelta) { }

	[Address(RVA = "0x121DBA8", Offset = "0x121DBA8", Length = "0x88")]
	[Token(Token = "0x60002FC")]
	internal static DateTime ConvertTime(DateTime dateTime, TimeZoneInfo sourceTimeZone, TimeZoneInfo destinationTimeZone, TimeZoneInfoOptions flags) { }

	[Address(RVA = "0x121DE48", Offset = "0x121DE48", Length = "0x468")]
	[Token(Token = "0x60002FD")]
	private static DateTime ConvertTime(DateTime dateTime, TimeZoneInfo sourceTimeZone, TimeZoneInfo destinationTimeZone, TimeZoneInfoOptions flags, CachedData cachedData) { }

	[Address(RVA = "0x121EFE8", Offset = "0x121EFE8", Length = "0xF4")]
	[Token(Token = "0x60002FE")]
	internal static DateTime ConvertTimeToUtc(DateTime dateTime, TimeZoneInfoOptions flags) { }

	[Address(RVA = "0x12202D4", Offset = "0x12202D4", Length = "0x1B4")]
	[Token(Token = "0x6000311")]
	private DateTime ConvertToFromUtc(DateTime dateTime, TimeSpan daylightDelta, TimeSpan baseUtcOffsetDelta, bool convertToUtc) { }

	[Address(RVA = "0x12202CC", Offset = "0x12202CC", Length = "0x8")]
	[Token(Token = "0x600030F")]
	private DateTime ConvertToUtc(DateTime dateTime, TimeSpan daylightDelta, TimeSpan baseUtcOffsetDelta) { }

	[Address(RVA = "0x121EDC8", Offset = "0x121EDC8", Length = "0x220")]
	[Token(Token = "0x6000312")]
	private static DateTime ConvertUtcToTimeZone(long ticks, TimeZoneInfo destinationTimeZone, out bool isAmbiguousLocalDst) { }

	[Address(RVA = "0x1221BDC", Offset = "0x1221BDC", Length = "0x804")]
	[Token(Token = "0x6000326")]
	private static List<AdjustmentRule> CreateAdjustmentRule(int year, out Int64[] data, out String[] names) { }

	[Address(RVA = "0x121F6F8", Offset = "0x121F6F8", Length = "0x104")]
	[Token(Token = "0x6000308")]
	public static TimeZoneInfo CreateCustomTimeZone(string id, TimeSpan baseUtcOffset, string displayName, string standardDisplayName, string daylightDisplayName, AdjustmentRule[] adjustmentRules, bool disableDaylightSavingTime) { }

	[Address(RVA = "0x121F664", Offset = "0x121F664", Length = "0x94")]
	[Token(Token = "0x6000307")]
	public static TimeZoneInfo CreateCustomTimeZone(string id, TimeSpan baseUtcOffset, string displayName, string standardDisplayName) { }

	[Address(RVA = "0x121A324", Offset = "0x121A324", Length = "0x4C4")]
	[Token(Token = "0x6000327")]
	private static TimeZoneInfo CreateLocalUnity() { }

	[Address(RVA = "0x12198A8", Offset = "0x12198A8", Length = "0x534")]
	[Token(Token = "0x60002D5")]
	private static void EnumerateFilesRecursively(string path, Predicate<String> condition) { }

	[Address(RVA = "0x121F2A0", Offset = "0x121F2A0", Length = "0x64")]
	[Token(Token = "0x6000300")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x121F0DC", Offset = "0x121F0DC", Length = "0x50")]
	[Token(Token = "0x60002FF")]
	public override bool Equals(TimeZoneInfo other) { }

	[Address(RVA = "0x121944C", Offset = "0x121944C", Length = "0x274")]
	[Token(Token = "0x60002D6")]
	private static string FindTimeZoneId(Byte[] rawData) { }

	[Address(RVA = "0x1219340", Offset = "0x1219340", Length = "0x10C")]
	[Token(Token = "0x60002D3")]
	private static string FindTimeZoneIdUsingReadLink(string tzFilePath) { }

	[Address(RVA = "0x121D644", Offset = "0x121D644", Length = "0x8")]
	[Token(Token = "0x60002F6")]
	public TimeSpan get_BaseUtcOffset() { }

	[Address(RVA = "0x121D620", Offset = "0x121D620", Length = "0x24")]
	[Token(Token = "0x60002F5")]
	public string get_DaylightName() { }

	[Address(RVA = "0x121D5D8", Offset = "0x121D5D8", Length = "0x24")]
	[Token(Token = "0x60002F3")]
	public string get_DisplayName() { }

	[Address(RVA = "0x121A894", Offset = "0x121A894", Length = "0x80")]
	[Token(Token = "0x6000303")]
	public static TimeZoneInfo get_Local() { }

	[Address(RVA = "0x121D5FC", Offset = "0x121D5FC", Length = "0x24")]
	[Token(Token = "0x60002F4")]
	public string get_StandardName() { }

	[Address(RVA = "0x121F52C", Offset = "0x121F52C", Length = "0x58")]
	[Token(Token = "0x6000305")]
	public static TimeZoneInfo get_Utc() { }

	[Address(RVA = "0x121FF60", Offset = "0x121FF60", Length = "0x1BC")]
	[Token(Token = "0x600030D")]
	private AdjustmentRule GetAdjustmentRuleForTime(DateTime dateTime, bool dateTimeisUtc, out Nullable<Int32>& ruleIndex) { }

	[Address(RVA = "0x121E350", Offset = "0x121E350", Length = "0xC")]
	[Token(Token = "0x600030C")]
	private AdjustmentRule GetAdjustmentRuleForTime(DateTime dateTime, out Nullable<Int32>& ruleIndex) { }

	[Address(RVA = "0x121A81C", Offset = "0x121A81C", Length = "0x78")]
	[Token(Token = "0x60002DB")]
	internal static TimeSpan GetDateTimeNowUtcOffsetFromUtc(DateTime time, out bool isAmbiguousLocalDst) { }

	[Address(RVA = "0x122111C", Offset = "0x122111C", Length = "0x78")]
	[Token(Token = "0x6000316")]
	private TimeSpan GetDaylightSavingsEndOffsetFromUtc(TimeSpan baseUtcOffset, AdjustmentRule rule) { }

	[Address(RVA = "0x1221054", Offset = "0x1221054", Length = "0xC8")]
	[Token(Token = "0x6000315")]
	private TimeSpan GetDaylightSavingsStartOffsetFromUtc(TimeSpan baseUtcOffset, AdjustmentRule rule, Nullable<Int32> ruleIndex) { }

	[Address(RVA = "0x121E4C0", Offset = "0x121E4C0", Length = "0x12C")]
	[Token(Token = "0x6000313")]
	private DaylightTimeStruct GetDaylightTime(int year, AdjustmentRule rule, Nullable<Int32> ruleIndex) { }

	[Address(RVA = "0x12196C0", Offset = "0x12196C0", Length = "0x1E8")]
	[Token(Token = "0x60002D4")]
	private static string GetDirectoryEntryFullPath(ref DirectoryEntry dirent, string currentPath) { }

	[Address(RVA = "0x121F304", Offset = "0x121F304", Length = "0xA0")]
	[Token(Token = "0x6000301")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x1220C50", Offset = "0x1220C50", Length = "0x404")]
	[Token(Token = "0x6000319")]
	private static bool GetIsAmbiguousTime(DateTime time, AdjustmentRule rule, DaylightTimeStruct daylightTime) { }

	[Address(RVA = "0x121E9F8", Offset = "0x121E9F8", Length = "0x3D0")]
	[Token(Token = "0x6000314")]
	private static bool GetIsDaylightSavings(DateTime time, AdjustmentRule rule, DaylightTimeStruct daylightTime, TimeZoneInfoOptions flags) { }

	[Address(RVA = "0x1221194", Offset = "0x1221194", Length = "0x840")]
	[Token(Token = "0x6000317")]
	private static bool GetIsDaylightSavingsFromUtc(DateTime time, int year, TimeSpan utc, AdjustmentRule rule, Nullable<Int32> ruleIndex, out bool isAmbiguousLocalDst, TimeZoneInfo zone) { }

	[Address(RVA = "0x121E5EC", Offset = "0x121E5EC", Length = "0x40C")]
	[Token(Token = "0x600031A")]
	private static bool GetIsInvalidTime(DateTime time, AdjustmentRule rule, DaylightTimeStruct daylightTime) { }

	[Address(RVA = "0x1218C70", Offset = "0x1218C70", Length = "0x4C")]
	[Token(Token = "0x60002CF")]
	private static TimeZoneInfo GetLocalTimeZone(CachedData cachedData) { }

	[Address(RVA = "0x1218CBC", Offset = "0x1218CBC", Length = "0x164")]
	[Token(Token = "0x60002D8")]
	private static TimeZoneInfo GetLocalTimeZoneFromTzFile() { }

	[Address(RVA = "0x121D9D0", Offset = "0x121D9D0", Length = "0x9C")]
	[Token(Token = "0x60002F9")]
	internal static TimeSpan GetLocalUtcOffset(DateTime dateTime, TimeZoneInfoOptions flags) { }

	[Address(RVA = "0x121D64C", Offset = "0x121D64C", Length = "0x178")]
	[Token(Token = "0x60002F7")]
	private AdjustmentRule GetPreviousAdjustmentRule(AdjustmentRule rule, Nullable<Int32> ruleIndex) { }

	[Address(RVA = "0x1219204", Offset = "0x1219204", Length = "0x13C")]
	[Token(Token = "0x60002DA")]
	private static string GetTimeZoneDirectory() { }

	[Address(RVA = "0x1221BC4", Offset = "0x1221BC4", Length = "0x18")]
	[Token(Token = "0x6000325")]
	private static string GetTimeZoneDirectoryUnity() { }

	[Address(RVA = "0x121A17C", Offset = "0x121A17C", Length = "0x1A8")]
	[Token(Token = "0x60002D9")]
	private static TimeZoneInfo GetTimeZoneFromTzData(Byte[] rawData, string id) { }

	[Address(RVA = "0x1218FDC", Offset = "0x1218FDC", Length = "0x98")]
	[Token(Token = "0x60002D1")]
	private static string GetTzEnvironmentVariable() { }

	[Address(RVA = "0x1221AFC", Offset = "0x1221AFC", Length = "0xC8")]
	[Token(Token = "0x6000322")]
	private static TimeSpan GetUtcOffset(TimeSpan baseUtcOffset, AdjustmentRule adjustmentRule) { }

	[Address(RVA = "0x121DCA0", Offset = "0x121DCA0", Length = "0x1A8")]
	[Token(Token = "0x600031B")]
	private static TimeSpan GetUtcOffset(DateTime time, TimeZoneInfo zone, TimeZoneInfoOptions flags) { }

	[Address(RVA = "0x121D838", Offset = "0x121D838", Length = "0x198")]
	[Token(Token = "0x60002FB")]
	private TimeSpan GetUtcOffset(DateTime dateTime, TimeZoneInfoOptions flags, CachedData cachedData) { }

	[Address(RVA = "0x121D7C4", Offset = "0x121D7C4", Length = "0x74")]
	[Token(Token = "0x60002F8")]
	public TimeSpan GetUtcOffset(DateTime dateTime) { }

	[Address(RVA = "0x121DAA4", Offset = "0x121DAA4", Length = "0x78")]
	[Token(Token = "0x60002FA")]
	internal TimeSpan GetUtcOffset(DateTime dateTime, TimeZoneInfoOptions flags) { }

	[Address(RVA = "0x121DC30", Offset = "0x121DC30", Length = "0x70")]
	[Token(Token = "0x600031C")]
	private static TimeSpan GetUtcOffsetFromUtc(DateTime time, TimeZoneInfo zone) { }

	[Address(RVA = "0x121A914", Offset = "0x121A914", Length = "0x2D0")]
	[Token(Token = "0x600031E")]
	internal static TimeSpan GetUtcOffsetFromUtc(DateTime time, TimeZoneInfo zone, out bool isDaylightSavings, out bool isAmbiguousLocalDst) { }

	[Address(RVA = "0x1220490", Offset = "0x1220490", Length = "0x80")]
	[Token(Token = "0x600031D")]
	private static TimeSpan GetUtcOffsetFromUtc(DateTime time, TimeZoneInfo zone, out bool isDaylightSavings) { }

	[Address(RVA = "0x121F12C", Offset = "0x121F12C", Length = "0x174")]
	[Token(Token = "0x6000302")]
	public bool HasSameRules(TimeZoneInfo other) { }

	[Address(RVA = "0x121B4D8", Offset = "0x121B4D8", Length = "0x74")]
	[Token(Token = "0x6000323")]
	private static bool IsValidAdjustmentRuleOffest(TimeSpan baseUtcOffset, AdjustmentRule adjustmentRule) { }

	[Address(RVA = "0x121B54C", Offset = "0x121B54C", Length = "0x250")]
	[Token(Token = "0x6000324")]
	private static void NormalizeAdjustmentRuleOffset(TimeSpan baseUtcOffset, ref AdjustmentRule adjustmentRule) { }

	[Address(RVA = "0x121C338", Offset = "0x121C338", Length = "0x2A8")]
	[Token(Token = "0x60002E2")]
	private static DateTime ParseTimeOfDay(string time) { }

	[Address(RVA = "0x121F7FC", Offset = "0x121F7FC", Length = "0x1D4")]
	[Token(Token = "0x6000309")]
	private override void System.Runtime.Serialization.IDeserializationCallback.OnDeserialization(object sender) { }

	[Address(RVA = "0x121F9D0", Offset = "0x121F9D0", Length = "0x1D8")]
	[Token(Token = "0x600030A")]
	private override void System.Runtime.Serialization.ISerializable.GetObjectData(SerializationInfo info, StreamingContext context) { }

	[Address(RVA = "0x121F508", Offset = "0x121F508", Length = "0x24")]
	[Token(Token = "0x6000304")]
	public virtual string ToString() { }

	[Address(RVA = "0x1220510", Offset = "0x1220510", Length = "0x2D0")]
	[Token(Token = "0x600031F")]
	internal static DateTime TransitionTimeToDateTime(int year, TransitionTime transitionTime) { }

	[Address(RVA = "0x1218E20", Offset = "0x1218E20", Length = "0x1BC")]
	[Token(Token = "0x60002D0")]
	private static bool TryGetLocalTzFile(out Byte[] rawData, out string id) { }

	[Address(RVA = "0x1219074", Offset = "0x1219074", Length = "0x190")]
	[Token(Token = "0x60002D2")]
	private static bool TryLoadTzFile(string tzFilePath, ref Byte[] rawData, ref string id) { }

	[Address(RVA = "0x121B31C", Offset = "0x121B31C", Length = "0xF4")]
	[Token(Token = "0x60002DE")]
	private static TimeSpan TZif_CalculateTransitionOffsetFromBase(TimeSpan transitionOffset, TimeSpan timeZoneBaseUtcOffset) { }

	[Address(RVA = "0x121B7FC", Offset = "0x121B7FC", Length = "0x490")]
	[Token(Token = "0x60002E0")]
	private static AdjustmentRule TZif_CreateAdjustmentRuleForPosixFormat(string posixFormat, DateTime startTransitionDate, TimeSpan timeZoneBaseUtcOffset) { }

	[Address(RVA = "0x121C0E0", Offset = "0x121C0E0", Length = "0x258")]
	[Token(Token = "0x60002E3")]
	private static Nullable<TransitionTime> TZif_CreateTransitionTimeFromPosixRule(string date, string time) { }

	[Address(RVA = "0x121ABE4", Offset = "0x121ABE4", Length = "0x688")]
	[Token(Token = "0x60002DD")]
	private static void TZif_GenerateAdjustmentRule(ref int index, TimeSpan timeZoneBaseUtcOffset, List<AdjustmentRule> rulesList, DateTime[] dts, Byte[] typeOfLocalTime, TZifType[] transitionTypes, Boolean[] StandardTime, Boolean[] GmtTime, string futureTransitionsPosixFormat) { }

	[Address(RVA = "0x12187DC", Offset = "0x12187DC", Length = "0x14C")]
	[Token(Token = "0x60002DC")]
	private static void TZif_GenerateAdjustmentRules(out AdjustmentRule[] rules, TimeSpan baseUtcOffset, DateTime[] dts, Byte[] typeOfLocalTime, TZifType[] transitionType, Boolean[] StandardTime, Boolean[] GmtTime, string futureTransitionsPosixFormat) { }

	[Address(RVA = "0x121B26C", Offset = "0x121B26C", Length = "0xB0")]
	[Token(Token = "0x60002DF")]
	private static TZifType TZif_GetEarlyDateTransitionType(TZifType[] transitionTypes) { }

	[Address(RVA = "0x1218778", Offset = "0x1218778", Length = "0x64")]
	[Token(Token = "0x60002ED")]
	private static string TZif_GetZoneAbbreviation(string zoneAbbreviations, int index) { }

	[Address(RVA = "0x121C844", Offset = "0x121C844", Length = "0x1E0")]
	[Token(Token = "0x60002E4")]
	private static void TZif_ParseJulianDay(string date, out int month, out int day) { }

	[Address(RVA = "0x121C5E0", Offset = "0x121C5E0", Length = "0x1FC")]
	[Token(Token = "0x60002E5")]
	private static bool TZif_ParseMDateRule(string dateRule, out int month, out int week, out DayOfWeek dayOfWeek) { }

	[Address(RVA = "0x121BE88", Offset = "0x121BE88", Length = "0x258")]
	[Token(Token = "0x60002E1")]
	private static Nullable<TimeSpan> TZif_ParseOffsetString(string offset) { }

	[Address(RVA = "0x121CEEC", Offset = "0x121CEEC", Length = "0x10C")]
	[Token(Token = "0x60002EA")]
	private static string TZif_ParsePosixDate(string posixFormat, ref int index) { }

	[Address(RVA = "0x121CD64", Offset = "0x121CD64", Length = "0xDC")]
	[Token(Token = "0x60002E9")]
	private static void TZif_ParsePosixDateTime(string posixFormat, ref int index, out string date, out string time) { }

	[Address(RVA = "0x121BC8C", Offset = "0x121BC8C", Length = "0x1FC")]
	[Token(Token = "0x60002E6")]
	private static bool TZif_ParsePosixFormat(string posixFormat, out string standardName, out string standardOffset, out string daylightSavingsName, out string daylightSavingsOffset, out string start, out string startTime, out string end, out string endTime) { }

	[Address(RVA = "0x121CA24", Offset = "0x121CA24", Length = "0x234")]
	[Token(Token = "0x60002E7")]
	private static string TZif_ParsePosixName(string posixFormat, ref int index) { }

	[Address(RVA = "0x121CC58", Offset = "0x121CC58", Length = "0x10C")]
	[Token(Token = "0x60002E8")]
	private static string TZif_ParsePosixOffset(string posixFormat, ref int index) { }

	[Address(RVA = "0x121CE40", Offset = "0x121CE40", Length = "0xAC")]
	[Token(Token = "0x60002EC")]
	private static string TZif_ParsePosixString(string posixFormat, ref int index, Func<Char, Boolean> breakCondition) { }

	[Address(RVA = "0x121CFF8", Offset = "0x121CFF8", Length = "0x10C")]
	[Token(Token = "0x60002EB")]
	private static string TZif_ParsePosixTime(string posixFormat, ref int index) { }

	[Address(RVA = "0x1218278", Offset = "0x1218278", Length = "0x500")]
	[Token(Token = "0x60002F2")]
	private static void TZif_ParseRaw(Byte[] data, out TZifHead t, out DateTime[] dts, out Byte[] typeOfLocalTime, out TZifType[] transitionType, out string zoneAbbreviations, out Boolean[] StandardTime, out Boolean[] GmtTime, out string futureTransitionsPosixFormat) { }

	[Address(RVA = "0x121D104", Offset = "0x121D104", Length = "0x30")]
	[Token(Token = "0x60002EE")]
	private static int TZif_ToInt32(Byte[] value, int startIndex) { }

	[Address(RVA = "0x121D134", Offset = "0x121D134", Length = "0x30")]
	[Token(Token = "0x60002EF")]
	private static long TZif_ToInt64(Byte[] value, int startIndex) { }

	[Address(RVA = "0x121D164", Offset = "0x121D164", Length = "0x98")]
	[Token(Token = "0x60002F0")]
	private static long TZif_ToUnixTime(Byte[] value, int startIndex, TZVersion version) { }

	[Address(RVA = "0x121D1FC", Offset = "0x121D1FC", Length = "0xF4")]
	[Token(Token = "0x60002F1")]
	private static DateTime TZif_UnixTimeToDateTime(long unixTime) { }

	[Address(RVA = "0x12219D4", Offset = "0x12219D4", Length = "0xF0")]
	[Token(Token = "0x6000321")]
	internal static bool UtcOffsetOutOfRange(TimeSpan offset) { }

	[Address(RVA = "0x1218928", Offset = "0x1218928", Length = "0x348")]
	[Token(Token = "0x6000320")]
	private static void ValidateTimeZoneInfo(string id, TimeSpan baseUtcOffset, AdjustmentRule[] adjustmentRules, out bool adjustmentRulesSupportDst) { }

}

