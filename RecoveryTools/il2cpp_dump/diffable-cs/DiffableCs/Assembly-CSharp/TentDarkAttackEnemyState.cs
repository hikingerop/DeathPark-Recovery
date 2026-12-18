//Type is in global namespace

[Token(Token = "0x2000066")]
public class TentDarkAttackEnemyState : State<Enemy>
{
	[CompilerGenerated]
	[Token(Token = "0x2000067")]
	private sealed class <>c
	{
		[Token(Token = "0x40001F9")]
		public static readonly <>c <>9; //Field offset: 0x0
		[Token(Token = "0x40001FA")]
		public static Func<RaycastHit, Boolean> <>9__10_0; //Field offset: 0x8

		[Address(RVA = "0xE205D4", Offset = "0xE205D4", Length = "0x5C")]
		[Token(Token = "0x60001DE")]
		private static <>c() { }

		[Address(RVA = "0xE20630", Offset = "0xE20630", Length = "0x8")]
		[Token(Token = "0x60001DF")]
		public <>c() { }

		[Address(RVA = "0xE20638", Offset = "0xE20638", Length = "0x64")]
		[Token(Token = "0x60001E0")]
		internal bool <SetDestination>b__10_0(RaycastHit x) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x2000068")]
	private sealed class <>c__DisplayClass9_0
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40001FB")]
		public Enemy enemy; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40001FC")]
		public TentDarkAttackEnemyState <>4__this; //Field offset: 0x18

		[Address(RVA = "0xE2028C", Offset = "0xE2028C", Length = "0x8")]
		[Token(Token = "0x60001E1")]
		public <>c__DisplayClass9_0() { }

		[Address(RVA = "0xE2069C", Offset = "0xE2069C", Length = "0x38")]
		[Token(Token = "0x60001E2")]
		internal void <Attack>b__0() { }

	}

	[CompilerGenerated]
	[Token(Token = "0x2000069")]
	private sealed class <EditPoint>d__11 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40001FD")]
		private int <>1__state; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40001FE")]
		private object <>2__current; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x40001FF")]
		public Enemy enemy; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000200")]
		public TentDarkAttackEnemyState <>4__this; //Field offset: 0x28
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4000201")]
		private bool <ranAround>5__2; //Field offset: 0x30

