//Type is in global namespace

[Token(Token = "0x2000119")]
public class EnterBasement : MonoBehaviour
{
	[CompilerGenerated]
	[Token(Token = "0x200011A")]
	private sealed class <>c__DisplayClass9_0
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000519")]
		public bool isActive; //Field offset: 0x10

		[Address(RVA = "0xE3ECDC", Offset = "0xE3ECDC", Length = "0x8")]
		[Token(Token = "0x600057B")]
		public <>c__DisplayClass9_0() { }

		[Address(RVA = "0xE3ECEC", Offset = "0xE3ECEC", Length = "0x40")]
		[Token(Token = "0x600057C")]
		internal bool <SetActiveForChildren>b__0(SphereCollider x) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x200011B")]
	private sealed class <PlayerEnterInBasement>d__8 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400051A")]
		private int <>1__state; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400051B")]
		private object <>2__current; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x400051C")]
		public EnterBasement <>4__this; //Field offset: 0x20

		[Token(Token = "0x170000E9")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[Address(RVA = "0xE3EEEC", Offset = "0xE3EEEC", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x6000580")]
			private get { } //Length: 8
		}

		[Token(Token = "0x170000EA")]
		private override object System.Collections.IEnumerator.Current
		{
			[Address(RVA = "0xE3EF2C", Offset = "0xE3EF2C", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x6000582")]
			private get { } //Length: 8
		}

		[Address(RVA = "0xE3ECB4", Offset = "0xE3ECB4", Length = "0x28")]
		[DebuggerHidden]
		[Token(Token = "0x600057D")]
		public <PlayerEnterInBasement>d__8(int <>1__state) { }

		[Address(RVA = "0xE3ED30", Offset = "0xE3ED30", Length = "0x1BC")]
		[Token(Token = "0x600057F")]
		private override bool MoveNext() { }

		[Address(RVA = "0xE3EEEC", Offset = "0xE3EEEC", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x6000580")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[Address(RVA = "0xE3EF2C", Offset = "0xE3EF2C", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x6000582")]
		private override object System.Collections.IEnumerator.get_Current() { }

		[Address(RVA = "0xE3EEF4", Offset = "0xE3EEF4", Length = "0x38")]
		[DebuggerHidden]
		[Token(Token = "0x6000581")]
		private override void System.Collections.IEnumerator.Reset() { }

		[Address(RVA = "0xE3ED2C", Offset = "0xE3ED2C", Length = "0x4")]
		[DebuggerHidden]
		[Token(Token = "0x600057E")]
		private override void System.IDisposable.Dispose() { }

	}

	[Token(Token = "0x4000514")]
	public static SphereCollider[] PointsFirstFloor; //Field offset: 0x0
	[Token(Token = "0x4000515")]
	public static SphereCollider[] PointsBasement; //Field offset: 0x8
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000513")]
	private bool _isChange; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000516")]
	public GameObject pointsFirstFloor; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000517")]
	public GameObject pointsBasement; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000518")]
	public bool isAutomat; //Field offset: 0x38

	[Address(RVA = "0xE3ECE4", Offset = "0xE3ECE4", Length = "0x8")]
	[Token(Token = "0x600057A")]
	public EnterBasement() { }

	[Address(RVA = "0xE3EAB8", Offset = "0xE3EAB8", Length = "0x19C")]
	[Token(Token = "0x6000577")]
	private void OnTriggerEnter(Collider other) { }

	[Address(RVA = "0xE3EC54", Offset = "0xE3EC54", Length = "0x60")]
	[IteratorStateMachine(typeof(<PlayerEnterInBasement>d__8))]
	[Token(Token = "0x6000578")]
	private IEnumerator PlayerEnterInBasement() { }

	[Address(RVA = "0xE3E988", Offset = "0xE3E988", Length = "0x130")]
	[Token(Token = "0x6000579")]
	private void SetActiveForChildren(SphereCollider[] sphereColliders, bool isActive) { }

	[Address(RVA = "0xE3E8C4", Offset = "0xE3E8C4", Length = "0xC4")]
	[Token(Token = "0x6000576")]
	private void Start() { }

}

