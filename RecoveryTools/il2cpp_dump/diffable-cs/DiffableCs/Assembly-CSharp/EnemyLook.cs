//Type is in global namespace

[Token(Token = "0x200004F")]
public class EnemyLook : MonoBehaviour
{
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40001AE")]
	private Enemy _enemy; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40001AF")]
	private int _lookRays; //Field offset: 0x28
	[FieldOffset(Offset = "0x2C")]
	[Token(Token = "0x40001B0")]
	public float deltaRayH; //Field offset: 0x2C
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x40001B1")]
	public float deltaRayV; //Field offset: 0x30
	[FieldOffset(Offset = "0x34")]
	[Token(Token = "0x40001B2")]
	public float deltaRayY; //Field offset: 0x34
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x40001B3")]
	public Vector3 offsetLook; //Field offset: 0x38

	[Address(RVA = "0xE1C120", Offset = "0xE1C120", Length = "0x20")]
	[Token(Token = "0x600016E")]
	public EnemyLook() { }

	[Address(RVA = "0xE1BA70", Offset = "0xE1BA70", Length = "0x44")]
	[Token(Token = "0x6000168")]
	private float GetEnemyLookDistance() { }

	[Address(RVA = "0xE1BEEC", Offset = "0xE1BEEC", Length = "0x234")]
	[Token(Token = "0x600016D")]
	private bool GetRaycast(Vector3 dir) { }

	[Address(RVA = "0xE1B180", Offset = "0xE1B180", Length = "0x78")]
	[Token(Token = "0x6000167")]
	public bool LookingAtPlayer() { }

	[Address(RVA = "0xE1BAB4", Offset = "0xE1BAB4", Length = "0x198")]
	[Token(Token = "0x6000169")]
	private bool PlayerInLookAngle() { }

	[Address(RVA = "0xE1BC4C", Offset = "0xE1BC4C", Length = "0x30")]
	[Token(Token = "0x600016A")]
	private bool RayToScan() { }

	[Address(RVA = "0xE1BC7C", Offset = "0xE1BC7C", Length = "0x164")]
	[Token(Token = "0x600016B")]
	private bool RayToScanHorizontal() { }

	[Address(RVA = "0xE1BDE0", Offset = "0xE1BDE0", Length = "0x10C")]
	[Token(Token = "0x600016C")]
	private bool RayToScanVertical() { }

	[Address(RVA = "0xE1BA10", Offset = "0xE1BA10", Length = "0x60")]
	[Token(Token = "0x6000166")]
	private void Start() { }

}

