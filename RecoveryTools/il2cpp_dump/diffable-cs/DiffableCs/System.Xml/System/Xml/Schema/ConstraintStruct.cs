namespace System.Xml.Schema;

[Token(Token = "0x2000156")]
internal sealed class ConstraintStruct
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000734")]
	internal CompiledIdentityConstraint constraint; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000735")]
	internal SelectorActiveAxis axisSelector; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000736")]
	internal ArrayList axisFields; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000737")]
	internal Hashtable qualifiedTable; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000738")]
	internal Hashtable keyrefTable; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000739")]
	private int tableDim; //Field offset: 0x38

	[Token(Token = "0x170003D3")]
	internal int TableDim
	{
		[Address(RVA = "0x16902C4", Offset = "0x16902C4", Length = "0x8")]
		[Token(Token = "0x6000EBF")]
		internal get { } //Length: 8
	}

	[Address(RVA = "0x16902CC", Offset = "0x16902CC", Length = "0x100")]
	[Token(Token = "0x6000EC0")]
	internal ConstraintStruct(CompiledIdentityConstraint constraint) { }

	[Address(RVA = "0x16902C4", Offset = "0x16902C4", Length = "0x8")]
	[Token(Token = "0x6000EBF")]
	internal int get_TableDim() { }

}

