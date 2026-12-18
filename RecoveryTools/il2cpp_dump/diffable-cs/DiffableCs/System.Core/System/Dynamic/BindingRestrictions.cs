namespace System.Dynamic;

[DebuggerDisplay("{DebugView}")]
[DebuggerTypeProxy(typeof(BindingRestrictionsProxy))]
[Token(Token = "0x2000257")]
public abstract class BindingRestrictions
{
	[Token(Token = "0x200025E")]
	private sealed class BindingRestrictionsProxy
	{

	}

	[Token(Token = "0x200025B")]
	private sealed class CustomRestriction : BindingRestrictions
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400043B")]
		private readonly Expression _expression; //Field offset: 0x10

		[Address(RVA = "0x1416388", Offset = "0x1416388", Length = "0x6C")]
		[Token(Token = "0x6000B90")]
		internal CustomRestriction(Expression expression) { }

		[Address(RVA = "0x14168C4", Offset = "0x14168C4", Length = "0x70")]
		[Token(Token = "0x6000B91")]
		public virtual bool Equals(object obj) { }

		[Address(RVA = "0x1416964", Offset = "0x1416964", Length = "0x8")]
		[Token(Token = "0x6000B93")]
		internal virtual Expression GetExpression() { }

		[Address(RVA = "0x1416934", Offset = "0x1416934", Length = "0x30")]
		[Token(Token = "0x6000B92")]
		public virtual int GetHashCode() { }

	}

	[Token(Token = "0x200025D")]
	private sealed class InstanceRestriction : BindingRestrictions
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400043E")]
		private readonly Expression _expression; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400043F")]
		private readonly object _instance; //Field offset: 0x18

		[Address(RVA = "0x1416264", Offset = "0x1416264", Length = "0x70")]
		[Token(Token = "0x6000B98")]
		internal InstanceRestriction(Expression parameter, object instance) { }

		[Address(RVA = "0x1416ADC", Offset = "0x1416ADC", Length = "0x8C")]
		[Token(Token = "0x6000B99")]
		public virtual bool Equals(object obj) { }

		[Address(RVA = "0x1416BB4", Offset = "0x1416BB4", Length = "0x360")]
		[Token(Token = "0x6000B9B")]
		internal virtual Expression GetExpression() { }

		[Address(RVA = "0x1416B68", Offset = "0x1416B68", Length = "0x4C")]
		[Token(Token = "0x6000B9A")]
		public virtual int GetHashCode() { }

	}

	[Token(Token = "0x200025A")]
	private sealed class MergedRestriction : BindingRestrictions
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000439")]
		internal readonly BindingRestrictions Left; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400043A")]
		internal readonly BindingRestrictions Right; //Field offset: 0x18

		[Address(RVA = "0x1415EC4", Offset = "0x1415EC4", Length = "0x70")]
		[Token(Token = "0x6000B8E")]
		internal MergedRestriction(BindingRestrictions left, BindingRestrictions right) { }

		[Address(RVA = "0x1416768", Offset = "0x1416768", Length = "0x15C")]
		[Token(Token = "0x6000B8F")]
		internal virtual Expression GetExpression() { }

	}

	[Token(Token = "0x2000258")]
	private sealed class TestBuilder
	{
		[Token(Token = "0x2000259")]
		private struct AndNode
		{
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000437")]
			internal int Depth; //Field offset: 0x0
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x4000438")]
			internal Expression Node; //Field offset: 0x8

		}

		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000435")]
		private readonly HashSet<BindingRestrictions> _unique; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000436")]
		private readonly Stack<AndNode> _tests; //Field offset: 0x18

		[Address(RVA = "0x14166A4", Offset = "0x14166A4", Length = "0xC4")]
		[Token(Token = "0x6000B8D")]
		public TestBuilder() { }

		[Address(RVA = "0x14163F4", Offset = "0x14163F4", Length = "0x8C")]
		[Token(Token = "0x6000B8A")]
		internal void Append(BindingRestrictions restrictions) { }

		[Address(RVA = "0x1416480", Offset = "0x1416480", Length = "0x140")]
		[Token(Token = "0x6000B8C")]
		private void Push(Expression node, int depth) { }

		[Address(RVA = "0x14165C0", Offset = "0x14165C0", Length = "0xE4")]
		[Token(Token = "0x6000B8B")]
		internal Expression ToExpression() { }

	}

	[Token(Token = "0x200025C")]
	private sealed class TypeRestriction : BindingRestrictions
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400043C")]
		private readonly Expression _expression; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400043D")]
		private readonly Type _type; //Field offset: 0x18

		[Address(RVA = "0x1415FEC", Offset = "0x1415FEC", Length = "0x70")]
		[Token(Token = "0x6000B94")]
		internal TypeRestriction(Expression parameter, Type type) { }

		[Address(RVA = "0x141696C", Offset = "0x141696C", Length = "0xBC")]
		[Token(Token = "0x6000B95")]
		public virtual bool Equals(object obj) { }

		[Address(RVA = "0x1416A7C", Offset = "0x1416A7C", Length = "0x60")]
		[Token(Token = "0x6000B97")]
		internal virtual Expression GetExpression() { }

		[Address(RVA = "0x1416A28", Offset = "0x1416A28", Length = "0x54")]
		[Token(Token = "0x6000B96")]
		public virtual int GetHashCode() { }

	}

	[Token(Token = "0x4000434")]
	public static readonly BindingRestrictions Empty; //Field offset: 0x0

	[Address(RVA = "0x14162E0", Offset = "0x14162E0", Length = "0xA8")]
	[Token(Token = "0x6000B89")]
	private static BindingRestrictions() { }

	[Address(RVA = "0x1415DCC", Offset = "0x1415DCC", Length = "0x8")]
	[Token(Token = "0x6000B82")]
	private BindingRestrictions() { }

	[Token(Token = "0x6000B83")]
	internal abstract Expression GetExpression() { }

	[Address(RVA = "0x14161A4", Offset = "0x14161A4", Length = "0x8C")]
	[Token(Token = "0x6000B87")]
	public static BindingRestrictions GetInstanceRestriction(Expression expression, object instance) { }

	[Address(RVA = "0x1415F34", Offset = "0x1415F34", Length = "0xB8")]
	[Token(Token = "0x6000B85")]
	public static BindingRestrictions GetTypeRestriction(Expression expression, Type type) { }

	[Address(RVA = "0x141605C", Offset = "0x141605C", Length = "0xBC")]
	[Token(Token = "0x6000B86")]
	internal static BindingRestrictions GetTypeRestriction(DynamicMetaObject obj) { }

	[Address(RVA = "0x1415DD4", Offset = "0x1415DD4", Length = "0xF0")]
	[Token(Token = "0x6000B84")]
	public BindingRestrictions Merge(BindingRestrictions restrictions) { }

	[Address(RVA = "0x14162D4", Offset = "0x14162D4", Length = "0xC")]
	[Token(Token = "0x6000B88")]
	public Expression ToExpression() { }

}

