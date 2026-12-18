//Type is in global namespace

[Token(Token = "0x2000017")]
public class CameraShake : MonoBehaviour
{
	[CompilerGenerated]
	[Token(Token = "0x2000018")]
	private sealed class <Shake>d__12 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000075")]
		private int <>1__state; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000076")]
		private object <>2__current; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000077")]
		public CameraShake <>4__this; //Field offset: 0x20

		[Token(Token = "0x17000014")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[Address(RVA = "0xE10FE4", Offset = "0xE10FE4", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x600006D")]
			private get { } //Length: 8
		}

		[Token(Token = "0x17000015")]
		private override object System.Collections.IEnumerator.Current
		{
			[Address(RVA = "0xE11024", Offset = "0xE11024", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x600006F")]
			private get { } //Length: 8
		}

		[Address(RVA = "0xE10D5C", Offset = "0xE10D5C", Length = "0x28")]
		[DebuggerHidden]
		[Token(Token = "0x600006A")]
		public <Shake>d__12(int <>1__state) { }

		[Address(RVA = "0xE10DA0", Offset = "0xE10DA0", Length = "0x244")]
		[Token(Token = "0x600006C")]
		private override bool MoveNext() { }

		[Address(RVA = "0xE10FE4", Offset = "0xE10FE4", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x600006D")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[Address(RVA = "0xE11024", Offset = "0xE11024", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x600006F")]
		private override object System.Collections.IEnumerator.get_Current() { }

		[Address(RVA = "0xE10FEC", Offset = "0xE10FEC", Length = "0x38")]
		[DebuggerHidden]
		[Token(Token = "0x600006E")]
		private override void System.Collections.IEnumerator.Reset() { }

		[Address(RVA = "0xE10D9C", Offset = "0xE10D9C", Length = "0x4")]
		[DebuggerHidden]
		[Token(Token = "0x600006B")]
		private override void System.IDisposable.Dispose() { }

	}

	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400006C")]
	public bool debugMode; //Field offset: 0x20
	[FieldOffset(Offset = "0x24")]
	[Token(Token = "0x400006D")]
	public float shakeAmount; //Field offset: 0x24
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x400006E")]
	public float shakeDuration; //Field offset: 0x28
	[FieldOffset(Offset = "0x2C")]
	[Token(Token = "0x400006F")]
	private float shakePercentage; //Field offset: 0x2C
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000070")]
	private float startAmount; //Field offset: 0x30
	[FieldOffset(Offset = "0x34")]
	[Token(Token = "0x4000071")]
	private float startDuration; //Field offset: 0x34
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000072")]
	private bool isRunning; //Field offset: 0x38
	[FieldOffset(Offset = "0x39")]
	[Token(Token = "0x4000073")]
	public bool smooth; //Field offset: 0x39
	[FieldOffset(Offset = "0x3C")]
	[Token(Token = "0x4000074")]
	public float smoothAmount; //Field offset: 0x3C

	[Address(RVA = "0xE10D84", Offset = "0xE10D84", Length = "0x18")]
	[Token(Token = "0x6000069")]
	public CameraShake() { }

	[Address(RVA = "0xE10CBC", Offset = "0xE10CBC", Length = "0x60")]
	[IteratorStateMachine(typeof(<Shake>d__12))]
	[Token(Token = "0x6000068")]
	private IEnumerator Shake() { }

	[Address(RVA = "0xE10C88", Offset = "0xE10C88", Length = "0x34")]
	[Token(Token = "0x6000066")]
	private void ShakeCamera() { }

	[Address(RVA = "0xE10D1C", Offset = "0xE10D1C", Length = "0x40")]
	[Token(Token = "0x6000067")]
	public void ShakeCamera(float amount, float duration) { }

	[Address(RVA = "0xE10C78", Offset = "0xE10C78", Length = "0x10")]
	[Token(Token = "0x6000065")]
	private void Start() { }

}

