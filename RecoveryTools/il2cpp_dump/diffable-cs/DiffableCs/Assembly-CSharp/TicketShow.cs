//Type is in global namespace

[Token(Token = "0x2000257")]
public class TicketShow : MonoBehaviour
{
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000956")]
	public PlayableDirector director; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000957")]
	public GameObject CamTicketShow; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000958")]
	public GameObject ticket; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000959")]
	private GameObject _player; //Field offset: 0x38

	[Address(RVA = "0xE85770", Offset = "0xE85770", Length = "0x8")]
	[Token(Token = "0x6000C38")]
	public TicketShow() { }

	[Address(RVA = "0xE85694", Offset = "0xE85694", Length = "0xDC")]
	[Token(Token = "0x6000C37")]
	private void CutsceneStopped(PlayableDirector obj) { }

	[Address(RVA = "0xE85560", Offset = "0xE85560", Length = "0x134")]
	[Token(Token = "0x6000C36")]
	private void OnTriggerEnter(Collider other) { }

	[Address(RVA = "0xE854D0", Offset = "0xE854D0", Length = "0x90")]
	[Token(Token = "0x6000C35")]
	private void Start() { }

}

