//Type is in global namespace

[Token(Token = "0x2000096")]
public class TrainHintLight : MonoBehaviour
{
	[CompilerGenerated]
	[Token(Token = "0x2000097")]
	private sealed class <LightBlink>d__8 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40002AA")]
		private int <>1__state; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40002AB")]
		private object <>2__current; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x40002AC")]
		public TrainHintLight <>4__this; //Field offset: 0x20

		[Token(Token = "0x1700006B")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[Address(RVA = "0xE28CA4", Offset = "0xE28CA4", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x60002CF")]
			private get { } //Length: 8
		}

		[Token(Token = "0x1700006C")]
		private override object System.Collections.IEnumerator.Current
		{
			[Address(RVA = "0xE28CE4", Offset = "0xE28CE4", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x60002D1")]
			private get { } //Length: 8
		}

		[Address(RVA = "0xE28B30", Offset = "0xE28B30", Length = "0x28")]
		[DebuggerHidden]
		[Token(Token = "0x60002CC")]
		public <LightBlink>d__8(int <>1__state) { }

		[Address(RVA = "0xE28B64", Offset = "0xE28B64", Length = "0x140")]
		[Token(Token = "0x60002CE")]
		private override bool MoveNext() { }

		[Address(RVA = "0xE28CA4", Offset = "0xE28CA4", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x60002CF")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[Address(RVA = "0xE28CE4", Offset = "0xE28CE4", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x60002D1")]
		private override object System.Collections.IEnumerator.get_Current() { }

		[Address(RVA = "0xE28CAC", Offset = "0xE28CAC", Length = "0x38")]
		[DebuggerHidden]
		[Token(Token = "0x60002D0")]
		private override void System.Collections.IEnumerator.Reset() { }

		[Address(RVA = "0xE28B60", Offset = "0xE28B60", Length = "0x4")]
		[DebuggerHidden]
		[Token(Token = "0x60002CD")]
		private override void System.IDisposable.Dispose() { }

	}

	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40002A6")]
	private bool _isQuitting; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40002A7")]
	private Coroutine _lightBlink; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x40002A8")]
	public Material material; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x40002A9")]
	public GameObject trainLight; //Field offset: 0x38

	[Address(RVA = "0xE28B58", Offset = "0xE28B58", Length = "0x8")]
	[Token(Token = "0x60002CB")]
	public TrainHintLight() { }

	[Address(RVA = "0xE28AD0", Offset = "0xE28AD0", Length = "0x60")]
	[IteratorStateMachine(typeof(<LightBlink>d__8))]
	[Token(Token = "0x60002CA")]
	private IEnumerator LightBlink() { }

	[Address(RVA = "0xE28770", Offset = "0xE28770", Length = "0xC")]
	[Token(Token = "0x60002C6")]
	private void OnApplicationQuit() { }

	[Address(RVA = "0xE288BC", Offset = "0xE288BC", Length = "0x158")]
	[Token(Token = "0x60002C8")]
	private void OnDisable() { }

	[Address(RVA = "0xE2877C", Offset = "0xE2877C", Length = "0x140")]
	[Token(Token = "0x60002C7")]
	private void OnEnable() { }

	[Address(RVA = "0xE28A14", Offset = "0xE28A14", Length = "0xBC")]
	[Token(Token = "0x60002C9")]
	private void OnTrainHint(bool isActive) { }

}

