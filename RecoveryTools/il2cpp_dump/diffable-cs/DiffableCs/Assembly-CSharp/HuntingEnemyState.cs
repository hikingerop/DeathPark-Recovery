//Type is in global namespace

[Token(Token = "0x200005A")]
public class HuntingEnemyState : State<Enemy>
{
	[Token(Token = "0x40001D9")]
	private static HuntingEnemyState _instanse; //Field offset: 0x0
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40001D4")]
	private Vector3 _previousPlayerPosition; //Field offset: 0x10
	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x40001D5")]
	private Vector3 _lastPlayerPosition; //Field offset: 0x1C
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40001D6")]
	private EnemySettings _standartEnemySettings; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x40001D7")]
	private PlayerSettings _standartPlayerSettings; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x40001D8")]
	private Player _player; //Field offset: 0x38

	[Token(Token = "0x1700003D")]
	public static HuntingEnemyState Instanse
	{
		[Address(RVA = "0xE1DABC", Offset = "0xE1DABC", Length = "0x64")]
		[Token(Token = "0x6000199")]
		 get { } //Length: 100
	}

	[Address(RVA = "0xE1DA40", Offset = "0xE1DA40", Length = "0x7C")]
	[Token(Token = "0x6000198")]
	private HuntingEnemyState() { }

	[Address(RVA = "0xE1DB20", Offset = "0xE1DB20", Length = "0x14C")]
	[Token(Token = "0x600019A")]
	public virtual void EnterState(Enemy enemy) { }

	[Address(RVA = "0xE1DEF4", Offset = "0xE1DEF4", Length = "0x9C")]
	[Token(Token = "0x600019C")]
	public virtual void ExitState(Enemy enemy) { }

	[Address(RVA = "0xE1DABC", Offset = "0xE1DABC", Length = "0x64")]
	[Token(Token = "0x6000199")]
	public static HuntingEnemyState get_Instanse() { }

	[Address(RVA = "0xE1DC6C", Offset = "0xE1DC6C", Length = "0x1C0")]
	[Token(Token = "0x600019B")]
	public virtual void UpdateState(Enemy enemy) { }

}

