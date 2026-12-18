//Type is in global namespace

[Token(Token = "0x20000C9")]
public class CameraShelter : MonoBehaviour
{
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000350")]
	private bool _isQuitting; //Field offset: 0x20
	[FieldOffset(Offset = "0x21")]
	[Token(Token = "0x4000351")]
	public bool useVerticalRotation; //Field offset: 0x21
	[FieldOffset(Offset = "0x24")]
	[Token(Token = "0x4000352")]
	public float minimumVer; //Field offset: 0x24
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000353")]
	public float maximumVer; //Field offset: 0x28
	[FieldOffset(Offset = "0x2C")]
	[Token(Token = "0x4000354")]
	public bool useHorizontalLimit; //Field offset: 0x2C
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000355")]
	public float minimumHor; //Field offset: 0x30
	[FieldOffset(Offset = "0x34")]
	[Token(Token = "0x4000356")]
	public float maximumHor; //Field offset: 0x34
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000357")]
	public float sensitivityHor; //Field offset: 0x38

	[Address(RVA = "0xE30CDC", Offset = "0xE30CDC", Length = "0x2C")]
	[Token(Token = "0x60003BC")]
	public CameraShelter() { }

	[Address(RVA = "0xE3091C", Offset = "0xE3091C", Length = "0xC")]
	[Token(Token = "0x60003B8")]
	private void OnApplicationQuit() { }

	[Address(RVA = "0xE30BC0", Offset = "0xE30BC0", Length = "0x11C")]
	[Token(Token = "0x60003BB")]
	private void OnCameraRotation(PlayerRotationEventParam eventParam) { }

	[Address(RVA = "0xE30A68", Offset = "0xE30A68", Length = "0x158")]
	[Token(Token = "0x60003BA")]
	private void OnDisable() { }

	[Address(RVA = "0xE30928", Offset = "0xE30928", Length = "0x140")]
	[Token(Token = "0x60003B9")]
	private void OnEnable() { }

}

