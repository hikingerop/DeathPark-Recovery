//Type is in global namespace

[Token(Token = "0x20000A7")]
public class CutsceneDoor : MonoBehaviour, IInteractiveItem, IInteractable, IDoorActions
{
	[CompilerGenerated]
	[Token(Token = "0x20000A8")]
	private sealed class <CheckLocked>d__6 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40002E6")]
		private int <>1__state; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40002E7")]
		private object <>2__current; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x40002E8")]
		public CutsceneDoor <>4__this; //Field offset: 0x20

		[Token(Token = "0x17000073")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[Address(RVA = "0xE2BAF8", Offset = "0xE2BAF8", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x6000312")]
			private get { } //Length: 8
		}

		[Token(Token = "0x17000074")]
		private override object System.Collections.IEnumerator.Current
		{
			[Address(RVA = "0xE2BB38", Offset = "0xE2BB38", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x6000314")]
			private get { } //Length: 8
		}

		[Address(RVA = "0xE2B2C8", Offset = "0xE2B2C8", Length = "0x28")]
		[DebuggerHidden]
		[Token(Token = "0x600030F")]
		public <CheckLocked>d__6(int <>1__state) { }

		[Address(RVA = "0xE2BA2C", Offset = "0xE2BA2C", Length = "0xCC")]
		[Token(Token = "0x6000311")]
		private override bool MoveNext() { }

		[Address(RVA = "0xE2BAF8", Offset = "0xE2BAF8", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x6000312")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[Address(RVA = "0xE2BB38", Offset = "0xE2BB38", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x6000314")]
		private override object System.Collections.IEnumerator.get_Current() { }

		[Address(RVA = "0xE2BB00", Offset = "0xE2BB00", Length = "0x38")]
		[DebuggerHidden]
		[Token(Token = "0x6000313")]
		private override void System.Collections.IEnumerator.Reset() { }

		[Address(RVA = "0xE2BA28", Offset = "0xE2BA28", Length = "0x4")]
		[DebuggerHidden]
		[Token(Token = "0x6000310")]
		private override void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	[Token(Token = "0x20000A9")]
	private sealed class <PlayExitSound>d__10 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40002E9")]
		private int <>1__state; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40002EA")]
		private object <>2__current; //Field offset: 0x18

		[Token(Token = "0x17000075")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[Address(RVA = "0xE2BC20", Offset = "0xE2BC20", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x6000318")]
			private get { } //Length: 8
		}

		[Token(Token = "0x17000076")]
		private override object System.Collections.IEnumerator.Current
		{
			[Address(RVA = "0xE2BC60", Offset = "0xE2BC60", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x600031A")]
			private get { } //Length: 8
		}

		[Address(RVA = "0xE2B9F8", Offset = "0xE2B9F8", Length = "0x28")]
		[DebuggerHidden]
		[Token(Token = "0x6000315")]
		public <PlayExitSound>d__10(int <>1__state) { }

		[Address(RVA = "0xE2BB44", Offset = "0xE2BB44", Length = "0xDC")]
		[Token(Token = "0x6000317")]
		private override bool MoveNext() { }

		[Address(RVA = "0xE2BC20", Offset = "0xE2BC20", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x6000318")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[Address(RVA = "0xE2BC60", Offset = "0xE2BC60", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x600031A")]
		private override object System.Collections.IEnumerator.get_Current() { }

		[Address(RVA = "0xE2BC28", Offset = "0xE2BC28", Length = "0x38")]
		[DebuggerHidden]
		[Token(Token = "0x6000319")]
		private override void System.Collections.IEnumerator.Reset() { }

		[Address(RVA = "0xE2BB40", Offset = "0xE2BB40", Length = "0x4")]
		[DebuggerHidden]
		[Token(Token = "0x6000316")]
		private override void System.IDisposable.Dispose() { }

	}

	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40002E1")]
	public bool Locked; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40002E2")]
	public PlayableDirector director; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x40002E3")]
	public Camera cutCamera; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x40002E4")]
	public GameObject room; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x40002E5")]
	public GameObject barier; //Field offset: 0x40

	[Address(RVA = "0xE2BA20", Offset = "0xE2BA20", Length = "0x8")]
	[Token(Token = "0x600030E")]
	public CutsceneDoor() { }

	[Address(RVA = "0xE2B1C0", Offset = "0xE2B1C0", Length = "0xA8")]
	[Token(Token = "0x6000308")]
	private void Awake() { }

	[Address(RVA = "0xE2B268", Offset = "0xE2B268", Length = "0x60")]
	[IteratorStateMachine(typeof(<CheckLocked>d__6))]
	[Token(Token = "0x6000309")]
	private IEnumerator CheckLocked() { }

	[Address(RVA = "0xE2B6E0", Offset = "0xE2B6E0", Length = "0x310")]
	[Token(Token = "0x600030B")]
	private void CutsceneStopped(PlayableDirector obj) { }

	[Address(RVA = "0xE2B2F0", Offset = "0xE2B2F0", Length = "0x398")]
	[Token(Token = "0x600030A")]
	public override void Operate() { }

	[Address(RVA = "0xE2B688", Offset = "0xE2B688", Length = "0x58")]
	[IteratorStateMachine(typeof(<PlayExitSound>d__10))]
	[Token(Token = "0x600030D")]
	private IEnumerator PlayExitSound() { }

	[Address(RVA = "0xE2B9F0", Offset = "0xE2B9F0", Length = "0x8")]
	[Token(Token = "0x600030C")]
	public override void Unlock() { }

}

