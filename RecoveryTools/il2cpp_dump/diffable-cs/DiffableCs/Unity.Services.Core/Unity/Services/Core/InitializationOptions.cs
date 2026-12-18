namespace Unity.Services.Core;

[Token(Token = "0x2000003")]
public class InitializationOptions
{
	[CompilerGenerated]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000003")]
	private readonly IDictionary<String, Object> <Values>k__BackingField; //Field offset: 0x10

	[Token(Token = "0x17000002")]
	internal IDictionary<String, Object> Values
	{
		[Address(RVA = "0x19999F4", Offset = "0x19999F4", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000004")]
		internal get { } //Length: 8
	}

	[Address(RVA = "0x19999FC", Offset = "0x19999FC", Length = "0x28")]
	[Token(Token = "0x6000005")]
	internal InitializationOptions(IDictionary<String, Object> values) { }

	[Address(RVA = "0x1999A24", Offset = "0x1999A24", Length = "0x8C")]
	[Token(Token = "0x6000006")]
	internal InitializationOptions(InitializationOptions source) { }

	[Address(RVA = "0x19999F4", Offset = "0x19999F4", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000004")]
	internal IDictionary<String, Object> get_Values() { }

}

