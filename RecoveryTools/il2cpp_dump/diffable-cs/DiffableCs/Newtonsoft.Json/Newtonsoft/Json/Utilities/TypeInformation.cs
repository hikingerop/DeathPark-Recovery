namespace Newtonsoft.Json.Utilities;

[Nullable(0)]
[NullableContext(1)]
[Token(Token = "0x2000046")]
internal class TypeInformation
{
	[CompilerGenerated]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000195")]
	private readonly Type <Type>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000196")]
	private readonly PrimitiveTypeCode <TypeCode>k__BackingField; //Field offset: 0x18

	[Token(Token = "0x17000062")]
	public Type Type
	{
		[Address(RVA = "0x13354A8", Offset = "0x13354A8", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600020D")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000063")]
	public PrimitiveTypeCode TypeCode
	{
		[Address(RVA = "0x13354B0", Offset = "0x13354B0", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600020E")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x13354B8", Offset = "0x13354B8", Length = "0x30")]
	[Token(Token = "0x600020F")]
	public TypeInformation(Type type, PrimitiveTypeCode typeCode) { }

	[Address(RVA = "0x13354A8", Offset = "0x13354A8", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600020D")]
	public Type get_Type() { }

	[Address(RVA = "0x13354B0", Offset = "0x13354B0", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600020E")]
	public PrimitiveTypeCode get_TypeCode() { }

}

