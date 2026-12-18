namespace System.ComponentModel;

[AttributeUsage(AttributeTargets::All (32767))]
[Token(Token = "0x2000142")]
public sealed class TypeConverterAttribute : Attribute
{
	[Token(Token = "0x400051E")]
	public static readonly TypeConverterAttribute Default; //Field offset: 0x0
	[CompilerGenerated]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400051F")]
	private readonly string <ConverterTypeName>k__BackingField; //Field offset: 0x10

	[Token(Token = "0x17000190")]
	public string ConverterTypeName
	{
		[Address(RVA = "0x1726984", Offset = "0x1726984", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60007BB")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x1726A1C", Offset = "0x1726A1C", Length = "0x74")]
	[Token(Token = "0x60007BE")]
	private static TypeConverterAttribute() { }

	[Address(RVA = "0x17268E8", Offset = "0x17268E8", Length = "0x30")]
	[Token(Token = "0x60007B8")]
	public TypeConverterAttribute() { }

	[Address(RVA = "0x1726918", Offset = "0x1726918", Length = "0x44")]
	[Token(Token = "0x60007B9")]
	public TypeConverterAttribute(Type type) { }

	[Address(RVA = "0x172695C", Offset = "0x172695C", Length = "0x28")]
	[Token(Token = "0x60007BA")]
	public TypeConverterAttribute(string typeName) { }

	[Address(RVA = "0x172698C", Offset = "0x172698C", Length = "0x74")]
	[Token(Token = "0x60007BC")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x1726984", Offset = "0x1726984", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60007BB")]
	public string get_ConverterTypeName() { }

	[Address(RVA = "0x1726A00", Offset = "0x1726A00", Length = "0x1C")]
	[Token(Token = "0x60007BD")]
	public virtual int GetHashCode() { }

}

