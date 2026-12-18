namespace UnityEngine.Rendering;

[Token(Token = "0x2000080")]
public abstract class DebugDisplayStats
{
	[CompilerGenerated]
	[Token(Token = "0x2000083")]
	private sealed class <>c__DisplayClass19_0
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000198")]
		public TProfileId samplerId; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000199")]
		public ProfilingSampler sampler; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400019A")]
		public DebugProfilingType<TProfileId> type; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400019B")]
		public DebugDisplayStats<TProfileId> <>4__this; //Field offset: 0x0

		[Address(RVA = "0xF6CF48", Offset = "0xF6CF48", Length = "0x8")]
		[Token(Token = "0x600055F")]
		public <>c__DisplayClass19_0() { }

		[Address(RVA = "0xF6CF50", Offset = "0xF6CF50", Length = "0x16C")]
		[Token(Token = "0x6000560")]
		internal object <BuildProfilingSamplerWidgetList>b__1() { }

	}

	[CompilerGenerated]
	[Token(Token = "0x2000084")]
	private sealed class <>c__DisplayClass19_1
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400019C")]
		public TProfileId samplerId; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400019D")]
		public DebugDisplayStats<TProfileId> <>4__this; //Field offset: 0x0

		[Address(RVA = "0xF6D0BC", Offset = "0xF6D0BC", Length = "0x8")]
		[Token(Token = "0x6000561")]
		public <>c__DisplayClass19_1() { }

		[Address(RVA = "0xF6D0C4", Offset = "0xF6D0C4", Length = "0x12C")]
		[Token(Token = "0x6000562")]
		internal bool <BuildProfilingSamplerWidgetList>b__2() { }

	}

	[CompilerGenerated]
	[Token(Token = "0x2000085")]
	private sealed class <>c__DisplayClass19_2
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400019E")]
		public ProfilingSampler sampler; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400019F")]
		public <>c__DisplayClass19_1<TProfileId> CS$<>8__locals1; //Field offset: 0x0

		[Address(RVA = "0xF6D1F0", Offset = "0xF6D1F0", Length = "0x8")]
		[Token(Token = "0x6000563")]
		public <>c__DisplayClass19_2() { }

		[Address(RVA = "0xF6D1F8", Offset = "0xF6D1F8", Length = "0x104")]
		[Token(Token = "0x6000564")]
		internal Value <BuildProfilingSamplerWidgetList>b__3(DebugProfilingType<TProfileId> e) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x2000086")]
	private sealed class <>c__DisplayClass6_0
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40001A0")]
		public Type type; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40001A1")]
		public Func<MemberInfo, Boolean> <>9__0; //Field offset: 0x0

		[Address(RVA = "0xF706A8", Offset = "0xF706A8", Length = "0x8")]
		[Token(Token = "0x6000565")]
		public <>c__DisplayClass6_0() { }

		[Address(RVA = "0xF706B0", Offset = "0xF706B0", Length = "0x64")]
		[Token(Token = "0x6000566")]
		internal bool <GetProfilerIdsToDisplay>b__0(MemberInfo m) { }

	}

	[Token(Token = "0x2000081")]
	private class AccumulatedTiming
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000192")]
		public float accumulatedValue; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000193")]
		public float lastAverage; //Field offset: 0x0

		[Address(RVA = "0xF8380C", Offset = "0xF8380C", Length = "0x8")]
		[Token(Token = "0x600055E")]
		public AccumulatedTiming() { }

		[Address(RVA = "0xF837F4", Offset = "0xF837F4", Length = "0x18")]
		[Token(Token = "0x600055D")]
		internal void UpdateLastAverage(int frameCount) { }

	}

	[Token(Token = "0x2000082")]
	private enum DebugProfilingType
	{
		CPU = 0,
		InlineCPU = 1,
		GPU = 2,
	}

	[Token(Token = "0x400018A")]
	private static readonly String[] k_DetailedStatsColumnLabels; //Field offset: 0x0
	[Token(Token = "0x400018F")]
	private const float k_AccumulationTimeInSeconds = 1; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400018B")]
	private Dictionary<TProfileId, AccumulatedTiming<TProfileId>>[] m_AccumulatedTiming; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400018C")]
	private float m_TimeSinceLastAvgValue; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400018D")]
	private int m_AccumulatedFrames; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400018E")]
	private HashSet<TProfileId> m_HiddenProfileIds; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000190")]
	protected bool averageProfilerTimingsOverASecond; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000191")]
	protected bool hideEmptyScopes; //Field offset: 0x0

	[Address(RVA = "0xFBAFC4", Offset = "0xFBAFC4", Length = "0x130")]
	[Token(Token = "0x600055B")]
	private static DebugDisplayStats`1() { }

	[Address(RVA = "0xFBADEC", Offset = "0xFBADEC", Length = "0x1D8")]
	[Token(Token = "0x600055A")]
	protected DebugDisplayStats`1() { }

	[Address(RVA = "0xFBB0F4", Offset = "0xFBB0F4", Length = "0x364")]
	[CompilerGenerated]
	[Token(Token = "0x600055C")]
	private Value <BuildProfilingSamplerWidgetList>g__CreateWidgetForSampler|19_0(TProfileId samplerId, ProfilingSampler sampler, DebugProfilingType<TProfileId> type) { }

	[Address(RVA = "0xFB9CC4", Offset = "0xFB9CC4", Length = "0x100")]
	[Token(Token = "0x6000556")]
	protected Widget BuildDetailedStatsList(string title, List<TProfileId> samplers) { }

	[Address(RVA = "0xFBA6B8", Offset = "0xFBA6B8", Length = "0x734")]
	[Token(Token = "0x6000559")]
	private ObservableList<Widget> BuildProfilingSamplerWidgetList(IEnumerable<TProfileId> samplers) { }

	[Token(Token = "0x6000551")]
	public abstract void DisableProfilingRecorders() { }

	[Token(Token = "0x6000550")]
	public abstract void EnableProfilingRecorders() { }

	[Address(RVA = "0xFB9794", Offset = "0xFB9794", Length = "0x49C")]
	[Token(Token = "0x6000554")]
	protected List<TProfileId> GetProfilerIdsToDisplay() { }

	[Address(RVA = "0xFBA574", Offset = "0xFBA574", Length = "0x144")]
	[Token(Token = "0x6000558")]
	private float GetSamplerTiming(TProfileId samplerId, ProfilingSampler sampler, DebugProfilingType<TProfileId> type) { }

	[Token(Token = "0x6000552")]
	public abstract void RegisterDebugUI(List<Widget> list) { }

	[Token(Token = "0x6000553")]
	public abstract void Update() { }

	[Address(RVA = "0xFB9C30", Offset = "0xFB9C30", Length = "0x94")]
	[Token(Token = "0x6000555")]
	protected void UpdateDetailedStats(List<TProfileId> samplers) { }

	[Address(RVA = "0xFB9DC4", Offset = "0xFB9DC4", Length = "0x7B0")]
	[Token(Token = "0x6000557")]
	private void UpdateListOfAveragedProfilerTimings(bool needUpdatingAverages, List<TProfileId> samplers) { }

}

