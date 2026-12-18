//Type is in global namespace

[Token(Token = "0x2000065")]
public class StunEnemyState : State<Enemy>
{
	[Token(Token = "0x40001F5")]
	private static StunEnemyState _instanse; //Field offset: 0x0
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40001F4")]
	private float _startStun; //Field offset: 0x10

	[Token(Token = "0x17000047")]
	public static StunEnemyState Instanse
	{
		[Address(RVA = "0xE1FC68", Offset = "0xE1FC68", Length = "0x64")]
		[Token(Token = "0x60001D1")]
		 get { } //Length: 100
	}

	[Address(RVA = "0xE1FBEC", Offset = "0xE1FBEC", Length = "0x7C")]
	[Token(Token = "0x60001D0")]
	private StunEnemyState() { }

	[Address(RVA = "0xE1FCCC", Offset = "0xE1FCCC", Length = "0x190")]
	[Token(Token = "0x60001D2")]
	public virtual void EnterState(Enemy enemy) { }

	[Address(RVA = "0xE1FEE8", Offset = "0xE1FEE8", Length = "0xAC")]
	[Token(Token = "0x60001D4")]
	public virtual void ExitState(Enemy enemy) { }

	[Address(RVA = "0xE1FC68", Offset = "0xE1FC68", Length = "0x64")]
	[Token(Token = "0x60001D1")]
	public static StunEnemyState get_Instanse() { }

	[Address(RVA = "0xE1FE5C", Offset = "0xE1FE5C", Length = "0x8C")]
	[Token(Token = "0x60001D3")]
	public virtual void UpdateState(Enemy enemy) { }

}

