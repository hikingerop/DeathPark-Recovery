namespace Systems.RoomSystem;

[RequireComponent(typeof(Collider))]
[Token(Token = "0x20002A6")]
public class RoomTrigger : MonoBehaviour
{
	[CompilerGenerated]
	[Token(Token = "0x20002A7")]
	private sealed class <>c
	{
		[Token(Token = "0x4000AEA")]
		public static readonly <>c <>9; //Field offset: 0x0
		[Token(Token = "0x4000AEB")]
		public static Action <>9__15_0; //Field offset: 0x8

		[Address(RVA = "0xE9B2E0", Offset = "0xE9B2E0", Length = "0x5C")]
		[Token(Token = "0x6000E94")]
		private static <>c() { }

		[Address(RVA = "0xE9B33C", Offset = "0xE9B33C", Length = "0x8")]
		[Token(Token = "0x6000E95")]
		public <>c() { }

		[Address(RVA = "0xE9B344", Offset = "0xE9B344", Length = "0x4")]
		[Token(Token = "0x6000E96")]
		internal void <.ctor>b__15_0() { }

	}

	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	[Token(Token = "0x4000AE5")]
	private bool isGeneral; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	[Token(Token = "0x4000AE6")]
	private GameObject[] hiddenObjects; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000AE7")]
	private int triggers; //Field offset: 0x30
	[FieldOffset(Offset = "0x34")]
	[Token(Token = "0x4000AE8")]
	private int playerEnterCount; //Field offset: 0x34
	[CompilerGenerated]
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000AE9")]
	private Action onStateChanged; //Field offset: 0x38

	[Token(Token = "0x1400000B")]
	public event Action onStateChanged
	{
		[Address(RVA = "0xE9A978", Offset = "0xE9A978", Length = "0x9C")]
		[CompilerGenerated]
		[Token(Token = "0x6000E8D")]
		 add { } //Length: 156
		[Address(RVA = "0xE9AFDC", Offset = "0xE9AFDC", Length = "0x9C")]
		[CompilerGenerated]
		[Token(Token = "0x6000E8E")]
		 remove { } //Length: 156
	}

	[Token(Token = "0x170002B8")]
	public bool HasPlayer
	{
		[Address(RVA = "0xE9AC98", Offset = "0xE9AC98", Length = "0x10")]
		[Token(Token = "0x6000E8B")]
		 get { } //Length: 16
	}

	[Token(Token = "0x170002B9")]
	public bool IsGeneral
	{
		[Address(RVA = "0xE9AFD4", Offset = "0xE9AFD4", Length = "0x8")]
		[Token(Token = "0x6000E8C")]
		 get { } //Length: 8
	}

	[Address(RVA = "0xE9B1FC", Offset = "0xE9B1FC", Length = "0xE4")]
	[Token(Token = "0x6000E93")]
	public RoomTrigger() { }

	[Address(RVA = "0xE9A978", Offset = "0xE9A978", Length = "0x9C")]
	[CompilerGenerated]
	[Token(Token = "0x6000E8D")]
	public void add_onStateChanged(Action value) { }

	[Address(RVA = "0xE9AC98", Offset = "0xE9AC98", Length = "0x10")]
	[Token(Token = "0x6000E8B")]
	public bool get_HasPlayer() { }

	[Address(RVA = "0xE9AFD4", Offset = "0xE9AFD4", Length = "0x8")]
	[Token(Token = "0x6000E8C")]
	public bool get_IsGeneral() { }

	[Address(RVA = "0xE9B1F4", Offset = "0xE9B1F4", Length = "0x8")]
	[Token(Token = "0x6000E92")]
	public GameObject[] GetObjects() { }

	[Address(RVA = "0xE9B0D4", Offset = "0xE9B0D4", Length = "0x94")]
	[Token(Token = "0x6000E90")]
	private void OnTriggerEnter(Collider other) { }

	[Address(RVA = "0xE9B168", Offset = "0xE9B168", Length = "0x8C")]
	[Token(Token = "0x6000E91")]
	private void OnTriggerExit(Collider other) { }

	[Address(RVA = "0xE9AFDC", Offset = "0xE9AFDC", Length = "0x9C")]
	[CompilerGenerated]
	[Token(Token = "0x6000E8E")]
	public void remove_onStateChanged(Action value) { }

	[Address(RVA = "0xE9B078", Offset = "0xE9B078", Length = "0x5C")]
	[Token(Token = "0x6000E8F")]
	private void Start() { }

}

