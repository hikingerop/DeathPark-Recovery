namespace System.Dynamic;

[Token(Token = "0x2000264")]
public abstract class DynamicMetaObjectBinder : CallSiteBinder
{

	[Token(Token = "0x17000263")]
	internal override bool IsStandardBinder
	{
		[Address(RVA = "0x1418554", Offset = "0x1418554", Length = "0x8")]
		[Token(Token = "0x6000BC8")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x17000262")]
	public override Type ReturnType
	{
		[Address(RVA = "0x1417D00", Offset = "0x1417D00", Length = "0x30")]
		[Token(Token = "0x6000BC3")]
		 get { } //Length: 48
	}

	[Address(RVA = "0x1417CA8", Offset = "0x1417CA8", Length = "0x58")]
	[Token(Token = "0x6000BC2")]
	protected DynamicMetaObjectBinder() { }

	[Address(RVA = "0x1417D30", Offset = "0x1417D30", Length = "0x5CC")]
	[Token(Token = "0x6000BC4")]
	public virtual Expression Bind(Object[] args, ReadOnlyCollection<ParameterExpression> parameters, LabelTarget returnLabel) { }

	[Token(Token = "0x6000BC6")]
	public abstract DynamicMetaObject Bind(DynamicMetaObject target, DynamicMetaObject[] args) { }

	[Address(RVA = "0x14182FC", Offset = "0x14182FC", Length = "0x198")]
	[Token(Token = "0x6000BC5")]
	private static DynamicMetaObject[] CreateArgumentMetaObjects(Object[] args, ReadOnlyCollection<ParameterExpression> parameters) { }

	[Address(RVA = "0x1418554", Offset = "0x1418554", Length = "0x8")]
	[Token(Token = "0x6000BC8")]
	internal override bool get_IsStandardBinder() { }

	[Address(RVA = "0x1417D00", Offset = "0x1417D00", Length = "0x30")]
	[Token(Token = "0x6000BC3")]
	public override Type get_ReturnType() { }

	[Address(RVA = "0x1418494", Offset = "0x1418494", Length = "0xC0")]
	[Token(Token = "0x6000BC7")]
	public Expression GetUpdateExpression(Type type) { }

}

