namespace System.Data;

[DefaultMember("Item")]
[Token(Token = "0x2000055")]
public class DataViewSettingCollection
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40001A7")]
	private readonly DataViewManager _dataViewManager; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40001A8")]
	private readonly Hashtable _list; //Field offset: 0x18

	[Token(Token = "0x170000DE")]
	public override DataViewSetting Item
	{
		[Address(RVA = "0x14869FC", Offset = "0x14869FC", Length = "0x12C")]
		[Token(Token = "0x600051C")]
		 get { } //Length: 300
		[Address(RVA = "0x1486B28", Offset = "0x1486B28", Length = "0x80")]
		[Token(Token = "0x600051D")]
		 set { } //Length: 128
	}

	[Address(RVA = "0x14869FC", Offset = "0x14869FC", Length = "0x12C")]
	[Token(Token = "0x600051C")]
	public override DataViewSetting get_Item(DataTable table) { }

	[Address(RVA = "0x1486BA8", Offset = "0x1486BA8", Length = "0x20")]
	[Token(Token = "0x600051E")]
	internal void Remove(DataTable table) { }

	[Address(RVA = "0x1486B28", Offset = "0x1486B28", Length = "0x80")]
	[Token(Token = "0x600051D")]
	public override void set_Item(DataTable table, DataViewSetting value) { }

}

