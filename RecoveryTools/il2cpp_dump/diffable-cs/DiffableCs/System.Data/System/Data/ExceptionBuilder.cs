namespace System.Data;

[Token(Token = "0x2000017")]
internal static class ExceptionBuilder
{

	[Address(RVA = "0x14583CC", Offset = "0x14583CC", Length = "0x5C")]
	[Token(Token = "0x60000C5")]
	internal static Exception _Argument(string error) { }

	[Address(RVA = "0x1458428", Offset = "0x1458428", Length = "0x6C")]
	[Token(Token = "0x60000C6")]
	internal static Exception _Argument(string error, Exception innerException) { }

	[Address(RVA = "0x1458494", Offset = "0x1458494", Length = "0x6C")]
	[Token(Token = "0x60000C7")]
	private static Exception _ArgumentNull(string paramName, string msg) { }

	[Address(RVA = "0x1458500", Offset = "0x1458500", Length = "0x6C")]
	[Token(Token = "0x60000C8")]
	internal static Exception _ArgumentOutOfRange(string paramName, string msg) { }

	[Address(RVA = "0x1458738", Offset = "0x1458738", Length = "0x68")]
	[Token(Token = "0x60000CF")]
	private static Exception _Constraint(string error) { }

	[Address(RVA = "0x14586D0", Offset = "0x14586D0", Length = "0x68")]
	[Token(Token = "0x60000CE")]
	private static Exception _Data(string error) { }

	[Address(RVA = "0x1458808", Offset = "0x1458808", Length = "0x68")]
	[Token(Token = "0x60000D1")]
	private static Exception _DeletedRowInaccessible(string error) { }

	[Address(RVA = "0x1458870", Offset = "0x1458870", Length = "0x68")]
	[Token(Token = "0x60000D2")]
	private static Exception _DuplicateName(string error) { }

	[Address(RVA = "0x145856C", Offset = "0x145856C", Length = "0x5C")]
	[Token(Token = "0x60000C9")]
	private static Exception _IndexOutOfRange(string error) { }

	[Address(RVA = "0x14588D8", Offset = "0x14588D8", Length = "0x68")]
	[Token(Token = "0x60000D3")]
	private static Exception _InRowChangingEvent(string error) { }

	[Address(RVA = "0x14587A0", Offset = "0x14587A0", Length = "0x68")]
	[Token(Token = "0x60000D0")]
	private static Exception _InvalidConstraint(string error) { }

	[Address(RVA = "0x1458624", Offset = "0x1458624", Length = "0x5C")]
	[Token(Token = "0x60000CB")]
	private static Exception _InvalidEnumArgumentException(string error) { }

	[Address(RVA = "0xF220A4", Offset = "0xF220A4", Length = "0x17C")]
	[Token(Token = "0x60000CC")]
	private static Exception _InvalidEnumArgumentException(T value) { }

	[Address(RVA = "0x14585C8", Offset = "0x14585C8", Length = "0x5C")]
	[Token(Token = "0x60000CA")]
	private static Exception _InvalidOperation(string error) { }

	[Address(RVA = "0x1458940", Offset = "0x1458940", Length = "0x68")]
	[Token(Token = "0x60000D4")]
	private static Exception _NoNullAllowed(string error) { }

	[Address(RVA = "0x14589A8", Offset = "0x14589A8", Length = "0x68")]
	[Token(Token = "0x60000D5")]
	private static Exception _ReadOnly(string error) { }

	[Address(RVA = "0x1458A10", Offset = "0x1458A10", Length = "0x68")]
	[Token(Token = "0x60000D6")]
	private static Exception _RowNotInTable(string error) { }

	[Address(RVA = "0x1458A78", Offset = "0x1458A78", Length = "0x68")]
	[Token(Token = "0x60000D7")]
	private static Exception _VersionNotFound(string error) { }

	[Address(RVA = "0x1459E5C", Offset = "0x1459E5C", Length = "0x40")]
	[Token(Token = "0x6000134")]
	public static Exception AddExternalObject() { }

	[Address(RVA = "0x1459CCC", Offset = "0x1459CCC", Length = "0x40")]
	[Token(Token = "0x600012F")]
	public static Exception AddNewNotAllowNull() { }

	[Address(RVA = "0x145913C", Offset = "0x145913C", Length = "0x40")]
	[Token(Token = "0x60000EF")]
	public static Exception AddPrimaryKeyConstraint() { }

	[Address(RVA = "0x145B97C", Offset = "0x145B97C", Length = "0xB8")]
	[Token(Token = "0x6000192")]
	public static Exception AggregateException(AggregateType aggregateType, Type type) { }

	[Address(RVA = "0x1450814", Offset = "0x1450814", Length = "0x54")]
	[Token(Token = "0x60000D8")]
	public static Exception ArgumentNull(string paramName) { }

	[Address(RVA = "0x1458AE0", Offset = "0x1458AE0", Length = "0x54")]
	[Token(Token = "0x60000D9")]
	public static Exception ArgumentOutOfRange(string paramName) { }

	[Address(RVA = "0x145BE30", Offset = "0x145BE30", Length = "0x64")]
	[Token(Token = "0x600019D")]
	public static Exception AttributeValues(string name, string value1, string value2) { }

	[Address(RVA = "0x14519D0", Offset = "0x14519D0", Length = "0x40")]
	[Token(Token = "0x6000107")]
	public static Exception AutoIncrementAndDefaultValue() { }

	[Address(RVA = "0x1451990", Offset = "0x1451990", Length = "0x40")]
	[Token(Token = "0x6000106")]
	public static Exception AutoIncrementAndExpression() { }

	[Address(RVA = "0x1451CA8", Offset = "0x1451CA8", Length = "0x4C")]
	[Token(Token = "0x6000123")]
	public static Exception AutoIncrementCannotSetIfHasData(string typeName) { }

	[Address(RVA = "0x1457524", Offset = "0x1457524", Length = "0x40")]
	[Token(Token = "0x6000108")]
	public static Exception AutoIncrementSeed() { }

	[Address(RVA = "0x1458B34", Offset = "0x1458B34", Length = "0x4C")]
	[Token(Token = "0x60000DA")]
	public static Exception BadObjectPropertyAccess(string error) { }

	[Address(RVA = "0x145A63C", Offset = "0x145A63C", Length = "0x40")]
	[Token(Token = "0x6000151")]
	public static Exception BeginEditInRowChanging() { }

