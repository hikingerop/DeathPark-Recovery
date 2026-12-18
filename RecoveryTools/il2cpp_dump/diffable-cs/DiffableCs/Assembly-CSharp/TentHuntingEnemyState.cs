//Type is in global namespace

[Token(Token = "0x200006B")]
public class TentHuntingEnemyState : State<Enemy>
{
	[Token(Token = "0x4000208")]
	private static TentHuntingEnemyState _instanse; //Field offset: 0x0

	[Token(Token = "0x1700004D")]
	public static TentHuntingEnemyState Instanse
	{
		[Address(RVA = "0xE10AFC", Offset = "0xE10AFC", Length = "0x64")]
		[Token(Token = "0x60001F0")]
		 get { } //Length: 100
	}

	[Address(RVA = "0xE20C4C", Offset = "0xE20C4C", Length = "0x7C")]
	[Token(Token = "0x60001EF")]
	private TentHuntingEnemyState() { }

	[Address(RVA = "0xE20CC8", Offset = "0xE20CC8", Length = "0x90")]
	[Token(Token = "0x60001F1")]
	public virtual void EnterState(Enemy enemy) { }

	[Address(RVA = "0xE20E5C", Offset = "0xE20E5C", Length = "0x68")]
	[Token(Token = "0x60001F3")]
	public virtual void ExitState(Enemy enemy) { }

	[Address(RVA = "0xE10AFC", Offset = "0xE10AFC", Length = "0x64")]
	[Token(Token = "0x60001F0")]
	public static TentHuntingEnemyState get_Instanse() { }

	[Address(RVA = "0xE20D58", Offset = "0xE20D58", Length = "0xA0")]
	[Token(Token = "0x60001F2")]
	public virtual void UpdateState(Enemy enemy) { }

}

