//Type is in global namespace

[RequireComponent(typeof(Image))]
[Token(Token = "0x2000158")]
public class AntarcticaButton : MonoBehaviour
{
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	[Token(Token = "0x40005BC")]
	private Sprite[] images; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40005BD")]
	private Image image; //Field offset: 0x28

	[Address(RVA = "0xE469E4", Offset = "0xE469E4", Length = "0x8")]
	[Token(Token = "0x6000680")]
	public AntarcticaButton() { }

	[Address(RVA = "0xE468FC", Offset = "0xE468FC", Length = "0xE8")]
	[Token(Token = "0x600067F")]
	private void OnEnable() { }

}

