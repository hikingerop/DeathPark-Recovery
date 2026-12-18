namespace System.Dynamic;

[Token(Token = "0x2000273")]
public abstract class GetMemberBinder : DynamicMetaObjectBinder
{
	[CompilerGenerated]
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400047B")]
	private readonly string <Name>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400047C")]
	private readonly bool <IgnoreCase>k__BackingField; //Field offset: 0x20

	[Token(Token = "0x1700027D")]
	public bool IgnoreCase
	{
		[Address(RVA = "0x141CF5C", Offset = "0x141CF5C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000C40")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700027E")]
	internal virtual bool IsStandardBinder
	{
		[Address(RVA = "0x141D040", Offset = "0x141D040", Length = "0x8")]
		[Token(Token = "0x6000C44")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x1700027C")]
	public string Name
	{
		[Address(RVA = "0x141CF54", Offset = "0x141CF54", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000C3F")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700027B")]
	public virtual Type ReturnType
	{
		[Address(RVA = "0x141CF24", Offset = "0x141CF24", Length = "0x30")]
		[Token(Token = "0x6000C3E")]
		 get { } //Length: 48
	}

	[Address(RVA = "0x141CEB0", Offset = "0x141CEB0", Length = "0x74")]
	[Token(Token = "0x6000C3D")]
	protected GetMemberBinder(string name, bool ignoreCase) { }

	[Address(RVA = "0x141CF64", Offset = "0x141CF64", Length = "0xA8")]
	[Token(Token = "0x6000C43")]
	public virtual DynamicMetaObject Bind(DynamicMetaObject target, DynamicMetaObject[] args) { }

	[Address(RVA = "0x141BBB8", Offset = "0x141BBB8", Length = "0x10")]
	[Token(Token = "0x6000C41")]
	public DynamicMetaObject FallbackGetMember(DynamicMetaObject target) { }

	[Token(Token = "0x6000C42")]
	public abstract DynamicMetaObject FallbackGetMember(DynamicMetaObject target, DynamicMetaObject errorSuggestion) { }

	[Address(RVA = "0x141CF5C", Offset = "0x141CF5C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000C40")]
	public bool get_IgnoreCase() { }

	[Address(RVA = "0x141D040", Offset = "0x141D040", Length = "0x8")]
	[Token(Token = "0x6000C44")]
	internal virtual bool get_IsStandardBinder() { }

	[Address(RVA = "0x141CF54", Offset = "0x141CF54", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000C3F")]
	public string get_Name() { }

	[Address(RVA = "0x141CF24", Offset = "0x141CF24", Length = "0x30")]
	[Token(Token = "0x6000C3E")]
	public virtual Type get_ReturnType() { }

}

