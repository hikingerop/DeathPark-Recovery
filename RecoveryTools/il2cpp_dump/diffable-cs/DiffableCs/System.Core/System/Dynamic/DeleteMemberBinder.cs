namespace System.Dynamic;

[Token(Token = "0x2000262")]
public abstract class DeleteMemberBinder : DynamicMetaObjectBinder
{
	[CompilerGenerated]
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000441")]
	private readonly string <Name>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000442")]
	private readonly bool <IgnoreCase>k__BackingField; //Field offset: 0x20

	[Token(Token = "0x1700025B")]
	public bool IgnoreCase
	{
		[Address(RVA = "0x1417180", Offset = "0x1417180", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000BA7")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700025A")]
	public string Name
	{
		[Address(RVA = "0x1417178", Offset = "0x1417178", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000BA6")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x1417198", Offset = "0x1417198", Length = "0xB0")]
	[Token(Token = "0x6000BAA")]
	public virtual DynamicMetaObject Bind(DynamicMetaObject target, DynamicMetaObject[] args) { }

	[Address(RVA = "0x1417188", Offset = "0x1417188", Length = "0x10")]
	[Token(Token = "0x6000BA8")]
	public DynamicMetaObject FallbackDeleteMember(DynamicMetaObject target) { }

	[Token(Token = "0x6000BA9")]
	public abstract DynamicMetaObject FallbackDeleteMember(DynamicMetaObject target, DynamicMetaObject errorSuggestion) { }

	[Address(RVA = "0x1417180", Offset = "0x1417180", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000BA7")]
	public bool get_IgnoreCase() { }

	[Address(RVA = "0x1417178", Offset = "0x1417178", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000BA6")]
	public string get_Name() { }

}

