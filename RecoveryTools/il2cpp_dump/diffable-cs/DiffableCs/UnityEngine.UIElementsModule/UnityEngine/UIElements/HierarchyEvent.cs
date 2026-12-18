namespace UnityEngine.UIElements;

[Token(Token = "0x200028C")]
internal sealed class HierarchyEvent : MulticastDelegate
{

	[Address(RVA = "0x1CA35E4", Offset = "0x1CA35E4", Length = "0x104")]
	[Token(Token = "0x600116A")]
	public HierarchyEvent(object object, IntPtr method) { }

	[Address(RVA = "0x1CA36E8", Offset = "0x1CA36E8", Length = "0x14")]
	[Token(Token = "0x600116B")]
	public override void Invoke(VisualElement ve, HierarchyChangeType changeType, IReadOnlyList<VisualElement> additionalContext = null) { }

}

