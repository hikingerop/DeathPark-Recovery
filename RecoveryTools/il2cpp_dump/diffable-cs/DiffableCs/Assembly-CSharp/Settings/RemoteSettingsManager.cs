namespace Settings;

[Token(Token = "0x20002C1")]
public class RemoteSettingsManager : MonoBehaviour
{
	[CompilerGenerated]
	[Token(Token = "0x20002C2")]
	private struct <Init>d__9 : IAsyncStateMachine
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000B7B")]
		public int <>1__state; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000B7C")]
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000B7D")]
		public RemoteSettingsManager <>4__this; //Field offset: 0x28
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4000B7E")]
		private TaskAwaiter<Boolean> <>u__1; //Field offset: 0x30

		[Address(RVA = "0xEA2648", Offset = "0xEA2648", Length = "0x2E4")]
		[Token(Token = "0x6000F36")]
		private override void MoveNext() { }

		[Address(RVA = "0xEA292C", Offset = "0xEA292C", Length = "0xC")]
		[DebuggerHidden]
		[Token(Token = "0x6000F37")]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x20002C3")]
	private struct <InitUnsafe>d__10 : IAsyncStateMachine
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000B7F")]
		public int <>1__state; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000B80")]
		public AsyncTaskMethodBuilder<Boolean> <>t__builder; //Field offset: 0x8
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000B81")]
		public RemoteSettingsManager <>4__this; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000B82")]
		private TaskAwaiter<Boolean> <>u__1; //Field offset: 0x28
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4000B83")]
		private TaskAwaiter <>u__2; //Field offset: 0x30

		[Address(RVA = "0xEA2938", Offset = "0xEA2938", Length = "0x7FC")]
		[Token(Token = "0x6000F38")]
		private override void MoveNext() { }

		[Address(RVA = "0xEA3134", Offset = "0xEA3134", Length = "0x7C")]
		[DebuggerHidden]
		[Token(Token = "0x6000F39")]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x20002C4")]
	private sealed class <Start>d__8 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000B84")]
		private int <>1__state; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000B85")]
		private object <>2__current; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000B86")]
		public RemoteSettingsManager <>4__this; //Field offset: 0x20

		[Token(Token = "0x170002D0")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[Address(RVA = "0xEA3254", Offset = "0xEA3254", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x6000F3D")]
			private get { } //Length: 8
		}

		[Token(Token = "0x170002D1")]
		private override object System.Collections.IEnumerator.Current
		{
			[Address(RVA = "0xEA3294", Offset = "0xEA3294", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x6000F3F")]
			private get { } //Length: 8
		}

		[Address(RVA = "0xEA2390", Offset = "0xEA2390", Length = "0x28")]
		[DebuggerHidden]
		[Token(Token = "0x6000F3A")]
		public <Start>d__8(int <>1__state) { }

		[Address(RVA = "0xEA31B4", Offset = "0xEA31B4", Length = "0xA0")]
		[Token(Token = "0x6000F3C")]
		private override bool MoveNext() { }

		[Address(RVA = "0xEA3254", Offset = "0xEA3254", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x6000F3D")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[Address(RVA = "0xEA3294", Offset = "0xEA3294", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x6000F3F")]
		private override object System.Collections.IEnumerator.get_Current() { }

		[Address(RVA = "0xEA325C", Offset = "0xEA325C", Length = "0x38")]
		[DebuggerHidden]
		[Token(Token = "0x6000F3E")]
		private override void System.Collections.IEnumerator.Reset() { }

		[Address(RVA = "0xEA31B0", Offset = "0xEA31B0", Length = "0x4")]
		[DebuggerHidden]
		[Token(Token = "0x6000F3B")]
		private override void System.IDisposable.Dispose() { }

	}

	[Token(Token = "0x4000B77")]
	private const string IsClownSkinAvailableKey = "penny"; //Field offset: 0x0
	[Token(Token = "0x4000B78")]
	private const string IsActiveStartAdsKey = "isActiveStartAds"; //Field offset: 0x0
	[Token(Token = "0x4000B79")]
	private const bool DefaultIsClownSkinAvailable = True; //Field offset: 0x0
	[Token(Token = "0x4000B7A")]
	private const bool DefaultIsActiveStartAds = True; //Field offset: 0x0
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000B75")]
	private readonly TimeSpan _cacheExpirationInterval; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000B76")]
	private readonly TimeSpan _fetchTimeout; //Field offset: 0x28

	[Token(Token = "0x170002CD")]
	private static FirebaseRemoteConfig FirebaseRemoteConfig
	{
		[Address(RVA = "0xEA22E0", Offset = "0xEA22E0", Length = "0x50")]
		[Token(Token = "0x6000F2F")]
		private get { } //Length: 80
	}

	[Token(Token = "0x170002CF")]
	public bool IsActiveStartAds
	{
		[Address(RVA = "0xEA2538", Offset = "0xEA2538", Length = "0x94")]
		[Token(Token = "0x6000F34")]
		 get { } //Length: 148
	}

	[Token(Token = "0x170002CE")]
	public bool IsClownSkinAvailable
	{
		[Address(RVA = "0xE9BD48", Offset = "0xE9BD48", Length = "0x8")]
		[Token(Token = "0x6000F33")]
		 get { } //Length: 8
	}

	[Address(RVA = "0xEA25CC", Offset = "0xEA25CC", Length = "0x7C")]
	[Token(Token = "0x6000F35")]
	public RemoteSettingsManager() { }

	[Address(RVA = "0xEA22E0", Offset = "0xEA22E0", Length = "0x50")]
	[Token(Token = "0x6000F2F")]
	private static FirebaseRemoteConfig get_FirebaseRemoteConfig() { }

	[Address(RVA = "0xEA2538", Offset = "0xEA2538", Length = "0x94")]
	[Token(Token = "0x6000F34")]
	public bool get_IsActiveStartAds() { }

	[Address(RVA = "0xE9BD48", Offset = "0xE9BD48", Length = "0x8")]
	[Token(Token = "0x6000F33")]
	public bool get_IsClownSkinAvailable() { }

	[Address(RVA = "0xEA23B8", Offset = "0xEA23B8", Length = "0x90")]
	[AsyncStateMachine(typeof(<Init>d__9))]
	[Token(Token = "0x6000F31")]
	public void Init() { }

	[Address(RVA = "0xEA2448", Offset = "0xEA2448", Length = "0xF0")]
	[AsyncStateMachine(typeof(<InitUnsafe>d__10))]
	[Token(Token = "0x6000F32")]
	private Task<Boolean> InitUnsafe() { }

	[Address(RVA = "0xEA2330", Offset = "0xEA2330", Length = "0x60")]
	[IteratorStateMachine(typeof(<Start>d__8))]
	[Token(Token = "0x6000F30")]
	private IEnumerator Start() { }

}

