namespace Unity.Collections;

[AttributeUsage(236, AllowMultiple = True)]
[Token(Token = "0x2000019")]
public class GenerateTestsForBurstCompatibilityAttribute : Attribute
{
	[CompilerGenerated]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000054")]
	private Type[] <GenericTypeArguments>k__BackingField; //Field offset: 0x10

	[Token(Token = "0x1700000A")]
	public Type[] GenericTypeArguments
	{
		[Address(RVA = "0x17A9560", Offset = "0x17A9560", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000039")]
		 set { } //Length: 8
	}

	[Address(RVA = "0x17A9568", Offset = "0x17A9568", Length = "0x8")]
	[Token(Token = "0x600003A")]
	public GenerateTestsForBurstCompatibilityAttribute() { }

	[Address(RVA = "0x17A9560", Offset = "0x17A9560", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000039")]
	public void set_GenericTypeArguments(Type[] value) { }

}

