//Type is in global namespace

[Token(Token = "0x20000BA")]
public class LettersLock : MonoBehaviour, IInteractiveItem, IInteractable
{
	[CompilerGenerated]
	[Token(Token = "0x20000BB")]
	private sealed class <>c
	{
		[Token(Token = "0x400031B")]
		public static readonly <>c <>9; //Field offset: 0x0
		[Token(Token = "0x400031C")]
		public static Func<InventoryCell, Boolean> <>9__7_0; //Field offset: 0x8

		[Address(RVA = "0xE2EB4C", Offset = "0xE2EB4C", Length = "0x5C")]
		[Token(Token = "0x6000373")]
		private static <>c() { }

		[Address(RVA = "0xE2EBA8", Offset = "0xE2EBA8", Length = "0x8")]
		[Token(Token = "0x6000374")]
		public <>c() { }

		[Address(RVA = "0xE2EBB0", Offset = "0xE2EBB0", Length = "0x54")]
		[Token(Token = "0x6000375")]
		internal bool <OpenDoor>b__7_0(InventoryCell x) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x20000BC")]
	private sealed class <OpenDoorWithDuration>d__6 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400031D")]
		private int <>1__state; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400031E")]
		private object <>2__current; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x400031F")]
		public LettersLock <>4__this; //Field offset: 0x20

		[Token(Token = "0x17000089")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[Address(RVA = "0xE2ED18", Offset = "0xE2ED18", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x6000379")]
			private get { } //Length: 8
		}

		[Token(Token = "0x1700008A")]
		private override object System.Collections.IEnumerator.Current
		{
			[Address(RVA = "0xE2ED58", Offset = "0xE2ED58", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x600037B")]
			private get { } //Length: 8
		}

		[Address(RVA = "0xE2EB1C", Offset = "0xE2EB1C", Length = "0x28")]
		[DebuggerHidden]
		[Token(Token = "0x6000376")]
		public <OpenDoorWithDuration>d__6(int <>1__state) { }

		[Address(RVA = "0xE2EC08", Offset = "0xE2EC08", Length = "0x110")]
		[Token(Token = "0x6000378")]
		private override bool MoveNext() { }

		[Address(RVA = "0xE2ED18", Offset = "0xE2ED18", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x6000379")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[Address(RVA = "0xE2ED58", Offset = "0xE2ED58", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x600037B")]
		private override object System.Collections.IEnumerator.get_Current() { }

		[Address(RVA = "0xE2ED20", Offset = "0xE2ED20", Length = "0x38")]
		[DebuggerHidden]
		[Token(Token = "0x600037A")]
		private override void System.Collections.IEnumerator.Reset() { }

		[Address(RVA = "0xE2EC04", Offset = "0xE2EC04", Length = "0x4")]
		[DebuggerHidden]
		[Token(Token = "0x6000377")]
		private override void System.IDisposable.Dispose() { }

	}

	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000317")]
	private BoxCollider _boxCollider; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000318")]
	private Material _buttonMaterial; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000319")]
	public Door door; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x400031A")]
	public GameObject signalLamp; //Field offset: 0x38

	[Address(RVA = "0xE2EB44", Offset = "0xE2EB44", Length = "0x8")]
	[Token(Token = "0x6000372")]
	public LettersLock() { }

	[Address(RVA = "0xE2E574", Offset = "0xE2E574", Length = "0x1D0")]
	[Token(Token = "0x6000371")]
	private void OpenDoor() { }

	[Address(RVA = "0xE2EABC", Offset = "0xE2EABC", Length = "0x60")]
	[IteratorStateMachine(typeof(<OpenDoorWithDuration>d__6))]
	[Token(Token = "0x6000370")]
	private IEnumerator OpenDoorWithDuration() { }

	[Address(RVA = "0xE2E744", Offset = "0xE2E744", Length = "0x378")]
	[Token(Token = "0x600036F")]
	public override void Operate() { }

	[Address(RVA = "0xE2E440", Offset = "0xE2E440", Length = "0x134")]
	[Token(Token = "0x600036E")]
	private void Start() { }

}

