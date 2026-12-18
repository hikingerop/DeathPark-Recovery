//Type is in global namespace

[Token(Token = "0x2000200")]
public class LoadingMenu : MonoBehaviour
{
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400082C")]
	public Transform LoadingIcon; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x400082D")]
	public float iconRotationSpeed; //Field offset: 0x28

	[Address(RVA = "0xE7A320", Offset = "0xE7A320", Length = "0x10")]
	[Token(Token = "0x6000AA4")]
	public LoadingMenu() { }

	[Address(RVA = "0xE7A2C8", Offset = "0xE7A2C8", Length = "0x58")]
	[Token(Token = "0x6000AA3")]
	private void AllowSceneActivation() { }

	[Address(RVA = "0xE79FD0", Offset = "0xE79FD0", Length = "0x150")]
	[Token(Token = "0x6000AA1")]
	private void Start() { }

	[Address(RVA = "0xE7A120", Offset = "0xE7A120", Length = "0x1A8")]
	[Token(Token = "0x6000AA2")]
	private void Update() { }

}

