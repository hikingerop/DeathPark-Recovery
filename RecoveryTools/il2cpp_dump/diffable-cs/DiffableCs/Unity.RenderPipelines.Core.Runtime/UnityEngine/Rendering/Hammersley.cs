namespace UnityEngine.Rendering;

[Token(Token = "0x2000170")]
public static class Hammersley
{
	[GenerateHLSL(PackingRules::Exact (0), True, False, False, 1, False, False, False, -1, ".\\Library\\PackageCache\\com.unity.render-pipelines.core@8e5ef103a380\\Runtime\\ShaderLibrary\\Sampling\\Hammersley.cs", needAccessors = False, generateCBuffer = True)]
	[Token(Token = "0x2000171")]
	private struct Hammersley2dSeq16
	{
		[CompilerGenerated]
		[Token(Token = "0x2000172")]
		[UnsafeValueType]
		internal struct <hammersley2dSeq16>e__FixedBuffer
		{
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000708")]
			public float FixedElementField; //Field offset: 0x0

		}

		[FieldOffset(Offset = "0x0")]
		[FixedBuffer(typeof(float), 64)]
		[HLSLArray(16, typeof(Vector4))]
		[Token(Token = "0x4000707")]
		public <hammersley2dSeq16>e__FixedBuffer hammersley2dSeq16; //Field offset: 0x0

	}

	[GenerateHLSL(PackingRules::Exact (0), True, False, False, 1, False, False, False, -1, ".\\Library\\PackageCache\\com.unity.render-pipelines.core@8e5ef103a380\\Runtime\\ShaderLibrary\\Sampling\\Hammersley.cs", needAccessors = False, generateCBuffer = True)]
	[Token(Token = "0x2000177")]
	private struct Hammersley2dSeq256
	{
		[CompilerGenerated]
		[Token(Token = "0x2000178")]
		[UnsafeValueType]
		internal struct <hammersley2dSeq256>e__FixedBuffer
		{
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x400070E")]
			public float FixedElementField; //Field offset: 0x0

		}

		[FieldOffset(Offset = "0x0")]
		[FixedBuffer(typeof(float), 1024)]
		[HLSLArray(256, typeof(Vector4))]
		[Token(Token = "0x400070D")]
		public <hammersley2dSeq256>e__FixedBuffer hammersley2dSeq256; //Field offset: 0x0

	}

	[GenerateHLSL(PackingRules::Exact (0), True, False, False, 1, False, False, False, -1, ".\\Library\\PackageCache\\com.unity.render-pipelines.core@8e5ef103a380\\Runtime\\ShaderLibrary\\Sampling\\Hammersley.cs", needAccessors = False, generateCBuffer = True)]
	[Token(Token = "0x2000173")]
	private struct Hammersley2dSeq32
	{
		[CompilerGenerated]
		[Token(Token = "0x2000174")]
		[UnsafeValueType]
		internal struct <hammersley2dSeq32>e__FixedBuffer
		{
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x400070A")]
			public float FixedElementField; //Field offset: 0x0

		}

		[FieldOffset(Offset = "0x0")]
		[FixedBuffer(typeof(float), 128)]
		[HLSLArray(32, typeof(Vector4))]
		[Token(Token = "0x4000709")]
		public <hammersley2dSeq32>e__FixedBuffer hammersley2dSeq32; //Field offset: 0x0

	}

	[GenerateHLSL(PackingRules::Exact (0), True, False, False, 1, False, False, False, -1, ".\\Library\\PackageCache\\com.unity.render-pipelines.core@8e5ef103a380\\Runtime\\ShaderLibrary\\Sampling\\Hammersley.cs", needAccessors = False, generateCBuffer = True)]
	[Token(Token = "0x2000175")]
	private struct Hammersley2dSeq64
	{
		[CompilerGenerated]
		[Token(Token = "0x2000176")]
		[UnsafeValueType]
		internal struct <hammersley2dSeq64>e__FixedBuffer
		{
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x400070C")]
			public float FixedElementField; //Field offset: 0x0

		}

		[FieldOffset(Offset = "0x0")]
		[FixedBuffer(typeof(float), 256)]
		[HLSLArray(64, typeof(Vector4))]
		[Token(Token = "0x400070B")]
		public <hammersley2dSeq64>e__FixedBuffer hammersley2dSeq64; //Field offset: 0x0

	}

	[Token(Token = "0x40006FF")]
	private static Single[] k_Hammersley2dSeq16; //Field offset: 0x0
	[Token(Token = "0x4000700")]
	private static Single[] k_Hammersley2dSeq32; //Field offset: 0x8
	[Token(Token = "0x4000701")]
	private static Single[] k_Hammersley2dSeq64; //Field offset: 0x10
	[Token(Token = "0x4000702")]
	private static Single[] k_Hammersley2dSeq256; //Field offset: 0x18
	[Token(Token = "0x4000703")]
	private static readonly int s_hammersley2DSeq16Id; //Field offset: 0x20
	[Token(Token = "0x4000704")]
	private static readonly int s_hammersley2DSeq32Id; //Field offset: 0x24
	[Token(Token = "0x4000705")]
	private static readonly int s_hammersley2DSeq64Id; //Field offset: 0x28
	[Token(Token = "0x4000706")]
	private static readonly int s_hammersley2DSeq256Id; //Field offset: 0x2C

	[Address(RVA = "0x1930404", Offset = "0x1930404", Length = "0x21C")]
	[Token(Token = "0x6000AC6")]
	private static Hammersley() { }

	[Address(RVA = "0x19302B0", Offset = "0x19302B0", Length = "0x154")]
	[Token(Token = "0x6000AC5")]
	public static void BindConstants(CommandBuffer cmd, ComputeShader cs) { }

	[Address(RVA = "0x192FEF4", Offset = "0x192FEF4", Length = "0x3BC")]
	[Token(Token = "0x6000AC4")]
	public static void Initialize() { }

}

