namespace Firebase.Platform;

[Token(Token = "0x200001A")]
internal sealed class FirebaseHandler
{
	[CompilerGenerated]
	[Token(Token = "0x200001C")]
	private sealed class <>c
	{
		[Token(Token = "0x4000035")]
		public static readonly <>c <>9; //Field offset: 0x0
		[Token(Token = "0x4000036")]
		public static Func<Boolean> <>9__19_0; //Field offset: 0x8

		[Address(RVA = "0xEE4E98", Offset = "0xEE4E98", Length = "0x5C")]
		[Token(Token = "0x6000057")]
		private static <>c() { }

		[Address(RVA = "0xEE4EF4", Offset = "0xEE4EF4", Length = "0x8")]
		[Token(Token = "0x6000058")]
		public <>c() { }

		[Address(RVA = "0xEE4EFC", Offset = "0xEE4EFC", Length = "0x110")]
		[Token(Token = "0x6000059")]
		internal bool <StopMonoBehaviour>b__19_0() { }

	}

	[CompilerGenerated]
	[Token(Token = "0x200001D")]
	private sealed class <>c__DisplayClass34_0
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000037")]
		public IFirebaseAppUtils appUtils; //Field offset: 0x10

		[Address(RVA = "0xEE4AA0", Offset = "0xEE4AA0", Length = "0x8")]
		[Token(Token = "0x600005A")]
		public <>c__DisplayClass34_0() { }

