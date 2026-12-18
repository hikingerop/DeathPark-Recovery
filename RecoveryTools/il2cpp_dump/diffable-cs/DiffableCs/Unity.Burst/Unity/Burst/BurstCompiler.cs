namespace Unity.Burst;

[Token(Token = "0x2000003")]
public static class BurstCompiler
{
	[Token(Token = "0x2000004")]
	private class FakeDelegate
	{
		[CompilerGenerated]
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000004")]
		private readonly MethodInfo <Method>k__BackingField; //Field offset: 0x10

		[Preserve]
		[Token(Token = "0x17000001")]
		public MethodInfo Method
		{
			[Address(RVA = "0x17A44D8", Offset = "0x17A44D8", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x6000004")]
			 get { } //Length: 8
		}

		[Address(RVA = "0x17A44D8", Offset = "0x17A44D8", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000004")]
		public MethodInfo get_Method() { }

	}

	[Token(Token = "0x4000001")]
	internal static bool _IsEnabled; //Field offset: 0x0
	[Token(Token = "0x4000002")]
	public static readonly BurstCompilerOptions Options; //Field offset: 0x8
	[Token(Token = "0x4000003")]
	private static readonly MethodInfo DummyMethodInfo; //Field offset: 0x10

	[Address(RVA = "0x17A4388", Offset = "0x17A4388", Length = "0xEC")]
	[Token(Token = "0x6000003")]
	private static BurstCompiler() { }

	[Address(RVA = "0x17A4384", Offset = "0x17A4384", Length = "0x4")]
	[Token(Token = "0x6000002")]
	private static void DummyMethod() { }

}

