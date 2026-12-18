//Type is in global namespace

[Token(Token = "0x2000061")]
public class ShelterAttackEnemyState : State<Enemy>
{
	[CompilerGenerated]
	[Token(Token = "0x2000062")]
	private sealed class <>c__DisplayClass10_0
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40001EA")]
		public ShelterAttackEnemyState <>4__this; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40001EB")]
		public Enemy enemy; //Field offset: 0x18

		[Address(RVA = "0xE1F5BC", Offset = "0xE1F5BC", Length = "0x8")]
		[Token(Token = "0x60001C5")]
		public <>c__DisplayClass10_0() { }

		[Address(RVA = "0xE1F7A4", Offset = "0xE1F7A4", Length = "0x18")]
		[Token(Token = "0x60001C6")]
		internal void <Attack>b__0() { }

		[Address(RVA = "0xE1F7BC", Offset = "0xE1F7BC", Length = "0x18")]
		[Token(Token = "0x60001C7")]
		internal void <Attack>b__1() { }

	}

	[CompilerGenerated]
	[Token(Token = "0x2000063")]
	private sealed class <>c__DisplayClass8_0
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40001EC")]
		public ShelterAttackEnemyState <>4__this; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40001ED")]
		public Enemy enemy; //Field offset: 0x18

		[Address(RVA = "0xE1F7D4", Offset = "0xE1F7D4", Length = "0x8")]
		[Token(Token = "0x60001C8")]
		public <>c__DisplayClass8_0() { }

		[Address(RVA = "0xE1F7DC", Offset = "0xE1F7DC", Length = "0x1C")]
		[Token(Token = "0x60001C9")]
		internal void <StartDeathCoroutine>b__0() { }

	}

	[CompilerGenerated]
	[Token(Token = "0x2000064")]
	private sealed class <StartDeathCoroutine>d__8 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40001EE")]
		private int <>1__state; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40001EF")]
		private object <>2__current; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x40001F0")]
		public ShelterAttackEnemyState <>4__this; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x40001F1")]
		public Enemy enemy; //Field offset: 0x28
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x40001F2")]
		private <>c__DisplayClass8_0 <>8__1; //Field offset: 0x30
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x40001F3")]
		private Shelter <shelter>5__2; //Field offset: 0x38

		[Token(Token = "0x17000045")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[Address(RVA = "0xE1FBA4", Offset = "0xE1FBA4", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x60001CD")]
			private get { } //Length: 8
		}

		[Token(Token = "0x17000046")]
		private override object System.Collections.IEnumerator.Current
		{
			[Address(RVA = "0xE1FBE4", Offset = "0xE1FBE4", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x60001CF")]
			private get { } //Length: 8
		}

		[Address(RVA = "0xE1F288", Offset = "0xE1F288", Length = "0x28")]
		[DebuggerHidden]
		[Token(Token = "0x60001CA")]
		public <StartDeathCoroutine>d__8(int <>1__state) { }

		[Address(RVA = "0xE1F7FC", Offset = "0xE1F7FC", Length = "0x3A8")]
		[Token(Token = "0x60001CC")]
		private override bool MoveNext() { }

		[Address(RVA = "0xE1FBA4", Offset = "0xE1FBA4", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x60001CD")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[Address(RVA = "0xE1FBE4", Offset = "0xE1FBE4", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x60001CF")]
		private override object System.Collections.IEnumerator.get_Current() { }

		[Address(RVA = "0xE1FBAC", Offset = "0xE1FBAC", Length = "0x38")]
		[DebuggerHidden]
		[Token(Token = "0x60001CE")]
		private override void System.Collections.IEnumerator.Reset() { }

		[Address(RVA = "0xE1F7F8", Offset = "0xE1F7F8", Length = "0x4")]
		[DebuggerHidden]
		[Token(Token = "0x60001CB")]
		private override void System.IDisposable.Dispose() { }

	}

	[Token(Token = "0x40001E8")]
	private static ShelterAttackEnemyState _instanse; //Field offset: 0x0
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40001E9")]
	private bool _isUsed; //Field offset: 0x10

	[Token(Token = "0x17000044")]
	public static ShelterAttackEnemyState Instanse
	{
		[Address(RVA = "0xE1DE2C", Offset = "0xE1DE2C", Length = "0x64")]
		[Token(Token = "0x60001BD")]
		 get { } //Length: 100
	}

	[Address(RVA = "0xE1F01C", Offset = "0xE1F01C", Length = "0x7C")]
	[Token(Token = "0x60001BC")]
	private ShelterAttackEnemyState() { }

	[Address(RVA = "0xE1F5C4", Offset = "0xE1F5C4", Length = "0x1E0")]
	[Token(Token = "0x60001C4")]
	private void AfterAttack(Enemy enemy) { }

	[Address(RVA = "0xE1F2D4", Offset = "0xE1F2D4", Length = "0x2E8")]
	[Token(Token = "0x60001C3")]
	private void Attack(Enemy enemy) { }

	[Address(RVA = "0xE1F098", Offset = "0xE1F098", Length = "0x74")]
	[Token(Token = "0x60001BE")]
	public virtual void EnterState(Enemy enemy) { }

	[Address(RVA = "0xE1F1F0", Offset = "0xE1F1F0", Length = "0x98")]
	[Token(Token = "0x60001C0")]
	public virtual void ExitState(Enemy enemy) { }

	[Address(RVA = "0xE1DE2C", Offset = "0xE1DE2C", Length = "0x64")]
	[Token(Token = "0x60001BD")]
	public static ShelterAttackEnemyState get_Instanse() { }

	[Address(RVA = "0xE1F2B0", Offset = "0xE1F2B0", Length = "0x24")]
	[Token(Token = "0x60001C2")]
	private bool KillPlayer() { }

	[Address(RVA = "0xE1F184", Offset = "0xE1F184", Length = "0x6C")]
	[IteratorStateMachine(typeof(<StartDeathCoroutine>d__8))]
	[Token(Token = "0x60001C1")]
	private IEnumerator StartDeathCoroutine(Enemy enemy) { }

	[Address(RVA = "0xE1F10C", Offset = "0xE1F10C", Length = "0x78")]
	[Token(Token = "0x60001BF")]
	public virtual void UpdateState(Enemy enemy) { }

}

