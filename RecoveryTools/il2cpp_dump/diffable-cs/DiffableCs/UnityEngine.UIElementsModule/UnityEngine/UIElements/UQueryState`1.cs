namespace UnityEngine.UIElements;

[Token(Token = "0x200047D")]
public struct UQueryState : IEnumerable<T>, IEnumerable, IEquatable<UQueryState`1<T>>
{
	[Token(Token = "0x200047F")]
	private class ActionQueryMatcher : UQueryMatcher
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000F0F")]
		private Action<T> <callBack>k__BackingField; //Field offset: 0x0

		[Token(Token = "0x1700090E")]
		internal Action<T> callBack
		{
			[Address(RVA = "0xF83814", Offset = "0xF83814", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x6002200")]
			internal get { } //Length: 8
			[Address(RVA = "0xF8381C", Offset = "0xF8381C", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x6002201")]
			internal set { } //Length: 8
		}

		[Address(RVA = "0xF83894", Offset = "0xF83894", Length = "0x8")]
		[Token(Token = "0x6002203")]
		public ActionQueryMatcher() { }

		[Address(RVA = "0xF83814", Offset = "0xF83814", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6002200")]
		internal Action<T> get_callBack() { }

		[Address(RVA = "0xF83824", Offset = "0xF83824", Length = "0x70")]
		[Token(Token = "0x6002202")]
		protected virtual bool OnRuleMatchedElement(RuleMatcher matcher, VisualElement element) { }

		[Address(RVA = "0xF8381C", Offset = "0xF8381C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6002201")]
		internal void set_callBack(Action<T> value) { }

	}

	[Token(Token = "0x2000480")]
	internal struct Enumerator : IEnumerator<T>, IEnumerator, IDisposable
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000F10")]
		private List<VisualElement> iterationList; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000F11")]
		private int currentIndex; //Field offset: 0x0

		[Token(Token = "0x1700090F")]
		public override T Current
		{
			[Address(RVA = "0xFD5CFC", Offset = "0xFD5CFC", Length = "0xC4")]
			[Token(Token = "0x6002205")]
			 get { } //Length: 196
		}

		[Token(Token = "0x17000910")]
		private override object System.Collections.IEnumerator.Current
		{
			[Address(RVA = "0xFD5DC0", Offset = "0xFD5DC0", Length = "0x38")]
			[Token(Token = "0x6002206")]
			private get { } //Length: 56
		}

		[Address(RVA = "0xFD5B3C", Offset = "0xFD5B3C", Length = "0x1C0")]
		[Token(Token = "0x6002204")]
		internal Enumerator(UQueryState<T> queryState) { }

		[Address(RVA = "0xFD5E60", Offset = "0xFD5E60", Length = "0x64")]
		[Token(Token = "0x6002209")]
		public override void Dispose() { }

		[Address(RVA = "0xFD5CFC", Offset = "0xFD5CFC", Length = "0xC4")]
		[Token(Token = "0x6002205")]
		public override T get_Current() { }

		[Address(RVA = "0xFD5DF8", Offset = "0xFD5DF8", Length = "0x5C")]
		[Token(Token = "0x6002207")]
		public override bool MoveNext() { }

		[Address(RVA = "0xFD5E54", Offset = "0xFD5E54", Length = "0xC")]
		[Token(Token = "0x6002208")]
		public override void Reset() { }

		[Address(RVA = "0xFD5DC0", Offset = "0xFD5DC0", Length = "0x38")]
		[Token(Token = "0x6002206")]
		private override object System.Collections.IEnumerator.get_Current() { }

	}

	[Token(Token = "0x200047E")]
	private class ListQueryMatcher : UQueryMatcher
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000F0E")]
		private List<TElement> <matches>k__BackingField; //Field offset: 0x0

		[Token(Token = "0x1700090D")]
		public List<TElement> matches
		{
			[Address(RVA = "0x1011C00", Offset = "0x1011C00", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x60021FB")]
			 get { } //Length: 8
			[Address(RVA = "0x1011C08", Offset = "0x1011C08", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x60021FC")]
			 set { } //Length: 8
		}

		[Address(RVA = "0x1011C88", Offset = "0x1011C88", Length = "0x8")]
		[Token(Token = "0x60021FF")]
		public ListQueryMatcher`1() { }

		[Address(RVA = "0x1011C00", Offset = "0x1011C00", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60021FB")]
		public List<TElement> get_matches() { }

		[Address(RVA = "0x1011C10", Offset = "0x1011C10", Length = "0x70")]
		[Token(Token = "0x60021FD")]
		protected virtual bool OnRuleMatchedElement(RuleMatcher matcher, VisualElement element) { }

		[Address(RVA = "0x1011C80", Offset = "0x1011C80", Length = "0x8")]
		[Token(Token = "0x60021FE")]
		public void Reset() { }

		[Address(RVA = "0x1011C08", Offset = "0x1011C08", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60021FC")]
		public void set_matches(List<TElement> value) { }

	}

	[Token(Token = "0x4000F09")]
	private static ActionQueryMatcher<T> s_Action; //Field offset: 0x0
	[Token(Token = "0x4000F0C")]
	private static readonly ListQueryMatcher<T, T> s_List; //Field offset: 0x0
	[Token(Token = "0x4000F0D")]
	private static readonly ListQueryMatcher<T, VisualElement> s_EnumerationList; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000F0A")]
	private readonly VisualElement m_Element; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000F0B")]
	internal readonly List<RuleMatcher> m_Matchers; //Field offset: 0x0

	[Address(RVA = "0x107E0A0", Offset = "0x107E0A0", Length = "0x260")]
	[Token(Token = "0x60021FA")]
	private static UQueryState`1() { }

	[Address(RVA = "0x107D680", Offset = "0x107D680", Length = "0x8")]
	[Token(Token = "0x60021ED")]
	internal UQueryState`1(VisualElement element, List<RuleMatcher> matchers) { }

	[Address(RVA = "0x107DE38", Offset = "0x107DE38", Length = "0x90")]
	[Token(Token = "0x60021F7")]
	public override bool Equals(UQueryState<T> other) { }

	[Address(RVA = "0x107DEC8", Offset = "0x107DEC8", Length = "0x128")]
	[Token(Token = "0x60021F8")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x107D76C", Offset = "0x107D76C", Length = "0xCC")]
	[Token(Token = "0x60021F0")]
	public T First() { }

	[Address(RVA = "0x107DA7C", Offset = "0x107DA7C", Length = "0x208")]
	[Token(Token = "0x60021F3")]
	public void ForEach(Action<T> funcCall) { }

	[Address(RVA = "0x107DC84", Offset = "0x107DC84", Length = "0x54")]
	[Token(Token = "0x60021F4")]
	public Enumerator<T> GetEnumerator() { }

	[Address(RVA = "0x107DFF0", Offset = "0x107DFF0", Length = "0xB0")]
	[Token(Token = "0x60021F9")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x107D688", Offset = "0x107D688", Length = "0x3C")]
	[Token(Token = "0x60021EE")]
	public UQueryState<T> RebuildOn(VisualElement element) { }

	[Address(RVA = "0x107D6C4", Offset = "0x107D6C4", Length = "0xA8")]
	[Token(Token = "0x60021EF")]
	private T Single(SingleQueryMatcher matcher) { }

	[Address(RVA = "0x107DCD8", Offset = "0x107DCD8", Length = "0xB0")]
	[Token(Token = "0x60021F5")]
	private override IEnumerator<T> System.Collections.Generic.IEnumerable<T>.GetEnumerator() { }

	[Address(RVA = "0x107DD88", Offset = "0x107DD88", Length = "0xB0")]
	[Token(Token = "0x60021F6")]
	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	[Address(RVA = "0x107D838", Offset = "0x107D838", Length = "0x15C")]
	[Token(Token = "0x60021F1")]
	public void ToList(List<T> results) { }

	[Address(RVA = "0x107D994", Offset = "0x107D994", Length = "0xE8")]
	[Token(Token = "0x60021F2")]
	public List<T> ToList() { }

}

