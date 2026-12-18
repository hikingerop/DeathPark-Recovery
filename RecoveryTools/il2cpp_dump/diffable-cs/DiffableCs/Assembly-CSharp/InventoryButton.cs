//Type is in global namespace

[Token(Token = "0x2000162")]
public class InventoryButton : MonoBehaviour, IPointerDownHandler, IEventSystemHandler
{
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40005D7")]
	public Action onSwipe; //Field offset: 0x20

	[Address(RVA = "0xE49920", Offset = "0xE49920", Length = "0x8")]
	[Token(Token = "0x60006B3")]
	public InventoryButton() { }

	[Address(RVA = "0xE497E4", Offset = "0xE497E4", Length = "0x13C")]
	[Token(Token = "0x60006B2")]
	public override void OnPointerDown(PointerEventData eventData) { }

}

