namespace UnityEngine;

[NativeHeader("Runtime/Graphics/CustomRenderTextureManager.h")]
[Token(Token = "0x20000B7")]
public static class CustomRenderTextureManager
{
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[Token(Token = "0x400021B")]
	private static Action<CustomRenderTexture> textureLoaded; //Field offset: 0x0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[Token(Token = "0x400021C")]
	private static Action<CustomRenderTexture> textureUnloaded; //Field offset: 0x8

	[Address(RVA = "0x1A00B7C", Offset = "0x1A00B7C", Length = "0x6C")]
	[RequiredByNativeCode]
	[Token(Token = "0x6000358")]
	private static void InvokeOnTextureLoaded_Internal(CustomRenderTexture source) { }

	[Address(RVA = "0x1A00BE8", Offset = "0x1A00BE8", Length = "0x6C")]
	[RequiredByNativeCode]
	[Token(Token = "0x6000359")]
	private static void InvokeOnTextureUnloaded_Internal(CustomRenderTexture source) { }

}

