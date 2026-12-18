//Type is in global namespace

[Token(Token = "0x2000074")]
public class PlayerInCabin : MonoBehaviour
{
	[CompilerGenerated]
	[Token(Token = "0x2000075")]
	private sealed class <ShowRoadToBedroom>d__11 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400022F")]
		private int <>1__state; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000230")]
		private object <>2__current; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000231")]
		public PlayerInCabin <>4__this; //Field offset: 0x20

		[Token(Token = "0x17000055")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[Address(RVA = "0xE231B0", Offset = "0xE231B0", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x6000228")]
			private get { } //Length: 8
		}

		[Token(Token = "0x17000056")]
		private override object System.Collections.IEnumerator.Current
		{
			[Address(RVA = "0xE231F0", Offset = "0xE231F0", Length = "0x1B4")]
			[DebuggerHidden]
			[Token(Token = "0x600022A")]
			private get { } //Length: 436
		}

		[Address(RVA = "0xE23064", Offset = "0xE23064", Length = "0x28")]
		[DebuggerHidden]
		[Token(Token = "0x6000225")]
		public <ShowRoadToBedroom>d__11(int <>1__state) { }

		[Address(RVA = "0xE23098", Offset = "0xE23098", Length = "0x118")]
		[Token(Token = "0x6000227")]
		private override bool MoveNext() { }

		[Address(RVA = "0xE231B0", Offset = "0xE231B0", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x6000228")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[Address(RVA = "0xE231F0", Offset = "0xE231F0", Length = "0x1B4")]
		[DebuggerHidden]
		[Token(Token = "0x600022A")]
		private override object System.Collections.IEnumerator.get_Current() { }

		[Address(RVA = "0xE231B8", Offset = "0xE231B8", Length = "0x38")]
		[DebuggerHidden]
		[Token(Token = "0x6000229")]
		private override void System.Collections.IEnumerator.Reset() { }

		[Address(RVA = "0xE23094", Offset = "0xE23094", Length = "0x4")]
		[DebuggerHidden]
		[Token(Token = "0x6000226")]
		private override void System.IDisposable.Dispose() { }

	}

	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000227")]
	public GameObject Enter1; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000228")]
	public GameObject Enter2; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000229")]
	public PlayableDirector director; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x400022A")]
	public GameObject centerOfRotation; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x400022B")]
	public GameObject viewPlan; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x400022C")]
	public GameObject lastScene; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x400022D")]
	private bool isPlayerOnTop; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x400022E")]
	private Transform _player; //Field offset: 0x58

	[Address(RVA = "0xE2308C", Offset = "0xE2308C", Length = "0x8")]
	[Token(Token = "0x6000224")]
	public PlayerInCabin() { }

	[Address(RVA = "0xE22ED0", Offset = "0xE22ED0", Length = "0x134")]
	[Token(Token = "0x6000222")]
	private void CutsceneStopped(PlayableDirector obj) { }

	[Address(RVA = "0xE22D4C", Offset = "0xE22D4C", Length = "0x184")]
	[Token(Token = "0x6000221")]
	private void OnTriggerEnter(Collider collider) { }

	[Address(RVA = "0xE23004", Offset = "0xE23004", Length = "0x60")]
	[IteratorStateMachine(typeof(<ShowRoadToBedroom>d__11))]
	[Token(Token = "0x6000223")]
	private IEnumerator ShowRoadToBedroom() { }

	[Address(RVA = "0xE22CBC", Offset = "0xE22CBC", Length = "0x90")]
	[Token(Token = "0x6000220")]
	private void Start() { }

}

