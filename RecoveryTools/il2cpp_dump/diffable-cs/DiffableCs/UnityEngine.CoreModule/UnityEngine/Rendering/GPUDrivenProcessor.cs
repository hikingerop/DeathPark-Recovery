namespace UnityEngine.Rendering;

[NativeHeader("Runtime/Camera/GPUDrivenProcessor.h")]
[RequiredByNativeCode]
[Token(Token = "0x200035C")]
internal class GPUDrivenProcessor
{
	[CompilerGenerated]
	[Token(Token = "0x200035D")]
	private sealed class <>c
	{
		[Token(Token = "0x4000AE2")]
		public static readonly <>c <>9; //Field offset: 0x0

		[Address(RVA = "0x1A6B4C8", Offset = "0x1A6B4C8", Length = "0x5C")]
		[Token(Token = "0x6001281")]
		private static <>c() { }

		[Address(RVA = "0x1A6B524", Offset = "0x1A6B524", Length = "0x8")]
		[Token(Token = "0x6001282")]
		public <>c() { }

		[Address(RVA = "0x1A6B52C", Offset = "0x1A6B52C", Length = "0x5B8")]
		[Token(Token = "0x6001283")]
		internal void <.cctor>b__34_0(in GPUDrivenRendererGroupDataNative nativeData, List<Mesh> meshes, List<Material> materials, GPUDrivenRendererDataCallback callback) { }

		[Address(RVA = "0x1A6BAE4", Offset = "0x1A6BAE4", Length = "0x2DC")]
		[Token(Token = "0x6001284")]
		internal void <.cctor>b__34_1(in GPUDrivenLODGroupDataNative nativeData, GPUDrivenLODGroupDataCallback callback) { }

	}

	[Token(Token = "0x4000AE0")]
	private static GPUDrivenRendererDataNativeCallback s_NativeRendererCallback; //Field offset: 0x0
	[Token(Token = "0x4000AE1")]
	private static GPUDrivenLODGroupDataNativeCallback s_NativeLODGroupCallback; //Field offset: 0x8
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000ADF")]
	internal IntPtr m_Ptr; //Field offset: 0x10

	[Address(RVA = "0x1A6B3A8", Offset = "0x1A6B3A8", Length = "0x120")]
	[Token(Token = "0x6001280")]
	private static GPUDrivenProcessor() { }

}

