//Type is in global namespace

[Token(Token = "0x2000139")]
public class HaloControl : MonoBehaviour
{
	[CompilerGenerated]
	[Token(Token = "0x200013A")]
	private sealed class <HaloBlink>d__8 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000572")]
		private int <>1__state; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000573")]
		private object <>2__current; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000574")]
		public MeshRenderer renderer; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000575")]
		public HaloControl <>4__this; //Field offset: 0x28

		[Token(Token = "0x17000101")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[Address(RVA = "0xE433D0", Offset = "0xE433D0", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x60005FB")]
			private get { } //Length: 8
		}

		[Token(Token = "0x17000102")]
		private override object System.Collections.IEnumerator.Current
		{
			[Address(RVA = "0xE43410", Offset = "0xE43410", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x60005FD")]
			private get { } //Length: 8
		}

		[Address(RVA = "0xE4319C", Offset = "0xE4319C", Length = "0x28")]
		[DebuggerHidden]
		[Token(Token = "0x60005F8")]
		public <HaloBlink>d__8(int <>1__state) { }

		[Address(RVA = "0xE431E8", Offset = "0xE431E8", Length = "0x1E8")]
		[Token(Token = "0x60005FA")]
		private override bool MoveNext() { }

		[Address(RVA = "0xE433D0", Offset = "0xE433D0", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x60005FB")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[Address(RVA = "0xE43410", Offset = "0xE43410", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x60005FD")]
		private override object System.Collections.IEnumerator.get_Current() { }

		[Address(RVA = "0xE433D8", Offset = "0xE433D8", Length = "0x38")]
		[DebuggerHidden]
		[Token(Token = "0x60005FC")]
		private override void System.Collections.IEnumerator.Reset() { }

		[Address(RVA = "0xE431E4", Offset = "0xE431E4", Length = "0x4")]
		[DebuggerHidden]
		[Token(Token = "0x60005F9")]
		private override void System.IDisposable.Dispose() { }

	}

	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400056B")]
	public float flashSpeed; //Field offset: 0x20
	[FieldOffset(Offset = "0x24")]
	[Token(Token = "0x400056C")]
	public float minSize; //Field offset: 0x24
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x400056D")]
	public float maxSize; //Field offset: 0x28
	[FieldOffset(Offset = "0x2C")]
	[Token(Token = "0x400056E")]
	private float _delay; //Field offset: 0x2C
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x400056F")]
	private bool _canFlash; //Field offset: 0x30
	[FieldOffset(Offset = "0x31")]
	[Token(Token = "0x4000570")]
	private bool flashingIn; //Field offset: 0x31
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000571")]
	private Light halo; //Field offset: 0x38

	[Address(RVA = "0xE431C4", Offset = "0xE431C4", Length = "0x20")]
	[Token(Token = "0x60005F7")]
	public HaloControl() { }

	[Address(RVA = "0xE43130", Offset = "0xE43130", Length = "0x6C")]
	[IteratorStateMachine(typeof(<HaloBlink>d__8))]
	[Token(Token = "0x60005F6")]
	private IEnumerator HaloBlink(MeshRenderer renderer) { }

	[Address(RVA = "0xE42F04", Offset = "0xE42F04", Length = "0x22C")]
	[Token(Token = "0x60005F5")]
	private void Start() { }

}

