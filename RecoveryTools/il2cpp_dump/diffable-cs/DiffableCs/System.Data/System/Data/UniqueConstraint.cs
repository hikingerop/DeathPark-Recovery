namespace System.Data;

[DefaultProperty("ConstraintName")]
[Token(Token = "0x200008E")]
public class UniqueConstraint : Constraint
{
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x40002C7")]
	private DataKey _key; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x40002C8")]
	private Index _constraintIndex; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x40002C9")]
	internal bool _bPrimaryKey; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x40002CA")]
	internal string _constraintName; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x40002CB")]
	internal String[] _columnNames; //Field offset: 0x58

	[Token(Token = "0x17000112")]
	internal String[] ColumnNames
	{
		[Address(RVA = "0x14A2DC0", Offset = "0x14A2DC0", Length = "0xC")]
		[Token(Token = "0x600072D")]
		internal get { } //Length: 12
	}

	[ReadOnly(True)]
	[Token(Token = "0x17000114")]
	public override DataColumn[] Columns
	{
		[Address(RVA = "0x14A3D2C", Offset = "0x14A3D2C", Length = "0xC")]
		[Token(Token = "0x600073C")]
		 get { } //Length: 12
	}

	[Token(Token = "0x17000115")]
	internal DataColumn[] ColumnsReference
	{
		[Address(RVA = "0x14A3350", Offset = "0x14A3350", Length = "0x8")]
		[Token(Token = "0x600073D")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x17000113")]
	internal Index ConstraintIndex
	{
		[Address(RVA = "0x14A2DCC", Offset = "0x14A2DCC", Length = "0x8")]
		[Token(Token = "0x600072E")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x17000117")]
	internal virtual bool InCollection
	{
		[Address(RVA = "0x14A3E28", Offset = "0x14A3E28", Length = "0x4C")]
		[Token(Token = "0x6000742")]
		internal set { } //Length: 76
	}

	[Token(Token = "0x17000116")]
	public bool IsPrimaryKey
	{
		[Address(RVA = "0x14A3D38", Offset = "0x14A3D38", Length = "0x44")]
		[Token(Token = "0x600073E")]
		 get { } //Length: 68
	}

	[Token(Token = "0x17000118")]
	internal DataKey Key
	{
		[Address(RVA = "0x14A3E74", Offset = "0x14A3E74", Length = "0x8")]
		[Token(Token = "0x6000743")]
		internal get { } //Length: 8
	}

	[ReadOnly(True)]
	[Token(Token = "0x17000119")]
	public virtual DataTable Table
	{
		[Address(RVA = "0x14A3E7C", Offset = "0x14A3E7C", Length = "0x34")]
		[Token(Token = "0x6000744")]
		 get { } //Length: 52
	}

	[Address(RVA = "0x14A2B44", Offset = "0x14A2B44", Length = "0xB0")]
	[Token(Token = "0x6000728")]
	public UniqueConstraint(DataColumn column) { }

	[Address(RVA = "0x14A2CDC", Offset = "0x14A2CDC", Length = "0x34")]
	[Token(Token = "0x6000729")]
	public UniqueConstraint(string name, DataColumn[] columns) { }

	[Address(RVA = "0x14A2D10", Offset = "0x14A2D10", Length = "0x30")]
	[Token(Token = "0x600072A")]
	public UniqueConstraint(DataColumn[] columns) { }

	[Address(RVA = "0x14A2D40", Offset = "0x14A2D40", Length = "0x3C")]
	[Browsable(False)]
	[Token(Token = "0x600072B")]
	public UniqueConstraint(string name, String[] columnNames, bool isPrimaryKey) { }

	[Address(RVA = "0x14A2D7C", Offset = "0x14A2D7C", Length = "0x44")]
	[Token(Token = "0x600072C")]
	public UniqueConstraint(string name, DataColumn[] columns, bool isPrimaryKey) { }

	[Address(RVA = "0x14A2E48", Offset = "0x14A2E48", Length = "0x16C")]
	[Token(Token = "0x6000734")]
	internal virtual bool CanBeRemovedFromCollection(ConstraintCollection constraints, bool fThrowException) { }

	[Address(RVA = "0x14A2FB4", Offset = "0x14A2FB4", Length = "0x4C")]
	[Token(Token = "0x6000735")]
	internal virtual bool CanEnableConstraint() { }

	[Address(RVA = "0x14A2E44", Offset = "0x14A2E44", Length = "0x4")]
	[Token(Token = "0x6000733")]
	internal virtual void CheckCanAddToCollection(ConstraintCollection constraints) { }

	[Address(RVA = "0x14A3258", Offset = "0x14A3258", Length = "0xF8")]
	[Token(Token = "0x6000737")]
	internal virtual void CheckConstraint(DataRow row, DataRowAction action) { }

	[Address(RVA = "0x14A2E2C", Offset = "0x14A2E2C", Length = "0xC")]
	[Token(Token = "0x6000731")]
	internal virtual void CheckState() { }

	[Address(RVA = "0x14A3364", Offset = "0x14A3364", Length = "0x10")]
	[Token(Token = "0x6000739")]
	internal virtual Constraint Clone(DataSet destination) { }

	[Address(RVA = "0x14A3374", Offset = "0x14A3374", Length = "0x534")]
	[Token(Token = "0x600073A")]
	internal virtual Constraint Clone(DataSet destination, bool ignorNSforTableLookup) { }

	[Address(RVA = "0x14A38A8", Offset = "0x14A38A8", Length = "0x484")]
	[Token(Token = "0x600073B")]
	internal UniqueConstraint Clone(DataTable table) { }

	[Address(RVA = "0x14A2DD4", Offset = "0x14A2DD4", Length = "0x20")]
	[Token(Token = "0x600072F")]
	internal void ConstraintIndexClear() { }

	[Address(RVA = "0x14A2DF4", Offset = "0x14A2DF4", Length = "0x38")]
	[Token(Token = "0x6000730")]
	internal void ConstraintIndexInitialize() { }

	[Address(RVA = "0x14A3358", Offset = "0x14A3358", Length = "0xC")]
	[Token(Token = "0x6000738")]
	internal virtual bool ContainsColumn(DataColumn column) { }

	[Address(RVA = "0x14A2BF4", Offset = "0x14A2BF4", Length = "0xE8")]
	[Token(Token = "0x600073F")]
	private void Create(string constraintName, DataColumn[] columns) { }

	[Address(RVA = "0x14A3D7C", Offset = "0x14A3D7C", Length = "0xA4")]
	[Token(Token = "0x6000740")]
	public virtual bool Equals(object key2) { }

	[Address(RVA = "0x14A2DC0", Offset = "0x14A2DC0", Length = "0xC")]
	[Token(Token = "0x600072D")]
	internal String[] get_ColumnNames() { }

	[Address(RVA = "0x14A3D2C", Offset = "0x14A3D2C", Length = "0xC")]
	[Token(Token = "0x600073C")]
	public override DataColumn[] get_Columns() { }

	[Address(RVA = "0x14A3350", Offset = "0x14A3350", Length = "0x8")]
	[Token(Token = "0x600073D")]
	internal DataColumn[] get_ColumnsReference() { }

	[Address(RVA = "0x14A2DCC", Offset = "0x14A2DCC", Length = "0x8")]
	[Token(Token = "0x600072E")]
	internal Index get_ConstraintIndex() { }

	[Address(RVA = "0x14A3D38", Offset = "0x14A3D38", Length = "0x44")]
	[Token(Token = "0x600073E")]
	public bool get_IsPrimaryKey() { }

	[Address(RVA = "0x14A3E74", Offset = "0x14A3E74", Length = "0x8")]
	[Token(Token = "0x6000743")]
	internal DataKey get_Key() { }

	[Address(RVA = "0x14A3E7C", Offset = "0x14A3E7C", Length = "0x34")]
	[Token(Token = "0x6000744")]
	public virtual DataTable get_Table() { }

	[Address(RVA = "0x14A3E20", Offset = "0x14A3E20", Length = "0x8")]
	[Token(Token = "0x6000741")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x14A3000", Offset = "0x14A3000", Length = "0x258")]
	[Token(Token = "0x6000736")]
	internal virtual bool IsConstraintViolated() { }

	[Address(RVA = "0x14A2E38", Offset = "0x14A2E38", Length = "0xC")]
	[Token(Token = "0x6000732")]
	private void NonVirtualCheckState() { }

	[Address(RVA = "0x14A3E28", Offset = "0x14A3E28", Length = "0x4C")]
	[Token(Token = "0x6000742")]
	internal virtual void set_InCollection(bool value) { }

}