	[Address(RVA = "0x145A67C", Offset = "0x145A67C", Length = "0x40")]
	[Token(Token = "0x6000152")]
	public static Exception CancelEditInRowChanging() { }

	[Address(RVA = "0x1458E3C", Offset = "0x1458E3C", Length = "0x4C")]
	[Token(Token = "0x60000E3")]
	public static Exception CannotAddColumn1(string column) { }

	[Address(RVA = "0x1458E88", Offset = "0x1458E88", Length = "0x4C")]
	[Token(Token = "0x60000E4")]
	public static Exception CannotAddColumn2(string column) { }

	[Address(RVA = "0x1455A90", Offset = "0x1455A90", Length = "0x40")]
	[Token(Token = "0x60000E5")]
	public static Exception CannotAddColumn3() { }

	[Address(RVA = "0x1455AD0", Offset = "0x1455AD0", Length = "0x4C")]
	[Token(Token = "0x60000E6")]
	public static Exception CannotAddColumn4(string column) { }

	[Address(RVA = "0x1458ED4", Offset = "0x1458ED4", Length = "0x4C")]
	[Token(Token = "0x60000E7")]
	public static Exception CannotAddDuplicate(string column) { }

	[Address(RVA = "0x1458F20", Offset = "0x1458F20", Length = "0x4C")]
	[Token(Token = "0x60000E8")]
	public static Exception CannotAddDuplicate2(string table) { }

	[Address(RVA = "0x1458F6C", Offset = "0x1458F6C", Length = "0x4C")]
	[Token(Token = "0x60000E9")]
	public static Exception CannotAddDuplicate3(string table) { }

	[Address(RVA = "0x145B2F0", Offset = "0x145B2F0", Length = "0x48")]
	[Token(Token = "0x600017C")]
	public static Exception CannotChangeCaseLocale(Exception innerException) { }

	[Address(RVA = "0x145B2E8", Offset = "0x145B2E8", Length = "0x8")]
	[Token(Token = "0x600017B")]
	public static Exception CannotChangeCaseLocale() { }

	[Address(RVA = "0x1454C0C", Offset = "0x1454C0C", Length = "0x4C")]
	[Token(Token = "0x6000121")]
	public static Exception CannotChangeNamespace(string columnName) { }

	[Address(RVA = "0x1459E9C", Offset = "0x1459E9C", Length = "0x40")]
	[Token(Token = "0x6000135")]
	public static Exception CanNotClear() { }

	[Address(RVA = "0x145C37C", Offset = "0x145C37C", Length = "0x5C")]
	[Token(Token = "0x60001AF")]
	public static Exception CannotConvert(string name, string type) { }

	[Address(RVA = "0x1459D8C", Offset = "0x1459D8C", Length = "0x40")]
	[Token(Token = "0x6000132")]
	public static Exception CanNotDelete() { }

	[Address(RVA = "0x145C45C", Offset = "0x145C45C", Length = "0x40")]
	[Token(Token = "0x60001B2")]
	public static Exception CanNotDeserializeObjectType() { }

	[Address(RVA = "0x145C1C0", Offset = "0x145C1C0", Length = "0x4C")]
	[Token(Token = "0x60001A9")]
	public static Exception CannotInstantiateAbstract(string name) { }

	[Address(RVA = "0x145B870", Offset = "0x145B870", Length = "0x40")]
	[Token(Token = "0x600018E")]
	public static Exception CanNotRemoteDataTable() { }

	[Address(RVA = "0x1459038", Offset = "0x1459038", Length = "0x4C")]
	[Token(Token = "0x60000EC")]
	public static Exception CannotRemoveChildKey(string relation) { }

	[Address(RVA = "0x1458FB8", Offset = "0x1458FB8", Length = "0x40")]
	[Token(Token = "0x60000EA")]
	public static Exception CannotRemoveColumn() { }

	[Address(RVA = "0x1459084", Offset = "0x1459084", Length = "0x5C")]
	[Token(Token = "0x60000ED")]
	public static Exception CannotRemoveConstraint(string constraint, string table) { }

	[Address(RVA = "0x14590E0", Offset = "0x14590E0", Length = "0x5C")]
	[Token(Token = "0x60000EE")]
	public static Exception CannotRemoveExpression(string column, string expression) { }

	[Address(RVA = "0x1458FF8", Offset = "0x1458FF8", Length = "0x40")]
	[Token(Token = "0x60000EB")]
	public static Exception CannotRemovePrimaryKey() { }

	[Address(RVA = "0x145B830", Offset = "0x145B830", Length = "0x40")]
	[Token(Token = "0x600018D")]
	public static Exception CanNotSerializeDataTableHierarchy() { }

	[Address(RVA = "0x145B8F0", Offset = "0x145B8F0", Length = "0x40")]
	[Token(Token = "0x6000190")]
	public static Exception CanNotSerializeDataTableWithEmptyName() { }

	[Address(RVA = "0x1453AD4", Offset = "0x1453AD4", Length = "0x40")]
	[Token(Token = "0x6000128")]
	public static Exception CannotSetDateTimeModeForNonDateTimeColumns() { }

	[Address(RVA = "0x14549EC", Offset = "0x14549EC", Length = "0xA4")]
	[Token(Token = "0x600011D")]
	public static Exception CannotSetMaxLength(DataColumn column, int value) { }

	[Address(RVA = "0x14545F8", Offset = "0x14545F8", Length = "0x54")]
	[Token(Token = "0x600011E")]
	public static Exception CannotSetMaxLength2(DataColumn column) { }

	[Address(RVA = "0x145B8B0", Offset = "0x145B8B0", Length = "0x40")]
	[Token(Token = "0x600018F")]
	public static Exception CanNotSetRemotingFormat() { }

	[Address(RVA = "0x1455A34", Offset = "0x1455A34", Length = "0x5C")]
	[Token(Token = "0x6000120")]
	public static Exception CannotSetSimpleContent(string columnName, Type type) { }

	[Address(RVA = "0x1453950", Offset = "0x1453950", Length = "0x5C")]
	[Token(Token = "0x600011F")]
	public static Exception CannotSetSimpleContentType(string columnName, Type type) { }

	[Address(RVA = "0x1459A5C", Offset = "0x1459A5C", Length = "0x54")]
	[Token(Token = "0x600011B")]
	public static Exception CannotSetToNull(DataColumn column) { }

	[Address(RVA = "0x1459C4C", Offset = "0x1459C4C", Length = "0x40")]
	[Token(Token = "0x600012D")]
	public static Exception CanNotUse() { }

