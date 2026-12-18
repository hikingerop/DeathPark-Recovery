namespace UnityEngine.Rendering.UI;

[Token(Token = "0x20002BE")]
public class DebugUIHandlerToggleHistory : DebugUIHandlerToggle
{
	[CompilerGenerated]
	[Token(Token = "0x20002BF")]
	private sealed class <RefreshAfterSanitization>d__4 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000C80")]
		private int <>1__state; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000C81")]
		private object <>2__current; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000C82")]
		public DebugUIHandlerToggleHistory <>4__this; //Field offset: 0x20

		[Token(Token = "0x17000235")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[Address(RVA = "0x1995C50", Offset = "0x1995C50", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x60012E7")]
			private get { } //Length: 8
		}

		[Token(Token = "0x17000236")]
		private override object System.Collections.IEnumerator.Current
		{
			[Address(RVA = "0x1995C90", Offset = "0x1995C90", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x60012E9")]
			private get { } //Length: 8
		}

		[Address(RVA = "0x1995B50", Offset = "0x1995B50", Length = "0x28")]
		[DebuggerHidden]
		[Token(Token = "0x60012E4")]
		public <RefreshAfterSanitization>d__4(int <>1__state) { }

		[Address(RVA = "0x1995B98", Offset = "0x1995B98", Length = "0xB8")]
		[Token(Token = "0x60012E6")]
		private override bool MoveNext() { }

		[Address(RVA = "0x1995C50", Offset = "0x1995C50", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x60012E7")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[Address(RVA = "0x1995C90", Offset = "0x1995C90", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x60012E9")]
		private override object System.Collections.IEnumerator.get_Current() { }

		[Address(RVA = "0x1995C58", Offset = "0x1995C58", Length = "0x38")]
		[DebuggerHidden]
		[Token(Token = "0x60012E8")]
		private override void System.Collections.IEnumerator.Reset() { }

		[Address(RVA = "0x1995B94", Offset = "0x1995B94", Length = "0x4")]
		[DebuggerHidden]
		[Token(Token = "0x60012E5")]
		private override void System.IDisposable.Dispose() { }

	}

	[Token(Token = "0x4000C7F")]
	private const float k_XOffset = 230; //Field offset: 0x0
	[FieldOffset(Offset = "0x80")]
	[Token(Token = "0x4000C7E")]
	private Toggle[] historyToggles; //Field offset: 0x80

	[Address(RVA = "0x1995B78", Offset = "0x1995B78", Length = "0x1C")]
	[Token(Token = "0x60012E3")]
	public DebugUIHandlerToggleHistory() { }

	[Address(RVA = "0x1995AF0", Offset = "0x1995AF0", Length = "0x60")]
	[IteratorStateMachine(typeof(<RefreshAfterSanitization>d__4))]
	[Token(Token = "0x60012E2")]
	private IEnumerator RefreshAfterSanitization() { }

	[Address(RVA = "0x19955C4", Offset = "0x19955C4", Length = "0x39C")]
	[Token(Token = "0x60012E0")]
	internal virtual void SetWidget(Widget widget) { }

	[Address(RVA = "0x1995960", Offset = "0x1995960", Length = "0x190")]
	[Token(Token = "0x60012E1")]
	protected private virtual void UpdateValueLabel() { }

}

