namespace System.Data;

[Token(Token = "0x200002F")]
public class DataColumnChangeEventArgs : EventArgs
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40000FD")]
	private DataColumn _column; //Field offset: 0x10
	[CompilerGenerated]
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40000FE")]
	private readonly DataRow <Row>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40000FF")]
	private object <ProposedValue>k__BackingField; //Field offset: 0x20

	[Token(Token = "0x17000080")]
	public object ProposedValue
	{
		[Address(RVA = "0x14724A8", Offset = "0x14724A8", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000377")]
		 get { } //Length: 8
		[Address(RVA = "0x14724B0", Offset = "0x14724B0", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000378")]
		 set { } //Length: 8
	}

	[Address(RVA = "0x14723BC", Offset = "0x14723BC", Length = "0x6C")]
	[Token(Token = "0x6000375")]
	internal DataColumnChangeEventArgs(DataRow row) { }

	[Address(RVA = "0x1472428", Offset = "0x1472428", Length = "0x80")]
	[Token(Token = "0x6000376")]
	public DataColumnChangeEventArgs(DataRow row, DataColumn column, object value) { }

	[Address(RVA = "0x14724A8", Offset = "0x14724A8", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000377")]
	public object get_ProposedValue() { }

	[Address(RVA = "0x14724B8", Offset = "0x14724B8", Length = "0xC")]
	[Token(Token = "0x6000379")]
	internal void InitializeColumnChangeEvent(DataColumn column, object value) { }

	[Address(RVA = "0x14724B0", Offset = "0x14724B0", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000378")]
	public void set_ProposedValue(object value) { }

}

