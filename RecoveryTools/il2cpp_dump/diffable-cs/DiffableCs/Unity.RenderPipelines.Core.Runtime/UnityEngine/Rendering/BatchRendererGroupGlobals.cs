namespace UnityEngine.Rendering;

[Obsolete("BatchRendererGroupGlobals and associated cbuffer are now set automatically by Unity. Setting it manually is no longer necessary or supported.")]
[Token(Token = "0x20001A2")]
public struct BatchRendererGroupGlobals : IEquatable<BatchRendererGroupGlobals>
{
	[Token(Token = "0x4000826")]
	public const string kGlobalsPropertyName = "unity_DOTSInstanceGlobalValues"; //Field offset: 0x0
	[Token(Token = "0x4000827")]
	public static readonly int kGlobalsPropertyId; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000828")]
	public Vector4 ProbesOcclusion; //Field offset: 0x0
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000829")]
	public Vector4 SpecCube0_HDR; //Field offset: 0x10
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400082A")]
	public Vector4 SpecCube1_HDR; //Field offset: 0x20
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x400082B")]
	public SHCoefficients SHCoefficients; //Field offset: 0x30

	[Token(Token = "0x17000181")]
	public static BatchRendererGroupGlobals Default
	{
		[Address(RVA = "0x1941B7C", Offset = "0x1941B7C", Length = "0x128")]
		[Token(Token = "0x6000BF2")]
		 get { } //Length: 296
	}

	[Address(RVA = "0x194203C", Offset = "0x194203C", Length = "0x68")]
	[Token(Token = "0x6000BF8")]
	private static BatchRendererGroupGlobals() { }

	[Address(RVA = "0x1941CA4", Offset = "0x1941CA4", Length = "0x120")]
	[Token(Token = "0x6000BF3")]
	public override bool Equals(BatchRendererGroupGlobals other) { }

	[Address(RVA = "0x1941DC4", Offset = "0x1941DC4", Length = "0xA0")]
	[Token(Token = "0x6000BF4")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x1941B7C", Offset = "0x1941B7C", Length = "0x128")]
	[Token(Token = "0x6000BF2")]
	public static BatchRendererGroupGlobals get_Default() { }

	[Address(RVA = "0x1941E64", Offset = "0x1941E64", Length = "0xCC")]
	[Token(Token = "0x6000BF5")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x1941F30", Offset = "0x1941F30", Length = "0x84")]
	[Token(Token = "0x6000BF6")]
	public static bool op_Equality(BatchRendererGroupGlobals left, BatchRendererGroupGlobals right) { }

	[Address(RVA = "0x1941FB4", Offset = "0x1941FB4", Length = "0x88")]
	[Token(Token = "0x6000BF7")]
	public static bool op_Inequality(BatchRendererGroupGlobals left, BatchRendererGroupGlobals right) { }

}

