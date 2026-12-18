namespace UnityEngine.UIElements;

[Token(Token = "0x2000458")]
internal class TextEventHandler
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000E5C")]
	private TextElement m_TextElement; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000E5D")]
	private EventCallback<PointerDownEvent> m_LinkTagOnPointerDown; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000E5E")]
	private EventCallback<PointerUpEvent> m_LinkTagOnPointerUp; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000E5F")]
	private EventCallback<PointerMoveEvent> m_LinkTagOnPointerMove; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000E60")]
	private EventCallback<PointerOutEvent> m_LinkTagOnPointerOut; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000E61")]
	private EventCallback<PointerUpEvent> m_ATagOnPointerUp; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000E62")]
	private EventCallback<PointerMoveEvent> m_ATagOnPointerMove; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4000E63")]
	private EventCallback<PointerOverEvent> m_ATagOnPointerOver; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4000E64")]
	private EventCallback<PointerOutEvent> m_ATagOnPointerOut; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x4000E65")]
	internal bool isOverridingCursor; //Field offset: 0x58
	[FieldOffset(Offset = "0x5C")]
	[Token(Token = "0x4000E66")]
	internal int currentLinkIDHash; //Field offset: 0x5C
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x4000E67")]
	internal bool hasLinkTag; //Field offset: 0x60
	[FieldOffset(Offset = "0x61")]
	[Token(Token = "0x4000E68")]
	internal bool hasATag; //Field offset: 0x61

	[Token(Token = "0x170008A1")]
	private TextInfo textInfo
	{
		[Address(RVA = "0x1B95438", Offset = "0x1B95438", Length = "0x24")]
		[Token(Token = "0x6002040")]
		private get { } //Length: 36
	}

	[Address(RVA = "0x1B91A50", Offset = "0x1B91A50", Length = "0x30")]
	[Token(Token = "0x6002041")]
	public TextEventHandler(TextElement textElement) { }

	[Address(RVA = "0x1B955D0", Offset = "0x1B955D0", Length = "0x154")]
	[Token(Token = "0x6002046")]
	private void AllocateATagCallbacks() { }

	[Address(RVA = "0x1B9547C", Offset = "0x1B9547C", Length = "0x154")]
	[Token(Token = "0x6002044")]
	private void AllocateLinkCallbacks() { }

	[Address(RVA = "0x1B958CC", Offset = "0x1B958CC", Length = "0x2BC")]
	[Token(Token = "0x6002049")]
	private void ATagOnPointerMove(PointerMoveEvent pme) { }

	[Address(RVA = "0x1B95B88", Offset = "0x1B95B88", Length = "0x8")]
	[Token(Token = "0x600204A")]
	private void ATagOnPointerOut(PointerOutEvent evt) { }

	[Address(RVA = "0x1B958C4", Offset = "0x1B958C4", Length = "0x8")]
	[Token(Token = "0x6002048")]
	private void ATagOnPointerOver(PointerOverEvent _) { }

	[Address(RVA = "0x1B95724", Offset = "0x1B95724", Length = "0x1A0")]
	[Token(Token = "0x6002047")]
	private void ATagOnPointerUp(PointerUpEvent pue) { }

	[Address(RVA = "0x1B95438", Offset = "0x1B95438", Length = "0x24")]
	[Token(Token = "0x6002040")]
	private TextInfo get_textInfo() { }

	[Address(RVA = "0x1B91DF0", Offset = "0x1B91DF0", Length = "0xEC")]
	[Token(Token = "0x6002051")]
	internal void HandleATag() { }

	[Address(RVA = "0x1B91FC8", Offset = "0x1B91FC8", Length = "0x40C")]
	[Token(Token = "0x600204F")]
	internal void HandleLinkAndATagCallbacks() { }

	[Address(RVA = "0x1B91EDC", Offset = "0x1B91EDC", Length = "0xEC")]
	[Token(Token = "0x6002050")]
	internal void HandleLinkTag() { }

	[Address(RVA = "0x1B9546C", Offset = "0x1B9546C", Length = "0x10")]
	[Token(Token = "0x6002045")]
	private bool HasAllocatedATagCallbacks() { }

	[Address(RVA = "0x1B9545C", Offset = "0x1B9545C", Length = "0x10")]
	[Token(Token = "0x6002043")]
	private bool HasAllocatedLinkCallbacks() { }

	[Address(RVA = "0x1B95B90", Offset = "0x1B95B90", Length = "0x298")]
	[Token(Token = "0x600204B")]
	private void LinkTagOnPointerDown(PointerDownEvent pde) { }

	[Address(RVA = "0x1B960C0", Offset = "0x1B960C0", Length = "0x504")]
	[Token(Token = "0x600204D")]
	private void LinkTagOnPointerMove(PointerMoveEvent pme) { }

	[Address(RVA = "0x1B965C4", Offset = "0x1B965C4", Length = "0x1B4")]
	[Token(Token = "0x600204E")]
	private void LinkTagOnPointerOut(PointerOutEvent poe) { }

	[Address(RVA = "0x1B95E28", Offset = "0x1B95E28", Length = "0x298")]
	[Token(Token = "0x600204C")]
	private void LinkTagOnPointerUp(PointerUpEvent pue) { }

	[Address(RVA = "0x1B92BB8", Offset = "0x1B92BB8", Length = "0x174")]
	[Token(Token = "0x6002042")]
	public void OnDestroy() { }

}