		[Token(Token = "0x17000049")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[Address(RVA = "0xE20A80", Offset = "0xE20A80", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x60001E6")]
			private get { } //Length: 8
		}

		[Token(Token = "0x1700004A")]
		private override object System.Collections.IEnumerator.Current
		{
			[Address(RVA = "0xE20AC0", Offset = "0xE20AC0", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x60001E8")]
			private get { } //Length: 8
		}

		[Address(RVA = "0xE20508", Offset = "0xE20508", Length = "0x28")]
		[DebuggerHidden]
		[Token(Token = "0x60001E3")]
		public <EditPoint>d__11(int <>1__state) { }

		[Address(RVA = "0xE206D8", Offset = "0xE206D8", Length = "0x3A8")]
		[Token(Token = "0x60001E5")]
		private override bool MoveNext() { }

		[Address(RVA = "0xE20A80", Offset = "0xE20A80", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x60001E6")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[Address(RVA = "0xE20AC0", Offset = "0xE20AC0", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x60001E8")]
		private override object System.Collections.IEnumerator.get_Current() { }

		[Address(RVA = "0xE20A88", Offset = "0xE20A88", Length = "0x38")]
		[DebuggerHidden]
		[Token(Token = "0x60001E7")]
		private override void System.Collections.IEnumerator.Reset() { }

		[Address(RVA = "0xE206D4", Offset = "0xE206D4", Length = "0x4")]
		[DebuggerHidden]
		[Token(Token = "0x60001E4")]
		private override void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	[Token(Token = "0x200006A")]
	private sealed class <PushPlayer>d__12 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000202")]
		private int <>1__state; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000203")]
		private object <>2__current; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000204")]
		public Vector3 dir; //Field offset: 0x20
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4000205")]
		private CharacterController <player>5__2; //Field offset: 0x30
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x4000206")]
		private float <speed>5__3; //Field offset: 0x38
		[FieldOffset(Offset = "0x3C")]
		[Token(Token = "0x4000207")]
		private float <counter>5__4; //Field offset: 0x3C

		[Token(Token = "0x1700004B")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[Address(RVA = "0xE20C04", Offset = "0xE20C04", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x60001EC")]
			private get { } //Length: 8
		}

		[Token(Token = "0x1700004C")]
		private override object System.Collections.IEnumerator.Current
		{
			[Address(RVA = "0xE20C44", Offset = "0xE20C44", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x60001EE")]
			private get { } //Length: 8
		}

		[Address(RVA = "0xE205AC", Offset = "0xE205AC", Length = "0x28")]
		[DebuggerHidden]
		[Token(Token = "0x60001E9")]
		public <PushPlayer>d__12(int <>1__state) { }

		[Address(RVA = "0xE20ACC", Offset = "0xE20ACC", Length = "0x138")]
		[Token(Token = "0x60001EB")]
		private override bool MoveNext() { }

		[Address(RVA = "0xE20C04", Offset = "0xE20C04", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x60001EC")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[Address(RVA = "0xE20C44", Offset = "0xE20C44", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x60001EE")]
		private override object System.Collections.IEnumerator.get_Current() { }

		[Address(RVA = "0xE20C0C", Offset = "0xE20C0C", Length = "0x38")]
		[DebuggerHidden]
		[Token(Token = "0x60001ED")]
		private override void System.Collections.IEnumerator.Reset() { }

		[Address(RVA = "0xE20AC8", Offset = "0xE20AC8", Length = "0x4")]
		[DebuggerHidden]
		[Token(Token = "0x60001EA")]
		private override void System.IDisposable.Dispose() { }

	}

	[Token(Token = "0x40001F6")]
	private static TentDarkAttackEnemyState _instanse; //Field offset: 0x0
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40001F7")]
	private bool _isUsed; //Field offset: 0x10
	[FieldOffset(Offset = "0x11")]
	[Token(Token = "0x40001F8")]
	private bool _attackPlayer; //Field offset: 0x11

	[Token(Token = "0x17000048")]
	public static TentDarkAttackEnemyState Instanse
	{
		[Address(RVA = "0xE10828", Offset = "0xE10828", Length = "0x64")]
		[Token(Token = "0x60001D6")]
		 get { } //Length: 100
	}

	[Address(RVA = "0xE1FF94", Offset = "0xE1FF94", Length = "0x7C")]
	[Token(Token = "0x60001D5")]
	private TentDarkAttackEnemyState() { }

	[Address(RVA = "0xE200EC", Offset = "0xE200EC", Length = "0x100")]
	[Token(Token = "0x60001DA")]
	private void Attack(Enemy enemy) { }

	[Address(RVA = "0xE2049C", Offset = "0xE2049C", Length = "0x6C")]
	[IteratorStateMachine(typeof(<EditPoint>d__11))]
	[Token(Token = "0x60001DC")]
	private IEnumerator EditPoint(Enemy enemy) { }

	[Address(RVA = "0xE20010", Offset = "0xE20010", Length = "0xC4")]
	[Token(Token = "0x60001D7")]
	public virtual void EnterState(Enemy enemy) { }

	[Address(RVA = "0xE201EC", Offset = "0xE201EC", Length = "0xA0")]
	[Token(Token = "0x60001D9")]
	public virtual void ExitState(Enemy enemy) { }

	[Address(RVA = "0xE10828", Offset = "0xE10828", Length = "0x64")]
	[Token(Token = "0x60001D6")]
	public static TentDarkAttackEnemyState get_Instanse() { }

	[Address(RVA = "0xE20530", Offset = "0xE20530", Length = "0x7C")]
	[IteratorStateMachine(typeof(<PushPlayer>d__12))]
	[Token(Token = "0x60001DD")]
	private IEnumerator PushPlayer(Vector3 dir) { }

	[Address(RVA = "0xE20294", Offset = "0xE20294", Length = "0x208")]
	[Token(Token = "0x60001DB")]
	private void SetDestination(Enemy enemy) { }

	[Address(RVA = "0xE200D4", Offset = "0xE200D4", Length = "0x18")]
	[Token(Token = "0x60001D8")]
	public virtual void UpdateState(Enemy enemy) { }

}

