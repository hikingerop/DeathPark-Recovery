namespace System.Data;

[DefaultProperty("ConstraintName")]
[Token(Token = "0x2000028")]
[TypeConverter(typeof(ConstraintConverter))]
public abstract class Constraint
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40000ED")]
	private string _schemaName; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40000EE")]
	private bool _inCollection; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40000EF")]
	private DataSet _dataSet; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40000F0")]
	internal string _name; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x40000F1")]
	internal PropertyCollection _extendedProperties; //Field offset: 0x30

	[CLSCompliant(False)]
	[Token(Token = "0x1700007A")]
	protected override DataSet _DataSet
	{
		[Address(RVA = "0x146F6D4", Offset = "0x146F6D4", Length = "0x8")]
		[Token(Token = "0x6000342")]
		 get { } //Length: 8
	}

	[DefaultValue(null)]
	[Token(Token = "0x17000075")]
	public override string ConstraintName
	{
		[Address(RVA = "0x146EFF4", Offset = "0x146EFF4", Length = "0x8")]
		[Token(Token = "0x6000330")]
		 get { } //Length: 8
		[Address(RVA = "0x146EFFC", Offset = "0x146EFFC", Length = "0x1C8")]
		[Token(Token = "0x6000331")]
		 set { } //Length: 456
	}

	[Browsable(False)]
	[Token(Token = "0x17000079")]
	public PropertyCollection ExtendedProperties
	{
		[Address(RVA = "0x146F4DC", Offset = "0x146F4DC", Length = "0x64")]
		[Token(Token = "0x6000337")]
		 get { } //Length: 100
	}

	[Token(Token = "0x17000077")]
	internal override bool InCollection
	{
		[Address(RVA = "0x146F494", Offset = "0x146F494", Length = "0x8")]
		[Token(Token = "0x6000334")]
		internal get { } //Length: 8
		[Address(RVA = "0x146F49C", Offset = "0x146F49C", Length = "0x40")]
		[Token(Token = "0x6000335")]
		internal set { } //Length: 64
	}

	[Token(Token = "0x17000076")]
	internal string SchemaName
	{
		[Address(RVA = "0x146F42C", Offset = "0x146F42C", Length = "0x38")]
		[Token(Token = "0x6000332")]
		internal get { } //Length: 56
		[Address(RVA = "0x146F464", Offset = "0x146F464", Length = "0x30")]
		[Token(Token = "0x6000333")]
		internal set { } //Length: 48
	}

	[Token(Token = "0x17000078")]
	public abstract DataTable Table
	{
		[Token(Token = "0x6000336")]
		 get { } //Length: 0
	}

	[Address(RVA = "0x146F6E8", Offset = "0x146F6E8", Length = "0x24")]
	[Token(Token = "0x6000345")]
	protected Constraint() { }

	[Token(Token = "0x600033E")]
	internal abstract bool CanBeRemovedFromCollection(ConstraintCollection constraint, bool fThrowException) { }

	[Token(Token = "0x6000339")]
	internal abstract bool CanEnableConstraint() { }

	[Token(Token = "0x600033D")]
	internal abstract void CheckCanAddToCollection(ConstraintCollection constraint) { }

	[Token(Token = "0x600033F")]
	internal abstract void CheckConstraint(DataRow row, DataRowAction action) { }

	[Address(RVA = "0x146F540", Offset = "0x146F540", Length = "0x54")]
	[Token(Token = "0x600033C")]
	internal void CheckConstraint() { }

	[Token(Token = "0x6000340")]
	internal abstract void CheckState() { }

	[Address(RVA = "0x146F594", Offset = "0x146F594", Length = "0x140")]
	[Token(Token = "0x6000341")]
	protected void CheckStateForProperty() { }

	[Token(Token = "0x600033B")]
	internal abstract Constraint Clone(DataSet destination, bool ignoreNSforTableLookup) { }

	[Token(Token = "0x600033A")]
	internal abstract Constraint Clone(DataSet destination) { }

	[Token(Token = "0x6000338")]
	internal abstract bool ContainsColumn(DataColumn column) { }

	[Address(RVA = "0x146F6D4", Offset = "0x146F6D4", Length = "0x8")]
	[Token(Token = "0x6000342")]
	protected override DataSet get__DataSet() { }

	[Address(RVA = "0x146EFF4", Offset = "0x146EFF4", Length = "0x8")]
	[Token(Token = "0x6000330")]
	public override string get_ConstraintName() { }

	[Address(RVA = "0x146F4DC", Offset = "0x146F4DC", Length = "0x64")]
	[Token(Token = "0x6000337")]
	public PropertyCollection get_ExtendedProperties() { }

	[Address(RVA = "0x146F494", Offset = "0x146F494", Length = "0x8")]
	[Token(Token = "0x6000334")]
	internal override bool get_InCollection() { }

	[Address(RVA = "0x146F42C", Offset = "0x146F42C", Length = "0x38")]
	[Token(Token = "0x6000332")]
	internal string get_SchemaName() { }

	[Token(Token = "0x6000336")]
	public abstract DataTable get_Table() { }

	[Token(Token = "0x6000343")]
	internal abstract bool IsConstraintViolated() { }

	[Address(RVA = "0x146EFFC", Offset = "0x146EFFC", Length = "0x1C8")]
	[Token(Token = "0x6000331")]
	public override void set_ConstraintName(string value) { }

	[Address(RVA = "0x146F49C", Offset = "0x146F49C", Length = "0x40")]
	[Token(Token = "0x6000335")]
	internal override void set_InCollection(bool value) { }

	[Address(RVA = "0x146F464", Offset = "0x146F464", Length = "0x30")]
	[Token(Token = "0x6000333")]
	internal void set_SchemaName(string value) { }

	[Address(RVA = "0x146F6DC", Offset = "0x146F6DC", Length = "0xC")]
	[Token(Token = "0x6000344")]
	public virtual string ToString() { }

}

