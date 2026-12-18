//Type is in global namespace

[Token(Token = "0x2000186")]
public class JoystickLook : MonoBehaviour, IBeginDragHandler, IEventSystemHandler, IDragHandler, IEndDragHandler
{
	[CompilerGenerated]
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000665")]
	private Vector2 <Delta>k__BackingField; //Field offset: 0x20

	[Token(Token = "0x1700013F")]
	public Vector2 Delta
	{
		[Address(RVA = "0xE53EF4", Offset = "0xE53EF4", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000772")]
		 get { } //Length: 8
		[Address(RVA = "0xE53EFC", Offset = "0xE53EFC", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000773")]
		 set { } //Length: 8
	}

	[Address(RVA = "0xE53F7C", Offset = "0xE53F7C", Length = "0x58")]
	[Token(Token = "0x6000777")]
	public JoystickLook() { }

	[Address(RVA = "0xE53EF4", Offset = "0xE53EF4", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000772")]
	public Vector2 get_Delta() { }

	[Address(RVA = "0xE53F04", Offset = "0xE53F04", Length = "0x4")]
	[Token(Token = "0x6000774")]
	public override void OnBeginDrag(PointerEventData eventData) { }

	[Address(RVA = "0xE53F08", Offset = "0xE53F08", Length = "0x24")]
	[Token(Token = "0x6000775")]
	public override void OnDrag(PointerEventData eventData) { }

	[Address(RVA = "0xE53F2C", Offset = "0xE53F2C", Length = "0x50")]
	[Token(Token = "0x6000776")]
	public override void OnEndDrag(PointerEventData eventData) { }

	[Address(RVA = "0xE53EFC", Offset = "0xE53EFC", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000773")]
	public void set_Delta(Vector2 value) { }

}

