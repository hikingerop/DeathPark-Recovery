//Type is in global namespace

[Token(Token = "0x200003E")]
public class CameraPostProcessing : MonoBehaviour
{
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000168")]
	private bool _isQuitting; //Field offset: 0x20

	[Address(RVA = "0xE18650", Offset = "0xE18650", Length = "0x8")]
	[Token(Token = "0x6000101")]
	public CameraPostProcessing() { }

	[Address(RVA = "0xE18124", Offset = "0xE18124", Length = "0xC")]
	[Token(Token = "0x60000FD")]
	private void OnApplicationQuit() { }

	[Address(RVA = "0xE1850C", Offset = "0xE1850C", Length = "0x144")]
	[Token(Token = "0x60000FF")]
	private void OnDisable() { }

	[Address(RVA = "0xE18130", Offset = "0xE18130", Length = "0x134")]
	[Token(Token = "0x60000FE")]
	private void OnEnable() { }

	[Address(RVA = "0xE18264", Offset = "0xE18264", Length = "0x2A8")]
	[Token(Token = "0x6000100")]
	private void OnUpdatePostProcess() { }

}

