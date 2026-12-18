namespace System.Data;

[DefaultProperty("ConstraintName")]
[Token(Token = "0x200006F")]
public class ForeignKeyConstraint : Constraint
{
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x400023A")]
	internal Rule _deleteRule; //Field offset: 0x38
	[FieldOffset(Offset = "0x3C")]
	[Token(Token = "0x400023B")]
	internal Rule _updateRule; //Field offset: 0x3C
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x400023C")]
	internal AcceptRejectRule _acceptRejectRule; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x400023D")]
	private DataKey _childKey; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x400023E")]
	private DataKey _parentKey; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x400023F")]
	internal string _constraintName; //Field offset: 0x58
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x4000240")]
	internal String[] _parentColumnNames; //Field offset: 0x60
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x4000241")]
	internal String[] _childColumnNames; //Field offset: 0x68
	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x4000242")]
	internal string _parentTableName; //Field offset: 0x70

	[DefaultValue(AcceptRejectRule::None (0))]
	[Token(Token = "0x170000EA")]
	public override AcceptRejectRule AcceptRejectRule
	{
		[Address(RVA = "0x149810C", Offset = "0x149810C", Length = "0x1C")]
		[Token(Token = "0x6000624")]
		 get { } //Length: 28
		[Address(RVA = "0x1498128", Offset = "0x1498128", Length = "0x50")]
		[Token(Token = "0x6000625")]
		 set { } //Length: 80
	}

	[Token(Token = "0x170000E9")]
	internal String[] ChildColumnNames
	{
		[Address(RVA = "0x1496410", Offset = "0x1496410", Length = "0xC")]
		[Token(Token = "0x6000614")]
		internal get { } //Length: 12
	}

	[Token(Token = "0x170000E5")]
	internal DataKey ChildKey
	{
		[Address(RVA = "0x14963A8", Offset = "0x14963A8", Length = "0x1C")]
		[Token(Token = "0x6000610")]
		internal get { } //Length: 28
	}

	[ReadOnly(True)]
	[Token(Token = "0x170000E6")]
	public override DataColumn[] Columns
	{
		[Address(RVA = "0x14963C4", Offset = "0x14963C4", Length = "0x20")]
		[Token(Token = "0x6000611")]
		 get { } //Length: 32
	}

	[DefaultValue(Rule::Cascade (1))]
	[Token(Token = "0x170000EB")]
	public override Rule DeleteRule
	{
		[Address(RVA = "0x1498ECC", Offset = "0x1498ECC", Length = "0x1C")]
		[Token(Token = "0x600062B")]
		 get { } //Length: 28
		[Address(RVA = "0x1498EE8", Offset = "0x1498EE8", Length = "0x50")]
		[Token(Token = "0x600062C")]
		 set { } //Length: 80
	}

	[Token(Token = "0x170000E8")]
	internal String[] ParentColumnNames
	{
		[Address(RVA = "0x1496404", Offset = "0x1496404", Length = "0xC")]
		[Token(Token = "0x6000613")]
		internal get { } //Length: 12
	}

	[Token(Token = "0x170000EE")]
	internal DataKey ParentKey
	{
		[Address(RVA = "0x1497AB8", Offset = "0x1497AB8", Length = "0x1C")]
		[Token(Token = "0x6000631")]
		internal get { } //Length: 28
	}

	[ReadOnly(True)]
	[Token(Token = "0x170000EC")]
	public override DataColumn[] RelatedColumns
	{
		[Address(RVA = "0x1499030", Offset = "0x1499030", Length = "0x20")]
		[Token(Token = "0x600062F")]
		 get { } //Length: 32
	}

	[Token(Token = "0x170000ED")]
	internal DataColumn[] RelatedColumnsReference
	{
		[Address(RVA = "0x14988E4", Offset = "0x14988E4", Length = "0x1C")]
		[Token(Token = "0x6000630")]
		internal get { } //Length: 28
	}

	[ReadOnly(True)]
	[Token(Token = "0x170000EF")]
	public override DataTable RelatedTable
	{
		[Address(RVA = "0x1499118", Offset = "0x1499118", Length = "0x20")]
		[Token(Token = "0x6000633")]
		 get { } //Length: 32
	}

	[ReadOnly(True)]
	[Token(Token = "0x170000E7")]
	public virtual DataTable Table
	{
		[Address(RVA = "0x14963E4", Offset = "0x14963E4", Length = "0x20")]
		[Token(Token = "0x6000612")]
		 get { } //Length: 32
	}

