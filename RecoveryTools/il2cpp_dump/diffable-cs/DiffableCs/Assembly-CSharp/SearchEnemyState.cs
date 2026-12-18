//Type is in global namespace

[Token(Token = "0x2000060")]
public class SearchEnemyState : State<Enemy>
{
	[Token(Token = "0x40001E7")]
	private static SearchEnemyState _instanse; //Field offset: 0x0
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40001E6")]
	private float _startSearch; //Field offset: 0x10

	[Token(Token = "0x17000043")]
	public static SearchEnemyState Instanse
	{
		[Address(RVA = "0xE1DE90", Offset = "0xE1DE90", Length = "0x64")]
		[Token(Token = "0x60001B8")]
		 get { } //Length: 100
	}

	[Address(RVA = "0xE1ED08", Offset = "0xE1ED08", Length = "0x7C")]
	[Token(Token = "0x60001B7")]
	private SearchEnemyState() { }

	[Address(RVA = "0xE1ED84", Offset = "0xE1ED84", Length = "0xC8")]
	[Token(Token = "0x60001B9")]
	public virtual void EnterState(Enemy enemy) { }

	[Address(RVA = "0xE1EF7C", Offset = "0xE1EF7C", Length = "0xA0")]
	[Token(Token = "0x60001BB")]
	public virtual void ExitState(Enemy enemy) { }

	[Address(RVA = "0xE1DE90", Offset = "0xE1DE90", Length = "0x64")]
	[Token(Token = "0x60001B8")]
	public static SearchEnemyState get_Instanse() { }

	[Address(RVA = "0xE1EE4C", Offset = "0xE1EE4C", Length = "0x130")]
	[Token(Token = "0x60001BA")]
	public virtual void UpdateState(Enemy enemy) { }

}

