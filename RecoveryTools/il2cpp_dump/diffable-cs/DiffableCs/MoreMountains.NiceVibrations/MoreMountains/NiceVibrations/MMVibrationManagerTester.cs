namespace MoreMountains.NiceVibrations;

[Token(Token = "0x2000006")]
public class MMVibrationManagerTester : MonoBehaviour
{
	[CompilerGenerated]
	[Token(Token = "0x2000009")]
	private sealed class <ContinuousHapticsCoroutine>d__23 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000045")]
		private int <>1__state; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000046")]
		private object <>2__current; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000047")]
		public MMVibrationManagerTester <>4__this; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000048")]
		private float <elapsedTime>5__2; //Field offset: 0x28

		[Token(Token = "0x17000001")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[Address(RVA = "0x1116A78", Offset = "0x1116A78", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x6000020")]
			private get { } //Length: 8
		}

		[Token(Token = "0x17000002")]
		private override object System.Collections.IEnumerator.Current
		{
			[Address(RVA = "0x1116AB8", Offset = "0x1116AB8", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x6000022")]
			private get { } //Length: 8
		}

		[Address(RVA = "0x11165AC", Offset = "0x11165AC", Length = "0x28")]
		[DebuggerHidden]
		[Token(Token = "0x600001D")]
		public <ContinuousHapticsCoroutine>d__23(int <>1__state) { }

		[Address(RVA = "0x1116878", Offset = "0x1116878", Length = "0x200")]
		[Token(Token = "0x600001F")]
		private override bool MoveNext() { }

		[Address(RVA = "0x1116A78", Offset = "0x1116A78", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x6000020")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[Address(RVA = "0x1116AB8", Offset = "0x1116AB8", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x6000022")]
		private override object System.Collections.IEnumerator.get_Current() { }

		[Address(RVA = "0x1116A80", Offset = "0x1116A80", Length = "0x38")]
		[DebuggerHidden]
		[Token(Token = "0x6000021")]
		private override void System.Collections.IEnumerator.Reset() { }

		[Address(RVA = "0x1116874", Offset = "0x1116874", Length = "0x4")]
		[DebuggerHidden]
		[Token(Token = "0x600001E")]
		private override void System.IDisposable.Dispose() { }

	}

	[Token(Token = "0x2000007")]
	internal enum HapticMethods
	{
		NativePreset = 0,
		Transient = 1,
		Continuous = 2,
		AdvancedPattern = 3,
		Stop = 4,
	}

	[Token(Token = "0x2000008")]
	internal enum Timescales
	{
		ScaledTime = 0,
		UnscaledTime = 1,
	}

	[Token(Token = "0x400003A")]
	protected static bool _continuousPlaying; //Field offset: 0x0
	[Token(Token = "0x400003B")]
	protected static float _continuousStartedAt; //Field offset: 0x4
	[FieldOffset(Offset = "0x20")]
	[Header("Haptics")]
	[Token(Token = "0x4000028")]
	public HapticMethods HapticMethod; //Field offset: 0x20
	[FieldOffset(Offset = "0x24")]
	[MMNVEnumCondition("HapticMethod", new IL2CPP_TYPE_I4[] {0})]
	[Token(Token = "0x4000029")]
	public HapticTypes HapticType; //Field offset: 0x24
	[FieldOffset(Offset = "0x28")]
	[MMNVEnumCondition("HapticMethod", new IL2CPP_TYPE_I4[] {1})]
	[Token(Token = "0x400002A")]
	public float TransientIntensity; //Field offset: 0x28
	[FieldOffset(Offset = "0x2C")]
	[MMNVEnumCondition("HapticMethod", new IL2CPP_TYPE_I4[] {1})]
	[Token(Token = "0x400002B")]
	public float TransientSharpness; //Field offset: 0x2C
	[FieldOffset(Offset = "0x30")]
	[MMNVEnumCondition("HapticMethod", new IL2CPP_TYPE_I4[] {2})]
	[Token(Token = "0x400002C")]
	public float InitialContinuousIntensity; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[MMNVEnumCondition("HapticMethod", new IL2CPP_TYPE_I4[] {2})]
	[Token(Token = "0x400002D")]
	public AnimationCurve ContinuousIntensityCurve; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[MMNVEnumCondition("HapticMethod", new IL2CPP_TYPE_I4[] {2})]
	[Token(Token = "0x400002E")]
	public float InitialContinuousSharpness; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[MMNVEnumCondition("HapticMethod", new IL2CPP_TYPE_I4[] {2})]
	[Token(Token = "0x400002F")]
	public AnimationCurve ContinuousSharpnessCurve; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[MMNVEnumCondition("HapticMethod", new IL2CPP_TYPE_I4[] {2})]
	[Token(Token = "0x4000030")]
	public float ContinuousDuration; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[MMNVEnumCondition("HapticMethod", new IL2CPP_TYPE_I4[] {3})]
	[Token(Token = "0x4000031")]
	public TextAsset AHAPFileForIOS; //Field offset: 0x58
	[FieldOffset(Offset = "0x60")]
	[MMNVEnumCondition("HapticMethod", new IL2CPP_TYPE_I4[] {3})]
	[Token(Token = "0x4000032")]
	public MMNVAndroidWaveFormAsset AndroidWaveFormFile; //Field offset: 0x60
	[FieldOffset(Offset = "0x68")]
	[MMNVEnumCondition("HapticMethod", new IL2CPP_TYPE_I4[] {3})]
	[Token(Token = "0x4000033")]
	public MMNVRumbleWaveFormAsset RumbleWaveFormFile; //Field offset: 0x68
	[FieldOffset(Offset = "0x70")]
	[MMNVEnumCondition("HapticMethod", new IL2CPP_TYPE_I4[] {3})]
	[Token(Token = "0x4000034")]
	public int AndroidRepeat; //Field offset: 0x70
	[FieldOffset(Offset = "0x74")]
	[MMNVEnumCondition("HapticMethod", new IL2CPP_TYPE_I4[] {3})]
	[Token(Token = "0x4000035")]
	public int RumbleRepeat; //Field offset: 0x74
	[FieldOffset(Offset = "0x78")]
	[MMNVEnumCondition("HapticMethod", new IL2CPP_TYPE_I4[] {3})]
	[Token(Token = "0x4000036")]
	public HapticTypes OldIOSFallback; //Field offset: 0x78
	[FieldOffset(Offset = "0x7C")]
	[MMNVEnumCondition("HapticMethod", new IL2CPP_TYPE_I4[] {3})]
	[Token(Token = "0x4000037")]
	public Timescales Timescale; //Field offset: 0x7C
	[FieldOffset(Offset = "0x80")]
	[Header("Rumble")]
	[Token(Token = "0x4000038")]
	public bool AllowRumble; //Field offset: 0x80
	[FieldOffset(Offset = "0x81")]
	[MMNVInspectorButton("TestVibration")]
	[Token(Token = "0x4000039")]
	public bool TestVibrationButton; //Field offset: 0x81

	[Address(RVA = "0x1116658", Offset = "0x1116658", Length = "0x21C")]
	[Token(Token = "0x600001C")]
	public MMVibrationManagerTester() { }

	[Address(RVA = "0x11165D4", Offset = "0x11165D4", Length = "0x68")]
	[Token(Token = "0x600001A")]
	protected override float ComputeElapsedTime() { }

	[Address(RVA = "0x111654C", Offset = "0x111654C", Length = "0x60")]
	[IteratorStateMachine(typeof(<ContinuousHapticsCoroutine>d__23))]
	[Token(Token = "0x6000019")]
	protected override IEnumerator ContinuousHapticsCoroutine() { }

	[Address(RVA = "0x111663C", Offset = "0x111663C", Length = "0x1C")]
	[Token(Token = "0x600001B")]
	public static float Remap(float x, float A, float B, float C, float D) { }

	[Address(RVA = "0x1116158", Offset = "0x1116158", Length = "0x3F4")]
	[Token(Token = "0x6000018")]
	protected override void TestVibration() { }

}

