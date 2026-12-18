//Type is in global namespace

[Token(Token = "0x20000C4")]
public class RequiredAlarmClock : MonoBehaviour, IInteractiveItem, IInteractable
{
	[CompilerGenerated]
	[Token(Token = "0x20000C5")]
	private sealed class <RemoveComponent>d__6 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000341")]
		private int <>1__state; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000342")]
		private object <>2__current; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000343")]
		public RequiredAlarmClock <>4__this; //Field offset: 0x20

		[Token(Token = "0x17000091")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[Address(RVA = "0xE30394", Offset = "0xE30394", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x60003A8")]
			private get { } //Length: 8
		}

		[Token(Token = "0x17000092")]
		private override object System.Collections.IEnumerator.Current
		{
			[Address(RVA = "0xE303D4", Offset = "0xE303D4", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x60003AA")]
			private get { } //Length: 8
		}

		[Address(RVA = "0xE3029C", Offset = "0xE3029C", Length = "0x28")]
		[DebuggerHidden]
		[Token(Token = "0x60003A5")]
		public <RemoveComponent>d__6(int <>1__state) { }

		[Address(RVA = "0xE302D0", Offset = "0xE302D0", Length = "0xC4")]
		[Token(Token = "0x60003A7")]
		private override bool MoveNext() { }

		[Address(RVA = "0xE30394", Offset = "0xE30394", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x60003A8")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[Address(RVA = "0xE303D4", Offset = "0xE303D4", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x60003AA")]
		private override object System.Collections.IEnumerator.get_Current() { }

		[Address(RVA = "0xE3039C", Offset = "0xE3039C", Length = "0x38")]
		[DebuggerHidden]
		[Token(Token = "0x60003A9")]
		private override void System.Collections.IEnumerator.Reset() { }

		[Address(RVA = "0xE302CC", Offset = "0xE302CC", Length = "0x4")]
		[DebuggerHidden]
		[Token(Token = "0x60003A6")]
		private override void System.IDisposable.Dispose() { }

	}

	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000340")]
	private bool _isQuitting; //Field offset: 0x20

	[Address(RVA = "0xE302C4", Offset = "0xE302C4", Length = "0x8")]
	[Token(Token = "0x60003A4")]
	public RequiredAlarmClock() { }

	[Address(RVA = "0xE30190", Offset = "0xE30190", Length = "0xAC")]
	[Token(Token = "0x60003A2")]
	private void OnAfterTakeItem(InventoryCell item) { }

	[Address(RVA = "0xE2FE64", Offset = "0xE2FE64", Length = "0xC")]
	[Token(Token = "0x600039F")]
	private void OnApplicationQuit() { }

	[Address(RVA = "0xE2FFF4", Offset = "0xE2FFF4", Length = "0x19C")]
	[Token(Token = "0x60003A1")]
	private void OnDisable() { }

	[Address(RVA = "0xE2FE70", Offset = "0xE2FE70", Length = "0x184")]
	[Token(Token = "0x60003A0")]
	private void OnEnable() { }

	[Address(RVA = "0xE2FDB8", Offset = "0xE2FDB8", Length = "0xAC")]
	[Token(Token = "0x600039E")]
	public override void Operate() { }

	[Address(RVA = "0xE3023C", Offset = "0xE3023C", Length = "0x60")]
	[IteratorStateMachine(typeof(<RemoveComponent>d__6))]
	[Token(Token = "0x60003A3")]
	private IEnumerator RemoveComponent() { }

}

