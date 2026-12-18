namespace MoreMountains.NiceVibrations;

[Token(Token = "0x2000014")]
public static class MMNViOSCoreHaptics
{
	[CompilerGenerated]
	[Token(Token = "0x2000015")]
	private sealed class <ContinuousHapticPatternCoroutine>d__27 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000045")]
		private int <>1__state; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000046")]
		private object <>2__current; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000047")]
		public float intensity; //Field offset: 0x20
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x4000048")]
		public float sharpness; //Field offset: 0x24
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000049")]
		public bool threaded; //Field offset: 0x28

		[Token(Token = "0x17000001")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[Address(RVA = "0x1125F90", Offset = "0x1125F90", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x6000059")]
			private get { } //Length: 8
		}

		[Token(Token = "0x17000002")]
		private override object System.Collections.IEnumerator.Current
		{
			[Address(RVA = "0x1125FD0", Offset = "0x1125FD0", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x600005B")]
			private get { } //Length: 8
		}

		[Address(RVA = "0x1125AF8", Offset = "0x1125AF8", Length = "0x28")]
		[DebuggerHidden]
		[Token(Token = "0x6000056")]
		public <ContinuousHapticPatternCoroutine>d__27(int <>1__state) { }

		[Address(RVA = "0x1125F10", Offset = "0x1125F10", Length = "0x80")]
		[Token(Token = "0x6000058")]
		private override bool MoveNext() { }

		[Address(RVA = "0x1125F90", Offset = "0x1125F90", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x6000059")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[Address(RVA = "0x1125FD0", Offset = "0x1125FD0", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x600005B")]
		private override object System.Collections.IEnumerator.get_Current() { }

		[Address(RVA = "0x1125F98", Offset = "0x1125F98", Length = "0x38")]
		[DebuggerHidden]
		[Token(Token = "0x600005A")]
		private override void System.Collections.IEnumerator.Reset() { }

		[Address(RVA = "0x1125F0C", Offset = "0x1125F0C", Length = "0x4")]
		[DebuggerHidden]
		[Token(Token = "0x6000057")]
		private override void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	[Token(Token = "0x4000040")]
	private static Action OnHapticPatternStopped; //Field offset: 0x0
	[CompilerGenerated]
	[Token(Token = "0x4000041")]
	private static Action OnHapticPatternError; //Field offset: 0x8
	[CompilerGenerated]
	[Token(Token = "0x4000042")]
	private static Action OnHapticPatternReset; //Field offset: 0x10
	[Token(Token = "0x4000043")]
	private static float _initialContinuousIntensity; //Field offset: 0x18
	[Token(Token = "0x4000044")]
	private static float _initialContinuousSharpness; //Field offset: 0x1C

	[Token(Token = "0x14000002")]
	public static event Action OnHapticPatternError
	{
		[Address(RVA = "0x11254C8", Offset = "0x11254C8", Length = "0xDC")]
		[CompilerGenerated]
		[Token(Token = "0x6000037")]
		 add { } //Length: 220
		[Address(RVA = "0x11255A4", Offset = "0x11255A4", Length = "0xDC")]
		[CompilerGenerated]
		[Token(Token = "0x6000038")]
		 remove { } //Length: 220
	}

	[Token(Token = "0x14000003")]
	public static event Action OnHapticPatternReset
	{
		[Address(RVA = "0x1125680", Offset = "0x1125680", Length = "0xDC")]
		[CompilerGenerated]
		[Token(Token = "0x6000039")]
		 add { } //Length: 220
		[Address(RVA = "0x112575C", Offset = "0x112575C", Length = "0xDC")]
		[CompilerGenerated]
		[Token(Token = "0x600003A")]
		 remove { } //Length: 220
	}

	[Token(Token = "0x14000001")]
	public static event Action OnHapticPatternStopped
	{
		[Address(RVA = "0x1125318", Offset = "0x1125318", Length = "0xD8")]
		[CompilerGenerated]
		[Token(Token = "0x6000035")]
		 add { } //Length: 216
		[Address(RVA = "0x11253F0", Offset = "0x11253F0", Length = "0xD8")]
		[CompilerGenerated]
		[Token(Token = "0x6000036")]
		 remove { } //Length: 216
	}

	[Address(RVA = "0x112586C", Offset = "0x112586C", Length = "0xC4")]
	[Token(Token = "0x6000047")]
	private static MMNViOSCoreHaptics() { }

	[Address(RVA = "0x11254C8", Offset = "0x11254C8", Length = "0xDC")]
	[CompilerGenerated]
	[Token(Token = "0x6000037")]
	public static void add_OnHapticPatternError(Action value) { }

	[Address(RVA = "0x1125680", Offset = "0x1125680", Length = "0xDC")]
	[CompilerGenerated]
	[Token(Token = "0x6000039")]
	public static void add_OnHapticPatternReset(Action value) { }

	[Address(RVA = "0x1125318", Offset = "0x1125318", Length = "0xD8")]
	[CompilerGenerated]
	[Token(Token = "0x6000035")]
	public static void add_OnHapticPatternStopped(Action value) { }

	[Address(RVA = "0x1125A80", Offset = "0x1125A80", Length = "0x78")]
	[IteratorStateMachine(typeof(<ContinuousHapticPatternCoroutine>d__27))]
	[Token(Token = "0x600004B")]
	public static IEnumerator ContinuousHapticPatternCoroutine(float intensity, float sharpness, bool threaded = false) { }

	[Address(RVA = "0x1125D60", Offset = "0x1125D60", Length = "0x50")]
	[Token(Token = "0x6000052")]
	public static bool CoreHapticsSupported() { }

	[Address(RVA = "0x1125C64", Offset = "0x1125C64", Length = "0x54")]
	[Token(Token = "0x600004F")]
	public static void CreateEngine() { }

	[Address(RVA = "0x1125E24", Offset = "0x1125E24", Length = "0x74")]
	[Token(Token = "0x6000054")]
	private static void HapticsErrorCallback() { }

	[Address(RVA = "0x1125E98", Offset = "0x1125E98", Length = "0x74")]
	[Token(Token = "0x6000055")]
	private static void HapticsResetCallback() { }

	[Address(RVA = "0x1125DB0", Offset = "0x1125DB0", Length = "0x74")]
	[Token(Token = "0x6000053")]
	private static void HapticStoppedCallback() { }

	[Address(RVA = "0x1125864", Offset = "0x1125864", Length = "0x4")]
	[Token(Token = "0x6000045")]
	private static void MMNViOS_CoreHapticsRegisterHapticEngineErrorCallback(Action callback) { }

	[Address(RVA = "0x1125860", Offset = "0x1125860", Length = "0x4")]
	[Token(Token = "0x6000044")]
	private static void MMNViOS_CoreHapticsRegisterHapticEngineFinishedCallback(Action callback) { }

	[Address(RVA = "0x1125868", Offset = "0x1125868", Length = "0x4")]
	[Token(Token = "0x6000046")]
	private static void MMNViOS_CoreHapticsRegisterHapticEngineResetCallback(Action callback) { }

	[Address(RVA = "0x1125840", Offset = "0x1125840", Length = "0x4")]
	[Token(Token = "0x600003C")]
	private static void MMNViOS_CoreHapticsSetDebugMode(bool status) { }

	[Address(RVA = "0x1125838", Offset = "0x1125838", Length = "0x8")]
	[Token(Token = "0x600003B")]
	private static bool MMNViOS_CoreHapticsSupported() { }

	[Address(RVA = "0x1125844", Offset = "0x1125844", Length = "0x4")]
	[Token(Token = "0x600003D")]
	private static void MMNViOS_CreateEngine() { }

	[Address(RVA = "0x1125850", Offset = "0x1125850", Length = "0x4")]
	[Token(Token = "0x6000040")]
	private static void MMNViOS_PlayContinuousHapticPattern(float intensity, float sharpness, float duration, bool threaded, bool fullIntensity) { }

	[Address(RVA = "0x112585C", Offset = "0x112585C", Length = "0x4")]
	[Token(Token = "0x6000043")]
	private static void MMNViOS_PlayCoreHapticsFromJSON(string jsonString, bool threaded) { }

	[Address(RVA = "0x112584C", Offset = "0x112584C", Length = "0x4")]
	[Token(Token = "0x600003F")]
	private static void MMNViOS_PlayTransientHapticPattern(float intensity, float sharpness, bool threaded) { }

	[Address(RVA = "0x1125858", Offset = "0x1125858", Length = "0x4")]
	[Token(Token = "0x6000042")]
	private static void MMNViOS_StopContinuousHaptic() { }

	[Address(RVA = "0x1125848", Offset = "0x1125848", Length = "0x4")]
	[Token(Token = "0x600003E")]
	private static void MMNViOS_StopEngine() { }

	[Address(RVA = "0x1125854", Offset = "0x1125854", Length = "0x4")]
	[Token(Token = "0x6000041")]
	private static void MMNViOS_UpdateContinuousHapticPattern(float intensity, float sharpness, bool threaded) { }

	[Address(RVA = "0x1125A08", Offset = "0x1125A08", Length = "0x78")]
	[Token(Token = "0x600004A")]
	public static void PlayContinuousHapticPattern(float intensity, float sharpness, float duration, MonoBehaviour coroutineMonobehaviour = null, bool threaded = false, bool fullIntensity = true) { }

	[Address(RVA = "0x1125930", Offset = "0x1125930", Length = "0x84")]
	[Token(Token = "0x6000048")]
	public static void PlayCoreHapticsFromJSON(string jsonString, bool threaded = false) { }

	[Address(RVA = "0x11259B4", Offset = "0x11259B4", Length = "0x54")]
	[Token(Token = "0x6000049")]
	public static void PlayTransientHapticPattern(float intensity, float sharpness, bool threaded = false) { }

	[Address(RVA = "0x11255A4", Offset = "0x11255A4", Length = "0xDC")]
	[CompilerGenerated]
	[Token(Token = "0x6000038")]
	public static void remove_OnHapticPatternError(Action value) { }

	[Address(RVA = "0x112575C", Offset = "0x112575C", Length = "0xDC")]
	[CompilerGenerated]
	[Token(Token = "0x600003A")]
	public static void remove_OnHapticPatternReset(Action value) { }

	[Address(RVA = "0x11253F0", Offset = "0x11253F0", Length = "0xD8")]
	[CompilerGenerated]
	[Token(Token = "0x6000036")]
	public static void remove_OnHapticPatternStopped(Action value) { }

	[Address(RVA = "0x1125D0C", Offset = "0x1125D0C", Length = "0x54")]
	[Token(Token = "0x6000051")]
	public static void SetDebugMode(bool newStatus) { }

	[Address(RVA = "0x1125CB8", Offset = "0x1125CB8", Length = "0x54")]
	[Token(Token = "0x6000050")]
	public static void StopEngine() { }

	[Address(RVA = "0x1125C10", Offset = "0x1125C10", Length = "0x54")]
	[Token(Token = "0x600004E")]
	public static void StopHapticPatterns() { }

	[Address(RVA = "0x1125B20", Offset = "0x1125B20", Length = "0x54")]
	[Token(Token = "0x600004C")]
	public static void UpdateContinuousHapticPattern(float intensity, float sharpness, bool threaded = false) { }

	[Address(RVA = "0x1125B74", Offset = "0x1125B74", Length = "0x9C")]
	[Token(Token = "0x600004D")]
	public static void UpdateContinuousHapticPatternRational(float intensity, float sharpness, bool threaded = false) { }

}

