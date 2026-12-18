//Type is in global namespace

[Token(Token = "0x2000072")]
public class FerrisWheelPanel : MonoBehaviour
{
	[CompilerGenerated]
	[Token(Token = "0x2000073")]
	private sealed class <StartCutscene>d__13 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000224")]
		private int <>1__state; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000225")]
		private object <>2__current; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000226")]
		public FerrisWheelPanel <>4__this; //Field offset: 0x20

		[Token(Token = "0x17000053")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[Address(RVA = "0xE22C74", Offset = "0xE22C74", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x600021D")]
			private get { } //Length: 8
		}

		[Token(Token = "0x17000054")]
		private override object System.Collections.IEnumerator.Current
		{
			[Address(RVA = "0xE22CB4", Offset = "0xE22CB4", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x600021F")]
			private get { } //Length: 8
		}

		[Address(RVA = "0xE229E4", Offset = "0xE229E4", Length = "0x28")]
		[DebuggerHidden]
		[Token(Token = "0x600021A")]
		public <StartCutscene>d__13(int <>1__state) { }

		[Address(RVA = "0xE22B94", Offset = "0xE22B94", Length = "0xE0")]
		[Token(Token = "0x600021C")]
		private override bool MoveNext() { }

		[Address(RVA = "0xE22C74", Offset = "0xE22C74", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x600021D")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[Address(RVA = "0xE22CB4", Offset = "0xE22CB4", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x600021F")]
		private override object System.Collections.IEnumerator.get_Current() { }

		[Address(RVA = "0xE22C7C", Offset = "0xE22C7C", Length = "0x38")]
		[DebuggerHidden]
		[Token(Token = "0x600021E")]
		private override void System.Collections.IEnumerator.Reset() { }

		[Address(RVA = "0xE22B90", Offset = "0xE22B90", Length = "0x4")]
		[DebuggerHidden]
		[Token(Token = "0x600021B")]
		private override void System.IDisposable.Dispose() { }

	}

	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400021C")]
	private readonly LeverType[] _rightCombination; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x400021D")]
	private readonly List<LeverType> _currentCombination; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x400021E")]
	private Material _buttonMaterial; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x400021F")]
	private bool _isSkip; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000220")]
	public Lever[] levers; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4000221")]
	public GameObject signalButton; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4000222")]
	public PlayableDirector director; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x4000223")]
	public Button skip; //Field offset: 0x58

	[Address(RVA = "0xE22AC4", Offset = "0xE22AC4", Length = "0xCC")]
	[Token(Token = "0x6000219")]
	public FerrisWheelPanel() { }

	[Address(RVA = "0xE22640", Offset = "0xE22640", Length = "0x1E4")]
	[Token(Token = "0x6000214")]
	private void CheckCombination() { }

	[Address(RVA = "0xE22940", Offset = "0xE22940", Length = "0xA4")]
	[Token(Token = "0x6000216")]
	private void CutsceneStopped(PlayableDirector obj) { }

	[Address(RVA = "0xE22824", Offset = "0xE22824", Length = "0xBC")]
	[Token(Token = "0x6000215")]
	private bool IsRightCombination() { }

	[Address(RVA = "0xE2259C", Offset = "0xE2259C", Length = "0xA4")]
	[Token(Token = "0x6000213")]
	private void LeverTurnedOn(object sender, LeverEventArgs args) { }

	[Address(RVA = "0xE22A0C", Offset = "0xE22A0C", Length = "0xB8")]
	[Token(Token = "0x6000218")]
	private void OnSkipClick() { }

	[Address(RVA = "0xE223C4", Offset = "0xE223C4", Length = "0x1D8")]
	[Token(Token = "0x6000212")]
	private void Start() { }

	[Address(RVA = "0xE228E0", Offset = "0xE228E0", Length = "0x60")]
	[IteratorStateMachine(typeof(<StartCutscene>d__13))]
	[Token(Token = "0x6000217")]
	private IEnumerator StartCutscene() { }

}

