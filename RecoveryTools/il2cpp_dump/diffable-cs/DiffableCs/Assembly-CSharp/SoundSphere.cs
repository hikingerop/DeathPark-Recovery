//Type is in global namespace

[Token(Token = "0x2000255")]
public class SoundSphere : MonoBehaviour
{
	[CompilerGenerated]
	[Token(Token = "0x2000256")]
	private sealed class <CreateSoundSphere>d__9 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000950")]
		private int <>1__state; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000951")]
		private object <>2__current; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000952")]
		public SoundSphere <>4__this; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000953")]
		private float <elapsed>5__2; //Field offset: 0x28
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x4000954")]
		private float <speed>5__3; //Field offset: 0x2C
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4000955")]
		private float <curLevel>5__4; //Field offset: 0x30

		[Token(Token = "0x17000224")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[Address(RVA = "0xE85488", Offset = "0xE85488", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x6000C32")]
			private get { } //Length: 8
		}

		[Token(Token = "0x17000225")]
		private override object System.Collections.IEnumerator.Current
		{
			[Address(RVA = "0xE854C8", Offset = "0xE854C8", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x6000C34")]
			private get { } //Length: 8
		}

		[Address(RVA = "0xE85308", Offset = "0xE85308", Length = "0x28")]
		[DebuggerHidden]
		[Token(Token = "0x6000C2F")]
		public <CreateSoundSphere>d__9(int <>1__state) { }

		[Address(RVA = "0xE8533C", Offset = "0xE8533C", Length = "0x14C")]
		[Token(Token = "0x6000C31")]
		private override bool MoveNext() { }

		[Address(RVA = "0xE85488", Offset = "0xE85488", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x6000C32")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[Address(RVA = "0xE854C8", Offset = "0xE854C8", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x6000C34")]
		private override object System.Collections.IEnumerator.get_Current() { }

		[Address(RVA = "0xE85490", Offset = "0xE85490", Length = "0x38")]
		[DebuggerHidden]
		[Token(Token = "0x6000C33")]
		private override void System.Collections.IEnumerator.Reset() { }

		[Address(RVA = "0xE85338", Offset = "0xE85338", Length = "0x4")]
		[DebuggerHidden]
		[Token(Token = "0x6000C30")]
		private override void System.IDisposable.Dispose() { }

	}

	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400094A")]
	private SphereCollider _sphere; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x400094B")]
	private bool _isBusy; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x400094C")]
	public Footsteps player; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x400094D")]
	public Player playerScript; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x400094E")]
	public AudioSource footsteps; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Range(5, 15)]
	[Token(Token = "0x400094F")]
	public float sphereRadius; //Field offset: 0x48

	[Address(RVA = "0xE85330", Offset = "0xE85330", Length = "0x8")]
	[Token(Token = "0x6000C2E")]
	public SoundSphere() { }

	[Address(RVA = "0xE852A0", Offset = "0xE852A0", Length = "0x60")]
	[IteratorStateMachine(typeof(<CreateSoundSphere>d__9))]
	[Token(Token = "0x6000C2D")]
	private IEnumerator CreateSoundSphere() { }

	[Address(RVA = "0xE85300", Offset = "0xE85300", Length = "0x8")]
	[Token(Token = "0x6000C2C")]
	private void OnDisable() { }

	[Address(RVA = "0xE851E4", Offset = "0xE851E4", Length = "0x60")]
	[Token(Token = "0x6000C2A")]
	private void Start() { }

	[Address(RVA = "0xE85244", Offset = "0xE85244", Length = "0x5C")]
	[Token(Token = "0x6000C2B")]
	private void Update() { }

}

