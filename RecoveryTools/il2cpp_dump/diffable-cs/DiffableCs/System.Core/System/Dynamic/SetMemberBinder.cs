namespace System.Dynamic;

[Token(Token = "0x2000278")]
public abstract class SetMemberBinder : DynamicMetaObjectBinder
{
	[CompilerGenerated]
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400047F")]
	private readonly string <Name>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000480")]
	private readonly bool <IgnoreCase>k__BackingField; //Field offset: 0x20

	[Token(Token = "0x17000283")]
	public bool IgnoreCase
	{
		[Address(RVA = "0x141D3C0", Offset = "0x141D3C0", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000C55")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000284")]
	internal virtual bool IsStandardBinder
	{
		[Address(RVA = "0x141D49C", Offset = "0x141D49C", Length = "0x8")]
		[Token(Token = "0x6000C57")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x17000282")]
	public string Name
	{
		[Address(RVA = "0x141D3B8", Offset = "0x141D3B8", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000C54")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000281")]
	public virtual Type ReturnType
	{
		[Address(RVA = "0x141D388", Offset = "0x141D388", Length = "0x30")]
		[Token(Token = "0x6000C53")]
		 get { } //Length: 48
	}

	[Address(RVA = "0x141D314", Offset = "0x141D314", Length = "0x74")]
	[Token(Token = "0x6000C52")]
	protected SetMemberBinder(string name, bool ignoreCase) { }

	[Address(RVA = "0x141D3C8", Offset = "0x141D3C8", Length = "0xD4")]
	[Token(Token = "0x6000C56")]
	public virtual DynamicMetaObject Bind(DynamicMetaObject target, DynamicMetaObject[] args) { }

	[Address(RVA = "0x141D4A4", Offset = "0x141D4A4", Length = "0x10")]
	[Token(Token = "0x6000C58")]
	public DynamicMetaObject FallbackSetMember(DynamicMetaObject target, DynamicMetaObject value) { }

	[Token(Token = "0x6000C59")]
	public abstract DynamicMetaObject FallbackSetMember(DynamicMetaObject target, DynamicMetaObject value, DynamicMetaObject errorSuggestion) { }

	[Address(RVA = "0x141D3C0", Offset = "0x141D3C0", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000C55")]
	public bool get_IgnoreCase() { }

	[Address(RVA = "0x141D49C", Offset = "0x141D49C", Length = "0x8")]
	[Token(Token = "0x6000C57")]
	internal virtual bool get_IsStandardBinder() { }

	[Address(RVA = "0x141D3B8", Offset = "0x141D3B8", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000C54")]
	public string get_Name() { }

	[Address(RVA = "0x141D388", Offset = "0x141D388", Length = "0x30")]
	[Token(Token = "0x6000C53")]
	public virtual Type get_ReturnType() { }

}

