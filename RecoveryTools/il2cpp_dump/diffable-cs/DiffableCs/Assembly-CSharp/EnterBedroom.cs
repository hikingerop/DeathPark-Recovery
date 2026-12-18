//Type is in global namespace

[Token(Token = "0x2000043")]
public class EnterBedroom : MonoBehaviour
{
	[CompilerGenerated]
	[Token(Token = "0x2000044")]
	private sealed class <MoveClown>d__14 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000182")]
		private int <>1__state; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000183")]
		private object <>2__current; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000184")]
		public EnterBedroom <>4__this; //Field offset: 0x20

		[Token(Token = "0x17000022")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[Address(RVA = "0xE199BC", Offset = "0xE199BC", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x600011D")]
			private get { } //Length: 8
		}

		[Token(Token = "0x17000023")]
		private override object System.Collections.IEnumerator.Current
		{
			[Address(RVA = "0xE199FC", Offset = "0xE199FC", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x600011F")]
			private get { } //Length: 8
		}

		[Address(RVA = "0xE194FC", Offset = "0xE194FC", Length = "0x28")]
		[DebuggerHidden]
		[Token(Token = "0x600011A")]
		public <MoveClown>d__14(int <>1__state) { }

		[Address(RVA = "0xE196B4", Offset = "0xE196B4", Length = "0x204")]
		[Token(Token = "0x600011C")]
		private override bool MoveNext() { }

		[Address(RVA = "0xE199BC", Offset = "0xE199BC", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x600011D")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[Address(RVA = "0xE199FC", Offset = "0xE199FC", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x600011F")]
		private override object System.Collections.IEnumerator.get_Current() { }

		[Address(RVA = "0xE199C4", Offset = "0xE199C4", Length = "0x38")]
		[DebuggerHidden]
		[Token(Token = "0x600011E")]
		private override void System.Collections.IEnumerator.Reset() { }

		[Address(RVA = "0xE196B0", Offset = "0xE196B0", Length = "0x4")]
		[DebuggerHidden]
		[Token(Token = "0x600011B")]
		private override void System.IDisposable.Dispose() { }

	}

	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000179")]
	private bool _isQuitting; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x400017A")]
	private Enemy _enemy; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x400017B")]
	private Coroutine _moveClown; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x400017C")]
	public Transform startPoint; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x400017D")]
	public Transform endPoint; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x400017E")]
	public PlayableDirector director; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x400017F")]
	public Button skip; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x4000180")]
	public float animatorSpeed; //Field offset: 0x58
	[FieldOffset(Offset = "0x5C")]
	[Token(Token = "0x4000181")]
	public float clownSpeed; //Field offset: 0x5C

	[Address(RVA = "0xE196A8", Offset = "0xE196A8", Length = "0x8")]
	[Token(Token = "0x6000119")]
	public EnterBedroom() { }

	[Address(RVA = "0xE19524", Offset = "0xE19524", Length = "0x100")]
	[Token(Token = "0x6000117")]
	private void CutsceneStopped(PlayableDirector obj) { }

	[Address(RVA = "0xE1949C", Offset = "0xE1949C", Length = "0x60")]
	[IteratorStateMachine(typeof(<MoveClown>d__14))]
	[Token(Token = "0x6000116")]
	private IEnumerator MoveClown() { }

	[Address(RVA = "0xE19108", Offset = "0xE19108", Length = "0xC")]
	[Token(Token = "0x6000112")]
	private void OnApplicationQuit() { }

	[Address(RVA = "0xE19240", Offset = "0xE19240", Length = "0x144")]
	[Token(Token = "0x6000114")]
	private void OnDisable() { }

	[Address(RVA = "0xE19114", Offset = "0xE19114", Length = "0x12C")]
	[Token(Token = "0x6000113")]
	private void OnEnable() { }

	[Address(RVA = "0xE19384", Offset = "0xE19384", Length = "0x118")]
	[Token(Token = "0x6000115")]
	private void OnPlayerHiding() { }

	[Address(RVA = "0xE19624", Offset = "0xE19624", Length = "0x84")]
	[Token(Token = "0x6000118")]
	private void OnSkipClick() { }

	[Address(RVA = "0xE19014", Offset = "0xE19014", Length = "0xF4")]
	[Token(Token = "0x6000111")]
	private void Start() { }

}

