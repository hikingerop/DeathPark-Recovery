namespace System.Data;

[Token(Token = "0x2000081")]
internal sealed class RelatedView : DataView, IFilter
{
	[FieldOffset(Offset = "0xB0")]
	[Token(Token = "0x4000294")]
	private readonly Nullable<DataKey> _parentKey; //Field offset: 0xB0
	[FieldOffset(Offset = "0xC0")]
	[Token(Token = "0x4000295")]
	private readonly DataKey _childKey; //Field offset: 0xC0
	[FieldOffset(Offset = "0xC8")]
	[Token(Token = "0x4000296")]
	private readonly DataRowView _parentRowView; //Field offset: 0xC8
	[FieldOffset(Offset = "0xD0")]
	[Token(Token = "0x4000297")]
	private readonly Object[] _filterValues; //Field offset: 0xD0

	[Address(RVA = "0x149D1D4", Offset = "0x149D1D4", Length = "0x118")]
	[Token(Token = "0x60006B0")]
	public RelatedView(DataColumn[] columns, Object[] values) { }

	[Address(RVA = "0x149D2EC", Offset = "0x149D2EC", Length = "0x10C")]
	[Token(Token = "0x60006B1")]
	public RelatedView(DataRowView parentRowView, DataKey parentKey, DataColumn[] childKeyColumns) { }

	[Address(RVA = "0x149D620", Offset = "0x149D620", Length = "0x60")]
	[Token(Token = "0x60006B5")]
	public virtual DataRowView AddNew() { }

	[Address(RVA = "0x149D61C", Offset = "0x149D61C", Length = "0x4")]
	[Token(Token = "0x60006B4")]
	internal virtual IFilter GetFilter() { }

	[Address(RVA = "0x149D3F8", Offset = "0x149D3F8", Length = "0x9C")]
	[Token(Token = "0x60006B2")]
	private Object[] GetParentValues() { }

	[Address(RVA = "0x149D494", Offset = "0x149D494", Length = "0x188")]
	[Token(Token = "0x60006B3")]
	public override bool Invoke(DataRow row, DataRowVersion version) { }

	[Address(RVA = "0x149D680", Offset = "0x149D680", Length = "0x24")]
	[Token(Token = "0x60006B6")]
	internal virtual void SetIndex(string newSort, DataViewRowState newRowStates, IFilter newRowFilter) { }

}

