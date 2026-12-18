namespace MoreMountains.NiceVibrations;

[Token(Token = "0x200000F")]
public class PowerBarElement : MonoBehaviour
{
	[CompilerGenerated]
	[Token(Token = "0x2000010")]
	private sealed class <ColorBump>d__11 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000056")]
		private int <>1__state; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000057")]
		private object <>2__current; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000058")]
		public PowerBarElement <>4__this; //Field offset: 0x20

		[Token(Token = "0x17000006")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[Address(RVA = "0x11192F0", Offset = "0x11192F0", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x6000041")]
			private get { } //Length: 8
		}

		[Token(Token = "0x17000007")]
		private override object System.Collections.IEnumerator.Current
		{
			[Address(RVA = "0x1119330", Offset = "0x1119330", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x6000043")]
			private get { } //Length: 8
		}

		[Address(RVA = "0x1119198", Offset = "0x1119198", Length = "0x28")]
		[DebuggerHidden]
		[Token(Token = "0x600003E")]
		public <ColorBump>d__11(int <>1__state) { }

		[Address(RVA = "0x11191D8", Offset = "0x11191D8", Length = "0x118")]
		[Token(Token = "0x6000040")]
		private override bool MoveNext() { }

		[Address(RVA = "0x11192F0", Offset = "0x11192F0", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x6000041")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[Address(RVA = "0x1119330", Offset = "0x1119330", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x6000043")]
		private override object System.Collections.IEnumerator.get_Current() { }

		[Address(RVA = "0x11192F8", Offset = "0x11192F8", Length = "0x38")]
		[DebuggerHidden]
		[Token(Token = "0x6000042")]
		private override void System.Collections.IEnumerator.Reset() { }

		[Address(RVA = "0x11191D4", Offset = "0x11191D4", Length = "0x4")]
		[DebuggerHidden]
		[Token(Token = "0x600003F")]
		private override void System.IDisposable.Dispose() { }

	}

	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400004E")]
	public float BumpDuration; //Field offset: 0x20
	[FieldOffset(Offset = "0x24")]
	[Token(Token = "0x400004F")]
	public Color NormalColor; //Field offset: 0x24
	[FieldOffset(Offset = "0x34")]
	[Token(Token = "0x4000050")]
	public Color InactiveColor; //Field offset: 0x34
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4000051")]
	public AnimationCurve Curve; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4000052")]
	protected Image _image; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x4000053")]
	protected float _bumpDuration; //Field offset: 0x58
	[FieldOffset(Offset = "0x5C")]
	[Token(Token = "0x4000054")]
	protected bool _active; //Field offset: 0x5C
	[FieldOffset(Offset = "0x5D")]
	[Token(Token = "0x4000055")]
	protected bool _activeLastFrame; //Field offset: 0x5D

	[Address(RVA = "0x11191C0", Offset = "0x11191C0", Length = "0x14")]
	[Token(Token = "0x600003D")]
	public PowerBarElement() { }

	[Address(RVA = "0x1119014", Offset = "0x1119014", Length = "0x68")]
	[Token(Token = "0x6000039")]
	protected override void Awake() { }

	[Address(RVA = "0x1119138", Offset = "0x1119138", Length = "0x60")]
	[IteratorStateMachine(typeof(<ColorBump>d__11))]
	[Token(Token = "0x600003C")]
	protected override IEnumerator ColorBump() { }

	[Address(RVA = "0x111907C", Offset = "0x111907C", Length = "0x6C")]
	[Token(Token = "0x600003A")]
	public override void SetActive(bool status) { }

	[Address(RVA = "0x11190E8", Offset = "0x11190E8", Length = "0x50")]
	[Token(Token = "0x600003B")]
	protected override void Update() { }

}