		[Address(RVA = "0xEE500C", Offset = "0xEE500C", Length = "0x26C")]
		[Token(Token = "0x600005B")]
		internal void <CreatePartialOnMainThread>b__0() { }

	}

	[Token(Token = "0x200001B")]
	public class ApplicationFocusChangedEventArgs : EventArgs
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000034")]
		private bool <HasFocus>k__BackingField; //Field offset: 0x10

		[Token(Token = "0x17000013")]
		public bool HasFocus
		{
			[Address(RVA = "0xEE4E90", Offset = "0xEE4E90", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x6000055")]
			 set { } //Length: 8
		}

		[Address(RVA = "0xEE4D5C", Offset = "0xEE4D5C", Length = "0x58")]
		[Token(Token = "0x6000056")]
		public ApplicationFocusChangedEventArgs() { }

		[Address(RVA = "0xEE4E90", Offset = "0xEE4E90", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000055")]
		public void set_HasFocus(bool value) { }

	}

	[Token(Token = "0x400002B")]
	private static FirebaseMonoBehaviour firebaseMonoBehaviour; //Field offset: 0x0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[Token(Token = "0x400002C")]
	private static IFirebaseAppUtils <AppUtils>k__BackingField; //Field offset: 0x8
	[Token(Token = "0x400002D")]
	private static int tickCount; //Field offset: 0x10
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[Token(Token = "0x400002E")]
	private static Dispatcher <ThreadDispatcher>k__BackingField; //Field offset: 0x18
	[Token(Token = "0x4000030")]
	private static FirebaseHandler firebaseHandler; //Field offset: 0x20
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400002F")]
	private bool <IsPlayMode>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000031")]
	private EventHandler<EventArgs> Updated; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000032")]
	internal Action UpdatedEventWrapper; //Field offset: 0x20
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000033")]
	private EventHandler<ApplicationFocusChangedEventArgs> ApplicationFocusChanged; //Field offset: 0x28

	[Token(Token = "0x1700000E")]
	public private static IFirebaseAppUtils AppUtils
	{
		[Address(RVA = "0xEE3E40", Offset = "0xEE3E40", Length = "0x58")]
		[CompilerGenerated]
		[Token(Token = "0x6000041")]
		 get { } //Length: 88
		[Address(RVA = "0xEE3E98", Offset = "0xEE3E98", Length = "0x5C")]
		[CompilerGenerated]
		[Token(Token = "0x6000042")]
		private set { } //Length: 92
	}

	[Token(Token = "0x17000012")]
	internal static FirebaseHandler DefaultInstance
	{
		[Address(RVA = "0xEE4934", Offset = "0xEE4934", Length = "0x58")]
		[Token(Token = "0x600004E")]
		internal get { } //Length: 88
	}

	[Token(Token = "0x17000011")]
	public bool IsPlayMode
	{
		[Address(RVA = "0xEE4000", Offset = "0xEE4000", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000046")]
		 get { } //Length: 8
		[Address(RVA = "0xEE4008", Offset = "0xEE4008", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000047")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000010")]
	private static Dispatcher ThreadDispatcher
	{
		[Address(RVA = "0xEE3F4C", Offset = "0xEE3F4C", Length = "0x58")]
		[CompilerGenerated]
		[Token(Token = "0x6000044")]
		private get { } //Length: 88
		[Address(RVA = "0xEE3FA4", Offset = "0xEE3FA4", Length = "0x5C")]
		[CompilerGenerated]
		[Token(Token = "0x6000045")]
		private set { } //Length: 92
	}

	[Token(Token = "0x1700000F")]
	public static int TickCount
	{
		[Address(RVA = "0xEE3EF4", Offset = "0xEE3EF4", Length = "0x58")]
		[Token(Token = "0x6000043")]
		 get { } //Length: 88
	}

	[Address(RVA = "0xEE4010", Offset = "0xEE4010", Length = "0xC0")]
	[Token(Token = "0x6000048")]
	private static FirebaseHandler() { }

	[Address(RVA = "0xEE40D0", Offset = "0xEE40D0", Length = "0xA0")]
	[Token(Token = "0x6000049")]
	private FirebaseHandler() { }

	[Address(RVA = "0xEE4E68", Offset = "0xEE4E68", Length = "0x28")]
	[CompilerGenerated]
	[Token(Token = "0x6000054")]
	private void <Update>b__36_0() { }

	[Address(RVA = "0xEE4AA8", Offset = "0xEE4AA8", Length = "0x58")]
	[Token(Token = "0x6000050")]
	internal static void Create(IFirebaseAppUtils appUtils) { }

	[Address(RVA = "0xEE498C", Offset = "0xEE498C", Length = "0x114")]
	[Token(Token = "0x600004F")]
	internal static void CreatePartialOnMainThread(IFirebaseAppUtils appUtils) { }

	[Address(RVA = "0xEE3E40", Offset = "0xEE3E40", Length = "0x58")]
	[CompilerGenerated]
	[Token(Token = "0x6000041")]
	public static IFirebaseAppUtils get_AppUtils() { }

	[Address(RVA = "0xEE4934", Offset = "0xEE4934", Length = "0x58")]
	[Token(Token = "0x600004E")]
	internal static FirebaseHandler get_DefaultInstance() { }

	[Address(RVA = "0xEE4000", Offset = "0xEE4000", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000046")]
	public bool get_IsPlayMode() { }

	[Address(RVA = "0xEE3F4C", Offset = "0xEE3F4C", Length = "0x58")]
	[CompilerGenerated]
	[Token(Token = "0x6000044")]
	private static Dispatcher get_ThreadDispatcher() { }

	[Address(RVA = "0xEE3EF4", Offset = "0xEE3EF4", Length = "0x58")]
	[Token(Token = "0x6000043")]
	public static int get_TickCount() { }

	[Address(RVA = "0xEE4CD0", Offset = "0xEE4CD0", Length = "0x8C")]
	[Token(Token = "0x6000052")]
	internal void OnApplicationFocus(bool hasFocus) { }

	[Address(RVA = "0xEE4DB4", Offset = "0xEE4DB4", Length = "0xB4")]
	[Token(Token = "0x6000053")]
	internal static void OnMonoBehaviourDestroyed(FirebaseMonoBehaviour behaviour) { }

	[Address(RVA = "0xF25478", Offset = "0xF25478", Length = "0x1E0")]
	[Token(Token = "0x600004C")]
	public static TResult RunOnMainThread(Func<TResult> f) { }

	[Address(RVA = "0xF25658", Offset = "0xF25658", Length = "0x114")]
	[Token(Token = "0x600004D")]
	public static Task<TResult> RunOnMainThreadAsync(Func<TResult> f) { }

	[Address(RVA = "0xEE3E98", Offset = "0xEE3E98", Length = "0x5C")]
	[CompilerGenerated]
	[Token(Token = "0x6000042")]
	private static void set_AppUtils(IFirebaseAppUtils value) { }

	[Address(RVA = "0xEE4008", Offset = "0xEE4008", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000047")]
	public void set_IsPlayMode(bool value) { }

	[Address(RVA = "0xEE3FA4", Offset = "0xEE3FA4", Length = "0x5C")]
	[CompilerGenerated]
	[Token(Token = "0x6000045")]
	private static void set_ThreadDispatcher(Dispatcher value) { }

	[Address(RVA = "0xEE4558", Offset = "0xEE4558", Length = "0x164")]
	[Token(Token = "0x600004A")]
	internal void StartMonoBehaviour() { }

	[Address(RVA = "0xEE47C8", Offset = "0xEE47C8", Length = "0x16C")]
	[Token(Token = "0x600004B")]
	internal void StopMonoBehaviour() { }

	[Address(RVA = "0xEE4B00", Offset = "0xEE4B00", Length = "0x1D0")]
	[Token(Token = "0x6000051")]
	internal void Update() { }

}

