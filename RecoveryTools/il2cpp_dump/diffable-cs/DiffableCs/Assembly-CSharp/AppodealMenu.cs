//Type is in global namespace

[Token(Token = "0x20001E9")]
public class AppodealMenu : MonoBehaviour
{
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40007B4")]
	public GameObject NextMenu; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40007B5")]
	public Button accept; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x40007B6")]
	public Button decline; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x40007B7")]
	public Button moreInfo; //Field offset: 0x38

	[Address(RVA = "0xE72E70", Offset = "0xE72E70", Length = "0x8")]
	[Token(Token = "0x6000A09")]
	public AppodealMenu() { }

	[Address(RVA = "0xE72B24", Offset = "0xE72B24", Length = "0x154")]
	[Token(Token = "0x6000A05")]
	private void OnAcceptClick() { }

	[Address(RVA = "0xE72CB4", Offset = "0xE72CB4", Length = "0x154")]
	[Token(Token = "0x6000A06")]
	private void OnDeclineClick() { }

	[Address(RVA = "0xE72E08", Offset = "0xE72E08", Length = "0x68")]
	[Token(Token = "0x6000A07")]
	private void OnMoreInfoClick() { }

	[Address(RVA = "0xE72C78", Offset = "0xE72C78", Length = "0x3C")]
	[Token(Token = "0x6000A08")]
	private void ShowNextMenu() { }

	[Address(RVA = "0xE729EC", Offset = "0xE729EC", Length = "0x138")]
	[Token(Token = "0x6000A04")]
	private void Start() { }

}

