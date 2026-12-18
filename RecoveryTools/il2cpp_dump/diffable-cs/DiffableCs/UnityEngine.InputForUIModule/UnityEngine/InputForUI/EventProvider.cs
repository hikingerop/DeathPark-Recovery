namespace UnityEngine.InputForUI;

[Token(Token = "0x200001D")]
[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule"})]
internal static class EventProvider
{
	[CompilerGenerated]
	[Token(Token = "0x200001F")]
	private sealed class <>c
	{
		[Token(Token = "0x40000AD")]
		public static readonly <>c <>9; //Field offset: 0x0
		[Token(Token = "0x40000AE")]
		public static Comparison<Registration> <>9__5_0; //Field offset: 0x8

		[Address(RVA = "0x1A9CF80", Offset = "0x1A9CF80", Length = "0x5C")]
		[Token(Token = "0x6000077")]
		private static <>c() { }

		[Address(RVA = "0x1A9CFDC", Offset = "0x1A9CFDC", Length = "0x8")]
		[Token(Token = "0x6000078")]
		public <>c() { }

		[Address(RVA = "0x1A9CFE4", Offset = "0x1A9CFE4", Length = "0x14")]
		[Token(Token = "0x6000079")]
		internal int <Subscribe>b__5_0(Registration a, Registration b) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x2000020")]
	private sealed class <>c__DisplayClass6_0
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40000AF")]
		public EventConsumer handler; //Field offset: 0x10

		[Address(RVA = "0x1A9C040", Offset = "0x1A9C040", Length = "0x8")]
		[Token(Token = "0x600007A")]
		public <>c__DisplayClass6_0() { }

		[Address(RVA = "0x1A9CFF8", Offset = "0x1A9CFF8", Length = "0x14")]
		[Token(Token = "0x600007B")]
		internal bool <Unsubscribe>b__0(Registration x) { }

	}

	[Token(Token = "0x200001E")]
	private struct Registration
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40000A9")]
		public EventConsumer handler; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40000AA")]
		public int priority; //Field offset: 0x8
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40000AB")]
		public Nullable<Int32> playerId; //Field offset: 0xC
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40000AC")]
		public HashSet<Type> _types; //Field offset: 0x18

	}

	[Token(Token = "0x40000A2")]
	private static IEventProviderImpl s_impl; //Field offset: 0x0
	[Token(Token = "0x40000A3")]
	private static EventSanitizer s_sanitizer; //Field offset: 0x8
	[Token(Token = "0x40000A4")]
	private static IEventProviderImpl s_implMockBackup; //Field offset: 0x10
	[Token(Token = "0x40000A5")]
	private static bool s_focusChangedRegistered; //Field offset: 0x18
	[Token(Token = "0x40000A6")]
	private static bool m_IsEnabled; //Field offset: 0x19
	[Token(Token = "0x40000A7")]
	private static bool m_IsInitialized; //Field offset: 0x1A
	[Token(Token = "0x40000A8")]
	private static List<Registration> _registrations; //Field offset: 0x20

	[Address(RVA = "0x1A9CD68", Offset = "0x1A9CD68", Length = "0xD0")]
	[Token(Token = "0x6000076")]
	private static EventProvider() { }

	[Address(RVA = "0x1A9BECC", Offset = "0x1A9BECC", Length = "0x74")]
	[Token(Token = "0x6000071")]
	private static void Bootstrap() { }

	[Address(RVA = "0x1A9C43C", Offset = "0x1A9C43C", Length = "0x2D4")]
	[Token(Token = "0x6000070")]
	internal static void Dispatch(in Event ev) { }

	[Address(RVA = "0x1A9C0D8", Offset = "0x1A9C0D8", Length = "0x1C4")]
	[Token(Token = "0x6000072")]
	private static void Initialize() { }

	[Address(RVA = "0x1A9C9F4", Offset = "0x1A9C9F4", Length = "0x184")]
	[RequiredByNativeCode]
	[Token(Token = "0x6000075")]
	internal static void NotifyUpdate() { }

	[Address(RVA = "0x1A9C918", Offset = "0x1A9C918", Length = "0xDC")]
	[Token(Token = "0x6000074")]
	private static void OnFocusChanged(bool focus) { }

	[Address(RVA = "0x1A9C048", Offset = "0x1A9C048", Length = "0x90")]
	[Token(Token = "0x600006F")]
	public static void SetEnabled(bool enable) { }

	[Address(RVA = "0x1A9C29C", Offset = "0x1A9C29C", Length = "0x1A0")]
	[Token(Token = "0x6000073")]
	private static void Shutdown() { }

	[Address(RVA = "0x1A9BCF0", Offset = "0x1A9BCF0", Length = "0x1DC")]
	[Token(Token = "0x600006D")]
	public static void Subscribe(EventConsumer handler, int priority = 0, Nullable<Int32> playerId = null, Type[] type) { }

	[Address(RVA = "0x1A9BF40", Offset = "0x1A9BF40", Length = "0x100")]
	[Token(Token = "0x600006E")]
	public static void Unsubscribe(EventConsumer handler) { }

}

