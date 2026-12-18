//Type is in global namespace

[Token(Token = "0x2000112")]
public class ParkController : MonoBehaviour
{
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40004FC")]
	private bool _isQuitting; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40004FD")]
	public GameObject realtimeLight; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x40004FE")]
	public GameObject steam; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x40004FF")]
	public GameObject gold; //Field offset: 0x38

	[Address(RVA = "0xE3DFC8", Offset = "0xE3DFC8", Length = "0x8")]
	[Token(Token = "0x600055C")]
	public ParkController() { }

	[Address(RVA = "0xE3D908", Offset = "0xE3D908", Length = "0xC")]
	[Token(Token = "0x6000557")]
	private void OnApplicationQuit() { }

	[Address(RVA = "0xE3DB48", Offset = "0xE3DB48", Length = "0x250")]
	[Token(Token = "0x6000559")]
	private void OnDisable() { }

	[Address(RVA = "0xE3D914", Offset = "0xE3D914", Length = "0x234")]
	[Token(Token = "0x6000558")]
	private void OnEnable() { }

	[Address(RVA = "0xE3DD98", Offset = "0xE3DD98", Length = "0x170")]
	[Token(Token = "0x600055A")]
	private void OnRealtimeLight(bool isActive) { }

	[Address(RVA = "0xE3DF08", Offset = "0xE3DF08", Length = "0xC0")]
	[Token(Token = "0x600055B")]
	private void OnTurnOnGold() { }

}

