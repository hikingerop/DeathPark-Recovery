//Type is in global namespace

[Token(Token = "0x2000210")]
public class WinMenu : MonoBehaviour
{
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400089E")]
	public GameObject donateMenu; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x400089F")]
	public Button rateUs; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x40008A0")]
	public Button donate; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x40008A1")]
	public GameObject donateLine; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x40008A2")]
	public GameObject additionalEnding; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x40008A3")]
	public Button endingClose; //Field offset: 0x48

	[Address(RVA = "0xE80CFC", Offset = "0xE80CFC", Length = "0x8")]
	[Token(Token = "0x6000B34")]
	public WinMenu() { }

	[Address(RVA = "0xE80C80", Offset = "0xE80C80", Length = "0x60")]
	[Token(Token = "0x6000B32")]
	private void OnDonateClick() { }

	[Address(RVA = "0xE809D8", Offset = "0xE809D8", Length = "0x1D4")]
	[Token(Token = "0x6000B30")]
	private void OnEnable() { }

	[Address(RVA = "0xE80CE0", Offset = "0xE80CE0", Length = "0x1C")]
	[Token(Token = "0x6000B33")]
	private void OnEndingClose() { }

	[Address(RVA = "0xE80BAC", Offset = "0xE80BAC", Length = "0xD4")]
	[Token(Token = "0x6000B31")]
	private void OnRateUsClick() { }

	[Address(RVA = "0xE808A0", Offset = "0xE808A0", Length = "0x138")]
	[Token(Token = "0x6000B2F")]
	private void Start() { }

}

