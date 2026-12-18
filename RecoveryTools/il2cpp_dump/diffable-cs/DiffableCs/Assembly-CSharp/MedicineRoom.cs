//Type is in global namespace

[Token(Token = "0x20000DC")]
public class MedicineRoom : MonoBehaviour
{
	[CompilerGenerated]
	[Token(Token = "0x20000DD")]
	private sealed class <>c
	{
		[Token(Token = "0x40003B8")]
		public static readonly <>c <>9; //Field offset: 0x0
		[Token(Token = "0x40003B9")]
		public static Func<InventoryCell, Boolean> <>9__9_0; //Field offset: 0x8

		[Address(RVA = "0xE34410", Offset = "0xE34410", Length = "0x5C")]
		[Token(Token = "0x6000414")]
		private static <>c() { }

		[Address(RVA = "0xE3446C", Offset = "0xE3446C", Length = "0x8")]
		[Token(Token = "0x6000415")]
		public <>c() { }

		[Address(RVA = "0xE34474", Offset = "0xE34474", Length = "0x8C")]
		[Token(Token = "0x6000416")]
		internal bool <OnAfterTakeItem>b__9_0(InventoryCell x) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x20000DE")]
	private sealed class <StartFreezing>d__10 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40003BA")]
		private int <>1__state; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40003BB")]
		private object <>2__current; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x40003BC")]
		public MedicineRoom <>4__this; //Field offset: 0x20

		[Token(Token = "0x170000A2")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[Address(RVA = "0xE34644", Offset = "0xE34644", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x600041A")]
			private get { } //Length: 8
		}

		[Token(Token = "0x170000A3")]
		private override object System.Collections.IEnumerator.Current
		{
			[Address(RVA = "0xE34684", Offset = "0xE34684", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x600041C")]
			private get { } //Length: 8
		}

		[Address(RVA = "0xE34324", Offset = "0xE34324", Length = "0x28")]
		[DebuggerHidden]
		[Token(Token = "0x6000417")]
		public <StartFreezing>d__10(int <>1__state) { }

		[Address(RVA = "0xE34504", Offset = "0xE34504", Length = "0x140")]
		[Token(Token = "0x6000419")]
		private override bool MoveNext() { }

		[Address(RVA = "0xE34644", Offset = "0xE34644", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x600041A")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[Address(RVA = "0xE34684", Offset = "0xE34684", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x600041C")]
		private override object System.Collections.IEnumerator.get_Current() { }

		[Address(RVA = "0xE3464C", Offset = "0xE3464C", Length = "0x38")]
		[DebuggerHidden]
		[Token(Token = "0x600041B")]
		private override void System.Collections.IEnumerator.Reset() { }

		[Address(RVA = "0xE34500", Offset = "0xE34500", Length = "0x4")]
		[DebuggerHidden]
		[Token(Token = "0x6000418")]
		private override void System.IDisposable.Dispose() { }

	}

	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40003B3")]
	private bool _isQuitting; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40003B4")]
	public Camera medRoomCamera; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x40003B5")]
	public PlayableDirector director; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x40003B6")]
	public PlayableDirector directorPenny; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x40003B7")]
	public GameObject freezingTrigger; //Field offset: 0x40

	[Address(RVA = "0xE34408", Offset = "0xE34408", Length = "0x8")]
	[Token(Token = "0x6000413")]
	public MedicineRoom() { }

	[Address(RVA = "0xE3434C", Offset = "0xE3434C", Length = "0xBC")]
	[Token(Token = "0x6000412")]
	private void CutsceneStopped(PlayableDirector obj) { }

	[Address(RVA = "0xE33F80", Offset = "0xE33F80", Length = "0x344")]
	[Token(Token = "0x6000410")]
	private void OnAfterTakeItem(InventoryCell item) { }

	[Address(RVA = "0xE33CDC", Offset = "0xE33CDC", Length = "0xC")]
	[Token(Token = "0x600040D")]
	private void OnApplicationQuit() { }

	[Address(RVA = "0xE33E28", Offset = "0xE33E28", Length = "0x158")]
	[Token(Token = "0x600040F")]
	private void OnDisable() { }

	[Address(RVA = "0xE33CE8", Offset = "0xE33CE8", Length = "0x140")]
	[Token(Token = "0x600040E")]
	private void OnEnable() { }

	[Address(RVA = "0xE33C18", Offset = "0xE33C18", Length = "0xC4")]
	[Token(Token = "0x600040C")]
	private void Start() { }

	[Address(RVA = "0xE342C4", Offset = "0xE342C4", Length = "0x60")]
	[IteratorStateMachine(typeof(<StartFreezing>d__10))]
	[Token(Token = "0x6000411")]
	private IEnumerator StartFreezing() { }

}

