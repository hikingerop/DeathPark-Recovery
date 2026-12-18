//Type is in global namespace

[Token(Token = "0x200006F")]
public class TentPatrolEnemyState : State<Enemy>
{
	[CompilerGenerated]
	[Token(Token = "0x2000071")]
	private sealed class <>c
	{
		[Token(Token = "0x4000219")]
		public static readonly <>c <>9; //Field offset: 0x0
		[Token(Token = "0x400021A")]
		public static Func<GameObject, String> <>9__10_0; //Field offset: 0x8
		[Token(Token = "0x400021B")]
		public static Func<PatrolPoint, Single> <>9__13_0; //Field offset: 0x10

		[Address(RVA = "0xE22334", Offset = "0xE22334", Length = "0x5C")]
		[Token(Token = "0x600020E")]
		private static <>c() { }

		[Address(RVA = "0xE22390", Offset = "0xE22390", Length = "0x8")]
		[Token(Token = "0x600020F")]
		public <>c() { }

		[Address(RVA = "0xE22398", Offset = "0xE22398", Length = "0x18")]
		[Token(Token = "0x6000210")]
		internal string <EnterState>b__10_0(GameObject x) { }

		[Address(RVA = "0xE223B0", Offset = "0xE223B0", Length = "0x14")]
		[Token(Token = "0x6000211")]
		internal float <GetNearestPoint>b__13_0(PatrolPoint x) { }

	}

	[Token(Token = "0x2000070")]
	private class PatrolPoint
	{
		[CompilerGenerated]
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000216")]
		private int <Index>k__BackingField; //Field offset: 0x10
		[CompilerGenerated]
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000217")]
		private GameObject <Point>k__BackingField; //Field offset: 0x18
		[CompilerGenerated]
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000218")]
		private float <DistanceToEnemy>k__BackingField; //Field offset: 0x20

		[Token(Token = "0x17000052")]
		public float DistanceToEnemy
		{
			[Address(RVA = "0xE22324", Offset = "0xE22324", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x600020B")]
			 get { } //Length: 8
			[Address(RVA = "0xE2232C", Offset = "0xE2232C", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x600020C")]
			 set { } //Length: 8
		}

		[Token(Token = "0x17000050")]
		public int Index
		{
			[Address(RVA = "0xE22304", Offset = "0xE22304", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x6000207")]
			 get { } //Length: 8
			[Address(RVA = "0xE2230C", Offset = "0xE2230C", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x6000208")]
			 set { } //Length: 8
		}

		[Token(Token = "0x17000051")]
		public GameObject Point
		{
			[Address(RVA = "0xE22314", Offset = "0xE22314", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x6000209")]
			 get { } //Length: 8
			[Address(RVA = "0xE2231C", Offset = "0xE2231C", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x600020A")]
			 set { } //Length: 8
		}

		[Address(RVA = "0xE222FC", Offset = "0xE222FC", Length = "0x8")]
		[Token(Token = "0x600020D")]
		public PatrolPoint() { }

		[Address(RVA = "0xE22324", Offset = "0xE22324", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600020B")]
		public float get_DistanceToEnemy() { }

		[Address(RVA = "0xE22304", Offset = "0xE22304", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000207")]
		public int get_Index() { }

		[Address(RVA = "0xE22314", Offset = "0xE22314", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000209")]
		public GameObject get_Point() { }

		[Address(RVA = "0xE2232C", Offset = "0xE2232C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600020C")]
		public void set_DistanceToEnemy(float value) { }

		[Address(RVA = "0xE2230C", Offset = "0xE2230C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000208")]
		public void set_Index(int value) { }

		[Address(RVA = "0xE2231C", Offset = "0xE2231C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600020A")]
		public void set_Point(GameObject value) { }

	}

	[Token(Token = "0x4000215")]
	private static TentPatrolEnemyState _instanse; //Field offset: 0x0
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400020F")]
	private GameObject[] _patrolPoints; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000210")]
	private PatrolPoint _firstPoint; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000211")]
	private int _currentIndex; //Field offset: 0x20
	[FieldOffset(Offset = "0x24")]
	[Token(Token = "0x4000212")]
	private bool _clockwiseDirection; //Field offset: 0x24
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000213")]
	private int _pointsForVisit; //Field offset: 0x28
	[FieldOffset(Offset = "0x2C")]
	[Token(Token = "0x4000214")]
	private int _numberPointsOneDirection; //Field offset: 0x2C

	[Token(Token = "0x1700004F")]
	public static TentPatrolEnemyState Instanse
	{
		[Address(RVA = "0xE21A20", Offset = "0xE21A20", Length = "0x64")]
		[Token(Token = "0x6000200")]
		 get { } //Length: 100
	}

	[Address(RVA = "0xE219A4", Offset = "0xE219A4", Length = "0x7C")]
	[Token(Token = "0x60001FF")]
	private TentPatrolEnemyState() { }

	[Address(RVA = "0xE21A84", Offset = "0xE21A84", Length = "0x230")]
	[Token(Token = "0x6000201")]
	public virtual void EnterState(Enemy enemy) { }

	[Address(RVA = "0xE22230", Offset = "0xE22230", Length = "0xCC")]
	[Token(Token = "0x6000203")]
	public virtual void ExitState(Enemy enemy) { }

	[Address(RVA = "0xE21A20", Offset = "0xE21A20", Length = "0x64")]
	[Token(Token = "0x6000200")]
	public static TentPatrolEnemyState get_Instanse() { }

	[Address(RVA = "0xE21F70", Offset = "0xE21F70", Length = "0x6C")]
	[Token(Token = "0x6000205")]
	private bool GetDirection(bool needChange = false) { }

	[Address(RVA = "0xE21CB4", Offset = "0xE21CB4", Length = "0x2BC")]
	[Token(Token = "0x6000204")]
	private PatrolPoint GetNearestPoint(Vector3 enemyPosition) { }

	[Address(RVA = "0xE220D0", Offset = "0xE220D0", Length = "0x160")]
	[Token(Token = "0x6000206")]
	private Vector3 GetNextPoint(Enemy enemy) { }

	[Address(RVA = "0xE21FDC", Offset = "0xE21FDC", Length = "0xF4")]
	[Token(Token = "0x6000202")]
	public virtual void UpdateState(Enemy enemy) { }

}

