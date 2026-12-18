namespace UnityEngine;

[NativeHeader("Runtime/Shaders/ComputeShader.h")]
[NativeHeader("Runtime/Graphics/ShaderScriptBindings.h")]
[NativeHeader("Runtime/Shaders/RayTracing/RayTracingAccelerationStructure.h")]
[Token(Token = "0x20001A8")]
[UsedByNativeCode]
public sealed class ComputeShader : object
{

	[Token(Token = "0x170001CF")]
	public LocalKeywordSpace keywordSpace
	{
		[Address(RVA = "0x1A3ACF4", Offset = "0x1A3ACF4", Length = "0x84")]
		[Token(Token = "0x6000B6C")]
		 get { } //Length: 132
	}

	[Token(Token = "0x170001D0")]
	public String[] shaderKeywords
	{
		[Address(RVA = "0x1A3B1E4", Offset = "0x1A3B1E4", Length = "0x4")]
		[Token(Token = "0x6000B70")]
		 set { } //Length: 4
	}

	[Address(RVA = "0x1A3B1E8", Offset = "0x1A3B1E8", Length = "0x58")]
	[Token(Token = "0x6000B71")]
	private ComputeShader() { }

	[Address(RVA = "0x1A3AF70", Offset = "0x1A3AF70", Length = "0x170")]
	[FreeFunction("ComputeShaderScripting::DisableKeyword", HasExplicitThis = True)]
	[Token(Token = "0x6000B6E")]
	public void DisableKeyword(string keyword) { }

	[Address(RVA = "0x1A3B0E0", Offset = "0x1A3B0E0", Length = "0x44")]
	[Token(Token = "0x6000B79")]
	private static void DisableKeyword_Injected(IntPtr _unity_self, ref ManagedSpanWrapper keyword) { }

	[Address(RVA = "0x1A3ADBC", Offset = "0x1A3ADBC", Length = "0x170")]
	[FreeFunction("ComputeShaderScripting::EnableKeyword", HasExplicitThis = True)]
	[Token(Token = "0x6000B6D")]
	public void EnableKeyword(string keyword) { }

	[Address(RVA = "0x1A3AF2C", Offset = "0x1A3AF2C", Length = "0x44")]
	[Token(Token = "0x6000B78")]
	private static void EnableKeyword_Injected(IntPtr _unity_self, ref ManagedSpanWrapper keyword) { }

	[Address(RVA = "0x1A3A760", Offset = "0x1A3A760", Length = "0x17C")]
	[NativeMethod(Name = "ComputeShaderScripting::FindKernel", HasExplicitThis = True, IsFreeFunction = True, ThrowsException = True)]
	[RequiredByNativeCode]
	[Token(Token = "0x6000B68")]
	public int FindKernel(string name) { }

	[Address(RVA = "0x1A3A8E8", Offset = "0x1A3A8E8", Length = "0x44")]
	[Token(Token = "0x6000B73")]
	private static int FindKernel_Injected(IntPtr _unity_self, ref ManagedSpanWrapper name) { }

	[Address(RVA = "0x1A3ACF4", Offset = "0x1A3ACF4", Length = "0x84")]
	[Token(Token = "0x6000B6C")]
	public LocalKeywordSpace get_keywordSpace() { }

	[Address(RVA = "0x1A3AD78", Offset = "0x1A3AD78", Length = "0x44")]
	[Token(Token = "0x6000B77")]
	private static void get_keywordSpace_Injected(IntPtr _unity_self, out LocalKeywordSpace ret) { }

	[Address(RVA = "0x1A3ABE4", Offset = "0x1A3ABE4", Length = "0xA4")]
	[NativeMethod(Name = "ComputeShaderScripting::GetKernelThreadGroupSizes", HasExplicitThis = True, IsFreeFunction = True, ThrowsException = True)]
	[Token(Token = "0x6000B6B")]
	public void GetKernelThreadGroupSizes(int kernelIndex, out uint x, out uint y, out uint z) { }

	[Address(RVA = "0x1A3AC88", Offset = "0x1A3AC88", Length = "0x6C")]
	[Token(Token = "0x6000B76")]
	private static void GetKernelThreadGroupSizes_Injected(IntPtr _unity_self, int kernelIndex, out uint x, out uint y, out uint z) { }

	[Address(RVA = "0x1A3B1E4", Offset = "0x1A3B1E4", Length = "0x4")]
	[Token(Token = "0x6000B70")]
	public void set_shaderKeywords(String[] value) { }

	[Address(RVA = "0x1A3B240", Offset = "0x1A3B240", Length = "0x4")]
	[Token(Token = "0x6000B72")]
	public void SetConstantBuffer(int nameID, ComputeBuffer buffer, int offset, int size) { }

	[Address(RVA = "0x1A3AA0C", Offset = "0x1A3AA0C", Length = "0xDC")]
	[FreeFunction(Name = "ComputeShaderScripting::SetConstantBuffer", HasExplicitThis = True)]
	[Token(Token = "0x6000B6A")]
	private void SetConstantComputeBuffer(int nameID, ComputeBuffer buffer, int offset, int size) { }

	[Address(RVA = "0x1A3AB78", Offset = "0x1A3AB78", Length = "0x6C")]
	[Token(Token = "0x6000B75")]
	private static void SetConstantComputeBuffer_Injected(IntPtr _unity_self, int nameID, IntPtr buffer, int offset, int size) { }

	[Address(RVA = "0x1A3A92C", Offset = "0x1A3A92C", Length = "0x8C")]
	[FreeFunction(Name = "ComputeShaderScripting::SetValue<int>", HasExplicitThis = True)]
	[Token(Token = "0x6000B69")]
	public void SetInt(int nameID, int val) { }

	[Address(RVA = "0x1A3A9B8", Offset = "0x1A3A9B8", Length = "0x54")]
	[Token(Token = "0x6000B74")]
	private static void SetInt_Injected(IntPtr _unity_self, int nameID, int val) { }

	[Address(RVA = "0x1A3B124", Offset = "0x1A3B124", Length = "0x7C")]
	[FreeFunction("ComputeShaderScripting::SetShaderKeywords", HasExplicitThis = True)]
	[Token(Token = "0x6000B6F")]
	private void SetShaderKeywords(String[] names) { }

	[Address(RVA = "0x1A3B1A0", Offset = "0x1A3B1A0", Length = "0x44")]
	[Token(Token = "0x6000B7A")]
	private static void SetShaderKeywords_Injected(IntPtr _unity_self, String[] names) { }

}

