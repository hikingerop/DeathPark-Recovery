namespace UnityEngine.UIElements;

[NativeType(Header = "Modules/UIElements/Core/Native/Renderer/UIRenderer.h")]
[Token(Token = "0x2000282")]
public sealed class UIRenderer : Renderer
{
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40009F4")]
	internal List<CommandList>[] commandLists; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40009F5")]
	internal bool skipRendering; //Field offset: 0x20

	[Address(RVA = "0x1CA33C0", Offset = "0x1CA33C0", Length = "0x8")]
	[Token(Token = "0x6001154")]
	public UIRenderer() { }

	[Address(RVA = "0x1CA32F8", Offset = "0x1CA32F8", Length = "0xC8")]
	[RequiredByNativeCode]
	[Token(Token = "0x6001153")]
	private static void OnRenderNodeExecute(UIRenderer renderer, int safeFrameIndex, int cmdListIndex) { }

	[Address(RVA = "0x1CA31D0", Offset = "0x1CA31D0", Length = "0xCC")]
	[Token(Token = "0x6001152")]
	internal void SetNativeData(int safeFrameIndex, int cmdListIndex, Material mat) { }

	[Address(RVA = "0x1CA329C", Offset = "0x1CA329C", Length = "0x5C")]
	[Token(Token = "0x6001155")]
	private static void SetNativeData_Injected(IntPtr _unity_self, int safeFrameIndex, int cmdListIndex, IntPtr mat) { }

}