	[Address(RVA = "0x1459970", Offset = "0x1459970", Length = "0x4C")]
	[Token(Token = "0x6000105")]
	public static Exception CantAddConstraintToMultipleNestedTable(string tableName) { }

	[Address(RVA = "0x145320C", Offset = "0x145320C", Length = "0x40")]
	[Token(Token = "0x6000109")]
	public static Exception CantChangeDataType() { }

	[Address(RVA = "0x1453B14", Offset = "0x1453B14", Length = "0xB8")]
	[Token(Token = "0x600012A")]
	public static Exception CantChangeDateTimeMode(DataSetDateTime oldValue, DataSetDateTime newValue) { }

	[Address(RVA = "0x1458BEC", Offset = "0x1458BEC", Length = "0x4C")]
	[Token(Token = "0x60000DC")]
	public static Exception CaseInsensitiveNameConflict(string name) { }

	[Address(RVA = "0x145B2A8", Offset = "0x145B2A8", Length = "0x40")]
	[Token(Token = "0x600017A")]
	public static Exception CaseLocaleMismatch() { }

	[Address(RVA = "0x145B228", Offset = "0x145B228", Length = "0x40")]
	[Token(Token = "0x6000178")]
	public static Exception ChildTableMismatch() { }

	[Address(RVA = "0x145C174", Offset = "0x145C174", Length = "0x4C")]
	[Token(Token = "0x60001A8")]
	public static Exception CircularComplexType(string name) { }

	[Address(RVA = "0x1452DF0", Offset = "0x1452DF0", Length = "0x40")]
	[Token(Token = "0x600010B")]
	public static Exception ColumnNameRequired() { }

	[Address(RVA = "0x1458D20", Offset = "0x1458D20", Length = "0x40")]
	[Token(Token = "0x60000E0")]
	public static Exception ColumnNotInAnyTable() { }

	[Address(RVA = "0x1458CC4", Offset = "0x1458CC4", Length = "0x5C")]
	[Token(Token = "0x60000DF")]
	public static Exception ColumnNotInTheTable(string column, string table) { }

	[Address(RVA = "0x1458DF0", Offset = "0x1458DF0", Length = "0x4C")]
	[Token(Token = "0x60000E2")]
	public static Exception ColumnOutOfRange(string column) { }

	[Address(RVA = "0x1458D60", Offset = "0x1458D60", Length = "0x90")]
	[Token(Token = "0x60000E1")]
	public static Exception ColumnOutOfRange(int index) { }

	[Address(RVA = "0x14533DC", Offset = "0x14533DC", Length = "0x40")]
	[Token(Token = "0x600013D")]
	public static Exception ColumnsTypeMismatch() { }

	[Address(RVA = "0x145C330", Offset = "0x145C330", Length = "0x4C")]
	[Token(Token = "0x60001AE")]
	public static Exception ColumnTypeConflict(string name) { }

	[Address(RVA = "0x1450868", Offset = "0x1450868", Length = "0x68")]
	[Token(Token = "0x600012B")]
	public static Exception ColumnTypeNotSupported() { }

	[Address(RVA = "0x1459710", Offset = "0x1459710", Length = "0x54")]
	[Token(Token = "0x60000FC")]
	public static Exception ConstraintAddFailed(DataTable table) { }

	[Address(RVA = "0x1459690", Offset = "0x1459690", Length = "0x40")]
	[Token(Token = "0x60000FA")]
	public static Exception ConstraintForeignTable() { }

	[Address(RVA = "0x14594A0", Offset = "0x14594A0", Length = "0x90")]
	[Token(Token = "0x60000F5")]
	public static Exception ConstraintOutOfRange(int index) { }

	[Address(RVA = "0x14596D0", Offset = "0x14596D0", Length = "0x40")]
	[Token(Token = "0x60000FB")]
	public static Exception ConstraintParentValues() { }

	[Address(RVA = "0x1459764", Offset = "0x1459764", Length = "0x40")]
	[Token(Token = "0x60000FD")]
	public static Exception ConstraintRemoveFailed() { }

	[Address(RVA = "0x1459490", Offset = "0x1459490", Length = "0x10")]
	[Token(Token = "0x60000F4")]
	public static Exception ConstraintViolation(DataColumn[] columns, Object[] values) { }

	[Address(RVA = "0x14591BC", Offset = "0x14591BC", Length = "0x4C")]
	[Token(Token = "0x60000F1")]
	public static Exception ConstraintViolation(string constraint) { }

	[Address(RVA = "0x145C730", Offset = "0x145C730", Length = "0x90")]
	[Token(Token = "0x60001BD")]
	public static Exception ConvertFailed(Type type1, Type type2) { }

	[Address(RVA = "0x1459D4C", Offset = "0x1459D4C", Length = "0x40")]
	[Token(Token = "0x6000131")]
	public static Exception CreateChildView() { }

	[Address(RVA = "0x145B5D0", Offset = "0x145B5D0", Length = "0x4C")]
	[Token(Token = "0x6000186")]
	public static Exception DatasetConflictingName(string table) { }

	[Address(RVA = "0x145AC5C", Offset = "0x145AC5C", Length = "0x4C")]
	[Token(Token = "0x6000166")]
	public static Exception DataSetUnsupportedSchema(string ns) { }

	[Address(RVA = "0x145C600", Offset = "0x145C600", Length = "0x40")]
	[Token(Token = "0x60001B8")]
	public static Exception DataTableInferenceNotSupported() { }

	[Address(RVA = "0x145C05C", Offset = "0x145C05C", Length = "0x40")]
	[Token(Token = "0x60001A4")]
	public static Exception DatatypeNotDefined() { }

	[Address(RVA = "0x1453C24", Offset = "0x1453C24", Length = "0x40")]
	[Token(Token = "0x600010C")]
	public static Exception DefaultValueAndAutoIncrement() { }

	[Address(RVA = "0x1453C64", Offset = "0x1453C64", Length = "0xA8")]
	[Token(Token = "0x600010E")]
	public static Exception DefaultValueColumnDataType(string column, Type defaultType, Type columnType, Exception inner) { }

	[Address(RVA = "0x145383C", Offset = "0x145383C", Length = "0x114")]
	[Token(Token = "0x600010D")]
	public static Exception DefaultValueDataType(string column, Type defaultType, Type columnType, Exception inner) { }

	[Address(RVA = "0x145A83C", Offset = "0x145A83C", Length = "0x40")]
	[Token(Token = "0x6000159")]
	public static Exception DeletedRowInaccessible() { }

