namespace System.Linq.Expressions;

[Token(Token = "0x2000097")]
internal sealed class FullExpression : ExpressionN<TDelegate>
{
	[CompilerGenerated]
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400018B")]
	private readonly string <NameCore>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400018C")]
	private readonly bool <TailCallCore>k__BackingField; //Field offset: 0x0

	[Token(Token = "0x170000AF")]
	internal virtual string NameCore
	{
		[Address(RVA = "0xFEF974", Offset = "0xFEF974", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600043A")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x170000B0")]
	internal virtual bool TailCallCore
	{
		[Address(RVA = "0xFEF97C", Offset = "0xFEF97C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600043B")]
		internal get { } //Length: 8
	}

	[Address(RVA = "0xFEF938", Offset = "0xFEF938", Length = "0x3C")]
	[Token(Token = "0x6000439")]
	public FullExpression`1(Expression body, string name, bool tailCall, IReadOnlyList<ParameterExpression> parameters) { }

	[Address(RVA = "0xFEF974", Offset = "0xFEF974", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600043A")]
	internal virtual string get_NameCore() { }

	[Address(RVA = "0xFEF97C", Offset = "0xFEF97C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600043B")]
	internal virtual bool get_TailCallCore() { }

}

