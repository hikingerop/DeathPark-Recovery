namespace System.Data;

[Token(Token = "0x2000051")]
internal sealed class DataViewListener
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000191")]
	private readonly WeakReference _dvWeak; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000192")]
	private DataTable _table; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000193")]
	private Index _index; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000194")]
	internal readonly int _objectID; //Field offset: 0x28

	[Address(RVA = "0x1483004", Offset = "0x1483004", Length = "0x7C")]
	[Token(Token = "0x6000506")]
	internal DataViewListener(DataView dv) { }

	[Address(RVA = "0x14860C8", Offset = "0x14860C8", Length = "0xB0")]
	[Token(Token = "0x6000507")]
	private void ChildRelationCollectionChanged(object sender, CollectionChangeEventArgs e) { }

	[Address(RVA = "0x1486178", Offset = "0x1486178", Length = "0x18")]
	[Token(Token = "0x6000511")]
	private void CleanUp(bool updateListeners) { }

	[Address(RVA = "0x1486240", Offset = "0x1486240", Length = "0xCC")]
	[Token(Token = "0x6000509")]
	private void ColumnCollectionChanged(object sender, CollectionChangeEventArgs e) { }

	[Address(RVA = "0x14863D8", Offset = "0x14863D8", Length = "0xB0")]
	[Token(Token = "0x600050B")]
	internal void IndexListChanged(ListChangedEventArgs e) { }

	[Address(RVA = "0x148630C", Offset = "0x148630C", Length = "0xCC")]
	[Token(Token = "0x600050A")]
	internal void MaintainDataView(ListChangedType changedType, DataRow row, bool trackAddRemove) { }

	[Address(RVA = "0x1486190", Offset = "0x1486190", Length = "0xB0")]
	[Token(Token = "0x6000508")]
	private void ParentRelationCollectionChanged(object sender, CollectionChangeEventArgs e) { }

	[Address(RVA = "0x148589C", Offset = "0x148589C", Length = "0xE8")]
	[Token(Token = "0x600050F")]
	internal void RegisterListChangedEvent(Index index) { }

	[Address(RVA = "0x1486488", Offset = "0x1486488", Length = "0x1E8")]
	[Token(Token = "0x6000512")]
	private void RegisterListener(DataTable table) { }

	[Address(RVA = "0x1483080", Offset = "0x1483080", Length = "0x1DC")]
	[Token(Token = "0x600050C")]
	internal void RegisterMetaDataEvents(DataTable table) { }

	[Address(RVA = "0x148579C", Offset = "0x148579C", Length = "0x100")]
	[Token(Token = "0x6000510")]
	internal void UnregisterListChangedEvent() { }

	[Address(RVA = "0x14838DC", Offset = "0x14838DC", Length = "0x8")]
	[Token(Token = "0x600050D")]
	internal void UnregisterMetaDataEvents() { }

	[Address(RVA = "0x1486670", Offset = "0x1486670", Length = "0x2A4")]
	[Token(Token = "0x600050E")]
	private void UnregisterMetaDataEvents(bool updateListeners) { }

}