	[Address(RVA = "0x145A6BC", Offset = "0x145A6BC", Length = "0x40")]
	[Token(Token = "0x6000153")]
	public static Exception DeleteInRowDeleting() { }

	[Address(RVA = "0x145C2A4", Offset = "0x145C2A4", Length = "0x40")]
	[Token(Token = "0x60001AC")]
	public static Exception DiffgramMissingSQL() { }

	[Address(RVA = "0x145C258", Offset = "0x145C258", Length = "0x4C")]
	[Token(Token = "0x60001AB")]
	public static Exception DiffgramMissingTable(string name) { }

	[Address(RVA = "0x1459530", Offset = "0x1459530", Length = "0x4C")]
	[Token(Token = "0x60000F6")]
	public static Exception DuplicateConstraint(string constraint) { }

	[Address(RVA = "0x145957C", Offset = "0x145957C", Length = "0x4C")]
	[Token(Token = "0x60000F7")]
	public static Exception DuplicateConstraintName(string constraint) { }

	[Address(RVA = "0x145C2E4", Offset = "0x145C2E4", Length = "0x4C")]
	[Token(Token = "0x60001AD")]
	public static Exception DuplicateConstraintRead(string str) { }

	[Address(RVA = "0x145C6A0", Offset = "0x145C6A0", Length = "0x4C")]
	[Token(Token = "0x60001BA")]
	public static Exception DuplicateDeclaration(string name) { }

	[Address(RVA = "0x145B0DC", Offset = "0x145B0DC", Length = "0x4C")]
	[Token(Token = "0x6000173")]
	public static Exception DuplicateRelation(string relation) { }

	[Address(RVA = "0x145B4DC", Offset = "0x145B4DC", Length = "0x4C")]
	[Token(Token = "0x6000183")]
	public static Exception DuplicateTableName(string table) { }

	[Address(RVA = "0x145B528", Offset = "0x145B528", Length = "0x5C")]
	[Token(Token = "0x6000184")]
	public static Exception DuplicateTableName2(string table, string ns) { }

	[Address(RVA = "0x145A5BC", Offset = "0x145A5BC", Length = "0x40")]
	[Token(Token = "0x600014F")]
	public static Exception EditInRowChanging() { }

	[Address(RVA = "0x145BE94", Offset = "0x145BE94", Length = "0x4C")]
	[Token(Token = "0x600019E")]
	public static Exception ElementTypeNotFound(string name) { }

	[Address(RVA = "0x145A5FC", Offset = "0x145A5FC", Length = "0x40")]
	[Token(Token = "0x6000150")]
	public static Exception EndEditInRowChanging() { }

	[Address(RVA = "0x145B268", Offset = "0x145B268", Length = "0x40")]
	[Token(Token = "0x6000179")]
	public static Exception EnforceConstraint() { }

	[Address(RVA = "0x145C890", Offset = "0x145C890", Length = "0x40")]
	[Token(Token = "0x60001C0")]
	public static Exception EnumeratorModified() { }

	[Address(RVA = "0x1453DB0", Offset = "0x1453DB0", Length = "0x78")]
	[Token(Token = "0x6000111")]
	public static Exception ExpressionAndConstraint(DataColumn column, Constraint constraint) { }

	[Address(RVA = "0x1453F70", Offset = "0x1453F70", Length = "0x40")]
	[Token(Token = "0x6000110")]
	public static Exception ExpressionAndReadOnly() { }

	[Address(RVA = "0x1453D70", Offset = "0x1453D70", Length = "0x40")]
	[Token(Token = "0x600010F")]
	public static Exception ExpressionAndUnique() { }

	[Address(RVA = "0x1453FB0", Offset = "0x1453FB0", Length = "0x40")]
	[Token(Token = "0x6000113")]
	public static Exception ExpressionCircular() { }

	[Address(RVA = "0x14599BC", Offset = "0x14599BC", Length = "0x54")]
	[Token(Token = "0x6000112")]
	public static Exception ExpressionInConstraint(DataColumn column) { }

	[Address(RVA = "0x14597A4", Offset = "0x14597A4", Length = "0x4C")]
	[Token(Token = "0x60000FE")]
	public static Exception FailedCascadeDelete(string constraint) { }

	[Address(RVA = "0x14597F0", Offset = "0x14597F0", Length = "0x4C")]
	[Token(Token = "0x60000FF")]
	public static Exception FailedCascadeUpdate(string constraint) { }

	[Address(RVA = "0x145983C", Offset = "0x145983C", Length = "0x64")]
	[Token(Token = "0x6000100")]
	public static Exception FailedClearParentTable(string table, string constraint, string childTable) { }

	[Address(RVA = "0x14598A0", Offset = "0x14598A0", Length = "0x68")]
	[Token(Token = "0x6000101")]
	public static Exception ForeignKeyViolation(string constraint, Object[] keys) { }

	[Address(RVA = "0x145A178", Offset = "0x145A178", Length = "0x40")]
	[Token(Token = "0x6000140")]
	public static Exception ForeignRelation() { }

	[Address(RVA = "0x145C6EC", Offset = "0x145C6EC", Length = "0x40")]
	[Token(Token = "0x60001BB")]
	public static Exception FoundEntity() { }

	[Address(RVA = "0x1459DCC", Offset = "0x1459DCC", Length = "0x90")]
	[Token(Token = "0x6000133")]
	public static Exception GetElementIndex(int index) { }

	[Address(RVA = "0x145A254", Offset = "0x145A254", Length = "0x5C")]
	[Token(Token = "0x6000143")]
	public static Exception GetParentRowTableMismatch(string t1, string t2) { }

	[Address(RVA = "0x145464C", Offset = "0x145464C", Length = "0x54")]
	[Token(Token = "0x6000122")]
	public static Exception HasToBeStringType(DataColumn column) { }

	[Address(RVA = "0x1459AFC", Offset = "0x1459AFC", Length = "0x4C")]
	[Token(Token = "0x6000125")]
	public static Exception IComparableNotImplemented(string typeName) { }

	[Address(RVA = "0x145AE34", Offset = "0x145AE34", Length = "0xDC")]
	[Token(Token = "0x600016D")]
	public static Exception IndexKeyLength(int length, int keyLength) { }

	[Address(RVA = "0x1459EDC", Offset = "0x1459EDC", Length = "0x40")]
	[Token(Token = "0x6000136")]
	public static Exception InsertExternalObject() { }

