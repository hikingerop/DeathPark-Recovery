//Type is in global namespace

[Token(Token = "0x200006C")]
public class TentLightAttackEnemyState : State<Enemy>
{
	[CompilerGenerated]
	[Token(Token = "0x200006D")]
	private sealed class <>c__DisplayClass6_0
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400020B")]
		public TentLightAttackEnemyState <>4__this; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400020C")]
		public Enemy enemy; //Field offset: 0x18

		[Address(RVA = "0xE211DC", Offset = "0xE211DC", Length = "0x8")]
		[Token(Token = "0x60001FB")]
		public <>c__DisplayClass6_0() { }

		[Address(RVA = "0xE21970", Offset = "0xE21970", Length = "0x1C")]
		[Token(Token = "0x60001FC")]
		internal void <UpdateState>b__0() { }

	}

	[CompilerGenerated]
	[Token(Token = "0x200006E")]
	private sealed class <>c__DisplayClass8_0
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400020D")]
		public TentLightAttackEnemyState <>4__this; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400020E")]
		public Enemy enemy; //Field offset: 0x18

		[Address(RVA = "0xE21464", Offset = "0xE21464", Length = "0x8")]
		[Token(Token = "0x60001FD")]
		public <>c__DisplayClass8_0() { }

		[Address(RVA = "0xE2198C", Offset = "0xE2198C", Length = "0x18")]
		[Token(Token = "0x60001FE")]
		internal void <Attack>b__0() { }

	}

	[Token(Token = "0x4000209")]
	private static TentLightAttackEnemyState _instanse; //Field offset: 0x0
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400020A")]
	private bool _isUsed; //Field offset: 0x10

	[Token(Token = "0x1700004E")]
	public static TentLightAttackEnemyState Instanse
	{
		[Address(RVA = "0xE20DF8", Offset = "0xE20DF8", Length = "0x64")]
		[Token(Token = "0x60001F5")]
		 get { } //Length: 100
	}

	[Address(RVA = "0xE20EC4", Offset = "0xE20EC4", Length = "0x7C")]
	[Token(Token = "0x60001F4")]
	private TentLightAttackEnemyState() { }

	[Address(RVA = "0xE2146C", Offset = "0xE2146C", Length = "0x504")]
	[Token(Token = "0x60001FA")]
	private void AfterAttack(Enemy enemy) { }

	[Address(RVA = "0xE2124C", Offset = "0xE2124C", Length = "0x218")]
	[Token(Token = "0x60001F9")]
	private void Attack(Enemy enemy) { }

	[Address(RVA = "0xE20F40", Offset = "0xE20F40", Length = "0x74")]
	[Token(Token = "0x60001F6")]
	public virtual void EnterState(Enemy enemy) { }

	[Address(RVA = "0xE211E4", Offset = "0xE211E4", Length = "0x68")]
	[Token(Token = "0x60001F8")]
	public virtual void ExitState(Enemy enemy) { }

	[Address(RVA = "0xE20DF8", Offset = "0xE20DF8", Length = "0x64")]
	[Token(Token = "0x60001F5")]
	public static TentLightAttackEnemyState get_Instanse() { }

	[Address(RVA = "0xE20FB4", Offset = "0xE20FB4", Length = "0x228")]
	[Token(Token = "0x60001F7")]
	public virtual void UpdateState(Enemy enemy) { }

}

