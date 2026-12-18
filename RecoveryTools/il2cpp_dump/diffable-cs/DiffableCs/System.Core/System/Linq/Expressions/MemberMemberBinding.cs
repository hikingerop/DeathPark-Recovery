namespace System.Linq.Expressions;

[Token(Token = "0x20000A2")]
public sealed class MemberMemberBinding : MemberBinding
{
	[CompilerGenerated]
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400019F")]
	private readonly ReadOnlyCollection<MemberBinding> <Bindings>k__BackingField; //Field offset: 0x20

	[Token(Token = "0x170000C3")]
	public ReadOnlyCollection<MemberBinding> Bindings
	{
		[Address(RVA = "0x13D6BA4", Offset = "0x13D6BA4", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600045B")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x13D6BA4", Offset = "0x13D6BA4", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600045B")]
	public ReadOnlyCollection<MemberBinding> get_Bindings() { }

}