	[Address(RVA = "0x145C81C", Offset = "0x145C81C", Length = "0x74")]
	[Token(Token = "0x60001BF")]
	internal static Exception InternalRBTreeError(RBTreeError internalError) { }

	[Address(RVA = "0x1459AB0", Offset = "0x1459AB0", Length = "0x4C")]
	[Token(Token = "0x6000124")]
	public static Exception INullableUDTwithoutStaticNull(string typeName) { }

	[Address(RVA = "0x145BDD4", Offset = "0x145BDD4", Length = "0x5C")]
	[Token(Token = "0x600019C")]
	public static Exception InvalidAttributeValue(string name, string value) { }

	[Address(RVA = "0x1459B94", Offset = "0x1459B94", Length = "0x6C")]
	[Token(Token = "0x6000127")]
	public static Exception InvalidDataColumnMapping(Type type) { }

	[Address(RVA = "0x1453BCC", Offset = "0x1453BCC", Length = "0x58")]
	[Token(Token = "0x6000129")]
	public static Exception InvalidDateTimeMode(DataSetDateTime mode) { }

	[Address(RVA = "0x145C7C0", Offset = "0x145C7C0", Length = "0x5C")]
	[Token(Token = "0x60001BE")]
	internal static Exception InvalidDuplicateNamedSimpleTypeDelaration(string stName, string errorStr) { }

	[Address(RVA = "0x145C0DC", Offset = "0x145C0DC", Length = "0x4C")]
	[Token(Token = "0x60001A6")]
	public static Exception InvalidField(string name) { }

	[Address(RVA = "0x145C20C", Offset = "0x145C20C", Length = "0x4C")]
	[Token(Token = "0x60001AA")]
	public static Exception InvalidKey(string name) { }

	[Address(RVA = "0x145A4A4", Offset = "0x145A4A4", Length = "0x4C")]
	[Token(Token = "0x600014B")]
	public static Exception InValidNestedRelation(string childTableName) { }

	[Address(RVA = "0x1458C84", Offset = "0x1458C84", Length = "0x40")]
	[Token(Token = "0x60000DE")]
	public static Exception InvalidOffsetLength() { }

	[Address(RVA = "0x145A4F0", Offset = "0x145A4F0", Length = "0x4C")]
	[Token(Token = "0x600014C")]
	public static Exception InvalidParentNamespaceinNestedRelation(string childTableName) { }

	[Address(RVA = "0x1453080", Offset = "0x1453080", Length = "0x4C")]
	[Token(Token = "0x60001B1")]
	public static Exception InvalidPrefix(string name) { }

	[Address(RVA = "0x145B338", Offset = "0x145B338", Length = "0x58")]
	[Token(Token = "0x600017D")]
	public static Exception InvalidRemotingFormat(SerializationFormat mode) { }

	[Address(RVA = "0x145AB90", Offset = "0x145AB90", Length = "0x40")]
	[Token(Token = "0x6000163")]
	public static Exception InvalidRowBitPattern() { }

	[Address(RVA = "0x145AB38", Offset = "0x145AB38", Length = "0x58")]
	[Token(Token = "0x6000162")]
	public static Exception InvalidRowState(DataRowState state) { }

	[Address(RVA = "0x145A8FC", Offset = "0x145A8FC", Length = "0x40")]
	[Token(Token = "0x600015C")]
	public static Exception InvalidRowVersion() { }

	[Address(RVA = "0x145C128", Offset = "0x145C128", Length = "0x4C")]
	[Token(Token = "0x60001A7")]
	public static Exception InvalidSelector(string name) { }

	[Address(RVA = "0x145B490", Offset = "0x145B490", Length = "0x4C")]
	[Token(Token = "0x6000182")]
	public static Exception InvalidSortString(string sort) { }

	[Address(RVA = "0x145BA34", Offset = "0x145BA34", Length = "0x94")]
	[Token(Token = "0x6000193")]
	public static Exception InvalidStorageType(TypeCode typecode) { }

	[Address(RVA = "0x145C49C", Offset = "0x145C49C", Length = "0x40")]
	[Token(Token = "0x60001B3")]
	public static Exception IsDataSetAttributeMissingInSchema() { }

	[Address(RVA = "0x145A1B8", Offset = "0x145A1B8", Length = "0x40")]
	[Token(Token = "0x6000141")]
	public static Exception KeyColumnsIdentical() { }

	[Address(RVA = "0x145A06C", Offset = "0x145A06C", Length = "0x4C")]
	[Token(Token = "0x600013B")]
	public static Exception KeyDuplicateColumns(string columnName) { }

	[Address(RVA = "0x145A0F8", Offset = "0x145A0F8", Length = "0x40")]
	[Token(Token = "0x600013E")]
	public static Exception KeyLengthMismatch() { }

	[Address(RVA = "0x145A138", Offset = "0x145A138", Length = "0x40")]
	[Token(Token = "0x600013F")]
	public static Exception KeyLengthZero() { }

	[Address(RVA = "0x1459F9C", Offset = "0x1459F9C", Length = "0x40")]
	[Token(Token = "0x6000139")]
	public static Exception KeyNoColumns() { }

	[Address(RVA = "0x1459208", Offset = "0x1459208", Length = "0x118")]
	[Token(Token = "0x60000F2")]
	public static string KeysToString(Object[] keys) { }

	[Address(RVA = "0x1459F5C", Offset = "0x1459F5C", Length = "0x40")]
	[Token(Token = "0x6000138")]
	public static Exception KeyTableMismatch() { }

	[Address(RVA = "0x1459FDC", Offset = "0x1459FDC", Length = "0x90")]
	[Token(Token = "0x600013A")]
	public static Exception KeyTooManyColumns(int cols) { }

	[Address(RVA = "0x1455C80", Offset = "0x1455C80", Length = "0x54")]
	[Token(Token = "0x600011C")]
	public static Exception LongerThanMaxLength(DataColumn column) { }

	[Address(RVA = "0x145A3D8", Offset = "0x145A3D8", Length = "0x4C")]
	[Token(Token = "0x6000148")]
	public static Exception LoopInNestedRelations(string tableName) { }

	[Address(RVA = "0x1456CB8", Offset = "0x1456CB8", Length = "0x48")]
	[Token(Token = "0x6000103")]
	public static string MaxLengthViolationText(string columnName) { }

	[Address(RVA = "0x145C72C", Offset = "0x145C72C", Length = "0x4")]
	[Token(Token = "0x60001BC")]
	public static Exception MergeFailed(string name) { }

