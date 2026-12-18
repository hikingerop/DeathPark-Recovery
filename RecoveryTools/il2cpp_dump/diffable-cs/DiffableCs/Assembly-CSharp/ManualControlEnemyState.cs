//Type is in global namespace

[Token(Token = "0x200005C")]
public class ManualControlEnemyState : State<Enemy>
{
	[Token(Token = "0x40001DB")]
	private static ManualControlEnemyState _instanse; //Field offset: 0x0

	[Token(Token = "0x1700003F")]
	public static ManualControlEnemyState Instanse
	{
		[Address(RVA = "0xE1E1F8", Offset = "0xE1E1F8", Length = "0x64")]
		[Token(Token = "0x60001A3")]
		 get { } //Length: 100
	}

	[Address(RVA = "0xE1E17C", Offset = "0xE1E17C", Length = "0x7C")]
	[Token(Token = "0x60001A2")]
	private ManualControlEnemyState() { }

	[Address(RVA = "0xE1E25C", Offset = "0xE1E25C", Length = "0x68")]
	[Token(Token = "0x60001A4")]
	public virtual void EnterState(Enemy enemy) { }

	[Address(RVA = "0xE1E2C8", Offset = "0xE1E2C8", Length = "0x68")]
	[Token(Token = "0x60001A6")]
	public virtual void ExitState(Enemy enemy) { }

	[Address(RVA = "0xE1E1F8", Offset = "0xE1E1F8", Length = "0x64")]
	[Token(Token = "0x60001A3")]
	public static ManualControlEnemyState get_Instanse() { }

	[Address(RVA = "0xE1E2C4", Offset = "0xE1E2C4", Length = "0x4")]
	[Token(Token = "0x60001A5")]
	public virtual void UpdateState(Enemy enemy) { }

}

