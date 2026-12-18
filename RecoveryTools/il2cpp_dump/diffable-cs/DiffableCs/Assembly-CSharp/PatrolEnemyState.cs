//Type is in global namespace

[Token(Token = "0x200005D")]
public class PatrolEnemyState : State<Enemy>
{
	[CompilerGenerated]
	[Token(Token = "0x200005F")]
	private sealed class <>c
	{
		[Token(Token = "0x40001E3")]
		public static readonly <>c <>9; //Field offset: 0x0
		[Token(Token = "0x40001E4")]
		public static Func<PatrolPoint, Single> <>9__12_0; //Field offset: 0x8
		[Token(Token = "0x40001E5")]
		public static Func<PatrolPoint, GameObject> <>9__12_1; //Field offset: 0x10

		[Address(RVA = "0xE1EC7C", Offset = "0xE1EC7C", Length = "0x5C")]
		[Token(Token = "0x60001B3")]
		private static <>c() { }

		[Address(RVA = "0xE1ECD8", Offset = "0xE1ECD8", Length = "0x8")]
		[Token(Token = "0x60001B4")]
		public <>c() { }

		[Address(RVA = "0xE1ECE0", Offset = "0xE1ECE0", Length = "0x14")]
		[Token(Token = "0x60001B5")]
		internal float <GetNearestPoints>b__12_0(PatrolPoint x) { }

		[Address(RVA = "0xE1ECF4", Offset = "0xE1ECF4", Length = "0x14")]
		[Token(Token = "0x60001B6")]
		internal GameObject <GetNearestPoints>b__12_1(PatrolPoint s) { }

	}

	[Token(Token = "0x200005E")]
	private class PatrolPoint
	{
		[CompilerGenerated]
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40001E1")]
		private GameObject <Point>k__BackingField; //Field offset: 0x10
		[CompilerGenerated]
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40001E2")]
		private float <DistanceToPlayer>k__BackingField; //Field offset: 0x18

		[Token(Token = "0x17000042")]
		public float DistanceToPlayer
		{
			[Address(RVA = "0xE1EC6C", Offset = "0xE1EC6C", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x60001B0")]
			 get { } //Length: 8
			[Address(RVA = "0xE1EC74", Offset = "0xE1EC74", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x60001B1")]
			 set { } //Length: 8
		}

		[Token(Token = "0x17000041")]
		public GameObject Point
		{
			[Address(RVA = "0xE1EC5C", Offset = "0xE1EC5C", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x60001AE")]
			 get { } //Length: 8
			[Address(RVA = "0xE1EC64", Offset = "0xE1EC64", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x60001AF")]
			 set { } //Length: 8
		}

		[Address(RVA = "0xE1EC54", Offset = "0xE1EC54", Length = "0x8")]
		[Token(Token = "0x60001B2")]
		public PatrolPoint() { }

		[Address(RVA = "0xE1EC6C", Offset = "0xE1EC6C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60001B0")]
		public float get_DistanceToPlayer() { }

		[Address(RVA = "0xE1EC5C", Offset = "0xE1EC5C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60001AE")]
		public GameObject get_Point() { }

		[Address(RVA = "0xE1EC74", Offset = "0xE1EC74", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60001B1")]
		public void set_DistanceToPlayer(float value) { }

		[Address(RVA = "0xE1EC64", Offset = "0xE1EC64", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60001AF")]
		public void set_Point(GameObject value) { }

	}

	[Token(Token = "0x40001E0")]
	private static PatrolEnemyState _instanse; //Field offset: 0x0
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40001DC")]
	private GameObject[] _lastPatrolPoints; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40001DD")]
	private GameObject _currentPoint; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40001DE")]
	private int _lastIndex; //Field offset: 0x20
	[FieldOffset(Offset = "0x24")]
	[Token(Token = "0x40001DF")]
	private float _startLookAroundPoint; //Field offset: 0x24

	[Token(Token = "0x17000040")]
	public static PatrolEnemyState Instanse
	{
		[Address(RVA = "0xE1A234", Offset = "0xE1A234", Length = "0x64")]
		[Token(Token = "0x60001A8")]
		 get { } //Length: 100
	}

	[Address(RVA = "0xE1E330", Offset = "0xE1E330", Length = "0x7C")]
	[Token(Token = "0x60001A7")]
	private PatrolEnemyState() { }

	[Address(RVA = "0xE1E68C", Offset = "0xE1E68C", Length = "0x1E8")]
	[Token(Token = "0x60001AC")]
	private void ChooseNewPatrolPoint(Enemy enemy) { }

	[Address(RVA = "0xE1E3AC", Offset = "0xE1E3AC", Length = "0xC8")]
	[Token(Token = "0x60001A9")]
	public virtual void EnterState(Enemy enemy) { }

	[Address(RVA = "0xE1E874", Offset = "0xE1E874", Length = "0x68")]
	[Token(Token = "0x60001AB")]
	public virtual void ExitState(Enemy enemy) { }

	[Address(RVA = "0xE1A234", Offset = "0xE1A234", Length = "0x64")]
	[Token(Token = "0x60001A8")]
	public static PatrolEnemyState get_Instanse() { }

	[Address(RVA = "0xE1E8DC", Offset = "0xE1E8DC", Length = "0x378")]
	[Token(Token = "0x60001AD")]
	private GameObject[] GetNearestPoints(GameObject[] gameObjects, int countPoints, Vector3 playerPosition) { }

	[Address(RVA = "0xE1E474", Offset = "0xE1E474", Length = "0x218")]
	[Token(Token = "0x60001AA")]
	public virtual void UpdateState(Enemy enemy) { }

}