	[Address(RVA = "0x145ACA8", Offset = "0x145ACA8", Length = "0x4C")]
	[Token(Token = "0x6000167")]
	public static Exception MergeMissingDefinition(string obj) { }

	[Address(RVA = "0x145C09C", Offset = "0x145C09C", Length = "0x40")]
	[Token(Token = "0x60001A5")]
	public static Exception MismatchKeyLength() { }

	[Address(RVA = "0x145BD78", Offset = "0x145BD78", Length = "0x5C")]
	[Token(Token = "0x600019B")]
	public static Exception MissingAttribute(string element, string attribute) { }

	[Address(RVA = "0x145BD58", Offset = "0x145BD58", Length = "0x20")]
	[Token(Token = "0x600019A")]
	public static Exception MissingAttribute(string attribute) { }

	[Address(RVA = "0x145C3D8", Offset = "0x145C3D8", Length = "0x84")]
	[Token(Token = "0x60001B0")]
	public static Exception MissingRefer(string name) { }

	[Address(RVA = "0x145C568", Offset = "0x145C568", Length = "0x4C")]
	[Token(Token = "0x60001B6")]
	public static Exception MultipleParentRows(string tableQName) { }

	[Address(RVA = "0x145AAF8", Offset = "0x145AAF8", Length = "0x40")]
	[Token(Token = "0x6000161")]
	public static Exception MultipleParents() { }

	[Address(RVA = "0x145B450", Offset = "0x145B450", Length = "0x40")]
	[Token(Token = "0x6000181")]
	public static Exception MultipleTextOnlyColumns() { }

	[Address(RVA = "0x1458C38", Offset = "0x1458C38", Length = "0x4C")]
	[Token(Token = "0x60000DD")]
	public static Exception NamespaceNameConflict(string name) { }

	[Address(RVA = "0x14595C8", Offset = "0x14595C8", Length = "0x88")]
	[Token(Token = "0x60000F8")]
	public static Exception NeededForForeignKeyConstraint(UniqueConstraint key, ForeignKeyConstraint fk) { }

	[Address(RVA = "0x145BBBC", Offset = "0x145BBBC", Length = "0x40")]
	[Token(Token = "0x6000196")]
	public static Exception NegativeMinimumCapacity() { }

	[Address(RVA = "0x145C51C", Offset = "0x145C51C", Length = "0x4C")]
	[Token(Token = "0x60001B5")]
	public static Exception NestedCircular(string name) { }

	[Address(RVA = "0x145917C", Offset = "0x145917C", Length = "0x40")]
	[Token(Token = "0x60000F0")]
	public static Exception NoConstraintName() { }

	[Address(RVA = "0x145A73C", Offset = "0x145A73C", Length = "0x40")]
	[Token(Token = "0x6000155")]
	public static Exception NoCurrentData() { }

	[Address(RVA = "0x1455D6C", Offset = "0x1455D6C", Length = "0x4C")]
	[Token(Token = "0x6000114")]
	public static Exception NonUniqueValues(string column) { }

	[Address(RVA = "0x145A77C", Offset = "0x145A77C", Length = "0x40")]
	[Token(Token = "0x6000156")]
	public static Exception NoOriginalData() { }

	[Address(RVA = "0x145A7BC", Offset = "0x145A7BC", Length = "0x40")]
	[Token(Token = "0x6000157")]
	public static Exception NoProposedData() { }

	[Address(RVA = "0x145B410", Offset = "0x145B410", Length = "0x40")]
	[Token(Token = "0x6000180")]
	public static Exception NoTableName() { }

	[Address(RVA = "0x1456E2C", Offset = "0x1456E2C", Length = "0x48")]
	[Token(Token = "0x6000104")]
	public static string NotAllowDBNullViolationText(string columnName) { }

	[Address(RVA = "0x1459D0C", Offset = "0x1459D0C", Length = "0x40")]
	[Token(Token = "0x6000130")]
	public static Exception NotOpen() { }

	[Address(RVA = "0x145324C", Offset = "0x145324C", Length = "0x40")]
	[Token(Token = "0x600010A")]
	public static Exception NullDataType() { }

	[Address(RVA = "0x1455CD4", Offset = "0x1455CD4", Length = "0x4C")]
	[Token(Token = "0x6000115")]
	public static Exception NullKeyValues(string column) { }

	[Address(RVA = "0x145BB7C", Offset = "0x145BB7C", Length = "0x40")]
	[Token(Token = "0x6000195")]
	public static Exception NullRange() { }

	[Address(RVA = "0x1455D20", Offset = "0x1455D20", Length = "0x4C")]
	[Token(Token = "0x6000116")]
	public static Exception NullValues(string column) { }

	[Address(RVA = "0x145A464", Offset = "0x145A464", Length = "0x40")]
	[Token(Token = "0x600014A")]
	public static Exception ParentOrChildColumnsDoNotHaveDataSet() { }

	[Address(RVA = "0x145B1E8", Offset = "0x145B1E8", Length = "0x40")]
	[Token(Token = "0x6000177")]
	public static Exception ParentTableMismatch() { }

	[Address(RVA = "0x145C5B4", Offset = "0x145C5B4", Length = "0x4C")]
	[Token(Token = "0x60001B7")]
	public static Exception PolymorphismNotSupported(string typeName) { }

	[Address(RVA = "0x145BBFC", Offset = "0x145BBFC", Length = "0xDC")]
	[Token(Token = "0x6000197")]
	public static Exception ProblematicChars(char charValue) { }

	[Address(RVA = "0x145BAC8", Offset = "0x145BAC8", Length = "0xB4")]
	[Token(Token = "0x6000194")]
	public static Exception RangeArgument(int min, int max) { }

	[Address(RVA = "0x1459A10", Offset = "0x1459A10", Length = "0x4C")]
	[Token(Token = "0x6000118")]
	public static Exception ReadOnly(string column) { }

	[Address(RVA = "0x1454DA0", Offset = "0x1454DA0", Length = "0x40")]
	[Token(Token = "0x6000117")]
	public static Exception ReadOnlyAndExpression() { }

	[Address(RVA = "0x145ADF4", Offset = "0x145ADF4", Length = "0x40")]
	[Token(Token = "0x600016C")]
	public static Exception RecordStateRange() { }

	[Address(RVA = "0x145AD34", Offset = "0x145AD34", Length = "0x40")]
	[Token(Token = "0x6000169")]
	public static Exception RelationAlreadyExists() { }

