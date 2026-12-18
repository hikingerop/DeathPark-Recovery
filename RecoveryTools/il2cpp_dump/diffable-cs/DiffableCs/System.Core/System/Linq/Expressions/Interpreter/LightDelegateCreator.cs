namespace System.Linq.Expressions.Interpreter;

[Token(Token = "0x200019A")]
internal sealed class LightDelegateCreator
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000365")]
	private readonly LambdaExpression _lambda; //Field offset: 0x10
	[CompilerGenerated]
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000366")]
	private readonly Interpreter <Interpreter>k__BackingField; //Field offset: 0x18

	[Token(Token = "0x170001CD")]
	internal Interpreter Interpreter
	{
		[Address(RVA = "0x1401AD4", Offset = "0x1401AD4", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60008CA")]
		internal get { } //Length: 8
	}

	[Address(RVA = "0x1401AA8", Offset = "0x1401AA8", Length = "0x2C")]
	[Token(Token = "0x60008C9")]
	internal LightDelegateCreator(Interpreter interpreter, LambdaExpression lambda) { }

	[Address(RVA = "0x1401ADC", Offset = "0x1401ADC", Length = "0x8")]
	[Token(Token = "0x60008CB")]
	public Delegate CreateDelegate() { }

	[Address(RVA = "0x1401AE4", Offset = "0x1401AE4", Length = "0x88")]
	[Token(Token = "0x60008CC")]
	internal Delegate CreateDelegate(IStrongBox[] closure) { }

	[Address(RVA = "0x1401AD4", Offset = "0x1401AD4", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60008CA")]
	internal Interpreter get_Interpreter() { }

}

