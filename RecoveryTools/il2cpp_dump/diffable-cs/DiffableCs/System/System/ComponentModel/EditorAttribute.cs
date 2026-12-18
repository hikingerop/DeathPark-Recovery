namespace System.ComponentModel;

[AttributeUsage(AttributeTargets::All (32767), AllowMultiple = True, Inherited = True)]
[Token(Token = "0x2000120")]
public sealed class EditorAttribute : Attribute
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40004DB")]
	private string _typeId; //Field offset: 0x10
	[CompilerGenerated]
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40004DC")]
	private readonly string <EditorBaseTypeName>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40004DD")]
	private readonly string <EditorTypeName>k__BackingField; //Field offset: 0x20

	[Token(Token = "0x17000157")]
	public string EditorBaseTypeName
	{
		[Address(RVA = "0x171D198", Offset = "0x171D198", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60006C3")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000158")]
	public string EditorTypeName
	{
		[Address(RVA = "0x171D1A0", Offset = "0x171D1A0", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60006C4")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000159")]
	public virtual object TypeId
	{
		[Address(RVA = "0x171D1A8", Offset = "0x171D1A8", Length = "0x8C")]
		[Token(Token = "0x60006C5")]
		 get { } //Length: 140
	}

	[Address(RVA = "0x171D108", Offset = "0x171D108", Length = "0x90")]
	[Token(Token = "0x60006C2")]
	public EditorAttribute(string typeName, string baseTypeName) { }

	[Address(RVA = "0x171D234", Offset = "0x171D234", Length = "0x98")]
	[Token(Token = "0x60006C6")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x171D198", Offset = "0x171D198", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60006C3")]
	public string get_EditorBaseTypeName() { }

	[Address(RVA = "0x171D1A0", Offset = "0x171D1A0", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60006C4")]
	public string get_EditorTypeName() { }

	[Address(RVA = "0x171D1A8", Offset = "0x171D1A8", Length = "0x8C")]
	[Token(Token = "0x60006C5")]
	public virtual object get_TypeId() { }

	[Address(RVA = "0x171D2CC", Offset = "0x171D2CC", Length = "0x8")]
	[Token(Token = "0x60006C7")]
	public virtual int GetHashCode() { }

}