	[Address(RVA = "0x145AF8C", Offset = "0x145AF8C", Length = "0x40")]
	[Token(Token = "0x600016F")]
	public static Exception RelationAlreadyInOtherDataSet() { }

	[Address(RVA = "0x145AFCC", Offset = "0x145AFCC", Length = "0x40")]
	[Token(Token = "0x6000170")]
	public static Exception RelationAlreadyInTheDataSet() { }

	[Address(RVA = "0x145BFC4", Offset = "0x145BFC4", Length = "0x4C")]
	[Token(Token = "0x60001A2")]
	public static Exception RelationChildKeyMissing(string rel) { }

	[Address(RVA = "0x145BF2C", Offset = "0x145BF2C", Length = "0x4C")]
	[Token(Token = "0x60001A0")]
	public static Exception RelationChildNameMissing(string rel) { }

	[Address(RVA = "0x145A0B8", Offset = "0x145A0B8", Length = "0x40")]
	[Token(Token = "0x600013C")]
	public static Exception RelationDataSetMismatch() { }

	[Address(RVA = "0x145B168", Offset = "0x145B168", Length = "0x40")]
	[Token(Token = "0x6000175")]
	public static Exception RelationDataSetNull() { }

	[Address(RVA = "0x145A424", Offset = "0x145A424", Length = "0x40")]
	[Token(Token = "0x6000149")]
	public static Exception RelationDoesNotExist() { }

	[Address(RVA = "0x145A30C", Offset = "0x145A30C", Length = "0x40")]
	[Token(Token = "0x6000145")]
	public static Exception RelationForeignRow() { }

	[Address(RVA = "0x145A1F8", Offset = "0x145A1F8", Length = "0x5C")]
	[Token(Token = "0x6000142")]
	public static Exception RelationForeignTable(string t1, string t2) { }

	[Address(RVA = "0x145A34C", Offset = "0x145A34C", Length = "0x40")]
	[Token(Token = "0x6000146")]
	public static Exception RelationNestedReadOnly() { }

	[Address(RVA = "0x145B00C", Offset = "0x145B00C", Length = "0x4C")]
	[Token(Token = "0x6000171")]
	public static Exception RelationNotInTheDataSet(string relation) { }

	[Address(RVA = "0x145B058", Offset = "0x145B058", Length = "0x84")]
	[Token(Token = "0x6000172")]
	public static Exception RelationOutOfRange(object index) { }

	[Address(RVA = "0x145BEE0", Offset = "0x145BEE0", Length = "0x4C")]
	[Token(Token = "0x600019F")]
	public static Exception RelationParentNameMissing(string rel) { }

	[Address(RVA = "0x145BF78", Offset = "0x145BF78", Length = "0x4C")]
	[Token(Token = "0x60001A1")]
	public static Exception RelationTableKeyMissing(string rel) { }

	[Address(RVA = "0x145B128", Offset = "0x145B128", Length = "0x40")]
	[Token(Token = "0x6000174")]
	public static Exception RelationTableNull() { }

	[Address(RVA = "0x145B1A8", Offset = "0x145B1A8", Length = "0x40")]
	[Token(Token = "0x6000176")]
	public static Exception RelationTableWasRemoved() { }

	[Address(RVA = "0x1459F1C", Offset = "0x1459F1C", Length = "0x40")]
	[Token(Token = "0x6000137")]
	public static Exception RemoveExternalObject() { }

	[Address(RVA = "0x1459908", Offset = "0x1459908", Length = "0x68")]
	[Token(Token = "0x6000102")]
	public static Exception RemoveParentRow(ForeignKeyConstraint constraint) { }

	[Address(RVA = "0x145AF10", Offset = "0x145AF10", Length = "0x7C")]
	[Token(Token = "0x600016E")]
	public static Exception RemovePrimaryKey(DataTable table) { }

	[Address(RVA = "0x145A87C", Offset = "0x145A87C", Length = "0x40")]
	[Token(Token = "0x600015A")]
	public static Exception RowAlreadyDeleted() { }

	[Address(RVA = "0x145AD74", Offset = "0x145AD74", Length = "0x40")]
	[Token(Token = "0x600016A")]
	public static Exception RowAlreadyInOtherCollection() { }

	[Address(RVA = "0x145ADB4", Offset = "0x145ADB4", Length = "0x40")]
	[Token(Token = "0x600016B")]
	public static Exception RowAlreadyInTheCollection() { }

	[Address(RVA = "0x145AAB8", Offset = "0x145AAB8", Length = "0x40")]
	[Token(Token = "0x6000160")]
	public static Exception RowAlreadyRemoved() { }

	[Address(RVA = "0x145A8BC", Offset = "0x145A8BC", Length = "0x40")]
	[Token(Token = "0x600015B")]
	public static Exception RowEmpty() { }

	[Address(RVA = "0x145AA6C", Offset = "0x145AA6C", Length = "0x4C")]
	[Token(Token = "0x600015F")]
	public static Exception RowInsertMissing(string tableName) { }

	[Address(RVA = "0x145A9CC", Offset = "0x145A9CC", Length = "0xA0")]
	[Token(Token = "0x600015E")]
	public static Exception RowInsertTwice(int index, string tableName) { }

	[Address(RVA = "0x145A53C", Offset = "0x145A53C", Length = "0x40")]
	[Token(Token = "0x600014D")]
	public static Exception RowNotInTheDataSet() { }

	[Address(RVA = "0x145A57C", Offset = "0x145A57C", Length = "0x40")]
	[Token(Token = "0x600014E")]
	public static Exception RowNotInTheTable() { }

	[Address(RVA = "0x145A93C", Offset = "0x145A93C", Length = "0x90")]
	[Token(Token = "0x600015D")]
	public static Exception RowOutOfRange(int index) { }

	[Address(RVA = "0x145A7FC", Offset = "0x145A7FC", Length = "0x40")]
	[Token(Token = "0x6000158")]
	public static Exception RowRemovedFromTheTable() { }

	[Address(RVA = "0x145B584", Offset = "0x145B584", Length = "0x4C")]
	[Token(Token = "0x6000185")]
	public static Exception SelfnestedDatasetConflictingName(string table) { }

	[Address(RVA = "0x145AC10", Offset = "0x145AC10", Length = "0x4C")]
	[Token(Token = "0x6000165")]
	internal static Exception SetDataSetNameConflicting(string name) { }

