//Type is in global namespace

[Token(Token = "0x2000176")]
public class ItemDragAndDropHandler : MonoBehaviour, IBeginDragHandler, IEventSystemHandler, IDragHandler, IEndDragHandler
{
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000641")]
	private Transform _HUD; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000642")]
	private Transform _inventoryPanel; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000643")]
	private Vector3 _startPosition; //Field offset: 0x30
	[CompilerGenerated]
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000644")]
	private InventoryCell <InventoryItem>k__BackingField; //Field offset: 0x40

	[Token(Token = "0x17000139")]
	public private InventoryCell InventoryItem
	{
		[Address(RVA = "0xE506E8", Offset = "0xE506E8", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000728")]
		 get { } //Length: 8
		[Address(RVA = "0xE506F0", Offset = "0xE506F0", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000729")]
		private set { } //Length: 8
	}

	[Token(Token = "0x17000138")]
	public bool IsDragable
	{
		[Address(RVA = "0xE506D8", Offset = "0xE506D8", Length = "0x10")]
		[Token(Token = "0x6000727")]
		 get { } //Length: 16
	}

	[Address(RVA = "0xE50CA8", Offset = "0xE50CA8", Length = "0x8")]
	[Token(Token = "0x600072F")]
	public ItemDragAndDropHandler() { }

	[Address(RVA = "0xE506E8", Offset = "0xE506E8", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000728")]
	public InventoryCell get_InventoryItem() { }

	[Address(RVA = "0xE506D8", Offset = "0xE506D8", Length = "0x10")]
	[Token(Token = "0x6000727")]
	public bool get_IsDragable() { }

	[Address(RVA = "0xE50810", Offset = "0xE50810", Length = "0x178")]
	[Token(Token = "0x600072C")]
	public override void OnBeginDrag(PointerEventData eventData) { }

	[Address(RVA = "0xE50988", Offset = "0xE50988", Length = "0x70")]
	[Token(Token = "0x600072D")]
	public override void OnDrag(PointerEventData eventData) { }

	[Address(RVA = "0xE509F8", Offset = "0xE509F8", Length = "0x200")]
	[Token(Token = "0x600072E")]
	public override void OnEndDrag(PointerEventData eventData) { }

	[Address(RVA = "0xE506F0", Offset = "0xE506F0", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000729")]
	private void set_InventoryItem(InventoryCell value) { }

	[Address(RVA = "0xE50758", Offset = "0xE50758", Length = "0xB8")]
	[Token(Token = "0x600072B")]
	public void SetInventoryItem(InventoryCell inventoryItem) { }

	[Address(RVA = "0xE506F8", Offset = "0xE506F8", Length = "0x60")]
	[Token(Token = "0x600072A")]
	private void Start() { }

}

