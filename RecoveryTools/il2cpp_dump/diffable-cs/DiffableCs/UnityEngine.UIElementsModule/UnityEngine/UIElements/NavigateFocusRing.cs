namespace UnityEngine.UIElements;

[Token(Token = "0x2000255")]
internal class NavigateFocusRing : IFocusRing
{
	[Token(Token = "0x2000256")]
	internal class ChangeDirection : FocusChangeDirection
	{

		[Address(RVA = "0x1C97D1C", Offset = "0x1C97D1C", Length = "0x6C")]
		[Token(Token = "0x6001050")]
		public ChangeDirection(int i) { }

	}

	[Token(Token = "0x2000257")]
	private struct FocusableHierarchyTraversal
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000920")]
		public VisualElement currentFocusable; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000921")]
		public Rect validRect; //Field offset: 0x8
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000922")]
		public bool firstPass; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000923")]
		public ChangeDirection direction; //Field offset: 0x20

		[Address(RVA = "0x1C97974", Offset = "0x1C97974", Length = "0xF8")]
		[Token(Token = "0x6001057")]
		public VisualElement GetBestOverall(VisualElement candidate, VisualElement bestSoFar = null) { }

		[Address(RVA = "0x1C97F18", Offset = "0x1C97F18", Length = "0xEC")]
		[Token(Token = "0x6001053")]
		private int Order(VisualElement a, VisualElement b) { }

		[Address(RVA = "0x1C982A8", Offset = "0x1C982A8", Length = "0x84")]
		[Token(Token = "0x6001054")]
		private int StrictOrder(VisualElement a, VisualElement b) { }

		[Address(RVA = "0x1C98004", Offset = "0x1C98004", Length = "0x1B4")]
		[Token(Token = "0x6001055")]
		private int StrictOrder(Rect ra, Rect rb) { }

		[Address(RVA = "0x1C981B8", Offset = "0x1C981B8", Length = "0xF0")]
		[Token(Token = "0x6001056")]
		private int TieBreaker(Rect ra, Rect rb) { }

		[Address(RVA = "0x1C97E50", Offset = "0x1C97E50", Length = "0xC8")]
		[Token(Token = "0x6001052")]
		private bool ValidateElement(VisualElement v) { }

		[Address(RVA = "0x1C97D88", Offset = "0x1C97D88", Length = "0xC8")]
		[Token(Token = "0x6001051")]
		private bool ValidateHierarchyTraversal(VisualElement v) { }

	}

	[Token(Token = "0x4000918")]
	public static readonly ChangeDirection Left; //Field offset: 0x0
	[Token(Token = "0x4000919")]
	public static readonly ChangeDirection Right; //Field offset: 0x8
	[Token(Token = "0x400091A")]
	public static readonly ChangeDirection Up; //Field offset: 0x10
	[Token(Token = "0x400091B")]
	public static readonly ChangeDirection Down; //Field offset: 0x18
	[Token(Token = "0x400091C")]
	public static readonly FocusChangeDirection Next; //Field offset: 0x20
	[Token(Token = "0x400091D")]
	public static readonly FocusChangeDirection Previous; //Field offset: 0x28
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400091E")]
	private readonly VisualElement m_Root; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400091F")]
	private readonly VisualElementFocusRing m_Ring; //Field offset: 0x18

	[Token(Token = "0x170002FF")]
	private FocusController focusController
	{
		[Address(RVA = "0x1C9705C", Offset = "0x1C9705C", Length = "0x20")]
		[Token(Token = "0x6001048")]
		private get { } //Length: 32
	}

	[Address(RVA = "0x1C97B94", Offset = "0x1C97B94", Length = "0x188")]
	[Token(Token = "0x600104F")]
	private static NavigateFocusRing() { }

	[Address(RVA = "0x1C9707C", Offset = "0x1C9707C", Length = "0x7C")]
	[Token(Token = "0x6001049")]
	public NavigateFocusRing(VisualElement root) { }

	[Address(RVA = "0x1C9705C", Offset = "0x1C9705C", Length = "0x20")]
	[Token(Token = "0x6001048")]
	private FocusController get_focusController() { }

	[Address(RVA = "0x1C970F8", Offset = "0x1C970F8", Length = "0x334")]
	[Token(Token = "0x600104A")]
	public override FocusChangeDirection GetFocusChangeDirection(Focusable currentFocusable, EventBase e) { }

	[Address(RVA = "0x1C9742C", Offset = "0x1C9742C", Length = "0x154")]
	[Token(Token = "0x600104B")]
	public override Focusable GetNextFocusable(Focusable currentFocusable, FocusChangeDirection direction) { }

	[Address(RVA = "0x1C97580", Offset = "0x1C97580", Length = "0x3F4")]
	[Token(Token = "0x600104C")]
	private Focusable GetNextFocusable2D(Focusable currentFocusable, ChangeDirection direction) { }

	[Address(RVA = "0x1C97A6C", Offset = "0x1C97A6C", Length = "0xD8")]
	[Token(Token = "0x600104D")]
	private static bool IsActive(VisualElement v) { }

	[Address(RVA = "0x1C97B44", Offset = "0x1C97B44", Length = "0x50")]
	[Token(Token = "0x600104E")]
	private static bool IsNavigable(Focusable focusable) { }

}

