//Type is in global namespace

[Token(Token = "0x2000223")]
public class Radio : MonoBehaviour
{
	[CompilerGenerated]
	[Token(Token = "0x2000224")]
	private sealed class <RadioPlay>d__6 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40008F1")]
		private int <>1__state; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40008F2")]
		private object <>2__current; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x40008F3")]
		public Radio <>4__this; //Field offset: 0x20

		[Token(Token = "0x170001CF")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[Address(RVA = "0xE833E8", Offset = "0xE833E8", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x6000B8D")]
			private get { } //Length: 8
		}

		[Token(Token = "0x170001D0")]
		private override object System.Collections.IEnumerator.Current
		{
			[Address(RVA = "0xE83428", Offset = "0xE83428", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x6000B8F")]
			private get { } //Length: 8
		}

		[Address(RVA = "0xE83240", Offset = "0xE83240", Length = "0x28")]
		[DebuggerHidden]
		[Token(Token = "0x6000B8A")]
		public <RadioPlay>d__6(int <>1__state) { }

		[Address(RVA = "0xE8327C", Offset = "0xE8327C", Length = "0x16C")]
		[Token(Token = "0x6000B8C")]
		private override bool MoveNext() { }

		[Address(RVA = "0xE833E8", Offset = "0xE833E8", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x6000B8D")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[Address(RVA = "0xE83428", Offset = "0xE83428", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x6000B8F")]
		private override object System.Collections.IEnumerator.get_Current() { }

		[Address(RVA = "0xE833F0", Offset = "0xE833F0", Length = "0x38")]
		[DebuggerHidden]
		[Token(Token = "0x6000B8E")]
		private override void System.Collections.IEnumerator.Reset() { }

		[Address(RVA = "0xE83278", Offset = "0xE83278", Length = "0x4")]
		[DebuggerHidden]
		[Token(Token = "0x6000B8B")]
		private override void System.IDisposable.Dispose() { }

	}

	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40008EC")]
	private AudioSource _audioSource; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40008ED")]
	public AudioClip[] radioSongs; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x40008EE")]
	public float minPause; //Field offset: 0x30
	[FieldOffset(Offset = "0x34")]
	[Token(Token = "0x40008EF")]
	public float maxPause; //Field offset: 0x34
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x40008F0")]
	public bool radioIsActive; //Field offset: 0x38

	[Address(RVA = "0xE83268", Offset = "0xE83268", Length = "0x10")]
	[Token(Token = "0x6000B89")]
	public Radio() { }

	[Address(RVA = "0xE831E0", Offset = "0xE831E0", Length = "0x60")]
	[IteratorStateMachine(typeof(<RadioPlay>d__6))]
	[Token(Token = "0x6000B88")]
	private IEnumerator RadioPlay() { }

	[Address(RVA = "0xE83168", Offset = "0xE83168", Length = "0x78")]
	[Token(Token = "0x6000B87")]
	private void Start() { }

}

