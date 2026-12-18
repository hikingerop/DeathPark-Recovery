//Type is in global namespace

[RequireComponent(typeof(NavMeshAgent))]
[Token(Token = "0x2000048")]
public class Enemy : MonoBehaviour
{
	[CompilerGenerated]
	[Token(Token = "0x2000049")]
	private sealed class <>c__DisplayClass53_0
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40001A2")]
		public EnemyStartPoint startPoint; //Field offset: 0x10

		[Address(RVA = "0xE1B3EC", Offset = "0xE1B3EC", Length = "0x8")]
		[Token(Token = "0x6000150")]
		public <>c__DisplayClass53_0() { }

		[Address(RVA = "0xE1B4B4", Offset = "0xE1B4B4", Length = "0x20")]
		[Token(Token = "0x6000151")]
		internal bool <MoveToStartPoint>b__0(EnemyLevelStart x) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x200004A")]
	private sealed class <PlayScream>d__55 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40001A3")]
		private int <>1__state; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40001A4")]
		private object <>2__current; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x40001A5")]
		public Enemy <>4__this; //Field offset: 0x20

		[Token(Token = "0x17000031")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[Address(RVA = "0xE1B684", Offset = "0xE1B684", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x6000155")]
			private get { } //Length: 8
		}

		[Token(Token = "0x17000032")]
		private override object System.Collections.IEnumerator.Current
		{
			[Address(RVA = "0xE1B6C4", Offset = "0xE1B6C4", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x6000157")]
			private get { } //Length: 8
		}

		[Address(RVA = "0xE1B474", Offset = "0xE1B474", Length = "0x28")]
		[DebuggerHidden]
		[Token(Token = "0x6000152")]
		public <PlayScream>d__55(int <>1__state) { }

		[Address(RVA = "0xE1B4D8", Offset = "0xE1B4D8", Length = "0x1AC")]
		[Token(Token = "0x6000154")]
		private override bool MoveNext() { }

		[Address(RVA = "0xE1B684", Offset = "0xE1B684", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x6000155")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[Address(RVA = "0xE1B6C4", Offset = "0xE1B6C4", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x6000157")]
		private override object System.Collections.IEnumerator.get_Current() { }

		[Address(RVA = "0xE1B68C", Offset = "0xE1B68C", Length = "0x38")]
		[DebuggerHidden]
		[Token(Token = "0x6000156")]
		private override void System.Collections.IEnumerator.Reset() { }

		[Address(RVA = "0xE1B4D4", Offset = "0xE1B4D4", Length = "0x4")]
		[DebuggerHidden]
		[Token(Token = "0x6000153")]
		private override void System.IDisposable.Dispose() { }

	}

	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000191")]
	private Player _player; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000192")]
	private NavMeshAgent _agent; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000193")]
	private EnemyEars _enemyEars; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000194")]
	private Text _enemyDistanceMessage; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000195")]
	private AnimatorClownSpeedController _animatorSpeedController; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4000196")]
	public Material clownIced; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4000197")]
	public SkinnedMeshRenderer meshRenderer; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x4000198")]
	public EnemyLook enemyLook; //Field offset: 0x58
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x4000199")]
	public Animator animator; //Field offset: 0x60
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x400019A")]
	public float horizontalSpeed; //Field offset: 0x68
	[FieldOffset(Offset = "0x6C")]
	[Token(Token = "0x400019B")]
	public float speedSearch; //Field offset: 0x6C
	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x400019C")]
	public float searchTime; //Field offset: 0x70
	[FieldOffset(Offset = "0x74")]
	[Token(Token = "0x400019D")]
	public float lookAroundPointTime; //Field offset: 0x74
	[FieldOffset(Offset = "0x78")]
	[Token(Token = "0x400019E")]
	public bool canDead; //Field offset: 0x78
	[CompilerGenerated]
	[FieldOffset(Offset = "0x80")]
	[Token(Token = "0x400019F")]
	private EnemySettings <Settings>k__BackingField; //Field offset: 0x80
	[CompilerGenerated]
	[FieldOffset(Offset = "0x88")]
	[Token(Token = "0x40001A0")]
	private Shelter <ShelterWithPlayer>k__BackingField; //Field offset: 0x88
	[CompilerGenerated]
	[FieldOffset(Offset = "0x90")]
	[Token(Token = "0x40001A1")]
	private StateMachine<Enemy> <StateMachine>k__BackingField; //Field offset: 0x90

	[Token(Token = "0x1700002A")]
	public float AttackDistance
	{
		[Address(RVA = "0xE1AB70", Offset = "0xE1AB70", Length = "0x8")]
		[Token(Token = "0x6000137")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700002B")]
	public Vector3 Destination
	{
		[Address(RVA = "0xE1AB78", Offset = "0xE1AB78", Length = "0x18")]
		[Token(Token = "0x6000138")]
		 get { } //Length: 24
	}

	[Token(Token = "0x17000029")]
	public float DistanceToPlayer
	{
		[Address(RVA = "0xE1AAC8", Offset = "0xE1AAC8", Length = "0xA8")]
		[Token(Token = "0x6000136")]
		 get { } //Length: 168
	}

	[Token(Token = "0x1700002C")]
	public bool IsDestination
	{
		[Address(RVA = "0xE10478", Offset = "0xE10478", Length = "0x80")]
		[Token(Token = "0x6000139")]
		 get { } //Length: 128
	}

	[Token(Token = "0x1700002D")]
	public bool IsStopped
	{
		[Address(RVA = "0xE1AB90", Offset = "0xE1AB90", Length = "0x18")]
		[Token(Token = "0x600013A")]
		 get { } //Length: 24
		[Address(RVA = "0xE1ABA8", Offset = "0xE1ABA8", Length = "0x1C")]
		[Token(Token = "0x600013B")]
		 set { } //Length: 28
	}

	[Token(Token = "0x17000028")]
	public Vector3 PlayerDirection
	{
		[Address(RVA = "0xE1AA84", Offset = "0xE1AA84", Length = "0x44")]
		[Token(Token = "0x6000135")]
		 get { } //Length: 68
	}

	[Token(Token = "0x17000027")]
	public Vector3 PlayerPosition
	{
		[Address(RVA = "0xE1AA5C", Offset = "0xE1AA5C", Length = "0x28")]
		[Token(Token = "0x6000134")]
		 get { } //Length: 40
	}

	[Token(Token = "0x17000026")]
	public Vector3 Position
	{
		[Address(RVA = "0xE1AA3C", Offset = "0xE1AA3C", Length = "0x20")]
		[Token(Token = "0x6000133")]
		 get { } //Length: 32
	}

	[Token(Token = "0x1700002E")]
	public private EnemySettings Settings
	{
		[Address(RVA = "0xE1ABC4", Offset = "0xE1ABC4", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600013C")]
		 get { } //Length: 8
		[Address(RVA = "0xE1ABCC", Offset = "0xE1ABCC", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600013D")]
		private set { } //Length: 8
	}

	[Token(Token = "0x1700002F")]
	public Shelter ShelterWithPlayer
	{
		[Address(RVA = "0xE1ABD4", Offset = "0xE1ABD4", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600013E")]
		 get { } //Length: 8
		[Address(RVA = "0xE1ABDC", Offset = "0xE1ABDC", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600013F")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000030")]
	public StateMachine<Enemy> StateMachine
	{
		[Address(RVA = "0xE1ABE4", Offset = "0xE1ABE4", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000140")]
		 get { } //Length: 8
		[Address(RVA = "0xE1ABEC", Offset = "0xE1ABEC", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000141")]
		 set { } //Length: 8
	}

	[Address(RVA = "0xE1B49C", Offset = "0xE1B49C", Length = "0x18")]
	[Token(Token = "0x600014F")]
	public Enemy() { }

	[Address(RVA = "0xE1ABF4", Offset = "0xE1ABF4", Length = "0x164")]
	[Token(Token = "0x6000142")]
	private void Awake() { }

	[Address(RVA = "0xE1AB70", Offset = "0xE1AB70", Length = "0x8")]
	[Token(Token = "0x6000137")]
	public float get_AttackDistance() { }

	[Address(RVA = "0xE1AB78", Offset = "0xE1AB78", Length = "0x18")]
	[Token(Token = "0x6000138")]
	public Vector3 get_Destination() { }

	[Address(RVA = "0xE1AAC8", Offset = "0xE1AAC8", Length = "0xA8")]
	[Token(Token = "0x6000136")]
	public float get_DistanceToPlayer() { }

	[Address(RVA = "0xE10478", Offset = "0xE10478", Length = "0x80")]
	[Token(Token = "0x6000139")]
	public bool get_IsDestination() { }

	[Address(RVA = "0xE1AB90", Offset = "0xE1AB90", Length = "0x18")]
	[Token(Token = "0x600013A")]
	public bool get_IsStopped() { }

	[Address(RVA = "0xE1AA84", Offset = "0xE1AA84", Length = "0x44")]
	[Token(Token = "0x6000135")]
	public Vector3 get_PlayerDirection() { }

	[Address(RVA = "0xE1AA5C", Offset = "0xE1AA5C", Length = "0x28")]
	[Token(Token = "0x6000134")]
	public Vector3 get_PlayerPosition() { }

	[Address(RVA = "0xE1AA3C", Offset = "0xE1AA3C", Length = "0x20")]
	[Token(Token = "0x6000133")]
	public Vector3 get_Position() { }

	[Address(RVA = "0xE1ABC4", Offset = "0xE1ABC4", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600013C")]
	public EnemySettings get_Settings() { }

	[Address(RVA = "0xE1ABD4", Offset = "0xE1ABD4", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600013E")]
	public Shelter get_ShelterWithPlayer() { }

	[Address(RVA = "0xE1ABE4", Offset = "0xE1ABE4", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000140")]
	public StateMachine<Enemy> get_StateMachine() { }

	[Address(RVA = "0xE1B030", Offset = "0xE1B030", Length = "0x88")]
	[Token(Token = "0x6000147")]
	public float GetSpeed() { }

	[Address(RVA = "0xE1B1F8", Offset = "0xE1B1F8", Length = "0x18")]
	[Token(Token = "0x600014B")]
	public bool HearsPlayer() { }

	[Address(RVA = "0xE1B16C", Offset = "0xE1B16C", Length = "0x14")]
	[Token(Token = "0x600014A")]
	public bool LookingAtPlayer() { }

	[Address(RVA = "0xE1B210", Offset = "0xE1B210", Length = "0x1DC")]
	[Token(Token = "0x600014C")]
	public void MoveToStartPoint(EnemyStartPoint startPoint) { }

	[Address(RVA = "0xE1B414", Offset = "0xE1B414", Length = "0x60")]
	[IteratorStateMachine(typeof(<PlayScream>d__55))]
	[Token(Token = "0x600014E")]
	private IEnumerator PlayScream() { }

	[Address(RVA = "0xE1B3F4", Offset = "0xE1B3F4", Length = "0x20")]
	[Token(Token = "0x600014D")]
	public void Scream() { }

	[Address(RVA = "0xE1ABA8", Offset = "0xE1ABA8", Length = "0x1C")]
	[Token(Token = "0x600013B")]
	public void set_IsStopped(bool value) { }

	[Address(RVA = "0xE1ABCC", Offset = "0xE1ABCC", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600013D")]
	private void set_Settings(EnemySettings value) { }

	[Address(RVA = "0xE1ABDC", Offset = "0xE1ABDC", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600013F")]
	public void set_ShelterWithPlayer(Shelter value) { }

	[Address(RVA = "0xE1ABEC", Offset = "0xE1ABEC", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000141")]
	public void set_StateMachine(StateMachine<Enemy> value) { }

	[Address(RVA = "0xE1B0B8", Offset = "0xE1B0B8", Length = "0x98")]
	[Token(Token = "0x6000148")]
	public void SetAgentActive(bool isActive) { }

	[Address(RVA = "0xE1B150", Offset = "0xE1B150", Length = "0x1C")]
	[Token(Token = "0x6000149")]
	public void SetAnimatorSpeedControllerActive(bool isActive) { }

	[Address(RVA = "0xE19950", Offset = "0xE19950", Length = "0x6C")]
	[Token(Token = "0x6000145")]
	public void SetDestination(Vector3 target) { }

	[Address(RVA = "0xE1B028", Offset = "0xE1B028", Length = "0x8")]
	[Token(Token = "0x6000144")]
	public void SetSettings(EnemySettings settings) { }

	[Address(RVA = "0xE198B8", Offset = "0xE198B8", Length = "0x98")]
	[Token(Token = "0x6000146")]
	public void SetSpeed(float speed) { }

	[Address(RVA = "0xE1AD58", Offset = "0xE1AD58", Length = "0x2D0")]
	[Token(Token = "0x6000143")]
	private void Update() { }

}