	[DefaultValue(Rule::Cascade (1))]
	[Token(Token = "0x170000F0")]
	public override Rule UpdateRule
	{
		[Address(RVA = "0x1499138", Offset = "0x1499138", Length = "0x1C")]
		[Token(Token = "0x6000634")]
		 get { } //Length: 28
		[Address(RVA = "0x1499154", Offset = "0x1499154", Length = "0x50")]
		[Token(Token = "0x6000635")]
		 set { } //Length: 80
	}

	[Address(RVA = "0x1496148", Offset = "0x1496148", Length = "0x40")]
	[Token(Token = "0x600060D")]
	public ForeignKeyConstraint(DataColumn[] parentColumns, DataColumn[] childColumns) { }

	[Address(RVA = "0x1496188", Offset = "0x1496188", Length = "0x4C")]
	[Token(Token = "0x600060E")]
	public ForeignKeyConstraint(string constraintName, DataColumn[] parentColumns, DataColumn[] childColumns) { }

	[Address(RVA = "0x149633C", Offset = "0x149633C", Length = "0x6C")]
	[Browsable(False)]
	[Token(Token = "0x600060F")]
	public ForeignKeyConstraint(string constraintName, string parentTableName, String[] parentColumnNames, String[] childColumnNames, AcceptRejectRule acceptRejectRule, Rule deleteRule, Rule updateRule) { }

	[Address(RVA = "0x1496544", Offset = "0x1496544", Length = "0x8")]
	[Token(Token = "0x6000616")]
	internal virtual bool CanBeRemovedFromCollection(ConstraintCollection constraints, bool fThrowException) { }

	[Address(RVA = "0x1496B3C", Offset = "0x1496B3C", Length = "0x154")]
	[Token(Token = "0x6000619")]
	internal virtual bool CanEnableConstraint() { }

	[Address(RVA = "0x1496C90", Offset = "0x1496C90", Length = "0x14C")]
	[Token(Token = "0x600061A")]
	internal void CascadeCommit(DataRow row) { }

	[Address(RVA = "0x1496DEC", Offset = "0x1496DEC", Length = "0x498")]
	[Token(Token = "0x600061B")]
	internal void CascadeDelete(DataRow row) { }

	[Address(RVA = "0x14972E8", Offset = "0x14972E8", Length = "0x1E8")]
	[Token(Token = "0x600061C")]
	internal void CascadeRollback(DataRow row) { }

	[Address(RVA = "0x14974D0", Offset = "0x14974D0", Length = "0x460")]
	[Token(Token = "0x600061D")]
	internal void CascadeUpdate(DataRow row) { }

	[Address(RVA = "0x149641C", Offset = "0x149641C", Length = "0x128")]
	[Token(Token = "0x6000615")]
	internal virtual void CheckCanAddToCollection(ConstraintCollection constraints) { }

	[Address(RVA = "0x1497930", Offset = "0x1497930", Length = "0xDC")]
	[Token(Token = "0x600061E")]
	internal void CheckCanClearParentTable(DataTable table) { }

	[Address(RVA = "0x1497A0C", Offset = "0x1497A0C", Length = "0xAC")]
	[Token(Token = "0x600061F")]
	internal void CheckCanRemoveParentRow(DataRow row) { }

	[Address(RVA = "0x1497AD4", Offset = "0x1497AD4", Length = "0x124")]
	[Token(Token = "0x6000620")]
	internal void CheckCascade(DataRow row, DataRowAction action) { }

	[Address(RVA = "0x1497BF8", Offset = "0x1497BF8", Length = "0x2CC")]
	[Token(Token = "0x6000621")]
	internal virtual void CheckConstraint(DataRow childRow, DataRowAction action) { }

	[Address(RVA = "0x1498108", Offset = "0x1498108", Length = "0x4")]
	[Token(Token = "0x6000623")]
	internal virtual void CheckState() { }

	[Address(RVA = "0x14981D0", Offset = "0x14981D0", Length = "0x714")]
	[Token(Token = "0x6000628")]
	internal virtual Constraint Clone(DataSet destination, bool ignorNSforTableLookup) { }

	[Address(RVA = "0x1498900", Offset = "0x1498900", Length = "0x5CC")]
	[Token(Token = "0x6000629")]
	internal ForeignKeyConstraint Clone(DataTable destination) { }

	[Address(RVA = "0x14981C0", Offset = "0x14981C0", Length = "0x10")]
	[Token(Token = "0x6000627")]
	internal virtual Constraint Clone(DataSet destination) { }

