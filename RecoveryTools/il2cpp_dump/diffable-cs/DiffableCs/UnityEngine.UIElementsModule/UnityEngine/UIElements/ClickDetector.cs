namespace UnityEngine.UIElements;

[Token(Token = "0x200004E")]
internal class ClickDetector
{
	[Token(Token = "0x200004F")]
	private class ButtonClickStatus
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000179")]
		public VisualElement m_Target; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400017A")]
		public Vector3 m_PointerDownPosition; //Field offset: 0x18
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x400017B")]
		public long m_LastPointerDownTime; //Field offset: 0x28
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x400017C")]
		public int m_ClickCount; //Field offset: 0x30

		[Address(RVA = "0x1B3B58C", Offset = "0x1B3B58C", Length = "0x8")]
		[Token(Token = "0x6000246")]
		public ButtonClickStatus() { }

		[Address(RVA = "0x1B3B7AC", Offset = "0x1B3B7AC", Length = "0x64")]
		[Token(Token = "0x6000245")]
		public void Reset() { }

	}

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[Token(Token = "0x4000178")]
	private static int <s_DoubleClickTime>k__BackingField; //Field offset: 0x0
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000177")]
	private List<ButtonClickStatus> m_ClickStatus; //Field offset: 0x10

	[Token(Token = "0x1700004B")]
	internal static int s_DoubleClickTime
	{
		[Address(RVA = "0x1B3B2C8", Offset = "0x1B3B2C8", Length = "0x58")]
		[CompilerGenerated]
		[Token(Token = "0x600023B")]
		internal get { } //Length: 88
		[Address(RVA = "0x1B3B320", Offset = "0x1B3B320", Length = "0x5C")]
		[CompilerGenerated]
		[Token(Token = "0x600023C")]
		internal set { } //Length: 92
	}

	[Address(RVA = "0x1B3BF60", Offset = "0x1B3BF60", Length = "0x4C")]
	[Token(Token = "0x6000244")]
	private static ClickDetector() { }

	[Address(RVA = "0x1B3B37C", Offset = "0x1B3B37C", Length = "0x210")]
	[Token(Token = "0x600023D")]
	public ClickDetector() { }

	[Address(RVA = "0x1B3BC60", Offset = "0x1B3BC60", Length = "0xF8")]
	[Token(Token = "0x6000240")]
	private void CancelClickTracking(EventBase evt) { }

	[Address(RVA = "0x1B3BD58", Offset = "0x1B3BD58", Length = "0x208")]
	[Token(Token = "0x6000243")]
	internal void Cleanup(List<VisualElement> elements) { }

	[Address(RVA = "0x1B3BAAC", Offset = "0x1B3BAAC", Length = "0x1B4")]
	[Token(Token = "0x6000242")]
	private static bool ContainsPointer(VisualElement element, IPointerEvent pe) { }

	[Address(RVA = "0x1B3B2C8", Offset = "0x1B3B2C8", Length = "0x58")]
	[CompilerGenerated]
	[Token(Token = "0x600023B")]
	internal static int get_s_DoubleClickTime() { }

	[Address(RVA = "0xF048CC", Offset = "0xF048CC", Length = "0x280")]
	[Token(Token = "0x6000241")]
	public void ProcessEvent(PointerEventBase<TEvent> evt) { }

	[Address(RVA = "0x1B3B810", Offset = "0x1B3B810", Length = "0x29C")]
	[Token(Token = "0x600023F")]
	private void SendClickEvent(EventBase evt) { }

	[Address(RVA = "0x1B3B320", Offset = "0x1B3B320", Length = "0x5C")]
	[CompilerGenerated]
	[Token(Token = "0x600023C")]
	internal static void set_s_DoubleClickTime(int value) { }

	[Address(RVA = "0x1B3B594", Offset = "0x1B3B594", Length = "0x218")]
	[Token(Token = "0x600023E")]
	private void StartClickTracking(EventBase evt) { }

}

