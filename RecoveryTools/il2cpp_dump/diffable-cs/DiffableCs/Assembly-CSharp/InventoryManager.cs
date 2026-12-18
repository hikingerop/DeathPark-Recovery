//Type is in global namespace

[CreateAssetMenu(fileName = "InventoryManager", menuName = "Managers/Inventory manager")]
[Token(Token = "0x20001C8")]
public class InventoryManager : ScriptableObject
{
	[CompilerGenerated]
	[Token(Token = "0x20001C9")]
	private sealed class <>c__DisplayClass14_0
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000742")]
		public string item; //Field offset: 0x10

		[Address(RVA = "0xE651B4", Offset = "0xE651B4", Length = "0x8")]
		[Token(Token = "0x60008E5")]
		public <>c__DisplayClass14_0() { }

		[Address(RVA = "0xE65238", Offset = "0xE65238", Length = "0x20")]
		[Token(Token = "0x60008E6")]
		internal bool <LoadProgress>b__0(ItemData x) { }

	}

	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400073E")]
	public ItemData[] allInventory; //Field offset: 0x18
	[CompilerGenerated]
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400073F")]
	private List<InventoryCell> <Items>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000740")]
	private EventHandler<InventoryEventArgs> ItemAdded; //Field offset: 0x28
	[CompilerGenerated]
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000741")]
	private EventHandler<InventoryEventArgs> ItemRemoved; //Field offset: 0x30

	[Token(Token = "0x14000007")]
	public event EventHandler<InventoryEventArgs> ItemAdded
	{
		[Address(RVA = "0xE64B18", Offset = "0xE64B18", Length = "0xB0")]
		[CompilerGenerated]
		[Token(Token = "0x60008DC")]
		 add { } //Length: 176
		[Address(RVA = "0xE64BC8", Offset = "0xE64BC8", Length = "0xB0")]
		[CompilerGenerated]
		[Token(Token = "0x60008DD")]
		 remove { } //Length: 176
	}

	[Token(Token = "0x14000008")]
	public event EventHandler<InventoryEventArgs> ItemRemoved
	{
		[Address(RVA = "0xE64C78", Offset = "0xE64C78", Length = "0xB0")]
		[CompilerGenerated]
		[Token(Token = "0x60008DE")]
		 add { } //Length: 176
		[Address(RVA = "0xE64D28", Offset = "0xE64D28", Length = "0xB0")]
		[CompilerGenerated]
		[Token(Token = "0x60008DF")]
		 remove { } //Length: 176
	}

	[Token(Token = "0x1700016F")]
	public private List<InventoryCell> Items
	{
		[Address(RVA = "0xE64B08", Offset = "0xE64B08", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60008DA")]
		 get { } //Length: 8
		[Address(RVA = "0xE64B10", Offset = "0xE64B10", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60008DB")]
		private set { } //Length: 8
	}

	[Address(RVA = "0xE651BC", Offset = "0xE651BC", Length = "0x7C")]
	[Token(Token = "0x60008E4")]
	public InventoryManager() { }

	[Address(RVA = "0xE64B18", Offset = "0xE64B18", Length = "0xB0")]
	[CompilerGenerated]
	[Token(Token = "0x60008DC")]
	public void add_ItemAdded(EventHandler<InventoryEventArgs> value) { }

	[Address(RVA = "0xE64C78", Offset = "0xE64C78", Length = "0xB0")]
	[CompilerGenerated]
	[Token(Token = "0x60008DE")]
	public void add_ItemRemoved(EventHandler<InventoryEventArgs> value) { }

	[Address(RVA = "0xE52588", Offset = "0xE52588", Length = "0x150")]
	[Token(Token = "0x60008E0")]
	public void AddItem(InventoryCell inventoryItem) { }

	[Address(RVA = "0xE5C040", Offset = "0xE5C040", Length = "0x11C")]
	[Token(Token = "0x60008E2")]
	public void Clear() { }

	[Address(RVA = "0xE64B08", Offset = "0xE64B08", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60008DA")]
	public List<InventoryCell> get_Items() { }

	[Address(RVA = "0xE64DD8", Offset = "0xE64DD8", Length = "0x3DC")]
	[Token(Token = "0x60008E3")]
	public void LoadProgress(List<String> items) { }

	[Address(RVA = "0xE64BC8", Offset = "0xE64BC8", Length = "0xB0")]
	[CompilerGenerated]
	[Token(Token = "0x60008DD")]
	public void remove_ItemAdded(EventHandler<InventoryEventArgs> value) { }

	[Address(RVA = "0xE64D28", Offset = "0xE64D28", Length = "0xB0")]
	[CompilerGenerated]
	[Token(Token = "0x60008DF")]
	public void remove_ItemRemoved(EventHandler<InventoryEventArgs> value) { }

	[Address(RVA = "0xE50BF8", Offset = "0xE50BF8", Length = "0xB0")]
	[Token(Token = "0x60008E1")]
	public void RemoveItem(InventoryCell inventoryItem) { }

	[Address(RVA = "0xE64B10", Offset = "0xE64B10", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60008DB")]
	private void set_Items(List<InventoryCell> value) { }

}

