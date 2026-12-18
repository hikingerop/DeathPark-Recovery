namespace System.Dynamic;

[Token(Token = "0x2000263")]
public class DynamicMetaObject
{
	[Token(Token = "0x4000443")]
	public static readonly DynamicMetaObject[] EmptyMetaObjects; //Field offset: 0x0
	[Token(Token = "0x4000444")]
	private static readonly object s_noValueSentinel; //Field offset: 0x8
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000445")]
	private readonly object _value; //Field offset: 0x10
	[CompilerGenerated]
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000446")]
	private readonly Expression <Expression>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000447")]
	private readonly BindingRestrictions <Restrictions>k__BackingField; //Field offset: 0x20

	[Token(Token = "0x1700025C")]
	public Expression Expression
	{
		[Address(RVA = "0x141733C", Offset = "0x141733C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000BAD")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700025F")]
	public bool HasValue
	{
		[Address(RVA = "0x141613C", Offset = "0x141613C", Length = "0x68")]
		[Token(Token = "0x6000BB0")]
		 get { } //Length: 104
	}

	[Token(Token = "0x17000261")]
	public Type LimitType
	{
		[Address(RVA = "0x1416230", Offset = "0x1416230", Length = "0x34")]
		[Token(Token = "0x6000BB2")]
		 get { } //Length: 52
	}

	[Token(Token = "0x1700025D")]
	public BindingRestrictions Restrictions
	{
		[Address(RVA = "0x1417344", Offset = "0x1417344", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000BAE")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000260")]
	public Type RuntimeType
	{
		[Address(RVA = "0x141734C", Offset = "0x141734C", Length = "0x78")]
		[Token(Token = "0x6000BB1")]
		 get { } //Length: 120
	}

	[Token(Token = "0x1700025E")]
	public object Value
	{
		[Address(RVA = "0x1416118", Offset = "0x1416118", Length = "0x24")]
		[Token(Token = "0x6000BAF")]
		 get { } //Length: 36
	}

	[Address(RVA = "0x1417BC0", Offset = "0x1417BC0", Length = "0xE8")]
	[Token(Token = "0x6000BC1")]
	private static DynamicMetaObject() { }

	[Address(RVA = "0x1417248", Offset = "0x1417248", Length = "0xD0")]
	[Token(Token = "0x6000BAB")]
	public DynamicMetaObject(Expression expression, BindingRestrictions restrictions) { }

	[Address(RVA = "0x1417318", Offset = "0x1417318", Length = "0x24")]
	[Token(Token = "0x6000BAC")]
	public DynamicMetaObject(Expression expression, BindingRestrictions restrictions, object value) { }

	[Address(RVA = "0x14178FC", Offset = "0x14178FC", Length = "0x80")]
	[Token(Token = "0x6000BBE")]
	public override DynamicMetaObject BindBinaryOperation(BinaryOperationBinder binder, DynamicMetaObject arg) { }

	[Address(RVA = "0x14173C4", Offset = "0x14173C4", Length = "0x78")]
	[Token(Token = "0x6000BB3")]
	public override DynamicMetaObject BindConvert(ConvertBinder binder) { }

	[Address(RVA = "0x141780C", Offset = "0x141780C", Length = "0x80")]
	[Token(Token = "0x6000BBC")]
	public override DynamicMetaObject BindCreateInstance(CreateInstanceBinder binder, DynamicMetaObject[] args) { }

	[Address(RVA = "0x141769C", Offset = "0x141769C", Length = "0x80")]
	[Token(Token = "0x6000BB9")]
	public override DynamicMetaObject BindDeleteIndex(DeleteIndexBinder binder, DynamicMetaObject[] indexes) { }

	[Address(RVA = "0x1417524", Offset = "0x1417524", Length = "0x78")]
	[Token(Token = "0x6000BB6")]
	public override DynamicMetaObject BindDeleteMember(DeleteMemberBinder binder) { }

	[Address(RVA = "0x141759C", Offset = "0x141759C", Length = "0x78")]
	[Token(Token = "0x6000BB7")]
	public override DynamicMetaObject BindGetIndex(GetIndexBinder binder, DynamicMetaObject[] indexes) { }

	[Address(RVA = "0x141743C", Offset = "0x141743C", Length = "0x70")]
	[Token(Token = "0x6000BB4")]
	public override DynamicMetaObject BindGetMember(GetMemberBinder binder) { }

	[Address(RVA = "0x1417794", Offset = "0x1417794", Length = "0x78")]
	[Token(Token = "0x6000BBB")]
	public override DynamicMetaObject BindInvoke(InvokeBinder binder, DynamicMetaObject[] args) { }

	[Address(RVA = "0x141771C", Offset = "0x141771C", Length = "0x78")]
	[Token(Token = "0x6000BBA")]
	public override DynamicMetaObject BindInvokeMember(InvokeMemberBinder binder, DynamicMetaObject[] args) { }

	[Address(RVA = "0x1417614", Offset = "0x1417614", Length = "0x88")]
	[Token(Token = "0x6000BB8")]
	public override DynamicMetaObject BindSetIndex(SetIndexBinder binder, DynamicMetaObject[] indexes, DynamicMetaObject value) { }

	[Address(RVA = "0x14174AC", Offset = "0x14174AC", Length = "0x78")]
	[Token(Token = "0x6000BB5")]
	public override DynamicMetaObject BindSetMember(SetMemberBinder binder, DynamicMetaObject value) { }

	[Address(RVA = "0x141788C", Offset = "0x141788C", Length = "0x70")]
	[Token(Token = "0x6000BBD")]
	public override DynamicMetaObject BindUnaryOperation(UnaryOperationBinder binder) { }

	[Address(RVA = "0x1417A10", Offset = "0x1417A10", Length = "0x1B0")]
	[Token(Token = "0x6000BC0")]
	public static DynamicMetaObject Create(object value, Expression expression) { }

	[Address(RVA = "0x141733C", Offset = "0x141733C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000BAD")]
	public Expression get_Expression() { }

	[Address(RVA = "0x141613C", Offset = "0x141613C", Length = "0x68")]
	[Token(Token = "0x6000BB0")]
	public bool get_HasValue() { }

	[Address(RVA = "0x1416230", Offset = "0x1416230", Length = "0x34")]
	[Token(Token = "0x6000BB2")]
	public Type get_LimitType() { }

	[Address(RVA = "0x1417344", Offset = "0x1417344", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000BAE")]
	public BindingRestrictions get_Restrictions() { }

	[Address(RVA = "0x141734C", Offset = "0x141734C", Length = "0x78")]
	[Token(Token = "0x6000BB1")]
	public Type get_RuntimeType() { }

	[Address(RVA = "0x1416118", Offset = "0x1416118", Length = "0x24")]
	[Token(Token = "0x6000BAF")]
	public object get_Value() { }

	[Address(RVA = "0x141797C", Offset = "0x141797C", Length = "0x94")]
	[Token(Token = "0x6000BBF")]
	public override IEnumerable<String> GetDynamicMemberNames() { }

}

