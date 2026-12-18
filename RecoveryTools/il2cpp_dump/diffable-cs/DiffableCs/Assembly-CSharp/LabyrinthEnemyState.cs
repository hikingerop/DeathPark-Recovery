//Type is in global namespace

[Token(Token = "0x200005B")]
public class LabyrinthEnemyState : State<Enemy>
{
	[Token(Token = "0x40001DA")]
	private static LabyrinthEnemyState _instanse; //Field offset: 0x0

	[Token(Token = "0x1700003E")]
	public static LabyrinthEnemyState Instanse
	{
		[Address(RVA = "0xE1A990", Offset = "0xE1A990", Length = "0x64")]
		[Token(Token = "0x600019E")]
		 get { } //Length: 100
	}

	[Address(RVA = "0xE1DF90", Offset = "0xE1DF90", Length = "0x7C")]
	[Token(Token = "0x600019D")]
	private LabyrinthEnemyState() { }

	[Address(RVA = "0xE1E00C", Offset = "0xE1E00C", Length = "0x68")]
	[Token(Token = "0x600019F")]
	public virtual void EnterState(Enemy enemy) { }

	[Address(RVA = "0xE1E114", Offset = "0xE1E114", Length = "0x68")]
	[Token(Token = "0x60001A1")]
	public virtual void ExitState(Enemy enemy) { }

	[Address(RVA = "0xE1A990", Offset = "0xE1A990", Length = "0x64")]
	[Token(Token = "0x600019E")]
	public static LabyrinthEnemyState get_Instanse() { }

	[Address(RVA = "0xE1E074", Offset = "0xE1E074", Length = "0xA0")]
	[Token(Token = "0x60001A0")]
	public virtual void UpdateState(Enemy enemy) { }

}

