namespace UnityEngine.UIElements;

[Extension]
[Token(Token = "0x20002B9")]
internal static class UIRUtility
{
	[ThreadStatic]
	[Token(Token = "0x4000AFF")]
	private static Nullable<Int32> s_ThreadIndex; //Field offset: 0x80000000
	[Token(Token = "0x4000AFC")]
	private static readonly ProfilerMarker k_ComputeTransformMatrixMarker; //Field offset: 0x0
	[Token(Token = "0x4000AFD")]
	public static readonly string k_DefaultShaderName; //Field offset: 0x8
	[Token(Token = "0x4000AFE")]
	public static readonly string k_DefaultWorldSpaceShaderName; //Field offset: 0x10

	[Address(RVA = "0x1CC82AC", Offset = "0x1CC82AC", Length = "0xBC")]
	[Token(Token = "0x6001307")]
	private static UIRUtility() { }

	[Address(RVA = "0x1CC7D28", Offset = "0x1CC7D28", Length = "0x14C")]
	[Token(Token = "0x60012FF")]
	internal static void ComputeTransformMatrix(VisualElement ve, VisualElement ancestor, out Matrix4x4 result) { }

	[Address(RVA = "0x1CC1EEC", Offset = "0x1CC1EEC", Length = "0xD8")]
	[Token(Token = "0x6001302")]
	public static void Destroy(object obj) { }

	[Address(RVA = "0x1CC2508", Offset = "0x1CC2508", Length = "0x1C")]
	[Token(Token = "0x6001304")]
	public static int GetNextPow2(int n) { }

	[Address(RVA = "0x1CC8148", Offset = "0x1CC8148", Length = "0x30")]
	[Token(Token = "0x6001305")]
	public static int GetNextPow2Exp(int n) { }

	[Address(RVA = "0x1CC8110", Offset = "0x1CC8110", Length = "0x38")]
	[Token(Token = "0x6001303")]
	public static int GetPrevPow2(int n) { }

	[Address(RVA = "0x1CC8178", Offset = "0x1CC8178", Length = "0x134")]
	[Token(Token = "0x6001306")]
	public static int GetThreadIndex() { }

	[Address(RVA = "0x1CC7B9C", Offset = "0x1CC7B9C", Length = "0x18C")]
	[Token(Token = "0x60012FE")]
	public static void GetVerticesTransformInfo(VisualElement ve, out Matrix4x4 transform) { }

	[Address(RVA = "0x1CC7E74", Offset = "0x1CC7E74", Length = "0x204")]
	[Token(Token = "0x6001300")]
	public static bool IsRoundRect(VisualElement ve) { }

	[Address(RVA = "0x1CC8078", Offset = "0x1CC8078", Length = "0x90")]
	[Token(Token = "0x6001301")]
	public static bool IsVectorImageBackground(VisualElement ve) { }

	[Address(RVA = "0x1CC7B20", Offset = "0x1CC7B20", Length = "0x7C")]
	[Token(Token = "0x60012FD")]
	public static bool ShapeWindingIsClockwise(int maskDepth, int stencilRef) { }

}

