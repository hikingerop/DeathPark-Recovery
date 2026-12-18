//Type is in global namespace

[Token(Token = "0x2000053")]
public class AttackEnemyState : State<Enemy>
{
	[CompilerGenerated]
	[Token(Token = "0x2000054")]
	private sealed class <>c__DisplayClass6_0
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40001BE")]
		public AttackEnemyState <>4__this; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40001BF")]
		public Enemy enemy; //Field offset: 0x18

		[Address(RVA = "0xE1C97C", Offset = "0xE1C97C", Length = "0x8")]
		[Token(Token = "0x600017B")]
		public <>c__DisplayClass6_0() { }

		[Address(RVA = "0xE1CE2C", Offset = "0xE1CE2C", Length = "0x1C")]
		[Token(Token = "0x600017C")]
		internal void <UpdateState>b__0() { }

	}

	[CompilerGenerated]
	[Token(Token = "0x2000055")]
	private sealed class <>c__DisplayClass8_0
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40001C0")]
		public AttackEnemyState <>4__this; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40001C1")]
		public Enemy enemy; //Field offset: 0x18

		[Address(RVA = "0xE1CC30", Offset = "0xE1CC30", Length = "0x8")]
		[Token(Token = "0x600017D")]
		public <>c__DisplayClass8_0() { }

		[Address(RVA = "0xE1CE48", Offset = "0xE1CE48", Length = "0x18")]
		[Token(Token = "0x600017E")]
		internal void <Attack>b__0() { }

	}

	[CompilerGenerated]
	[Token(Token = "0x2000056")]
	private sealed class <StartVibration>d__10 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40001C2")]
		private int <>1__state; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40001C3")]
		private object <>2__current; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x40001C4")]
		private int <index>5__2; //Field offset: 0x20

		[Token(Token = "0x17000036")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[Address(RVA = "0xE1D018", Offset = "0xE1D018", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x6000182")]
			private get { } //Length: 8
		}

		[Token(Token = "0x17000037")]
		private override object System.Collections.IEnumerator.Current
		{
			[Address(RVA = "0xE1D058", Offset = "0xE1D058", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x6000184")]
			private get { } //Length: 8
		}

		[Address(RVA = "0xE1CE04", Offset = "0xE1CE04", Length = "0x28")]
		[DebuggerHidden]
		[Token(Token = "0x600017F")]
		public <StartVibration>d__10(int <>1__state) { }

		[Address(RVA = "0xE1CE64", Offset = "0xE1CE64", Length = "0x1B4")]
		[Token(Token = "0x6000181")]
		private override bool MoveNext() { }

		[Address(RVA = "0xE1D018", Offset = "0xE1D018", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x6000182")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[Address(RVA = "0xE1D058", Offset = "0xE1D058", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x6000184")]
		private override object System.Collections.IEnumerator.get_Current() { }

		[Address(RVA = "0xE1D020", Offset = "0xE1D020", Length = "0x38")]
		[DebuggerHidden]
		[Token(Token = "0x6000183")]
		private override void System.Collections.IEnumerator.Reset() { }

		[Address(RVA = "0xE1CE60", Offset = "0xE1CE60", Length = "0x4")]
		[DebuggerHidden]
		[Token(Token = "0x6000180")]
		private override void System.IDisposable.Dispose() { }

	}

	[Token(Token = "0x40001BC")]
	private static AttackEnemyState _instanse; //Field offset: 0x0
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40001BD")]
	private bool _isUsed; //Field offset: 0x10

	[Token(Token = "0x17000035")]
	public static AttackEnemyState Instanse
	{
		[Address(RVA = "0xE1C5F8", Offset = "0xE1C5F8", Length = "0x64")]
		[Token(Token = "0x6000174")]
		 get { } //Length: 100
	}

	[Address(RVA = "0xE1C57C", Offset = "0xE1C57C", Length = "0x7C")]
	[Token(Token = "0x6000173")]
	private AttackEnemyState() { }

	[Address(RVA = "0xE1CC38", Offset = "0xE1CC38", Length = "0x1CC")]
	[Token(Token = "0x6000179")]
	private void AfterAttack(Enemy enemy) { }

	[Address(RVA = "0xE1CA44", Offset = "0xE1CA44", Length = "0x1EC")]
	[Token(Token = "0x6000178")]
	private void Attack(Enemy enemy) { }

	[Address(RVA = "0xE1C65C", Offset = "0xE1C65C", Length = "0x74")]
	[Token(Token = "0x6000175")]
	public virtual void EnterState(Enemy enemy) { }

	[Address(RVA = "0xE1C9DC", Offset = "0xE1C9DC", Length = "0x68")]
	[Token(Token = "0x6000177")]
	public virtual void ExitState(Enemy enemy) { }

	[Address(RVA = "0xE1C5F8", Offset = "0xE1C5F8", Length = "0x64")]
	[Token(Token = "0x6000174")]
	public static AttackEnemyState get_Instanse() { }

	[Address(RVA = "0xE1C984", Offset = "0xE1C984", Length = "0x58")]
	[IteratorStateMachine(typeof(<StartVibration>d__10))]
	[Token(Token = "0x600017A")]
	private IEnumerator StartVibration() { }

	[Address(RVA = "0xE1C6D0", Offset = "0xE1C6D0", Length = "0x2AC")]
	[Token(Token = "0x6000176")]
	public virtual void UpdateState(Enemy enemy) { }

}

