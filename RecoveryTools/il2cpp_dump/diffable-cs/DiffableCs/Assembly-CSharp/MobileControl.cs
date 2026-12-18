//Type is in global namespace

[Token(Token = "0x2000185")]
public class MobileControl : MonoBehaviour
{
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000662")]
	public GameObject sitButton; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000663")]
	public GameObject handButton; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000664")]
	public GameObject joystickWalk; //Field offset: 0x30

	[Address(RVA = "0xE53EEC", Offset = "0xE53EEC", Length = "0x8")]
	[Token(Token = "0x6000771")]
	public MobileControl() { }

	[Address(RVA = "0xE53E30", Offset = "0xE53E30", Length = "0x24")]
	[Token(Token = "0x600076E")]
	public void Close() { }

	[Address(RVA = "0xE53E54", Offset = "0xE53E54", Length = "0x4C")]
	[Token(Token = "0x600076F")]
	public void OnEnterShelter() { }

	[Address(RVA = "0xE53EA0", Offset = "0xE53EA0", Length = "0x4C")]
	[Token(Token = "0x6000770")]
	public void OnExitShelter() { }

	[Address(RVA = "0xE53E0C", Offset = "0xE53E0C", Length = "0x24")]
	[Token(Token = "0x600076D")]
	public void Open() { }

}

