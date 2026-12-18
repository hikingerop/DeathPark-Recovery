namespace UnityEngine.UIElements;

[Token(Token = "0x20001D9")]
internal static class EventDispatchUtilities
{

	[Address(RVA = "0x1C84A10", Offset = "0x1C84A10", Length = "0x34")]
	[Token(Token = "0x6000D7C")]
	public static void DefaultDispatch(EventBase evt, BaseVisualElementPanel panel) { }

	[Address(RVA = "0x1C877FC", Offset = "0x1C877FC", Length = "0x3C")]
	[Token(Token = "0x6000D77")]
	private static bool Disabled(EventBase evt, VisualElement target) { }

	[Address(RVA = "0x1C88080", Offset = "0x1C88080", Length = "0x98")]
	[Token(Token = "0x6000D7B")]
	public static void DispatchToAssignedTarget(EventBase evt, BaseVisualElementPanel panel) { }

	[Address(RVA = "0x1C87FA0", Offset = "0x1C87FA0", Length = "0xE0")]
	[Token(Token = "0x6000D7A")]
	public static void DispatchToCachedElementUnderPointerOrPanelRoot(EventBase evt, BaseVisualElementPanel panel, int pointerId, Vector2 position) { }

	[Address(RVA = "0x1C881A0", Offset = "0x1C881A0", Length = "0x11C")]
	[Token(Token = "0x6000D7E")]
	private static bool DispatchToCapturingElement(EventBase evt, BaseVisualElementPanel panel, int pointerId, Vector2 position) { }

	[Address(RVA = "0x1C88118", Offset = "0x1C88118", Length = "0x88")]
	[Token(Token = "0x6000D7D")]
	public static void DispatchToCapturingElementOrElementUnderPointer(EventBase evt, BaseVisualElementPanel panel, int pointerId, Vector2 position) { }

	[Address(RVA = "0x1C87EBC", Offset = "0x1C87EBC", Length = "0xE4")]
	[Token(Token = "0x6000D79")]
	public static void DispatchToElementUnderPointerOrPanelRoot(EventBase evt, BaseVisualElementPanel panel, int pointerId, Vector2 position) { }

	[Address(RVA = "0x1C87C24", Offset = "0x1C87C24", Length = "0x230")]
	[Token(Token = "0x6000D78")]
	public static void DispatchToFocusedElementOrPanelRoot(EventBase evt, BaseVisualElementPanel panel) { }

	[Address(RVA = "0x1C882BC", Offset = "0x1C882BC", Length = "0x54")]
	[Token(Token = "0x6000D7F")]
	internal static void DispatchToPanelRoot(EventBase evt, BaseVisualElementPanel panel) { }

	[Address(RVA = "0x1C87B20", Offset = "0x1C87B20", Length = "0x104")]
	[Token(Token = "0x6000D76")]
	private static void HandleEvent_BubbleUpAllDefaultActions(EventBase evt, BaseVisualElementPanel panel, VisualElement element, bool disabled, bool isCapturingTarget) { }

	[Address(RVA = "0x1C87A44", Offset = "0x1C87A44", Length = "0x2C")]
	[Token(Token = "0x6000D73")]
	private static void HandleEvent_BubbleUpCallbacks(EventBase evt, BaseVisualElementPanel panel, VisualElement element) { }

	[Address(RVA = "0x1C87AC8", Offset = "0x1C87AC8", Length = "0x58")]
	[Token(Token = "0x6000D75")]
	private static void HandleEvent_BubbleUpHandleEvent(EventBase evt, BaseVisualElementPanel panel, VisualElement element, bool disabled) { }

	[Address(RVA = "0x1C87928", Offset = "0x1C87928", Length = "0xF0")]
	[Token(Token = "0x6000D71")]
	private static void HandleEvent_DefaultAction(EventBase evt, BaseVisualElementPanel panel, VisualElement element, bool disabled) { }

	[Address(RVA = "0x1C87838", Offset = "0x1C87838", Length = "0xF0")]
	[Token(Token = "0x6000D70")]
	private static void HandleEvent_DefaultActionAtTarget(EventBase evt, BaseVisualElementPanel panel, VisualElement element, bool disabled) { }

	[Address(RVA = "0x1C87A18", Offset = "0x1C87A18", Length = "0x2C")]
	[Token(Token = "0x6000D72")]
	private static void HandleEvent_TrickleDownCallbacks(EventBase evt, BaseVisualElementPanel panel, VisualElement element) { }

	[Address(RVA = "0x1C87A70", Offset = "0x1C87A70", Length = "0x58")]
	[Token(Token = "0x6000D74")]
	private static void HandleEvent_TrickleDownHandleEvent(EventBase evt, BaseVisualElementPanel panel, VisualElement element, bool disabled) { }

	[Address(RVA = "0x1C86C90", Offset = "0x1C86C90", Length = "0x794")]
	[Token(Token = "0x6000D6E")]
	private static void HandleEventAcrossPropagationPath(EventBase evt, BaseVisualElementPanel panel, VisualElement target, bool isCapturingTarget) { }

	[Address(RVA = "0x1C86130", Offset = "0x1C86130", Length = "0xB60")]
	[Token(Token = "0x6000D6F")]
	private static void HandleEventAcrossPropagationPathWithCompatibilityEvent(EventBase evt, EventBase compatibilityEvt, BaseVisualElementPanel panel, VisualElement target, bool isCapturingTarget) { }

	[Address(RVA = "0x1C87424", Offset = "0x1C87424", Length = "0x3D8")]
	[Token(Token = "0x6000D6D")]
	public static void HandleEventAtTargetAndDefaultPhase(EventBase evt, BaseVisualElementPanel panel, VisualElement target) { }

	[Address(RVA = "0x1C85FE8", Offset = "0x1C85FE8", Length = "0x148")]
	[Token(Token = "0x6000D6C")]
	private static void PropagateEvent(EventBase evt, BaseVisualElementPanel panel, VisualElement target, bool isCapturingTarget) { }

	[Address(RVA = "0x1C88310", Offset = "0x1C88310", Length = "0x444")]
	[Token(Token = "0x6000D81")]
	private static void PropagateToRemainingIMGUIContainerRecursive(EventBase evt, VisualElement root) { }

	[Address(RVA = "0x1C87E54", Offset = "0x1C87E54", Length = "0x68")]
	[Token(Token = "0x6000D80")]
	internal static void PropagateToRemainingIMGUIContainers(EventBase evt, VisualElement root) { }

}

