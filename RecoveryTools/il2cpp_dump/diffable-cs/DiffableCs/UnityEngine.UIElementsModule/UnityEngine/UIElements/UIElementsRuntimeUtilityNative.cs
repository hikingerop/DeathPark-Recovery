namespace UnityEngine.UIElements;

[NativeHeader("Modules/UIElements/Core/Native/UIElementsRuntimeUtilityNative.h")]
[Token(Token = "0x2000283")]
[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"Unity.UIElements"})]
internal static class UIElementsRuntimeUtilityNative
{
	[Token(Token = "0x40009F6")]
	internal static Action UpdatePanelsCallback; //Field offset: 0x0
	[Token(Token = "0x40009F7")]
	internal static Action<Boolean> RepaintPanelsCallback; //Field offset: 0x8
	[Token(Token = "0x40009F8")]
	internal static Action RenderOffscreenPanelsCallback; //Field offset: 0x10

	[Address(RVA = "0x1CA3504", Offset = "0x1CA3504", Length = "0x28")]
	[Token(Token = "0x6001159")]
	public static void RegisterPlayerloopCallback() { }

	[Address(RVA = "0x1CA34A0", Offset = "0x1CA34A0", Length = "0x64")]
	[RequiredByNativeCode]
	[Token(Token = "0x6001158")]
	public static void RenderOffscreenPanels() { }

	[Address(RVA = "0x1CA342C", Offset = "0x1CA342C", Length = "0x74")]
	[RequiredByNativeCode]
	[Token(Token = "0x6001157")]
	public static void RepaintPanels(bool onlyOffscreen) { }

	[Address(RVA = "0x1CA352C", Offset = "0x1CA352C", Length = "0x28")]
	[Token(Token = "0x600115A")]
	public static void UnregisterPlayerloopCallback() { }

	[Address(RVA = "0x1CA33C8", Offset = "0x1CA33C8", Length = "0x64")]
	[RequiredByNativeCode]
	[Token(Token = "0x6001156")]
	public static void UpdatePanels() { }

	[Address(RVA = "0x1C9410C", Offset = "0x1C9410C", Length = "0x28")]
	[Token(Token = "0x600115B")]
	public static void VisualElementCreation() { }

}

