namespace UnityEngine.Rendering.UI;

[Token(Token = "0x20002A8")]
public class DebugUIHandlerEnumHistory : DebugUIHandlerEnumField
{
	[CompilerGenerated]
	[Token(Token = "0x20002A9")]
	private sealed class <RefreshAfterSanitization>d__4 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000C30")]
		private int <>1__state; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000C31")]
		private object <>2__current; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000C32")]
		public DebugUIHandlerEnumHistory <>4__this; //Field offset: 0x20

		[Token(Token = "0x17000233")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[Address(RVA = "0x1991804", Offset = "0x1991804", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x600125F")]
			private get { } //Length: 8
		}

		[Token(Token = "0x17000234")]
		private override object System.Collections.IEnumerator.Current
		{
			[Address(RVA = "0x1991844", Offset = "0x1991844", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x6001261")]
			private get { } //Length: 8
		}

		[Address(RVA = "0x19916EC", Offset = "0x19916EC", Length = "0x28")]
		[DebuggerHidden]
		[Token(Token = "0x600125C")]
		public <RefreshAfterSanitization>d__4(int <>1__state) { }

		[Address(RVA = "0x199171C", Offset = "0x199171C", Length = "0xE8")]
		[Token(Token = "0x600125E")]
		private override bool MoveNext() { }

		[Address(RVA = "0x1991804", Offset = "0x1991804", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x600125F")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[Address(RVA = "0x1991844", Offset = "0x1991844", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x6001261")]
		private override object System.Collections.IEnumerator.get_Current() { }

		[Address(RVA = "0x199180C", Offset = "0x199180C", Length = "0x38")]
		[DebuggerHidden]
		[Token(Token = "0x6001260")]
		private override void System.Collections.IEnumerator.Reset() { }

		[Address(RVA = "0x1991718", Offset = "0x1991718", Length = "0x4")]
		[DebuggerHidden]
		[Token(Token = "0x600125D")]
		private override void System.IDisposable.Dispose() { }

	}

	[Token(Token = "0x4000C2F")]
	private const float k_XOffset = 230; //Field offset: 0x0
	[FieldOffset(Offset = "0x88")]
	[Token(Token = "0x4000C2E")]
	private Text[] historyValues; //Field offset: 0x88

	[Address(RVA = "0x1991714", Offset = "0x1991714", Length = "0x4")]
	[Token(Token = "0x600125B")]
	public DebugUIHandlerEnumHistory() { }

	[Address(RVA = "0x199168C", Offset = "0x199168C", Length = "0x60")]
	[IteratorStateMachine(typeof(<RefreshAfterSanitization>d__4))]
	[Token(Token = "0x600125A")]
	private IEnumerator RefreshAfterSanitization() { }

	[Address(RVA = "0x19911EC", Offset = "0x19911EC", Length = "0x284")]
	[Token(Token = "0x6001258")]
	internal virtual void SetWidget(Widget widget) { }

	[Address(RVA = "0x1991470", Offset = "0x1991470", Length = "0x21C")]
	[Token(Token = "0x6001259")]
	public virtual void UpdateValueLabel() { }

}