	[Address(RVA = "0x145ABD0", Offset = "0x145ABD0", Length = "0x40")]
	[Token(Token = "0x6000164")]
	internal static Exception SetDataSetNameToEmpty() { }

	[Address(RVA = "0x1455100", Offset = "0x1455100", Length = "0xD8")]
	[Token(Token = "0x600011A")]
	public static Exception SetFailed(object value, DataColumn column, Type type, Exception innerException) { }

	[Address(RVA = "0x1459C00", Offset = "0x1459C00", Length = "0x4C")]
	[Token(Token = "0x600012C")]
	public static Exception SetFailed(string name) { }

	[Address(RVA = "0x1459C8C", Offset = "0x1459C8C", Length = "0x40")]
	[Token(Token = "0x600012E")]
	public static Exception SetIListObject() { }

	[Address(RVA = "0x145A2B0", Offset = "0x145A2B0", Length = "0x5C")]
	[Token(Token = "0x6000144")]
	public static Exception SetParentRowTableMismatch(string t1, string t2) { }

	[Address(RVA = "0x145BD18", Offset = "0x145BD18", Length = "0x40")]
	[Token(Token = "0x6000199")]
	public static Exception SimpleTypeNotSupported() { }

	[Address(RVA = "0x145BCD8", Offset = "0x145BCD8", Length = "0x40")]
	[Token(Token = "0x6000198")]
	public static Exception StorageSetFailed() { }

	[Address(RVA = "0x145B61C", Offset = "0x145B61C", Length = "0x40")]
	[Token(Token = "0x6000187")]
	public static Exception TableAlreadyInOtherDataSet() { }

	[Address(RVA = "0x145B65C", Offset = "0x145B65C", Length = "0x40")]
	[Token(Token = "0x6000188")]
	public static Exception TableAlreadyInTheDataSet() { }

	[Address(RVA = "0x145B3D0", Offset = "0x145B3D0", Length = "0x40")]
	[Token(Token = "0x600017F")]
	public static Exception TableCannotAddToSimpleContent() { }

	[Address(RVA = "0x145A38C", Offset = "0x145A38C", Length = "0x4C")]
	[Token(Token = "0x6000147")]
	public static Exception TableCantBeNestedInTwoTables(string tableName) { }

	[Address(RVA = "0x145B390", Offset = "0x145B390", Length = "0x40")]
	[Token(Token = "0x600017E")]
	public static Exception TableForeignPrimaryKey() { }

	[Address(RVA = "0x145B7B8", Offset = "0x145B7B8", Length = "0x78")]
	[Token(Token = "0x600018C")]
	public static Exception TableInConstraint(DataTable table, Constraint constraint) { }

	[Address(RVA = "0x145B778", Offset = "0x145B778", Length = "0x40")]
	[Token(Token = "0x600018B")]
	public static Exception TableInRelation() { }

	[Address(RVA = "0x145B930", Offset = "0x145B930", Length = "0x4C")]
	[Token(Token = "0x6000191")]
	public static Exception TableNotFound(string tableName) { }

	[Address(RVA = "0x145B72C", Offset = "0x145B72C", Length = "0x4C")]
	[Token(Token = "0x600018A")]
	public static Exception TableNotInTheDataSet(string table) { }

	[Address(RVA = "0x145B69C", Offset = "0x145B69C", Length = "0x90")]
	[Token(Token = "0x6000189")]
	public static Exception TableOutOfRange(int index) { }

	[Address(RVA = "0x145ACF4", Offset = "0x145ACF4", Length = "0x40")]
	[Token(Token = "0x6000168")]
	public static Exception TablesInDifferentSets() { }

	[Address(RVA = "0x1458680", Offset = "0x1458680", Length = "0x50")]
	[Token(Token = "0x60000CD")]
	private static void ThrowDataException(string error, Exception innerException) { }

	[Address(RVA = "0x145C640", Offset = "0x145C640", Length = "0x60")]
	[Token(Token = "0x60001B9")]
	internal static void ThrowMultipleTargetConverter(Exception innerException) { }

	[Address(RVA = "0x145C4DC", Offset = "0x145C4DC", Length = "0x40")]
	[Token(Token = "0x60001B4")]
	public static Exception TooManyIsDataSetAtributeInSchema() { }

	[Address(RVA = "0x14582E4", Offset = "0x14582E4", Length = "0x98")]
	[Token(Token = "0x60000C1")]
	private static void TraceException(string trace, Exception e) { }

	[Address(RVA = "0x145837C", Offset = "0x145837C", Length = "0x50")]
	[Token(Token = "0x60000C2")]
	internal static Exception TraceExceptionAsReturnValue(Exception e) { }

	[Address(RVA = "0x1453F20", Offset = "0x1453F20", Length = "0x50")]
	[Token(Token = "0x60000C3")]
	internal static Exception TraceExceptionForCapture(Exception e) { }

	[Address(RVA = "0x1454164", Offset = "0x1454164", Length = "0x50")]
	[Token(Token = "0x60000C4")]
	internal static Exception TraceExceptionWithoutRethrow(Exception e) { }

	[Address(RVA = "0x1458B80", Offset = "0x1458B80", Length = "0x6C")]
	[Token(Token = "0x60000DB")]
	public static Exception TypeNotAllowed(Type type) { }

	[Address(RVA = "0x1459B48", Offset = "0x1459B48", Length = "0x4C")]
	[Token(Token = "0x6000126")]
	public static Exception UDTImplementsIChangeTrackingButnotIRevertible(string typeName) { }

	[Address(RVA = "0x145C010", Offset = "0x145C010", Length = "0x4C")]
	[Token(Token = "0x60001A3")]
	public static Exception UndefinedDatatype(string name) { }

	[Address(RVA = "0x1455760", Offset = "0x1455760", Length = "0x40")]
	[Token(Token = "0x6000119")]
	public static Exception UniqueAndExpression() { }

	[Address(RVA = "0x1459650", Offset = "0x1459650", Length = "0x40")]
	[Token(Token = "0x60000F9")]
	public static Exception UniqueConstraintViolation() { }

	[Address(RVA = "0x1459320", Offset = "0x1459320", Length = "0x170")]
	[Token(Token = "0x60000F3")]
	public static string UniqueConstraintViolationText(DataColumn[] columns, Object[] values) { }

	[Address(RVA = "0x145A6FC", Offset = "0x145A6FC", Length = "0x40")]
	[Token(Token = "0x6000154")]
	public static Exception ValueArrayLength() { }

}

