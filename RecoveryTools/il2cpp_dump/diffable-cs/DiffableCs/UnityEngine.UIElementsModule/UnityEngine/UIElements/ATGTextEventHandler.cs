namespace UnityEngine.UIElements;

[Token(Token = "0x2000450")]
internal class ATGTextEventHandler
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000E2B")]
	private TextElement m_TextElement; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000E2C")]
	private EventCallback<PointerDownEvent> m_LinkTagOnPointerDown; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000E2D")]
	private EventCallback<PointerUpEvent> m_LinkTagOnPointerUp; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000E2E")]
	private EventCallback<PointerMoveEvent> m_LinkTagOnPointerMove; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000E2F")]
	private EventCallback<PointerOutEvent> m_LinkTagOnPointerOut; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000E30")]
	private EventCallback<PointerUpEvent> m_HyperlinkOnPointerUp; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000E31")]
	private EventCallback<PointerMoveEvent> m_HyperlinkOnPointerMove; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4000E32")]
	private EventCallback<PointerOverEvent> m_HyperlinkOnPointerOver; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4000E33")]
	private EventCallback<PointerOutEvent> m_HyperlinkOnPointerOut; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x4000E34")]
	internal bool isOverridingCursor; //Field offset: 0x58
	[FieldOffset(Offset = "0x5C")]
	[Token(Token = "0x4000E35")]
	internal int currentLinkIDHash; //Field offset: 0x5C

	[Address(RVA = "0x1B8ED30", Offset = "0x1B8ED30", Length = "0x98")]
	[Token(Token = "0x6001FEF")]
	public ATGTextEventHandler(TextElement textElement) { }

	[Address(RVA = "0x1B8F1D0", Offset = "0x1B8F1D0", Length = "0x154")]
	[Token(Token = "0x6001FF4")]
	private void AllocateHyperlinkCallbacks() { }

	[Address(RVA = "0x1B8F06C", Offset = "0x1B8F06C", Length = "0x154")]
	[Token(Token = "0x6001FF2")]
	private void AllocateLinkCallbacks() { }

	[Address(RVA = "0x1B8F1C0", Offset = "0x1B8F1C0", Length = "0x10")]
	[Token(Token = "0x6001FF3")]
	private bool HasAllocatedHyperlinkCallbacks() { }

	[Address(RVA = "0x1B8F05C", Offset = "0x1B8F05C", Length = "0x10")]
	[Token(Token = "0x6001FF1")]
	private bool HasAllocatedLinkCallbacks() { }

	[Address(RVA = "0x1B8F5DC", Offset = "0x1B8F5DC", Length = "0x27C")]
	[Token(Token = "0x6001FF7")]
	private void HyperlinkOnPointerMove(PointerMoveEvent pme) { }

	[Address(RVA = "0x1B8F858", Offset = "0x1B8F858", Length = "0x8")]
	[Token(Token = "0x6001FF8")]
	private void HyperlinkOnPointerOut(PointerOutEvent evt) { }

	[Address(RVA = "0x1B8F5D4", Offset = "0x1B8F5D4", Length = "0x8")]
	[Token(Token = "0x6001FF6")]
	private void HyperlinkOnPointerOver(PointerOverEvent _) { }

	[Address(RVA = "0x1B8F324", Offset = "0x1B8F324", Length = "0x120")]
	[Token(Token = "0x6001FF5")]
	private void HyperlinkOnPointerUp(PointerUpEvent pue) { }

	[Address(RVA = "0x1B8F860", Offset = "0x1B8F860", Length = "0x204")]
	[Token(Token = "0x6001FF9")]
	private void LinkTagOnPointerDown(PointerDownEvent pde) { }

	[Address(RVA = "0x1B8FC68", Offset = "0x1B8FC68", Length = "0x454")]
	[Token(Token = "0x6001FFB")]
	private void LinkTagOnPointerMove(PointerMoveEvent pme) { }

	[Address(RVA = "0x1B900BC", Offset = "0x1B900BC", Length = "0x1B4")]
	[Token(Token = "0x6001FFC")]
	private void LinkTagOnPointerOut(PointerOutEvent poe) { }

	[Address(RVA = "0x1B8FA64", Offset = "0x1B8FA64", Length = "0x204")]
	[Token(Token = "0x6001FFA")]
	private void LinkTagOnPointerUp(PointerUpEvent pue) { }

	[Address(RVA = "0x1B8EDC8", Offset = "0x1B8EDC8", Length = "0x18")]
	[Token(Token = "0x6001FF0")]
	public void OnDestroy() { }

	[Address(RVA = "0x1B90374", Offset = "0x1B90374", Length = "0x194")]
	[Token(Token = "0x6001FFF")]
	internal void RegisterHyperlinkCallbacks() { }

	[Address(RVA = "0x1B90270", Offset = "0x1B90270", Length = "0x104")]
	[Token(Token = "0x6001FFD")]
	internal void RegisterLinkTagCallbacks() { }

	[Address(RVA = "0x1B8EECC", Offset = "0x1B8EECC", Length = "0x190")]
	[Token(Token = "0x6002000")]
	internal void UnRegisterHyperlinkCallbacks() { }

	[Address(RVA = "0x1B8EDE0", Offset = "0x1B8EDE0", Length = "0xEC")]
	[Token(Token = "0x6001FFE")]
	internal void UnRegisterLinkTagCallbacks() { }

}

