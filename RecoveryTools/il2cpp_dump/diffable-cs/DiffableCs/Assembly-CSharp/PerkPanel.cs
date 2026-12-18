//Type is in global namespace

[Token(Token = "0x200018D")]
public class PerkPanel : MonoBehaviour
{
	[CompilerGenerated]
	[Token(Token = "0x200018E")]
	private sealed class <HidePerks>d__4 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400067D")]
		private int <>1__state; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400067E")]
		private object <>2__current; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x400067F")]
		public PerkPanel <>4__this; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000680")]
		private float <speed>5__2; //Field offset: 0x28
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x4000681")]
		private float <counter>5__3; //Field offset: 0x2C

		[Token(Token = "0x17000148")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[Address(RVA = "0xE55888", Offset = "0xE55888", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x60007A3")]
			private get { } //Length: 8
		}

		[Token(Token = "0x17000149")]
		private override object System.Collections.IEnumerator.Current
		{
			[Address(RVA = "0xE558C8", Offset = "0xE558C8", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x60007A5")]
			private get { } //Length: 8
		}

		[Address(RVA = "0xE556E8", Offset = "0xE556E8", Length = "0x28")]
		[DebuggerHidden]
		[Token(Token = "0x60007A0")]
		public <HidePerks>d__4(int <>1__state) { }

		[Address(RVA = "0xE55724", Offset = "0xE55724", Length = "0x164")]
		[Token(Token = "0x60007A2")]
		private override bool MoveNext() { }

		[Address(RVA = "0xE55888", Offset = "0xE55888", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x60007A3")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[Address(RVA = "0xE558C8", Offset = "0xE558C8", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x60007A5")]
		private override object System.Collections.IEnumerator.get_Current() { }

		[Address(RVA = "0xE55890", Offset = "0xE55890", Length = "0x38")]
		[DebuggerHidden]
		[Token(Token = "0x60007A4")]
		private override void System.Collections.IEnumerator.Reset() { }

		[Address(RVA = "0xE55720", Offset = "0xE55720", Length = "0x4")]
		[DebuggerHidden]
		[Token(Token = "0x60007A1")]
		private override void System.IDisposable.Dispose() { }

	}

	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400067A")]
	private readonly float _showItemLives; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x400067B")]
	private Coroutine _hidePerks; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x400067C")]
	public Perk[] perks; //Field offset: 0x30

	[Address(RVA = "0xE55710", Offset = "0xE55710", Length = "0x10")]
	[Token(Token = "0x600079F")]
	public PerkPanel() { }

	[Address(RVA = "0xE55688", Offset = "0xE55688", Length = "0x60")]
	[IteratorStateMachine(typeof(<HidePerks>d__4))]
	[Token(Token = "0x600079E")]
	private IEnumerator HidePerks() { }

	[Address(RVA = "0xE555B4", Offset = "0xE555B4", Length = "0xD4")]
	[Token(Token = "0x600079D")]
	public void ShowPerks() { }

}

