//Type is in global namespace

[Token(Token = "0x2000010")]
public class BattleController : MonoBehaviour
{
	[CompilerGenerated]
	[Token(Token = "0x2000012")]
	private sealed class <>c
	{
		[Token(Token = "0x4000058")]
		public static readonly <>c <>9; //Field offset: 0x0
		[Token(Token = "0x4000059")]
		public static Func<GameObject, String> <>9__15_0; //Field offset: 0x8

		[Address(RVA = "0xE101AC", Offset = "0xE101AC", Length = "0x5C")]
		[Token(Token = "0x600004E")]
		private static <>c() { }

		[Address(RVA = "0xE10208", Offset = "0xE10208", Length = "0x8")]
		[Token(Token = "0x600004F")]
		public <>c() { }

		[Address(RVA = "0xE10210", Offset = "0xE10210", Length = "0x18")]
		[Token(Token = "0x6000050")]
		internal string <StartBattle>b__15_0(GameObject x) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x2000013")]
	private sealed class <ProjectorFollowClown>d__23 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400005A")]
		private int <>1__state; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400005B")]
		private object <>2__current; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x400005C")]
		public BattleController <>4__this; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x400005D")]
		public Enemy enemy; //Field offset: 0x28

		[Token(Token = "0x1700000E")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[Address(RVA = "0xE104F8", Offset = "0xE104F8", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x6000054")]
			private get { } //Length: 8
		}

		[Token(Token = "0x1700000F")]
		private override object System.Collections.IEnumerator.Current
		{
			[Address(RVA = "0xE10538", Offset = "0xE10538", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x6000056")]
			private get { } //Length: 8
		}

		[Address(RVA = "0xE0FDE4", Offset = "0xE0FDE4", Length = "0x28")]
		[DebuggerHidden]
		[Token(Token = "0x6000051")]
		public <ProjectorFollowClown>d__23(int <>1__state) { }

		[Address(RVA = "0xE1022C", Offset = "0xE1022C", Length = "0x24C")]
		[Token(Token = "0x6000053")]
		private override bool MoveNext() { }

		[Address(RVA = "0xE104F8", Offset = "0xE104F8", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x6000054")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[Address(RVA = "0xE10538", Offset = "0xE10538", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x6000056")]
		private override object System.Collections.IEnumerator.get_Current() { }

		[Address(RVA = "0xE10500", Offset = "0xE10500", Length = "0x38")]
		[DebuggerHidden]
		[Token(Token = "0x6000055")]
		private override void System.Collections.IEnumerator.Reset() { }

		[Address(RVA = "0xE10228", Offset = "0xE10228", Length = "0x4")]
		[DebuggerHidden]
		[Token(Token = "0x6000052")]
		private override void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	[Token(Token = "0x2000014")]
	private sealed class <StartDarkBattle>d__16 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400005E")]
		private int <>1__state; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400005F")]
		private object <>2__current; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000060")]
		public BattleController <>4__this; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000061")]
		private int <counter>5__2; //Field offset: 0x28
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4000062")]
		private Enemy <enemy>5__3; //Field offset: 0x30

		[Token(Token = "0x17000010")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[Address(RVA = "0xE1088C", Offset = "0xE1088C", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x600005A")]
			private get { } //Length: 8
		}

		[Token(Token = "0x17000011")]
		private override object System.Collections.IEnumerator.Current
		{
			[Address(RVA = "0xE108CC", Offset = "0xE108CC", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x600005C")]
			private get { } //Length: 8
		}

		[Address(RVA = "0xE0F794", Offset = "0xE0F794", Length = "0x28")]
		[DebuggerHidden]
		[Token(Token = "0x6000057")]
		public <StartDarkBattle>d__16(int <>1__state) { }

		[Address(RVA = "0xE10544", Offset = "0xE10544", Length = "0x2E4")]
		[Token(Token = "0x6000059")]
		private override bool MoveNext() { }

		[Address(RVA = "0xE1088C", Offset = "0xE1088C", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x600005A")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[Address(RVA = "0xE108CC", Offset = "0xE108CC", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x600005C")]
		private override object System.Collections.IEnumerator.get_Current() { }

		[Address(RVA = "0xE10894", Offset = "0xE10894", Length = "0x38")]
		[DebuggerHidden]
		[Token(Token = "0x600005B")]
		private override void System.Collections.IEnumerator.Reset() { }

		[Address(RVA = "0xE10540", Offset = "0xE10540", Length = "0x4")]
		[DebuggerHidden]
		[Token(Token = "0x6000058")]
		private override void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	[Token(Token = "0x2000015")]
	private sealed class <StartHunting>d__17 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000063")]
		private int <>1__state; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000064")]
		private object <>2__current; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000065")]
		public BattleController <>4__this; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000066")]
		private Enemy <enemy>5__2; //Field offset: 0x28

		[Token(Token = "0x17000012")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[Address(RVA = "0xE10B60", Offset = "0xE10B60", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x6000060")]
			private get { } //Length: 8
		}

		[Token(Token = "0x17000013")]
		private override object System.Collections.IEnumerator.Current
		{
			[Address(RVA = "0xE10BA0", Offset = "0xE10BA0", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x6000062")]
			private get { } //Length: 8
		}

		[Address(RVA = "0xE0F81C", Offset = "0xE0F81C", Length = "0x28")]
		[DebuggerHidden]
		[Token(Token = "0x600005D")]
		public <StartHunting>d__17(int <>1__state) { }

		[Address(RVA = "0xE108D8", Offset = "0xE108D8", Length = "0x224")]
		[Token(Token = "0x600005F")]
		private override bool MoveNext() { }

		[Address(RVA = "0xE10B60", Offset = "0xE10B60", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x6000060")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[Address(RVA = "0xE10BA0", Offset = "0xE10BA0", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x6000062")]
		private override object System.Collections.IEnumerator.get_Current() { }

		[Address(RVA = "0xE10B68", Offset = "0xE10B68", Length = "0x38")]
		[DebuggerHidden]
		[Token(Token = "0x6000061")]
		private override void System.Collections.IEnumerator.Reset() { }

		[Address(RVA = "0xE108D4", Offset = "0xE108D4", Length = "0x4")]
		[DebuggerHidden]
		[Token(Token = "0x600005E")]
		private override void System.IDisposable.Dispose() { }

	}

	[Token(Token = "0x2000011")]
	private class PatrolPoint
	{
		[CompilerGenerated]
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000056")]
		private GameObject <Point>k__BackingField; //Field offset: 0x10
		[CompilerGenerated]
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000057")]
		private float <DistanceToPlayer>k__BackingField; //Field offset: 0x18

		[Token(Token = "0x1700000D")]
		public float DistanceToPlayer
		{
			[Address(RVA = "0xE1019C", Offset = "0xE1019C", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x600004B")]
			 get { } //Length: 8
			[Address(RVA = "0xE101A4", Offset = "0xE101A4", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x600004C")]
			 set { } //Length: 8
		}

		[Token(Token = "0x1700000C")]
		public GameObject Point
		{
			[Address(RVA = "0xE1018C", Offset = "0xE1018C", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x6000049")]
			 get { } //Length: 8
			[Address(RVA = "0xE10194", Offset = "0xE10194", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x600004A")]
			 set { } //Length: 8
		}

		[Address(RVA = "0xE0FAC4", Offset = "0xE0FAC4", Length = "0x8")]
		[Token(Token = "0x600004D")]
		public PatrolPoint() { }

		[Address(RVA = "0xE1019C", Offset = "0xE1019C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600004B")]
		public float get_DistanceToPlayer() { }

		[Address(RVA = "0xE1018C", Offset = "0xE1018C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000049")]
		public GameObject get_Point() { }

		[Address(RVA = "0xE101A4", Offset = "0xE101A4", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600004C")]
		public void set_DistanceToPlayer(float value) { }

		[Address(RVA = "0xE10194", Offset = "0xE10194", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600004A")]
		public void set_Point(GameObject value) { }

	}

	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000047")]
	private GameObject[] _patrolPoints; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000048")]
	private bool _isQuitting; //Field offset: 0x28
	[FieldOffset(Offset = "0x29")]
	[Token(Token = "0x4000049")]
	private bool _isDarkBattle; //Field offset: 0x29
	[FieldOffset(Offset = "0x2C")]
	[Token(Token = "0x400004A")]
	private int _tentLife; //Field offset: 0x2C
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x400004B")]
	private int _countAttacksInDark; //Field offset: 0x30
	[FieldOffset(Offset = "0x34")]
	[Token(Token = "0x400004C")]
	private float _timeAttackInLight; //Field offset: 0x34
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x400004D")]
	private float _timeWaitInDark; //Field offset: 0x38
	[FieldOffset(Offset = "0x3C")]
	[Token(Token = "0x400004E")]
	private int _darkBattleCount; //Field offset: 0x3C
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x400004F")]
	private float _minDistanceToPlayer; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4000050")]
	public GameObject tentBright; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4000051")]
	public GameObject tentDark; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x4000052")]
	public CageTrigger cageTrigger1; //Field offset: 0x58
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x4000053")]
	public CageTrigger cageTrigger2; //Field offset: 0x60
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x4000054")]
	public GameObject projector; //Field offset: 0x68
	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x4000055")]
	public Color32[] projectorColors; //Field offset: 0x70

	[Address(RVA = "0xE10148", Offset = "0xE10148", Length = "0x24")]
	[Token(Token = "0x6000047")]
	public BattleController() { }

	[Address(RVA = "0xE1016C", Offset = "0xE1016C", Length = "0x20")]
	[CompilerGenerated]
	[Token(Token = "0x6000048")]
	private bool <GetRandomPoint>b__18_0(PatrolPoint x) { }

	[Address(RVA = "0xE0FACC", Offset = "0xE0FACC", Length = "0x12C")]
	[Token(Token = "0x600003F")]
	private void ChangeTent() { }

	[Address(RVA = "0xE0FBF8", Offset = "0xE0FBF8", Length = "0x108")]
	[Token(Token = "0x6000040")]
	private Enemy CreateClown() { }

	[Address(RVA = "0xE0F844", Offset = "0xE0F844", Length = "0x280")]
	[Token(Token = "0x600003E")]
	private GameObject GetRandomPoint(Vector3 playerPosition) { }

	[Address(RVA = "0xE0FE0C", Offset = "0xE0FE0C", Length = "0xC")]
	[Token(Token = "0x6000043")]
	private void OnApplicationQuit() { }

	[Address(RVA = "0xE0FF88", Offset = "0xE0FF88", Length = "0x188")]
	[Token(Token = "0x6000045")]
	private void OnDisable() { }

	[Address(RVA = "0xE0FE18", Offset = "0xE0FE18", Length = "0x170")]
	[Token(Token = "0x6000044")]
	private void OnEnable() { }

	[Address(RVA = "0xE10110", Offset = "0xE10110", Length = "0x38")]
	[Token(Token = "0x6000046")]
	private void OnTentAttack() { }

	[Address(RVA = "0xE0FD78", Offset = "0xE0FD78", Length = "0x6C")]
	[IteratorStateMachine(typeof(<ProjectorFollowClown>d__23))]
	[Token(Token = "0x6000042")]
	private IEnumerator ProjectorFollowClown(Enemy enemy) { }

	[Address(RVA = "0xE0FD00", Offset = "0xE0FD00", Length = "0x78")]
	[Token(Token = "0x6000041")]
	private void SetLightProbe(GameObject gameObject, LightProbeUsage lightProbe) { }

	[Address(RVA = "0xE0F548", Offset = "0xE0F548", Length = "0x1EC")]
	[Token(Token = "0x600003B")]
	public void StartBattle() { }

	[Address(RVA = "0xE0F734", Offset = "0xE0F734", Length = "0x60")]
	[IteratorStateMachine(typeof(<StartDarkBattle>d__16))]
	[Token(Token = "0x600003C")]
	private IEnumerator StartDarkBattle() { }

	[Address(RVA = "0xE0F7BC", Offset = "0xE0F7BC", Length = "0x60")]
	[IteratorStateMachine(typeof(<StartHunting>d__17))]
	[Token(Token = "0x600003D")]
	private IEnumerator StartHunting() { }

}

