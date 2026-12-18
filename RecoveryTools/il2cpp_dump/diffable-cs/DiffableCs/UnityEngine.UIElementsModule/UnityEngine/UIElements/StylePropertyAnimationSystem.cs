namespace UnityEngine.UIElements;

[Token(Token = "0x200040F")]
[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
internal class StylePropertyAnimationSystem : IStylePropertyAnimationSystem
{
	[Token(Token = "0x2000411")]
	private struct AnimationDataSet
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000D6D")]
		public VisualElement[] elements; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000D6E")]
		public StylePropertyId[] properties; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000D6F")]
		public TTimingData[] timing; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000D70")]
		public TStyleData[] style; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000D71")]
		public int count; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000D72")]
		private Dictionary<ElementPropertyPair, Int32> indices; //Field offset: 0x0

		[Token(Token = "0x17000867")]
		private int capacity
		{
			[Address(RVA = "0xF84C68", Offset = "0xF84C68", Length = "0x18")]
			[Token(Token = "0x6001EB5")]
			private get { } //Length: 24
			[Address(RVA = "0xF84C80", Offset = "0xF84C80", Length = "0xD8")]
			[Token(Token = "0x6001EB6")]
			private set { } //Length: 216
		}

		[Address(RVA = "0xF84FBC", Offset = "0xF84FBC", Length = "0x340")]
		[Token(Token = "0x6001EBA")]
		public void Add(VisualElement owner, StylePropertyId prop, TTimingData timingData, TStyleData styleData) { }

		[Address(RVA = "0xF84EC8", Offset = "0xF84EC8", Length = "0x54")]
		[Token(Token = "0x6001EB8")]
		public static AnimationDataSet<TTimingData, TStyleData> Create() { }

		[Address(RVA = "0xF84C68", Offset = "0xF84C68", Length = "0x18")]
		[Token(Token = "0x6001EB5")]
		private int get_capacity() { }

		[Address(RVA = "0xF85A88", Offset = "0xF85A88", Length = "0xD0")]
		[Token(Token = "0x6001EBF")]
		public void GetActivePropertiesForElement(VisualElement ve, List<StylePropertyId> outProperties) { }

		[Address(RVA = "0xF84F1C", Offset = "0xF84F1C", Length = "0xA0")]
		[Token(Token = "0x6001EB9")]
		public bool IndexOf(VisualElement ve, StylePropertyId prop, out int index) { }

		[Address(RVA = "0xF84D58", Offset = "0xF84D58", Length = "0x170")]
		[Token(Token = "0x6001EB7")]
		private void LocalInit() { }

		[Address(RVA = "0xF852FC", Offset = "0xF852FC", Length = "0x420")]
		[Token(Token = "0x6001EBB")]
		public void Remove(int cancelledIndex) { }

		[Address(RVA = "0xF858FC", Offset = "0xF858FC", Length = "0x94")]
		[Token(Token = "0x6001EBD")]
		public void RemoveAll(VisualElement ve) { }

		[Address(RVA = "0xF85990", Offset = "0xF85990", Length = "0xF8")]
		[Token(Token = "0x6001EBE")]
		public void RemoveAll() { }

		[Address(RVA = "0xF8571C", Offset = "0xF8571C", Length = "0x1E0")]
		[Token(Token = "0x6001EBC")]
		public void Replace(int index, TTimingData timingData, TStyleData styleData) { }

		[Address(RVA = "0xF84C80", Offset = "0xF84C80", Length = "0xD8")]
		[Token(Token = "0x6001EB6")]
		private void set_capacity(int value) { }

	}

	[Token(Token = "0x2000412")]
	private struct ElementPropertyPair
	{
		[Token(Token = "0x2000413")]
		private class EqualityComparer : IEqualityComparer<ElementPropertyPair>
		{

			[Address(RVA = "0x1B8718C", Offset = "0x1B8718C", Length = "0x8")]
			[Token(Token = "0x6001EC4")]
			public EqualityComparer() { }

			[Address(RVA = "0x1B87194", Offset = "0x1B87194", Length = "0x10")]
			[Token(Token = "0x6001EC2")]
			public override bool Equals(ElementPropertyPair x, ElementPropertyPair y) { }

			[Address(RVA = "0x1B871A4", Offset = "0x1B871A4", Length = "0x38")]
			[Token(Token = "0x6001EC3")]
			public override int GetHashCode(ElementPropertyPair obj) { }

		}

		[Token(Token = "0x4000D73")]
		public static readonly IEqualityComparer<ElementPropertyPair> Comparer; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000D74")]
		public readonly VisualElement element; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000D75")]
		public readonly StylePropertyId property; //Field offset: 0x8

		[Address(RVA = "0x1B8711C", Offset = "0x1B8711C", Length = "0x70")]
		[Token(Token = "0x6001EC1")]
		private static ElementPropertyPair() { }

		[Address(RVA = "0x1B87110", Offset = "0x1B87110", Length = "0xC")]
		[Token(Token = "0x6001EC0")]
		public ElementPropertyPair(VisualElement element, StylePropertyId property) { }

	}

	[Flags]
	[Token(Token = "0x2000410")]
	private enum TransitionState
	{
		None = 0,
		Running = 1,
		Started = 2,
		Ended = 4,
		Canceled = 8,
	}

	[Token(Token = "0x2000414")]
	private abstract class Values
	{

		[Address(RVA = "0x1B871DC", Offset = "0x1B871DC", Length = "0x8")]
		[Token(Token = "0x6001ECE")]
		protected Values() { }

		[Token(Token = "0x6001EC5")]
		public abstract void CancelAllAnimations() { }

		[Token(Token = "0x6001EC6")]
		public abstract void CancelAllAnimations(VisualElement ve) { }

		[Token(Token = "0x6001EC7")]
		public abstract void CancelAnimation(VisualElement ve, StylePropertyId id) { }

		[Token(Token = "0x6001EC9")]
		public abstract void GetAllAnimations(VisualElement ve, List<StylePropertyId> outPropertyIds) { }

		[Token(Token = "0x6001ECA")]
		public abstract void Update(long currentTimeMs) { }

		[Token(Token = "0x6001EC8")]
		public abstract void UpdateAnimation(VisualElement ve, StylePropertyId id) { }

		[Token(Token = "0x6001ECC")]
		protected abstract void UpdateComputedStyle() { }

		[Token(Token = "0x6001ECD")]
		protected abstract void UpdateComputedStyle(int i) { }

		[Token(Token = "0x6001ECB")]
		protected abstract void UpdateValues() { }

	}

	[Token(Token = "0x2000415")]
	private abstract class Values : Values
	{
		[Token(Token = "0x200041A")]
		internal struct EmptyData
		{
			[Token(Token = "0x4000D8C")]
			public static EmptyData<T> Default; //Field offset: 0x0

			[Address(RVA = "0xFD3368", Offset = "0xFD3368", Length = "0x40")]
			[Token(Token = "0x6001EF2")]
			private static EmptyData() { }

		}

		[Token(Token = "0x2000419")]
		internal struct StyleData
		{
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000D88")]
			public T startValue; //Field offset: 0x0
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000D89")]
			public T endValue; //Field offset: 0x0
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000D8A")]
			public T reversingAdjustedStartValue; //Field offset: 0x0
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000D8B")]
			public T currentValue; //Field offset: 0x0

		}

		[Token(Token = "0x2000418")]
		internal struct TimingData
		{
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000D81")]
			public long startTimeMs; //Field offset: 0x0
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000D82")]
			public int durationMs; //Field offset: 0x0
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000D83")]
			public Func<Single, Single> easingCurve; //Field offset: 0x0
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000D84")]
			public float easedProgress; //Field offset: 0x0
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000D85")]
			public float reversingShorteningFactor; //Field offset: 0x0
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000D86")]
			public bool isStarted; //Field offset: 0x0
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000D87")]
			public int delayMs; //Field offset: 0x0

		}

		[Token(Token = "0x2000416")]
		private class TransitionEventsFrameState
		{
			[CompilerGenerated]
			[Token(Token = "0x2000417")]
			private sealed class <>c
			{
				[Token(Token = "0x4000D80")]
				public static readonly <>c<T> <>9; //Field offset: 0x0

				[Address(RVA = "0xF68A6C", Offset = "0xF68A6C", Length = "0xD8")]
				[Token(Token = "0x6001EEF")]
				private static <>c() { }

				[Address(RVA = "0xF68B44", Offset = "0xF68B44", Length = "0x8")]
				[Token(Token = "0x6001EF0")]
				public <>c() { }

				[Address(RVA = "0xF68B4C", Offset = "0xF68B4C", Length = "0x6C")]
				[Token(Token = "0x6001EF1")]
				internal Queue<EventBase> <.cctor>b__11_0() { }

			}

			[Token(Token = "0x4000D7B")]
			private static readonly ObjectPool<Queue`1<EventBase>> k_EventQueuePool; //Field offset: 0x0
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000D7C")]
			public readonly Dictionary<ElementPropertyPair, TransitionState> elementPropertyStateDelta; //Field offset: 0x0
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000D7D")]
			public readonly Dictionary<ElementPropertyPair, Queue`1<EventBase>> elementPropertyQueuedEvents; //Field offset: 0x0
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000D7E")]
			public IPanel panel; //Field offset: 0x0
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000D7F")]
			private int m_ChangesCount; //Field offset: 0x0

			[Address(RVA = "0x107502C", Offset = "0x107502C", Length = "0x1C8")]
			[Token(Token = "0x6001EEE")]
			private static TransitionEventsFrameState() { }

			[Address(RVA = "0x1074F24", Offset = "0x1074F24", Length = "0x108")]
			[Token(Token = "0x6001EED")]
			public TransitionEventsFrameState() { }

			[Address(RVA = "0x1074AC4", Offset = "0x1074AC4", Length = "0x460")]
			[Token(Token = "0x6001EEC")]
			public void Clear() { }

			[Address(RVA = "0x10749DC", Offset = "0x10749DC", Length = "0xB8")]
			[Token(Token = "0x6001EE8")]
			public static Queue<EventBase> GetPooledQueue() { }

			[Address(RVA = "0x1074A94", Offset = "0x1074A94", Length = "0x10")]
			[Token(Token = "0x6001EE9")]
			public void RegisterChange() { }

			[Address(RVA = "0x1074AB4", Offset = "0x1074AB4", Length = "0x10")]
			[Token(Token = "0x6001EEB")]
			public bool StateChanged() { }

			[Address(RVA = "0x1074AA4", Offset = "0x1074AA4", Length = "0x10")]
			[Token(Token = "0x6001EEA")]
			public void UnregisterChange() { }

		}

		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000D76")]
		private long m_CurrentTimeMs; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000D77")]
		private TransitionEventsFrameState<T> m_CurrentFrameEventsState; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000D78")]
		private TransitionEventsFrameState<T> m_NextFrameEventsState; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000D79")]
		public AnimationDataSet<TimingData<T>, StyleData<T>> running; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000D7A")]
		public AnimationDataSet<EmptyData<T>, T> completed; //Field offset: 0x0

		[Token(Token = "0x17000868")]
		public bool isEmpty
		{
			[Address(RVA = "0x10AFCC4", Offset = "0x10AFCC4", Length = "0x14")]
			[Token(Token = "0x6001ECF")]
			 get { } //Length: 20
		}

		[Token(Token = "0x17000869")]
		public abstract Func<T, T, Boolean> SameFunc
		{
			[Token(Token = "0x6001ED0")]
			 get { } //Length: 0
		}

		[Address(RVA = "0x10AFCE0", Offset = "0x10AFCE0", Length = "0x140")]
		[Token(Token = "0x6001ED2")]
		protected Values`1() { }

		[Address(RVA = "0x10B0C90", Offset = "0x10B0C90", Length = "0x41C")]
		[Token(Token = "0x6001EDB")]
		public virtual void CancelAllAnimations() { }

		[Address(RVA = "0x10B10AC", Offset = "0x10B10AC", Length = "0x468")]
		[Token(Token = "0x6001EDC")]
		public virtual void CancelAllAnimations(VisualElement ve) { }

		[Address(RVA = "0x10B1514", Offset = "0x10B1514", Length = "0x2CC")]
		[Token(Token = "0x6001EDD")]
		public virtual void CancelAnimation(VisualElement ve, StylePropertyId id) { }

		[Address(RVA = "0x10AFFAC", Offset = "0x10AFFAC", Length = "0x104")]
		[Token(Token = "0x6001ED5")]
		private void ClearEventQueue(ElementPropertyPair epp) { }

		[Address(RVA = "0x10B19BC", Offset = "0x10B19BC", Length = "0xF0")]
		[Token(Token = "0x6001EE2")]
		private int ComputeReversingDelay(int delayMs, float newReversingShorteningFactor) { }

		[Address(RVA = "0x10B18D8", Offset = "0x10B18D8", Length = "0xE4")]
		[Token(Token = "0x6001EE1")]
		private int ComputeReversingDuration(int newTransitionDurationMs, float newReversingShorteningFactor) { }

		[Address(RVA = "0x10B188C", Offset = "0x10B188C", Length = "0x4C")]
		[Token(Token = "0x6001EE0")]
		private float ComputeReversingShorteningFactor(int oldIndex) { }

		[Address(RVA = "0x10AFCD8", Offset = "0x10AFCD8", Length = "0x8")]
		[Token(Token = "0x6001ED1")]
		protected override bool ConvertUnits(VisualElement owner, StylePropertyId prop, ref T a, ref T b) { }

		[Address(RVA = "0x10B29BC", Offset = "0x10B29BC", Length = "0x134")]
		[Token(Token = "0x6001EE4")]
		private void ForceComputedStyleEndValue(int runningIndex) { }

		[Address(RVA = "0x10AFCC4", Offset = "0x10AFCC4", Length = "0x14")]
		[Token(Token = "0x6001ECF")]
		public bool get_isEmpty() { }

		[Token(Token = "0x6001ED0")]
		public abstract Func<T, T, Boolean> get_SameFunc() { }

		[Address(RVA = "0x10B1834", Offset = "0x10B1834", Length = "0x58")]
		[Token(Token = "0x6001EDF")]
		public virtual void GetAllAnimations(VisualElement ve, List<StylePropertyId> outPropertyIds) { }

		[Address(RVA = "0x10B2B7C", Offset = "0x10B2B7C", Length = "0x508")]
		[Token(Token = "0x6001EE6")]
		private void ProcessEventQueue() { }

		[Address(RVA = "0x10AFE30", Offset = "0x10AFE30", Length = "0x17C")]
		[Token(Token = "0x6001ED4")]
		private void QueueEvent(EventBase evt, ElementPropertyPair epp) { }

		[Address(RVA = "0x10B0770", Offset = "0x10B0770", Length = "0x2CC")]
		[Token(Token = "0x6001ED9")]
		private void QueueTransitionCancelEvent(VisualElement ve, int runningIndex, long panelElapsedMs) { }

		[Address(RVA = "0x10B0550", Offset = "0x10B0550", Length = "0x220")]
		[Token(Token = "0x6001ED8")]
		private void QueueTransitionEndEvent(VisualElement ve, int runningIndex) { }

		[Address(RVA = "0x10B00B0", Offset = "0x10B00B0", Length = "0x250")]
		[Token(Token = "0x6001ED6")]
		private void QueueTransitionRunEvent(VisualElement ve, int runningIndex) { }

		[Address(RVA = "0x10B0300", Offset = "0x10B0300", Length = "0x250")]
		[Token(Token = "0x6001ED7")]
		private void QueueTransitionStartEvent(VisualElement ve, int runningIndex) { }

		[Address(RVA = "0x10B0A3C", Offset = "0x10B0A3C", Length = "0x254")]
		[Token(Token = "0x6001EDA")]
		private void SendTransitionCancelEvent(VisualElement ve, int runningIndex, long panelElapsedMs) { }

		[Address(RVA = "0x10B1AAC", Offset = "0x10B1AAC", Length = "0xF10")]
		[Token(Token = "0x6001EE3")]
		public bool StartTransition(VisualElement owner, StylePropertyId prop, T startValue, T endValue, int durationMs, int delayMs, Func<Single, Single> easingCurve, long currentTimeMs) { }

		[Address(RVA = "0x10AFE20", Offset = "0x10AFE20", Length = "0x10")]
		[Token(Token = "0x6001ED3")]
		private void SwapFrameStates() { }

		[Address(RVA = "0x10B2AF0", Offset = "0x10B2AF0", Length = "0x8C")]
		[Token(Token = "0x6001EE5")]
		public virtual void Update(long currentTimeMs) { }

		[Address(RVA = "0x10B17E0", Offset = "0x10B17E0", Length = "0x54")]
		[Token(Token = "0x6001EDE")]
		public virtual void UpdateAnimation(VisualElement ve, StylePropertyId id) { }

		[Address(RVA = "0x10B3084", Offset = "0x10B3084", Length = "0x5E0")]
		[Token(Token = "0x6001EE7")]
		private void UpdateProgress(long currentTimeMs) { }

	}

	[Token(Token = "0x2000421")]
	private class ValuesBackground : ValuesDiscrete<Background>
	{

		[Address(RVA = "0x1B883E4", Offset = "0x1B883E4", Length = "0x48")]
		[Token(Token = "0x6001F1A")]
		public ValuesBackground() { }

		[Address(RVA = "0x1B88328", Offset = "0x1B88328", Length = "0xBC")]
		[Token(Token = "0x6001F19")]
		protected virtual void UpdateComputedStyle(int i) { }

		[Address(RVA = "0x1B88248", Offset = "0x1B88248", Length = "0xE0")]
		[Token(Token = "0x6001F18")]
		protected virtual void UpdateComputedStyle() { }

	}

	[Token(Token = "0x2000429")]
	private class ValuesBackgroundPosition : ValuesDiscrete<BackgroundPosition>
	{

		[Address(RVA = "0x1B89CA0", Offset = "0x1B89CA0", Length = "0x48")]
		[Token(Token = "0x6001F48")]
		public ValuesBackgroundPosition() { }

		[Address(RVA = "0x1B89BF0", Offset = "0x1B89BF0", Length = "0xB0")]
		[Token(Token = "0x6001F47")]
		protected virtual void UpdateComputedStyle(int i) { }

		[Address(RVA = "0x1B89B10", Offset = "0x1B89B10", Length = "0xE0")]
		[Token(Token = "0x6001F46")]
		protected virtual void UpdateComputedStyle() { }

	}

	[Token(Token = "0x200042A")]
	private class ValuesBackgroundRepeat : ValuesDiscrete<BackgroundRepeat>
	{

		[Address(RVA = "0x1B89E5C", Offset = "0x1B89E5C", Length = "0x48")]
		[Token(Token = "0x6001F4B")]
		public ValuesBackgroundRepeat() { }

		[Address(RVA = "0x1B89DB4", Offset = "0x1B89DB4", Length = "0xA8")]
		[Token(Token = "0x6001F4A")]
		protected virtual void UpdateComputedStyle(int i) { }

		[Address(RVA = "0x1B89CE8", Offset = "0x1B89CE8", Length = "0xCC")]
		[Token(Token = "0x6001F49")]
		protected virtual void UpdateComputedStyle() { }

	}

	[Token(Token = "0x200042B")]
	private class ValuesBackgroundSize : Values<BackgroundSize>
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
		[FieldOffset(Offset = "0x88")]
		[Token(Token = "0x4000D97")]
		private readonly Func<BackgroundSize, BackgroundSize, Boolean> <SameFunc>k__BackingField; //Field offset: 0x88

		[Token(Token = "0x17000874")]
		public virtual Func<BackgroundSize, BackgroundSize, Boolean> SameFunc
		{
			[Address(RVA = "0x1B89EA4", Offset = "0x1B89EA4", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x6001F4C")]
			 get { } //Length: 8
		}

		[Address(RVA = "0x1B8A254", Offset = "0x1B8A254", Length = "0x98")]
		[Token(Token = "0x6001F53")]
		public ValuesBackgroundSize() { }

		[Address(RVA = "0x1B89EF4", Offset = "0x1B89EF4", Length = "0x20")]
		[Token(Token = "0x6001F4E")]
		protected virtual bool ConvertUnits(VisualElement owner, StylePropertyId prop, ref BackgroundSize a, ref BackgroundSize b) { }

		[Address(RVA = "0x1B89EA4", Offset = "0x1B89EA4", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6001F4C")]
		public virtual Func<BackgroundSize, BackgroundSize, Boolean> get_SameFunc() { }

		[Address(RVA = "0x1B89EAC", Offset = "0x1B89EAC", Length = "0x48")]
		[Token(Token = "0x6001F4D")]
		private static bool IsSame(BackgroundSize a, BackgroundSize b) { }

		[Address(RVA = "0x1B8A0C4", Offset = "0x1B8A0C4", Length = "0xAC")]
		[Token(Token = "0x6001F51")]
		private static BackgroundSize Lerp(BackgroundSize a, BackgroundSize b, float t) { }

		[Address(RVA = "0x1B89F14", Offset = "0x1B89F14", Length = "0xE8")]
		[Token(Token = "0x6001F4F")]
		protected virtual void UpdateComputedStyle() { }

		[Address(RVA = "0x1B89FFC", Offset = "0x1B89FFC", Length = "0xC8")]
		[Token(Token = "0x6001F50")]
		protected virtual void UpdateComputedStyle(int i) { }

		[Address(RVA = "0x1B8A170", Offset = "0x1B8A170", Length = "0xE4")]
		[Token(Token = "0x6001F52")]
		protected virtual void UpdateValues() { }

	}

	[Token(Token = "0x200041E")]
	private class ValuesColor : Values<Color>
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
		[FieldOffset(Offset = "0x88")]
		[Token(Token = "0x4000D90")]
		private readonly Func<Color, Color, Boolean> <SameFunc>k__BackingField; //Field offset: 0x88

		[Token(Token = "0x1700086D")]
		public virtual Func<Color, Color, Boolean> SameFunc
		{
			[Address(RVA = "0x1B87C78", Offset = "0x1B87C78", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x6001F09")]
			 get { } //Length: 8
		}

		[Address(RVA = "0x1B87FF4", Offset = "0x1B87FF4", Length = "0x98")]
		[Token(Token = "0x6001F0F")]
		public ValuesColor() { }

		[Address(RVA = "0x1B87C78", Offset = "0x1B87C78", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6001F09")]
		public virtual Func<Color, Color, Boolean> get_SameFunc() { }

		[Address(RVA = "0x1B87C80", Offset = "0x1B87C80", Length = "0x138")]
		[Token(Token = "0x6001F0A")]
		private static bool IsSame(Color c, Color d) { }

		[Address(RVA = "0x1B87DB8", Offset = "0x1B87DB8", Length = "0x38")]
		[Token(Token = "0x6001F0B")]
		private static Color Lerp(Color a, Color b, float t) { }

		[Address(RVA = "0x1B87E74", Offset = "0x1B87E74", Length = "0xD4")]
		[Token(Token = "0x6001F0D")]
		protected virtual void UpdateComputedStyle() { }

		[Address(RVA = "0x1B87F48", Offset = "0x1B87F48", Length = "0xAC")]
		[Token(Token = "0x6001F0E")]
		protected virtual void UpdateComputedStyle(int i) { }

		[Address(RVA = "0x1B87DF0", Offset = "0x1B87DF0", Length = "0x84")]
		[Token(Token = "0x6001F0C")]
		protected virtual void UpdateValues() { }

	}

	[Token(Token = "0x200041F")]
	private abstract class ValuesDiscrete : Values<T>
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000D91")]
		private readonly Func<T, T, Boolean> <SameFunc>k__BackingField; //Field offset: 0x0

		[Token(Token = "0x1700086E")]
		public virtual Func<T, T, Boolean> SameFunc
		{
			[Address(RVA = "0x10AF6AC", Offset = "0x10AF6AC", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x6001F10")]
			 get { } //Length: 8
		}

		[Address(RVA = "0x10AFC50", Offset = "0x10AFC50", Length = "0x74")]
		[Token(Token = "0x6001F14")]
		protected ValuesDiscrete`1() { }

		[Address(RVA = "0x10AF6AC", Offset = "0x10AF6AC", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6001F10")]
		public virtual Func<T, T, Boolean> get_SameFunc() { }

		[Address(RVA = "0x10AF6B4", Offset = "0x10AF6B4", Length = "0x200")]
		[Token(Token = "0x6001F11")]
		private static bool IsSame(T a, T b) { }

		[Address(RVA = "0x10AF8B4", Offset = "0x10AF8B4", Length = "0x130")]
		[Token(Token = "0x6001F12")]
		private static T Lerp(T a, T b, float t) { }

		[Address(RVA = "0x10AF9E4", Offset = "0x10AF9E4", Length = "0x26C")]
		[Token(Token = "0x6001F13")]
		protected virtual void UpdateValues() { }

	}

	[Token(Token = "0x2000420")]
	private class ValuesEnum : ValuesDiscrete<Int32>
	{

		[Address(RVA = "0x1B88200", Offset = "0x1B88200", Length = "0x48")]
		[Token(Token = "0x6001F17")]
		public ValuesEnum() { }

		[Address(RVA = "0x1B88158", Offset = "0x1B88158", Length = "0xA8")]
		[Token(Token = "0x6001F16")]
		protected virtual void UpdateComputedStyle(int i) { }

		[Address(RVA = "0x1B8808C", Offset = "0x1B8808C", Length = "0xCC")]
		[Token(Token = "0x6001F15")]
		protected virtual void UpdateComputedStyle() { }

	}

	[Token(Token = "0x200041B")]
	private class ValuesFloat : Values<Single>
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
		[FieldOffset(Offset = "0x88")]
		[Token(Token = "0x4000D8D")]
		private readonly Func<Single, Single, Boolean> <SameFunc>k__BackingField; //Field offset: 0x88

		[Token(Token = "0x1700086A")]
		public virtual Func<Single, Single, Boolean> SameFunc
		{
			[Address(RVA = "0x1B871E4", Offset = "0x1B871E4", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x6001EF3")]
			 get { } //Length: 8
		}

		[Address(RVA = "0x1B87478", Offset = "0x1B87478", Length = "0x98")]
		[Token(Token = "0x6001EF9")]
		public ValuesFloat() { }

		[Address(RVA = "0x1B871E4", Offset = "0x1B871E4", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6001EF3")]
		public virtual Func<Single, Single, Boolean> get_SameFunc() { }

		[Address(RVA = "0x1B871EC", Offset = "0x1B871EC", Length = "0x88")]
		[Token(Token = "0x6001EF4")]
		private static bool IsSame(float a, float b) { }

		[Address(RVA = "0x1B87274", Offset = "0x1B87274", Length = "0x10")]
		[Token(Token = "0x6001EF5")]
		private static float Lerp(float a, float b, float t) { }

		[Address(RVA = "0x1B87304", Offset = "0x1B87304", Length = "0xCC")]
		[Token(Token = "0x6001EF7")]
		protected virtual void UpdateComputedStyle() { }

		[Address(RVA = "0x1B873D0", Offset = "0x1B873D0", Length = "0xA8")]
		[Token(Token = "0x6001EF8")]
		protected virtual void UpdateComputedStyle(int i) { }

		[Address(RVA = "0x1B87284", Offset = "0x1B87284", Length = "0x80")]
		[Token(Token = "0x6001EF6")]
		protected virtual void UpdateValues() { }

	}

	[Token(Token = "0x2000423")]
	private class ValuesFont : ValuesDiscrete<Font>
	{

		[Address(RVA = "0x1B88760", Offset = "0x1B88760", Length = "0x48")]
		[Token(Token = "0x6001F20")]
		public ValuesFont() { }

		[Address(RVA = "0x1B886B8", Offset = "0x1B886B8", Length = "0xA8")]
		[Token(Token = "0x6001F1F")]
		protected virtual void UpdateComputedStyle(int i) { }

		[Address(RVA = "0x1B885EC", Offset = "0x1B885EC", Length = "0xCC")]
		[Token(Token = "0x6001F1E")]
		protected virtual void UpdateComputedStyle() { }

	}

	[Token(Token = "0x2000422")]
	private class ValuesFontDefinition : ValuesDiscrete<FontDefinition>
	{

		[Address(RVA = "0x1B885A4", Offset = "0x1B885A4", Length = "0x48")]
		[Token(Token = "0x6001F1D")]
		public ValuesFontDefinition() { }

		[Address(RVA = "0x1B884FC", Offset = "0x1B884FC", Length = "0xA8")]
		[Token(Token = "0x6001F1C")]
		protected virtual void UpdateComputedStyle(int i) { }

		[Address(RVA = "0x1B8842C", Offset = "0x1B8842C", Length = "0xD0")]
		[Token(Token = "0x6001F1B")]
		protected virtual void UpdateComputedStyle() { }

	}

	[Token(Token = "0x200041C")]
	private class ValuesInt : Values<Int32>
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
		[FieldOffset(Offset = "0x88")]
		[Token(Token = "0x4000D8E")]
		private readonly Func<Int32, Int32, Boolean> <SameFunc>k__BackingField; //Field offset: 0x88

		[Token(Token = "0x1700086B")]
		public virtual Func<Int32, Int32, Boolean> SameFunc
		{
			[Address(RVA = "0x1B87510", Offset = "0x1B87510", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x6001EFA")]
			 get { } //Length: 8
		}

		[Address(RVA = "0x1B8781C", Offset = "0x1B8781C", Length = "0x98")]
		[Token(Token = "0x6001F00")]
		public ValuesInt() { }

		[Address(RVA = "0x1B87510", Offset = "0x1B87510", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6001EFA")]
		public virtual Func<Int32, Int32, Boolean> get_SameFunc() { }

		[Address(RVA = "0x1B87518", Offset = "0x1B87518", Length = "0xC")]
		[Token(Token = "0x6001EFB")]
		private static bool IsSame(int a, int b) { }

		[Address(RVA = "0x1B87524", Offset = "0x1B87524", Length = "0xEC")]
		[Token(Token = "0x6001EFC")]
		private static int Lerp(int a, int b, float t) { }

		[Address(RVA = "0x1B876A8", Offset = "0x1B876A8", Length = "0xCC")]
		[Token(Token = "0x6001EFE")]
		protected virtual void UpdateComputedStyle() { }

		[Address(RVA = "0x1B87774", Offset = "0x1B87774", Length = "0xA8")]
		[Token(Token = "0x6001EFF")]
		protected virtual void UpdateComputedStyle(int i) { }

		[Address(RVA = "0x1B87610", Offset = "0x1B87610", Length = "0x98")]
		[Token(Token = "0x6001EFD")]
		protected virtual void UpdateValues() { }

	}

	[Token(Token = "0x200041D")]
	private class ValuesLength : Values<Length>
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
		[FieldOffset(Offset = "0x88")]
		[Token(Token = "0x4000D8F")]
		private readonly Func<Length, Length, Boolean> <SameFunc>k__BackingField; //Field offset: 0x88

		[Token(Token = "0x1700086C")]
		public virtual Func<Length, Length, Boolean> SameFunc
		{
			[Address(RVA = "0x1B878B4", Offset = "0x1B878B4", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x6001F01")]
			 get { } //Length: 8
		}

		[Address(RVA = "0x1B87BE0", Offset = "0x1B87BE0", Length = "0x98")]
		[Token(Token = "0x6001F08")]
		public ValuesLength() { }

		[Address(RVA = "0x1B87958", Offset = "0x1B87958", Length = "0x28")]
		[Token(Token = "0x6001F03")]
		protected virtual bool ConvertUnits(VisualElement owner, StylePropertyId prop, ref Length a, ref Length b) { }

		[Address(RVA = "0x1B878B4", Offset = "0x1B878B4", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6001F01")]
		public virtual Func<Length, Length, Boolean> get_SameFunc() { }

		[Address(RVA = "0x1B878BC", Offset = "0x1B878BC", Length = "0x9C")]
		[Token(Token = "0x6001F02")]
		private static bool IsSame(Length a, Length b) { }

		[Address(RVA = "0x1B87980", Offset = "0x1B87980", Length = "0x3C")]
		[Token(Token = "0x6001F04")]
		internal static Length Lerp(Length a, Length b, float t) { }

		[Address(RVA = "0x1B87A6C", Offset = "0x1B87A6C", Length = "0xCC")]
		[Token(Token = "0x6001F06")]
		protected virtual void UpdateComputedStyle() { }

		[Address(RVA = "0x1B87B38", Offset = "0x1B87B38", Length = "0xA8")]
		[Token(Token = "0x6001F07")]
		protected virtual void UpdateComputedStyle(int i) { }

		[Address(RVA = "0x1B879BC", Offset = "0x1B879BC", Length = "0xB0")]
		[Token(Token = "0x6001F05")]
		protected virtual void UpdateValues() { }

	}

	[Token(Token = "0x2000426")]
	private class ValuesRotate : Values<Rotate>
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
		[FieldOffset(Offset = "0x88")]
		[Token(Token = "0x4000D94")]
		private readonly Func<Rotate, Rotate, Boolean> <SameFunc>k__BackingField; //Field offset: 0x88

		[Token(Token = "0x17000871")]
		public virtual Func<Rotate, Rotate, Boolean> SameFunc
		{
			[Address(RVA = "0x1B88EC8", Offset = "0x1B88EC8", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x6001F2F")]
			 get { } //Length: 8
		}

		[Address(RVA = "0x1B89218", Offset = "0x1B89218", Length = "0x98")]
		[Token(Token = "0x6001F35")]
		public ValuesRotate() { }

		[Address(RVA = "0x1B88EC8", Offset = "0x1B88EC8", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6001F2F")]
		public virtual Func<Rotate, Rotate, Boolean> get_SameFunc() { }

		[Address(RVA = "0x1B88ED0", Offset = "0x1B88ED0", Length = "0x48")]
		[Token(Token = "0x6001F30")]
		private static bool IsSame(Rotate a, Rotate b) { }

		[Address(RVA = "0x1B890C8", Offset = "0x1B890C8", Length = "0x7C")]
		[Token(Token = "0x6001F33")]
		private static Rotate Lerp(Rotate a, Rotate b, float t) { }

		[Address(RVA = "0x1B88F18", Offset = "0x1B88F18", Length = "0xE8")]
		[Token(Token = "0x6001F31")]
		protected virtual void UpdateComputedStyle() { }

		[Address(RVA = "0x1B89000", Offset = "0x1B89000", Length = "0xC8")]
		[Token(Token = "0x6001F32")]
		protected virtual void UpdateComputedStyle(int i) { }

		[Address(RVA = "0x1B89144", Offset = "0x1B89144", Length = "0xD4")]
		[Token(Token = "0x6001F34")]
		protected virtual void UpdateValues() { }

	}

	[Token(Token = "0x2000425")]
	private class ValuesScale : Values<Scale>
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
		[FieldOffset(Offset = "0x88")]
		[Token(Token = "0x4000D93")]
		private readonly Func<Scale, Scale, Boolean> <SameFunc>k__BackingField; //Field offset: 0x88

		[Token(Token = "0x17000870")]
		public virtual Func<Scale, Scale, Boolean> SameFunc
		{
			[Address(RVA = "0x1B88BA0", Offset = "0x1B88BA0", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x6001F28")]
			 get { } //Length: 8
		}

		[Address(RVA = "0x1B88E30", Offset = "0x1B88E30", Length = "0x98")]
		[Token(Token = "0x6001F2E")]
		public ValuesScale() { }

		[Address(RVA = "0x1B88BA0", Offset = "0x1B88BA0", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6001F28")]
		public virtual Func<Scale, Scale, Boolean> get_SameFunc() { }

		[Address(RVA = "0x1B88BA8", Offset = "0x1B88BA8", Length = "0x8")]
		[Token(Token = "0x6001F29")]
		private static bool IsSame(Scale a, Scale b) { }

		[Address(RVA = "0x1B88D28", Offset = "0x1B88D28", Length = "0x6C")]
		[Token(Token = "0x6001F2C")]
		private static Scale Lerp(Scale a, Scale b, float t) { }

		[Address(RVA = "0x1B88BB0", Offset = "0x1B88BB0", Length = "0xD0")]
		[Token(Token = "0x6001F2A")]
		protected virtual void UpdateComputedStyle() { }

		[Address(RVA = "0x1B88C80", Offset = "0x1B88C80", Length = "0xA8")]
		[Token(Token = "0x6001F2B")]
		protected virtual void UpdateComputedStyle(int i) { }

		[Address(RVA = "0x1B88D94", Offset = "0x1B88D94", Length = "0x9C")]
		[Token(Token = "0x6001F2D")]
		protected virtual void UpdateValues() { }

	}

	[Token(Token = "0x2000424")]
	private class ValuesTextShadow : Values<TextShadow>
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
		[FieldOffset(Offset = "0x88")]
		[Token(Token = "0x4000D92")]
		private readonly Func<TextShadow, TextShadow, Boolean> <SameFunc>k__BackingField; //Field offset: 0x88

		[Token(Token = "0x1700086F")]
		public virtual Func<TextShadow, TextShadow, Boolean> SameFunc
		{
			[Address(RVA = "0x1B887A8", Offset = "0x1B887A8", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x6001F21")]
			 get { } //Length: 8
		}

		[Address(RVA = "0x1B88B08", Offset = "0x1B88B08", Length = "0x98")]
		[Token(Token = "0x6001F27")]
		public ValuesTextShadow() { }

		[Address(RVA = "0x1B887A8", Offset = "0x1B887A8", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6001F21")]
		public virtual Func<TextShadow, TextShadow, Boolean> get_SameFunc() { }

		[Address(RVA = "0x1B887B0", Offset = "0x1B887B0", Length = "0x48")]
		[Token(Token = "0x6001F22")]
		private static bool IsSame(TextShadow a, TextShadow b) { }

		[Address(RVA = "0x1B887F8", Offset = "0x1B887F8", Length = "0x5C")]
		[Token(Token = "0x6001F23")]
		private static TextShadow Lerp(TextShadow a, TextShadow b, float t) { }

		[Address(RVA = "0x1B88948", Offset = "0x1B88948", Length = "0xF0")]
		[Token(Token = "0x6001F25")]
		protected virtual void UpdateComputedStyle() { }

		[Address(RVA = "0x1B88A38", Offset = "0x1B88A38", Length = "0xD0")]
		[Token(Token = "0x6001F26")]
		protected virtual void UpdateComputedStyle(int i) { }

		[Address(RVA = "0x1B88854", Offset = "0x1B88854", Length = "0xF4")]
		[Token(Token = "0x6001F24")]
		protected virtual void UpdateValues() { }

	}

	[Token(Token = "0x2000428")]
	private class ValuesTransformOrigin : Values<TransformOrigin>
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
		[FieldOffset(Offset = "0x88")]
		[Token(Token = "0x4000D96")]
		private readonly Func<TransformOrigin, TransformOrigin, Boolean> <SameFunc>k__BackingField; //Field offset: 0x88

		[Token(Token = "0x17000873")]
		public virtual Func<TransformOrigin, TransformOrigin, Boolean> SameFunc
		{
			[Address(RVA = "0x1B896E0", Offset = "0x1B896E0", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x6001F3E")]
			 get { } //Length: 8
		}

		[Address(RVA = "0x1B89A78", Offset = "0x1B89A78", Length = "0x98")]
		[Token(Token = "0x6001F45")]
		public ValuesTransformOrigin() { }

		[Address(RVA = "0x1B89730", Offset = "0x1B89730", Length = "0x20")]
		[Token(Token = "0x6001F40")]
		protected virtual bool ConvertUnits(VisualElement owner, StylePropertyId prop, ref TransformOrigin a, ref TransformOrigin b) { }

		[Address(RVA = "0x1B896E0", Offset = "0x1B896E0", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6001F3E")]
		public virtual Func<TransformOrigin, TransformOrigin, Boolean> get_SameFunc() { }

		[Address(RVA = "0x1B896E8", Offset = "0x1B896E8", Length = "0x48")]
		[Token(Token = "0x6001F3F")]
		private static bool IsSame(TransformOrigin a, TransformOrigin b) { }

		[Address(RVA = "0x1B89900", Offset = "0x1B89900", Length = "0xA4")]
		[Token(Token = "0x6001F43")]
		private static TransformOrigin Lerp(TransformOrigin a, TransformOrigin b, float t) { }

		[Address(RVA = "0x1B89750", Offset = "0x1B89750", Length = "0xE8")]
		[Token(Token = "0x6001F41")]
		protected virtual void UpdateComputedStyle() { }

		[Address(RVA = "0x1B89838", Offset = "0x1B89838", Length = "0xC8")]
		[Token(Token = "0x6001F42")]
		protected virtual void UpdateComputedStyle(int i) { }

		[Address(RVA = "0x1B899A4", Offset = "0x1B899A4", Length = "0xD4")]
		[Token(Token = "0x6001F44")]
		protected virtual void UpdateValues() { }

	}

	[Token(Token = "0x2000427")]
	private class ValuesTranslate : Values<Translate>
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
		[FieldOffset(Offset = "0x88")]
		[Token(Token = "0x4000D95")]
		private readonly Func<Translate, Translate, Boolean> <SameFunc>k__BackingField; //Field offset: 0x88

		[Token(Token = "0x17000872")]
		public virtual Func<Translate, Translate, Boolean> SameFunc
		{
			[Address(RVA = "0x1B892B0", Offset = "0x1B892B0", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x6001F36")]
			 get { } //Length: 8
		}

		[Address(RVA = "0x1B89648", Offset = "0x1B89648", Length = "0x98")]
		[Token(Token = "0x6001F3D")]
		public ValuesTranslate() { }

		[Address(RVA = "0x1B89300", Offset = "0x1B89300", Length = "0x20")]
		[Token(Token = "0x6001F38")]
		protected virtual bool ConvertUnits(VisualElement owner, StylePropertyId prop, ref Translate a, ref Translate b) { }

		[Address(RVA = "0x1B892B0", Offset = "0x1B892B0", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6001F36")]
		public virtual Func<Translate, Translate, Boolean> get_SameFunc() { }

		[Address(RVA = "0x1B892B8", Offset = "0x1B892B8", Length = "0x48")]
		[Token(Token = "0x6001F37")]
		private static bool IsSame(Translate a, Translate b) { }

		[Address(RVA = "0x1B894D0", Offset = "0x1B894D0", Length = "0xA4")]
		[Token(Token = "0x6001F3B")]
		private static Translate Lerp(Translate a, Translate b, float t) { }

		[Address(RVA = "0x1B89320", Offset = "0x1B89320", Length = "0xE8")]
		[Token(Token = "0x6001F39")]
		protected virtual void UpdateComputedStyle() { }

		[Address(RVA = "0x1B89408", Offset = "0x1B89408", Length = "0xC8")]
		[Token(Token = "0x6001F3A")]
		protected virtual void UpdateComputedStyle(int i) { }

		[Address(RVA = "0x1B89574", Offset = "0x1B89574", Length = "0xD4")]
		[Token(Token = "0x6001F3C")]
		protected virtual void UpdateValues() { }

	}

	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000D54")]
	private long m_CurrentTimeMs; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000D55")]
	private ValuesFloat m_Floats; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000D56")]
	private ValuesInt m_Ints; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000D57")]
	private ValuesLength m_Lengths; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000D58")]
	private ValuesColor m_Colors; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000D59")]
	private ValuesEnum m_Enums; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000D5A")]
	private ValuesBackground m_Backgrounds; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4000D5B")]
	private ValuesFontDefinition m_FontDefinitions; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4000D5C")]
	private ValuesFont m_Fonts; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x4000D5D")]
	private ValuesTextShadow m_TextShadows; //Field offset: 0x58
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x4000D5E")]
	private ValuesScale m_Scale; //Field offset: 0x60
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x4000D5F")]
	private ValuesRotate m_Rotate; //Field offset: 0x68
	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x4000D60")]
	private ValuesTranslate m_Translate; //Field offset: 0x70
	[FieldOffset(Offset = "0x78")]
	[Token(Token = "0x4000D61")]
	private ValuesTransformOrigin m_TransformOrigin; //Field offset: 0x78
	[FieldOffset(Offset = "0x80")]
	[Token(Token = "0x4000D62")]
	private ValuesBackgroundPosition m_BackgroundPosition; //Field offset: 0x80
	[FieldOffset(Offset = "0x88")]
	[Token(Token = "0x4000D63")]
	private ValuesBackgroundRepeat m_BackgroundRepeat; //Field offset: 0x88
	[FieldOffset(Offset = "0x90")]
	[Token(Token = "0x4000D64")]
	private ValuesBackgroundSize m_BackgroundSize; //Field offset: 0x90
	[FieldOffset(Offset = "0x98")]
	[Token(Token = "0x4000D65")]
	private readonly List<Values> m_AllValues; //Field offset: 0x98
	[FieldOffset(Offset = "0xA0")]
	[Token(Token = "0x4000D66")]
	private readonly Dictionary<StylePropertyId, Values> m_PropertyToValues; //Field offset: 0xA0

	[Address(RVA = "0x1B85778", Offset = "0x1B85778", Length = "0xFC")]
	[Token(Token = "0x6001E9A")]
	public StylePropertyAnimationSystem() { }

	[Address(RVA = "0x1B86A10", Offset = "0x1B86A10", Length = "0x318")]
	[Token(Token = "0x6001EAE")]
	public override void CancelAllAnimations(VisualElement owner) { }

	[Address(RVA = "0x1B86864", Offset = "0x1B86864", Length = "0x1AC")]
	[Token(Token = "0x6001EAD")]
	public override void CancelAllAnimations() { }

	[Address(RVA = "0x1B86D28", Offset = "0x1B86D28", Length = "0x9C")]
	[Token(Token = "0x6001EAF")]
	public override void CancelAnimation(VisualElement owner, StylePropertyId id) { }

	[Address(RVA = "0x1B8702C", Offset = "0x1B8702C", Length = "0x8")]
	[Token(Token = "0x6001EB3")]
	private long CurrentTimeMs() { }

	[Address(RVA = "0x1B86E60", Offset = "0x1B86E60", Length = "0x1CC")]
	[Token(Token = "0x6001EB1")]
	public override void GetAllAnimations(VisualElement owner, List<StylePropertyId> propertyIds) { }

	[Address(RVA = "0xF53830", Offset = "0xF53830", Length = "0x1CC")]
	[Token(Token = "0x6001E9B")]
	private T GetOrCreate(ref T values) { }

	[Address(RVA = "0x1B86744", Offset = "0x1B86744", Length = "0x120")]
	[Token(Token = "0x6001EAC")]
	public override bool StartTransition(VisualElement owner, StylePropertyId prop, BackgroundSize startValue, BackgroundSize endValue, int durationMs, int delayMs, Func<Single, Single> easingCurve) { }

	[Address(RVA = "0x1B86660", Offset = "0x1B86660", Length = "0xE4")]
	[Token(Token = "0x6001EAB")]
	public override bool StartTransition(VisualElement owner, StylePropertyId prop, BackgroundRepeat startValue, BackgroundRepeat endValue, int durationMs, int delayMs, Func<Single, Single> easingCurve) { }

	[Address(RVA = "0x1B86568", Offset = "0x1B86568", Length = "0xF8")]
	[Token(Token = "0x6001EAA")]
	public override bool StartTransition(VisualElement owner, StylePropertyId prop, BackgroundPosition startValue, BackgroundPosition endValue, int durationMs, int delayMs, Func<Single, Single> easingCurve) { }

	[Address(RVA = "0x1B86448", Offset = "0x1B86448", Length = "0x120")]
	[Token(Token = "0x6001EA9")]
	public override bool StartTransition(VisualElement owner, StylePropertyId prop, TransformOrigin startValue, TransformOrigin endValue, int durationMs, int delayMs, Func<Single, Single> easingCurve) { }

	[Address(RVA = "0x1B8632C", Offset = "0x1B8632C", Length = "0x11C")]
	[Token(Token = "0x6001EA8")]
	public override bool StartTransition(VisualElement owner, StylePropertyId prop, Translate startValue, Translate endValue, int durationMs, int delayMs, Func<Single, Single> easingCurve) { }

	[Address(RVA = "0x1B86210", Offset = "0x1B86210", Length = "0x11C")]
	[Token(Token = "0x6001EA7")]
	public override bool StartTransition(VisualElement owner, StylePropertyId prop, Rotate startValue, Rotate endValue, int durationMs, int delayMs, Func<Single, Single> easingCurve) { }

	[Address(RVA = "0x1B86000", Offset = "0x1B86000", Length = "0x120")]
	[Token(Token = "0x6001EA5")]
	public override bool StartTransition(VisualElement owner, StylePropertyId prop, TextShadow startValue, TextShadow endValue, int durationMs, int delayMs, Func<Single, Single> easingCurve) { }

	[Address(RVA = "0x1B85F20", Offset = "0x1B85F20", Length = "0xE0")]
	[Token(Token = "0x6001EA4")]
	public override bool StartTransition(VisualElement owner, StylePropertyId prop, Font startValue, Font endValue, int durationMs, int delayMs, Func<Single, Single> easingCurve) { }

	[Address(RVA = "0x1B85E30", Offset = "0x1B85E30", Length = "0xF0")]
	[Token(Token = "0x6001EA3")]
	public override bool StartTransition(VisualElement owner, StylePropertyId prop, FontDefinition startValue, FontDefinition endValue, int durationMs, int delayMs, Func<Single, Single> easingCurve) { }

	[Address(RVA = "0x1B85D30", Offset = "0x1B85D30", Length = "0x100")]
	[Token(Token = "0x6001EA2")]
	public override bool StartTransition(VisualElement owner, StylePropertyId prop, Background startValue, Background endValue, int durationMs, int delayMs, Func<Single, Single> easingCurve) { }

	[Address(RVA = "0x1B85B28", Offset = "0x1B85B28", Length = "0x120")]
	[Token(Token = "0x6001EA0")]
	public override bool StartTransition(VisualElement owner, StylePropertyId prop, Color startValue, Color endValue, int durationMs, int delayMs, Func<Single, Single> easingCurve) { }

	[Address(RVA = "0x1B85A44", Offset = "0x1B85A44", Length = "0xE4")]
	[Token(Token = "0x6001E9F")]
	public override bool StartTransition(VisualElement owner, StylePropertyId prop, Length startValue, Length endValue, int durationMs, int delayMs, Func<Single, Single> easingCurve) { }

	[Address(RVA = "0x1B8595C", Offset = "0x1B8595C", Length = "0xE8")]
	[Token(Token = "0x6001E9E")]
	public override bool StartTransition(VisualElement owner, StylePropertyId prop, int startValue, int endValue, int durationMs, int delayMs, Func<Single, Single> easingCurve) { }

	[Address(RVA = "0x1B85874", Offset = "0x1B85874", Length = "0xE8")]
	[Token(Token = "0x6001E9D")]
	public override bool StartTransition(VisualElement owner, StylePropertyId prop, float startValue, float endValue, int durationMs, int delayMs, Func<Single, Single> easingCurve) { }

	[Address(RVA = "0xF539FC", Offset = "0xF539FC", Length = "0x1C8")]
	[Token(Token = "0x6001E9C")]
	private bool StartTransition(VisualElement owner, StylePropertyId prop, T startValue, T endValue, int durationMs, int delayMs, Func<Single, Single> easingCurve, Values<T> values) { }

	[Address(RVA = "0x1B86120", Offset = "0x1B86120", Length = "0xF0")]
	[Token(Token = "0x6001EA6")]
	public override bool StartTransition(VisualElement owner, StylePropertyId prop, Scale startValue, Scale endValue, int durationMs, int delayMs, Func<Single, Single> easingCurve) { }

	[Address(RVA = "0x1B85C48", Offset = "0x1B85C48", Length = "0xE8")]
	[Token(Token = "0x6001EA1")]
	public override bool StartTransitionEnum(VisualElement owner, StylePropertyId prop, int startValue, int endValue, int durationMs, int delayMs, Func<Single, Single> easingCurve) { }

	[Address(RVA = "0x1B87034", Offset = "0x1B87034", Length = "0xDC")]
	[Token(Token = "0x6001EB4")]
	public override void Update() { }

	[Address(RVA = "0x1B86DC4", Offset = "0x1B86DC4", Length = "0x9C")]
	[Token(Token = "0x6001EB0")]
	public override void UpdateAnimation(VisualElement owner, StylePropertyId id) { }

	[Address(RVA = "0xF53BC4", Offset = "0xF53BC4", Length = "0xB0")]
	[Token(Token = "0x6001EB2")]
	private void UpdateTracking(Values<T> values) { }

}

