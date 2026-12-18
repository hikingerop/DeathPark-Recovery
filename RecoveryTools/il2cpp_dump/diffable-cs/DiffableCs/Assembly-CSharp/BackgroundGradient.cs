//Type is in global namespace

[Token(Token = "0x200000D")]
public class BackgroundGradient : MonoBehaviour
{
	[CompilerGenerated]
	[Token(Token = "0x200000E")]
	private sealed class <Gradient>d__5 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000041")]
		private int <>1__state; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000042")]
		private object <>2__current; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000043")]
		public BackgroundGradient <>4__this; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000044")]
		private float <speed>5__2; //Field offset: 0x28

		[Token(Token = "0x1700000A")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[Address(RVA = "0xE0F4F8", Offset = "0xE0F4F8", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x6000037")]
			private get { } //Length: 8
		}

		[Token(Token = "0x1700000B")]
		private override object System.Collections.IEnumerator.Current
		{
			[Address(RVA = "0xE0F538", Offset = "0xE0F538", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x6000039")]
			private get { } //Length: 8
		}

		[Address(RVA = "0xE0F398", Offset = "0xE0F398", Length = "0x28")]
		[DebuggerHidden]
		[Token(Token = "0x6000034")]
		public <Gradient>d__5(int <>1__state) { }

		[Address(RVA = "0xE0F3CC", Offset = "0xE0F3CC", Length = "0x12C")]
		[Token(Token = "0x6000036")]
		private override bool MoveNext() { }

		[Address(RVA = "0xE0F4F8", Offset = "0xE0F4F8", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x6000037")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[Address(RVA = "0xE0F538", Offset = "0xE0F538", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x6000039")]
		private override object System.Collections.IEnumerator.get_Current() { }

		[Address(RVA = "0xE0F500", Offset = "0xE0F500", Length = "0x38")]
		[DebuggerHidden]
		[Token(Token = "0x6000038")]
		private override void System.Collections.IEnumerator.Reset() { }

		[Address(RVA = "0xE0F3C8", Offset = "0xE0F3C8", Length = "0x4")]
		[DebuggerHidden]
		[Token(Token = "0x6000035")]
		private override void System.IDisposable.Dispose() { }

	}

	[Token(Token = "0x4000040")]
	public static float hue; //Field offset: 0x0
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400003E")]
	private UIHsvModifier _modifier; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x400003F")]
	private Coroutine _gradient; //Field offset: 0x28

	[Address(RVA = "0xE0F3C0", Offset = "0xE0F3C0", Length = "0x8")]
	[Token(Token = "0x6000033")]
	public BackgroundGradient() { }

	[Address(RVA = "0xE0F2CC", Offset = "0xE0F2CC", Length = "0x60")]
	[IteratorStateMachine(typeof(<Gradient>d__5))]
	[Token(Token = "0x6000032")]
	private IEnumerator Gradient() { }

	[Address(RVA = "0xE0F32C", Offset = "0xE0F32C", Length = "0x6C")]
	[Token(Token = "0x6000031")]
	private void OnDisable() { }

	[Address(RVA = "0xE0F214", Offset = "0xE0F214", Length = "0xB8")]
	[Token(Token = "0x6000030")]
	private void OnEnable() { }

}

