//Type is in global namespace

[Token(Token = "0x20000AC")]
public class Door : MonoBehaviour, IInteractiveItem, IInteractable, IDoorActions
{
	[CompilerGenerated]
	[Token(Token = "0x20000AD")]
	private sealed class <SetCarve>d__29 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40002FD")]
		private int <>1__state; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40002FE")]
		private object <>2__current; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x40002FF")]
		public Door <>4__this; //Field offset: 0x20

		[Token(Token = "0x1700007E")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[Address(RVA = "0xE2CA5C", Offset = "0xE2CA5C", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x600033C")]
			private get { } //Length: 8
		}

		[Token(Token = "0x1700007F")]
		private override object System.Collections.IEnumerator.Current
		{
			[Address(RVA = "0xE2CA9C", Offset = "0xE2CA9C", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x600033E")]
			private get { } //Length: 8
		}

		[Address(RVA = "0xE2C95C", Offset = "0xE2C95C", Length = "0x28")]
		[DebuggerHidden]
		[Token(Token = "0x6000339")]
		public <SetCarve>d__29(int <>1__state) { }

		[Address(RVA = "0xE2C990", Offset = "0xE2C990", Length = "0xCC")]
		[Token(Token = "0x600033B")]
		private override bool MoveNext() { }

		[Address(RVA = "0xE2CA5C", Offset = "0xE2CA5C", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x600033C")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[Address(RVA = "0xE2CA9C", Offset = "0xE2CA9C", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x600033E")]
		private override object System.Collections.IEnumerator.get_Current() { }

		[Address(RVA = "0xE2CA64", Offset = "0xE2CA64", Length = "0x38")]
		[DebuggerHidden]
		[Token(Token = "0x600033D")]
		private override void System.Collections.IEnumerator.Reset() { }

		[Address(RVA = "0xE2C98C", Offset = "0xE2C98C", Length = "0x4")]
		[DebuggerHidden]
		[Token(Token = "0x600033A")]
		private override void System.IDisposable.Dispose() { }

	}

	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40002F5")]
	private Vector3 _startRotation; //Field offset: 0x20
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x40002F6")]
	private NavMeshObstacle _meshObstacle; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x40002F7")]
	public bool Locked; //Field offset: 0x38
	[FieldOffset(Offset = "0x3C")]
	[Token(Token = "0x40002F8")]
	public DoorMaterial Material; //Field offset: 0x3C
	[CompilerGenerated]
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x40002F9")]
	private float <RotationAngle>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	[FieldOffset(Offset = "0x44")]
	[Token(Token = "0x40002FA")]
	private bool <CanUse>k__BackingField; //Field offset: 0x44
	[CompilerGenerated]
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x40002FB")]
	private GameObject <DoorUser>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x40002FC")]
	private StateMachine<Door> <StateMachine>k__BackingField; //Field offset: 0x50

	[Token(Token = "0x1700007A")]
	public bool CanUse
	{
		[Address(RVA = "0xE2C20C", Offset = "0xE2C20C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000329")]
		 get { } //Length: 8
		[Address(RVA = "0xE2C214", Offset = "0xE2C214", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600032A")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700007C")]
	public GameObject DoorUser
	{
		[Address(RVA = "0xE2C2D0", Offset = "0xE2C2D0", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600032C")]
		 get { } //Length: 8
		[Address(RVA = "0xE2C2D8", Offset = "0xE2C2D8", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600032D")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700007B")]
	public bool IsOpen
	{
		[Address(RVA = "0xE2C21C", Offset = "0xE2C21C", Length = "0xB4")]
		[Token(Token = "0x600032B")]
		 get { } //Length: 180
	}

	[Token(Token = "0x17000079")]
	public float RotationAngle
	{
		[Address(RVA = "0xE2C1FC", Offset = "0xE2C1FC", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000327")]
		 get { } //Length: 8
		[Address(RVA = "0xE2C204", Offset = "0xE2C204", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000328")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700007D")]
	public StateMachine<Door> StateMachine
	{
		[Address(RVA = "0xE2C2E0", Offset = "0xE2C2E0", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600032E")]
		 get { } //Length: 8
		[Address(RVA = "0xE2C2E8", Offset = "0xE2C2E8", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600032F")]
		 set { } //Length: 8
	}

	[Address(RVA = "0xE2C984", Offset = "0xE2C984", Length = "0x8")]
	[Token(Token = "0x6000338")]
	public Door() { }

	[Address(RVA = "0xE2C20C", Offset = "0xE2C20C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000329")]
	public bool get_CanUse() { }

	[Address(RVA = "0xE2C2D0", Offset = "0xE2C2D0", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600032C")]
	public GameObject get_DoorUser() { }

	[Address(RVA = "0xE2C21C", Offset = "0xE2C21C", Length = "0xB4")]
	[Token(Token = "0x600032B")]
	public bool get_IsOpen() { }

	[Address(RVA = "0xE2C1FC", Offset = "0xE2C1FC", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000327")]
	public float get_RotationAngle() { }

	[Address(RVA = "0xE2C2E0", Offset = "0xE2C2E0", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600032E")]
	public StateMachine<Door> get_StateMachine() { }

	[Address(RVA = "0xE2C450", Offset = "0xE2C450", Length = "0x1AC")]
	[Token(Token = "0x6000331")]
	public override void Operate() { }

	[Address(RVA = "0xE2C65C", Offset = "0xE2C65C", Length = "0x98")]
	[Token(Token = "0x6000332")]
	public void Operate(Enemy enemy) { }

	[Address(RVA = "0xE2C7E8", Offset = "0xE2C7E8", Length = "0xEC")]
	[Token(Token = "0x6000335")]
	public void PlayCloseSound() { }

	[Address(RVA = "0xE2C6FC", Offset = "0xE2C6FC", Length = "0xEC")]
	[Token(Token = "0x6000334")]
	public void PlayOpenSound() { }

	[Address(RVA = "0xE2C8D4", Offset = "0xE2C8D4", Length = "0x88")]
	[Token(Token = "0x6000336")]
	public void ResetState() { }

	[Address(RVA = "0xE2C214", Offset = "0xE2C214", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600032A")]
	public void set_CanUse(bool value) { }

	[Address(RVA = "0xE2C2D8", Offset = "0xE2C2D8", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600032D")]
	public void set_DoorUser(GameObject value) { }

	[Address(RVA = "0xE2C204", Offset = "0xE2C204", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000328")]
	public void set_RotationAngle(float value) { }

	[Address(RVA = "0xE2C2E8", Offset = "0xE2C2E8", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600032F")]
	public void set_StateMachine(StateMachine<Door> value) { }

	[Address(RVA = "0xE2C5FC", Offset = "0xE2C5FC", Length = "0x60")]
	[IteratorStateMachine(typeof(<SetCarve>d__29))]
	[Token(Token = "0x6000337")]
	private IEnumerator SetCarve() { }

	[Address(RVA = "0xE2C2F0", Offset = "0xE2C2F0", Length = "0xFC")]
	[Token(Token = "0x6000330")]
	private void Start() { }

	[Address(RVA = "0xE2C6F4", Offset = "0xE2C6F4", Length = "0x8")]
	[Token(Token = "0x6000333")]
	public override void Unlock() { }

}

