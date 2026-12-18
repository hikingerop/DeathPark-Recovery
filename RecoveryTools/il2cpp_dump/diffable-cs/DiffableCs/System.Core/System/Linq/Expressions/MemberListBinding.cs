namespace System.Linq.Expressions;

[Token(Token = "0x20000A1")]
public sealed class MemberListBinding : MemberBinding
{
	[CompilerGenerated]
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400019E")]
	private readonly ReadOnlyCollection<ElementInit> <Initializers>k__BackingField; //Field offset: 0x20

	[Token(Token = "0x170000C2")]
	public ReadOnlyCollection<ElementInit> Initializers
	{
		[Address(RVA = "0x13D6B9C", Offset = "0x13D6B9C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600045A")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x13D6B9C", Offset = "0x13D6B9C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600045A")]
	public ReadOnlyCollection<ElementInit> get_Initializers() { }

}

