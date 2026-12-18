namespace Newtonsoft.Json;

[AttributeUsage(3484, AllowMultiple = False)]
[Nullable(0)]
[NullableContext(1)]
[Token(Token = "0x2000019")]
public sealed class JsonConverterAttribute : Attribute
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400003A")]
	private readonly Type _converterType; //Field offset: 0x10
	[CompilerGenerated]
	[FieldOffset(Offset = "0x18")]
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	[Token(Token = "0x400003B")]
	private readonly Object[] <ConverterParameters>k__BackingField; //Field offset: 0x18

	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	[Token(Token = "0x1700000C")]
	public Object[] ConverterParameters
	{
		[Address(RVA = "0x131C718", Offset = "0x131C718", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600002F")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700000B")]
	public Type ConverterType
	{
		[Address(RVA = "0x131C710", Offset = "0x131C710", Length = "0x8")]
		[Token(Token = "0x600002E")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x131C718", Offset = "0x131C718", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600002F")]
	public Object[] get_ConverterParameters() { }

	[Address(RVA = "0x131C710", Offset = "0x131C710", Length = "0x8")]
	[Token(Token = "0x600002E")]
	public Type get_ConverterType() { }

}

