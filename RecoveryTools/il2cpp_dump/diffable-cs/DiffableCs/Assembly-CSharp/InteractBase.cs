//Type is in global namespace

[Token(Token = "0x2000177")]
public abstract class InteractBase : MonoBehaviour
{
	[CompilerGenerated]
	[Token(Token = "0x2000178")]
	private sealed class <>c
	{
		[Token(Token = "0x4000649")]
		public static readonly <>c <>9; //Field offset: 0x0
		[Token(Token = "0x400064A")]
		public static Func<Boolean, Boolean> <>9__9_0; //Field offset: 0x8

		[Address(RVA = "0xE526E8", Offset = "0xE526E8", Length = "0x5C")]
		[Token(Token = "0x600073E")]
		private static <>c() { }

		[Address(RVA = "0xE52744", Offset = "0xE52744", Length = "0x8")]
		[Token(Token = "0x600073F")]
		public <>c() { }

		[Address(RVA = "0xE5274C", Offset = "0xE5274C", Length = "0xC")]
		[Token(Token = "0x6000740")]
		internal bool <CheckApplyingObject>b__9_0(bool x) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x2000179")]
	private sealed class <>c__DisplayClass16_0
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400064B")]
		public InventoryCell itemCell; //Field offset: 0x10

		[Address(RVA = "0xE52580", Offset = "0xE52580", Length = "0x8")]
		[Token(Token = "0x6000741")]
		public <>c__DisplayClass16_0() { }

		[Address(RVA = "0xE52758", Offset = "0xE52758", Length = "0x2C")]
		[Token(Token = "0x6000742")]
		internal bool <Interact>b__0(InventoryCell x) { }

	}

	[Token(Token = "0x4000647")]
	public static string selectedObject; //Field offset: 0x0
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000645")]
	private bool _isQuitting; //Field offset: 0x20
	[FieldOffset(Offset = "0x24")]
	[Token(Token = "0x4000646")]
	public float maxDistanceToInteract; //Field offset: 0x24
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000648")]
	public string internalObject; //Field offset: 0x28

	[Token(Token = "0x1700013A")]
	private Player Player
	{
		[Address(RVA = "0xE50CB0", Offset = "0xE50CB0", Length = "0x58")]
		[Token(Token = "0x6000730")]
		private get { } //Length: 88
	}

	[Address(RVA = "0xE526D8", Offset = "0xE526D8", Length = "0x10")]
	[Token(Token = "0x600073D")]
	protected InteractBase() { }

	[Address(RVA = "0xE51168", Offset = "0xE51168", Length = "0x3B0")]
	[Token(Token = "0x6000734")]
	private void CheckApplyingObject(Collider collider) { }

	[Address(RVA = "0xE5174C", Offset = "0xE5174C", Length = "0x258")]
	[Token(Token = "0x6000736")]
	private void CheckChangeLevel(Collider collider) { }

	[Address(RVA = "0xE50D8C", Offset = "0xE50D8C", Length = "0xA8")]
	[Token(Token = "0x6000732")]
	private void CheckInteract() { }

	[Address(RVA = "0xE50E34", Offset = "0xE50E34", Length = "0x334")]
	[Token(Token = "0x6000733")]
	private void CheckInteractableObject(Collider collider) { }

	[Address(RVA = "0xE519A4", Offset = "0xE519A4", Length = "0x290")]
	[Token(Token = "0x6000737")]
	private void CheckSaveAutomat(Collider collider) { }

	[Address(RVA = "0xE51518", Offset = "0xE51518", Length = "0x234")]
	[Token(Token = "0x6000735")]
	private void CheckShelter(Collider collider) { }

	[Address(RVA = "0xE50CB0", Offset = "0xE50CB0", Length = "0x58")]
	[Token(Token = "0x6000730")]
	private Player get_Player() { }

	[Token(Token = "0x600073C")]
	protected abstract RaycastHit GetRaycastHit() { }

	[Address(RVA = "0xE52158", Offset = "0xE52158", Length = "0x428")]
	[Token(Token = "0x600073B")]
	protected void Interact() { }

	[Address(RVA = "0xE51E00", Offset = "0xE51E00", Length = "0xC")]
	[Token(Token = "0x6000738")]
	private void OnApplicationQuit() { }

	[Address(RVA = "0xE51F34", Offset = "0xE51F34", Length = "0x140")]
	[Token(Token = "0x600073A")]
	private void OnDisable() { }

	[Address(RVA = "0xE51E0C", Offset = "0xE51E0C", Length = "0x128")]
	[Token(Token = "0x6000739")]
	private void OnEnable() { }

	[Address(RVA = "0xE50D08", Offset = "0xE50D08", Length = "0x84")]
	[Token(Token = "0x6000731")]
	private void Update() { }

}

