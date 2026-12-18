namespace System.Linq.Expressions;

[Token(Token = "0x200009C")]
public abstract class MemberBinding
{
	[CompilerGenerated]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000197")]
	private readonly MemberBindingType <BindingType>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000198")]
	private readonly MemberInfo <Member>k__BackingField; //Field offset: 0x18

	[Token(Token = "0x170000B9")]
	public MemberBindingType BindingType
	{
		[Address(RVA = "0x13D6948", Offset = "0x13D6948", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000447")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170000BA")]
	public MemberInfo Member
	{
		[Address(RVA = "0x13D6950", Offset = "0x13D6950", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000448")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x13D6948", Offset = "0x13D6948", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000447")]
	public MemberBindingType get_BindingType() { }

	[Address(RVA = "0x13D6950", Offset = "0x13D6950", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000448")]
	public MemberInfo get_Member() { }

}

