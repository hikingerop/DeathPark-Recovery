//Type is in global namespace

[Token(Token = "0x20000A0")]
public class Jack : MonoBehaviour, IInteractable
{
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40002C9")]
	public ItemData item; //Field offset: 0x20

	[Address(RVA = "0xE2A4A4", Offset = "0xE2A4A4", Length = "0x8")]
	[Token(Token = "0x60002F1")]
	public Jack() { }

	[Address(RVA = "0xE2A124", Offset = "0xE2A124", Length = "0x380")]
	[Token(Token = "0x60002F0")]
	public void OnPickup() { }

	[Address(RVA = "0xE2A040", Offset = "0xE2A040", Length = "0xE4")]
	[Token(Token = "0x60002EF")]
	private void Start() { }

}