	[Address(RVA = "0x1498178", Offset = "0x1498178", Length = "0x48")]
	[Token(Token = "0x6000626")]
	internal virtual bool ContainsColumn(DataColumn column) { }

	[Address(RVA = "0x14961D4", Offset = "0x14961D4", Length = "0x168")]
	[Token(Token = "0x600062A")]
	private void Create(string relationName, DataColumn[] parentColumns, DataColumn[] childColumns) { }

	[Address(RVA = "0x1498F38", Offset = "0x1498F38", Length = "0xF0")]
	[Token(Token = "0x600062D")]
	public virtual bool Equals(object key) { }

	[Address(RVA = "0x1499050", Offset = "0x1499050", Length = "0xC8")]
	[Token(Token = "0x6000632")]
	internal DataRelation FindParentRelation() { }

	[Address(RVA = "0x149810C", Offset = "0x149810C", Length = "0x1C")]
	[Token(Token = "0x6000624")]
	public override AcceptRejectRule get_AcceptRejectRule() { }

	[Address(RVA = "0x1496410", Offset = "0x1496410", Length = "0xC")]
	[Token(Token = "0x6000614")]
	internal String[] get_ChildColumnNames() { }

	[Address(RVA = "0x14963A8", Offset = "0x14963A8", Length = "0x1C")]
	[Token(Token = "0x6000610")]
	internal DataKey get_ChildKey() { }

	[Address(RVA = "0x14963C4", Offset = "0x14963C4", Length = "0x20")]
	[Token(Token = "0x6000611")]
	public override DataColumn[] get_Columns() { }

	[Address(RVA = "0x1498ECC", Offset = "0x1498ECC", Length = "0x1C")]
	[Token(Token = "0x600062B")]
	public override Rule get_DeleteRule() { }

	[Address(RVA = "0x1496404", Offset = "0x1496404", Length = "0xC")]
	[Token(Token = "0x6000613")]
	internal String[] get_ParentColumnNames() { }

	[Address(RVA = "0x1497AB8", Offset = "0x1497AB8", Length = "0x1C")]
	[Token(Token = "0x6000631")]
	internal DataKey get_ParentKey() { }

	[Address(RVA = "0x1499030", Offset = "0x1499030", Length = "0x20")]
	[Token(Token = "0x600062F")]
	public override DataColumn[] get_RelatedColumns() { }

	[Address(RVA = "0x14988E4", Offset = "0x14988E4", Length = "0x1C")]
	[Token(Token = "0x6000630")]
	internal DataColumn[] get_RelatedColumnsReference() { }

	[Address(RVA = "0x1499118", Offset = "0x1499118", Length = "0x20")]
	[Token(Token = "0x6000633")]
	public override DataTable get_RelatedTable() { }

	[Address(RVA = "0x14963E4", Offset = "0x14963E4", Length = "0x20")]
	[Token(Token = "0x6000612")]
	public virtual DataTable get_Table() { }

	[Address(RVA = "0x1499138", Offset = "0x1499138", Length = "0x1C")]
	[Token(Token = "0x6000634")]
	public override Rule get_UpdateRule() { }

	[Address(RVA = "0x1499028", Offset = "0x1499028", Length = "0x8")]
	[Token(Token = "0x600062E")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x1496608", Offset = "0x1496608", Length = "0x1F4")]
	[Token(Token = "0x6000618")]
	internal virtual bool IsConstraintViolated() { }

	[Address(RVA = "0x149654C", Offset = "0x149654C", Length = "0xBC")]
	[Token(Token = "0x6000617")]
	internal bool IsKeyNull(Object[] values) { }

	[Address(RVA = "0x1497EC4", Offset = "0x1497EC4", Length = "0x244")]
	[Token(Token = "0x6000622")]
	private void NonVirtualCheckState() { }

	[Address(RVA = "0x1498128", Offset = "0x1498128", Length = "0x50")]
	[Token(Token = "0x6000625")]
	public override void set_AcceptRejectRule(AcceptRejectRule value) { }

	[Address(RVA = "0x1498EE8", Offset = "0x1498EE8", Length = "0x50")]
	[Token(Token = "0x600062C")]
	public override void set_DeleteRule(Rule value) { }

	[Address(RVA = "0x1499154", Offset = "0x1499154", Length = "0x50")]
	[Token(Token = "0x6000635")]
	public override void set_UpdateRule(Rule value) { }

}

