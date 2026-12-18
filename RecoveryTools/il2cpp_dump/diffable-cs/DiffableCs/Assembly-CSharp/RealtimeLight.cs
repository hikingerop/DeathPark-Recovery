//Type is in global namespace

[Token(Token = "0x20000D9")]
public class RealtimeLight : MonoBehaviour
{
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40003AE")]
	public bool onlyHighQuality; //Field offset: 0x20

	[Address(RVA = "0xE336F4", Offset = "0xE336F4", Length = "0x8")]
	[Token(Token = "0x6000405")]
	public RealtimeLight() { }

	[Address(RVA = "0xE335C8", Offset = "0xE335C8", Length = "0x12C")]
	[Token(Token = "0x6000404")]
	private void Start() { }

}

