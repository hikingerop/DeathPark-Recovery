namespace UnityEngine.UIElements;

[Token(Token = "0x20004F1")]
public class VisualElementFocusRing : IFocusRing
{
	[Token(Token = "0x20004F2")]
	internal enum DefaultFocusOrder
	{
		ChildOrder = 0,
		PositionXY = 1,
		PositionYX = 2,
	}

	[Token(Token = "0x20004F3")]
	private class FocusRingRecord
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400103F")]
		public int m_AutoIndex; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4001040")]
		public Focusable m_Focusable; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4001041")]
		public bool m_IsSlot; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4001042")]
		public List<FocusRingRecord> m_ScopeNavigationOrder; //Field offset: 0x28

		[Address(RVA = "0x1BBC960", Offset = "0x1BBC960", Length = "0x8")]
		[Token(Token = "0x60023B9")]
		public FocusRingRecord() { }

	}

	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4001038")]
	private readonly VisualElement root; //Field offset: 0x10
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4001039")]
	private DefaultFocusOrder <defaultFocusOrder>k__BackingField; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400103A")]
	private List<FocusRingRecord> m_FocusRing; //Field offset: 0x20

	[Token(Token = "0x17000962")]
	public DefaultFocusOrder defaultFocusOrder
	{
		[Address(RVA = "0x1BBBEFC", Offset = "0x1BBBEFC", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60023AD")]
		 get { } //Length: 8
		[Address(RVA = "0x1BBBF04", Offset = "0x1BBBF04", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60023AE")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000961")]
	private FocusController focusController
	{
		[Address(RVA = "0x1BBBEDC", Offset = "0x1BBBEDC", Length = "0x20")]
		[Token(Token = "0x60023AC")]
		private get { } //Length: 32
	}

	[Address(RVA = "0x1BBBE44", Offset = "0x1BBBE44", Length = "0x98")]
	[Token(Token = "0x60023AB")]
	public VisualElementFocusRing(VisualElement root, DefaultFocusOrder dfo = 0) { }

	[Address(RVA = "0x1BBC420", Offset = "0x1BBC420", Length = "0x260")]
	[Token(Token = "0x60023B2")]
	private void BuildRingForScopeRecursive(VisualElement ve, ref int scopeIndex, List<FocusRingRecord> scopeList) { }

	[Address(RVA = "0x1BBC314", Offset = "0x1BBC314", Length = "0x10C")]
	[Token(Token = "0x60023B1")]
	private void DoUpdate() { }

	[Address(RVA = "0x1BBBF0C", Offset = "0x1BBBF0C", Length = "0x318")]
	[Token(Token = "0x60023AF")]
	private int FocusRingAutoIndexSort(FocusRingRecord a, FocusRingRecord b) { }

	[Address(RVA = "0x1BBC224", Offset = "0x1BBC224", Length = "0xF0")]
	[Token(Token = "0x60023B0")]
	private int FocusRingSort(FocusRingRecord a, FocusRingRecord b) { }

	[Address(RVA = "0x1BBBEFC", Offset = "0x1BBBEFC", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60023AD")]
	public DefaultFocusOrder get_defaultFocusOrder() { }

	[Address(RVA = "0x1BBBEDC", Offset = "0x1BBBEDC", Length = "0x20")]
	[Token(Token = "0x60023AC")]
	private FocusController get_focusController() { }

	[Address(RVA = "0x1BBC968", Offset = "0x1BBC968", Length = "0xB0")]
	[Token(Token = "0x60023B4")]
	private int GetFocusableInternalIndex(Focusable f) { }

	[Address(RVA = "0x1BBCA18", Offset = "0x1BBCA18", Length = "0x324")]
	[Token(Token = "0x60023B5")]
	public override FocusChangeDirection GetFocusChangeDirection(Focusable currentFocusable, EventBase e) { }

	[Address(RVA = "0x1BBCD3C", Offset = "0x1BBCD3C", Length = "0x4B8")]
	[Token(Token = "0x60023B6")]
	public override Focusable GetNextFocusable(Focusable currentFocusable, FocusChangeDirection direction) { }

	[Address(RVA = "0x1BBD1F4", Offset = "0x1BBD1F4", Length = "0x9C")]
	[Token(Token = "0x60023B7")]
	internal static Focusable GetNextFocusableInTree(VisualElement currentFocusable) { }

	[Address(RVA = "0x1BBD290", Offset = "0x1BBD290", Length = "0xE4")]
	[Token(Token = "0x60023B8")]
	internal static Focusable GetPreviousFocusableInTree(VisualElement currentFocusable) { }

	[Address(RVA = "0x1BBBF04", Offset = "0x1BBBF04", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60023AE")]
	public void set_defaultFocusOrder(DefaultFocusOrder value) { }

	[Address(RVA = "0x1BBC680", Offset = "0x1BBC680", Length = "0x2E0")]
	[Token(Token = "0x60023B3")]
	private void SortAndFlattenScopeLists(List<FocusRingRecord> rootScopeList) { }

}

