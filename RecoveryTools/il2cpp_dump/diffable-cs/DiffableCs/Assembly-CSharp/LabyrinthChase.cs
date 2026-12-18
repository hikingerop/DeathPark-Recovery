//Type is in global namespace

[Token(Token = "0x2000046")]
public class LabyrinthChase : MonoBehaviour
{
	[CompilerGenerated]
	[Token(Token = "0x2000047")]
	private sealed class <ClownScream>d__6 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400018E")]
		private int <>1__state; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400018F")]
		private object <>2__current; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000190")]
		public LabyrinthChase <>4__this; //Field offset: 0x20

		[Token(Token = "0x17000024")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[Address(RVA = "0xE1A9F4", Offset = "0xE1A9F4", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x6000130")]
			private get { } //Length: 8
		}

		[Token(Token = "0x17000025")]
		private override object System.Collections.IEnumerator.Current
		{
			[Address(RVA = "0xE1AA34", Offset = "0xE1AA34", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x6000132")]
			private get { } //Length: 8
		}

		[Address(RVA = "0xE1A6B8", Offset = "0xE1A6B8", Length = "0x28")]
		[DebuggerHidden]
		[Token(Token = "0x600012D")]
		public <ClownScream>d__6(int <>1__state) { }

		[Address(RVA = "0xE1A6EC", Offset = "0xE1A6EC", Length = "0x2A4")]
		[Token(Token = "0x600012F")]
		private override bool MoveNext() { }

		[Address(RVA = "0xE1A9F4", Offset = "0xE1A9F4", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x6000130")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[Address(RVA = "0xE1AA34", Offset = "0xE1AA34", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x6000132")]
		private override object System.Collections.IEnumerator.get_Current() { }

		[Address(RVA = "0xE1A9FC", Offset = "0xE1A9FC", Length = "0x38")]
		[DebuggerHidden]
		[Token(Token = "0x6000131")]
		private override void System.Collections.IEnumerator.Reset() { }

		[Address(RVA = "0xE1A6E8", Offset = "0xE1A6E8", Length = "0x4")]
		[DebuggerHidden]
		[Token(Token = "0x600012E")]
		private override void System.IDisposable.Dispose() { }

	}

	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400018B")]
	private Enemy _enemy; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x400018C")]
	public PlayableDirector director; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x400018D")]
	public CameraShake cameraShake; //Field offset: 0x30

	[Address(RVA = "0xE1A6E0", Offset = "0xE1A6E0", Length = "0x8")]
	[Token(Token = "0x600012C")]
	public LabyrinthChase() { }

	[Address(RVA = "0xE1A580", Offset = "0xE1A580", Length = "0x60")]
	[IteratorStateMachine(typeof(<ClownScream>d__6))]
	[Token(Token = "0x600012B")]
	private IEnumerator ClownScream() { }

	[Address(RVA = "0xE1A5E0", Offset = "0xE1A5E0", Length = "0xD8")]
	[Token(Token = "0x600012A")]
	private void CutsceneStopped(PlayableDirector obj) { }

	[Address(RVA = "0xE1A3E8", Offset = "0xE1A3E8", Length = "0x198")]
	[Token(Token = "0x6000129")]
	private void OnTriggerEnter(Collider other) { }

	[Address(RVA = "0xE1A358", Offset = "0xE1A358", Length = "0x90")]
	[Token(Token = "0x6000128")]
	private void Start() { }

}

