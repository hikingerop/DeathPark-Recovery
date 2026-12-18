namespace System.Dynamic;

[Token(Token = "0x2000276")]
public abstract class InvokeMemberBinder : DynamicMetaObjectBinder
{
	[CompilerGenerated]
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400047D")]
	private readonly string <Name>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400047E")]
	private readonly bool <IgnoreCase>k__BackingField; //Field offset: 0x20

	[Token(Token = "0x17000280")]
	public bool IgnoreCase
	{
		[Address(RVA = "0x141D118", Offset = "0x141D118", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000C4A")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700027F")]
	public string Name
	{
		[Address(RVA = "0x141D110", Offset = "0x141D110", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000C49")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x141D120", Offset = "0x141D120", Length = "0xB8")]
	[Token(Token = "0x6000C4B")]
	public virtual DynamicMetaObject Bind(DynamicMetaObject target, DynamicMetaObject[] args) { }

	[Token(Token = "0x6000C4E")]
	public abstract DynamicMetaObject FallbackInvoke(DynamicMetaObject target, DynamicMetaObject[] args, DynamicMetaObject errorSuggestion) { }

	[Address(RVA = "0x141BCF8", Offset = "0x141BCF8", Length = "0x10")]
	[Token(Token = "0x6000C4C")]
	public DynamicMetaObject FallbackInvokeMember(DynamicMetaObject target, DynamicMetaObject[] args) { }

	[Token(Token = "0x6000C4D")]
	public abstract DynamicMetaObject FallbackInvokeMember(DynamicMetaObject target, DynamicMetaObject[] args, DynamicMetaObject errorSuggestion) { }

	[Address(RVA = "0x141D118", Offset = "0x141D118", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000C4A")]
	public bool get_IgnoreCase() { }

	[Address(RVA = "0x141D110", Offset = "0x141D110", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000C49")]
	public string get_Name() { }

}

