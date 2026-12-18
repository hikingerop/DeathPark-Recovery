namespace MoreMountains.NiceVibrations;

[Token(Token = "0x2000017")]
public class DemoManager : MonoBehaviour
{
	[FieldOffset(Offset = "0x20")]
	[Header("Demo")]
	[Token(Token = "0x40000AD")]
	public AudioSource DebugAudioTransient; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40000AE")]
	public AudioSource DebugAudioContinuous; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x40000AF")]
	public MMUIShaker Logo; //Field offset: 0x30

	[Address(RVA = "0x11173F4", Offset = "0x11173F4", Length = "0x8")]
	[Token(Token = "0x600007F")]
	public DemoManager() { }

}

