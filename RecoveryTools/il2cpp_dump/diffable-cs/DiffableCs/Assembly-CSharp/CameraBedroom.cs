//Type is in global namespace

[Token(Token = "0x200003C")]
public class CameraBedroom : MonoBehaviour
{
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000167")]
	private bool _isQuitting; //Field offset: 0x20

	[Address(RVA = "0xE17FE8", Offset = "0xE17FE8", Length = "0x8")]
	[Token(Token = "0x60000FA")]
	public CameraBedroom() { }

	[Address(RVA = "0xE17C08", Offset = "0xE17C08", Length = "0xC")]
	[Token(Token = "0x60000F6")]
	private void OnApplicationQuit() { }

	[Address(RVA = "0xE17D54", Offset = "0xE17D54", Length = "0x158")]
	[Token(Token = "0x60000F8")]
	private void OnDisable() { }

	[Address(RVA = "0xE17C14", Offset = "0xE17C14", Length = "0x140")]
	[Token(Token = "0x60000F7")]
	private void OnEnable() { }

	[Address(RVA = "0xE17EAC", Offset = "0xE17EAC", Length = "0x13C")]
	[Token(Token = "0x60000F9")]
	private void OnRealtimeLight(bool lightOn) { }

}

