namespace UnityEngine;

[NativeClass("UI::Canvas")]
[NativeHeader("Modules/UI/UIStructs.h")]
[NativeHeader("Modules/UI/CanvasManager.h")]
[NativeHeader("Modules/UI/Canvas.h")]
[RequireComponent(typeof(RectTransform))]
[Token(Token = "0x2000008")]
public sealed class Canvas : Behaviour
{
	[Token(Token = "0x2000009")]
	internal sealed class WillRenderCanvases : MulticastDelegate
	{

		[Address(RVA = "0x1CD9504", Offset = "0x1CD9504", Length = "0x88")]
		[Token(Token = "0x600008D")]
		public WillRenderCanvases(object object, IntPtr method) { }

		[Address(RVA = "0x1CD958C", Offset = "0x1CD958C", Length = "0x14")]
		[Token(Token = "0x600008E")]
		public override void Invoke() { }

	}

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[Token(Token = "0x400000E")]
	private static WillRenderCanvases preWillRenderCanvases; //Field offset: 0x0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[Token(Token = "0x400000F")]
	private static WillRenderCanvases willRenderCanvases; //Field offset: 0x8
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[Token(Token = "0x4000010")]
	private static Action<Int32> <externBeginRenderOverlays>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[Token(Token = "0x4000011")]
	private static Action<Int32, Int32> <externRenderOverlaysBefore>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[Token(Token = "0x4000012")]
	private static Action<Int32> <externEndRenderOverlays>k__BackingField; //Field offset: 0x20

	[Token(Token = "0x14000001")]
	public static event WillRenderCanvases preWillRenderCanvases
	{
		[Address(RVA = "0x1CD7E0C", Offset = "0x1CD7E0C", Length = "0xB8")]
		[CompilerGenerated]
		[Token(Token = "0x600004F")]
		 add { } //Length: 184
		[Address(RVA = "0x1CD7EC4", Offset = "0x1CD7EC4", Length = "0xB8")]
		[CompilerGenerated]
		[Token(Token = "0x6000050")]
		 remove { } //Length: 184
	}

	[Token(Token = "0x14000002")]
	public static event WillRenderCanvases willRenderCanvases
	{
		[Address(RVA = "0x1CD7F7C", Offset = "0x1CD7F7C", Length = "0xBC")]
		[CompilerGenerated]
		[Token(Token = "0x6000051")]
		 add { } //Length: 188
		[Address(RVA = "0x1CD8038", Offset = "0x1CD8038", Length = "0xBC")]
		[CompilerGenerated]
		[Token(Token = "0x6000052")]
		 remove { } //Length: 188
	}

	[Token(Token = "0x17000016")]
	public AdditionalCanvasShaderChannels additionalShaderChannels
	{
		[Address(RVA = "0x1CD8CB4", Offset = "0x1CD8CB4", Length = "0x78")]
		[Token(Token = "0x6000063")]
		 get { } //Length: 120
	}

	[Token(Token = "0x17000019")]
	internal static Action<Int32> externBeginRenderOverlays
	{
		[Address(RVA = "0x1CD8F04", Offset = "0x1CD8F04", Length = "0x48")]
		[CompilerGenerated]
		[Token(Token = "0x6000066")]
		internal get { } //Length: 72
		[Address(RVA = "0x1CD8F4C", Offset = "0x1CD8F4C", Length = "0x4C")]
		[CompilerGenerated]
		[Token(Token = "0x6000067")]
		[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule"})]
		internal set { } //Length: 76
	}

	[Token(Token = "0x1700001B")]
	internal static Action<Int32> externEndRenderOverlays
	{
		[Address(RVA = "0x1CD902C", Offset = "0x1CD902C", Length = "0x48")]
		[CompilerGenerated]
		[Token(Token = "0x600006A")]
		internal get { } //Length: 72
		[Address(RVA = "0x1CD9074", Offset = "0x1CD9074", Length = "0x4C")]
		[CompilerGenerated]
		[Token(Token = "0x600006B")]
		[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule"})]
		internal set { } //Length: 76
	}

	[Token(Token = "0x1700001A")]
	internal static Action<Int32, Int32> externRenderOverlaysBefore
	{
		[Address(RVA = "0x1CD8F98", Offset = "0x1CD8F98", Length = "0x48")]
		[CompilerGenerated]
		[Token(Token = "0x6000068")]
		internal get { } //Length: 72
		[Address(RVA = "0x1CD8FE0", Offset = "0x1CD8FE0", Length = "0x4C")]
		[CompilerGenerated]
		[Token(Token = "0x6000069")]
		[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule"})]
		internal set { } //Length: 76
	}

	[Token(Token = "0x1700000D")]
	public bool isRootCanvas
	{
		[Address(RVA = "0x1CD826C", Offset = "0x1CD826C", Length = "0x78")]
		[Token(Token = "0x6000055")]
		 get { } //Length: 120
	}

	[Token(Token = "0x17000012")]
	public bool overrideSorting
	{
		[Address(RVA = "0x1CD8798", Offset = "0x1CD8798", Length = "0x78")]
		[Token(Token = "0x600005C")]
		 get { } //Length: 120
		[Address(RVA = "0x1CD884C", Offset = "0x1CD884C", Length = "0x80")]
		[Token(Token = "0x600005D")]
		 set { } //Length: 128
	}

	[Token(Token = "0x17000010")]
	public bool pixelPerfect
	{
		[Address(RVA = "0x1CD8630", Offset = "0x1CD8630", Length = "0x78")]
		[Token(Token = "0x600005A")]
		 get { } //Length: 120
	}

	[Token(Token = "0x1700000F")]
	public float referencePixelsPerUnit
	{
		[Address(RVA = "0x1CD84A8", Offset = "0x1CD84A8", Length = "0x78")]
		[Token(Token = "0x6000058")]
		 get { } //Length: 120
		[Address(RVA = "0x1CD855C", Offset = "0x1CD855C", Length = "0x88")]
		[Token(Token = "0x6000059")]
		 set { } //Length: 136
	}

	[Token(Token = "0x17000018")]
	public Vector2 renderingDisplaySize
	{
		[Address(RVA = "0x1CD8E38", Offset = "0x1CD8E38", Length = "0x88")]
		[Token(Token = "0x6000065")]
		 get { } //Length: 136
	}

	[Token(Token = "0x1700000C")]
	public RenderMode renderMode
	{
		[Address(RVA = "0x1CD80F4", Offset = "0x1CD80F4", Length = "0x78")]
		[Token(Token = "0x6000053")]
		 get { } //Length: 120
		[Address(RVA = "0x1CD81A8", Offset = "0x1CD81A8", Length = "0x80")]
		[Token(Token = "0x6000054")]
		 set { } //Length: 128
	}

	[Token(Token = "0x17000011")]
	public int renderOrder
	{
		[Address(RVA = "0x1CD86E4", Offset = "0x1CD86E4", Length = "0x78")]
		[Token(Token = "0x600005B")]
		 get { } //Length: 120
	}

	[Token(Token = "0x17000017")]
	public Canvas rootCanvas
	{
		[Address(RVA = "0x1CD8D68", Offset = "0x1CD8D68", Length = "0x94")]
		[Token(Token = "0x6000064")]
		 get { } //Length: 148
	}

	[Token(Token = "0x1700000E")]
	public float scaleFactor
	{
		[Address(RVA = "0x1CD8320", Offset = "0x1CD8320", Length = "0x78")]
		[Token(Token = "0x6000056")]
		 get { } //Length: 120
		[Address(RVA = "0x1CD83D4", Offset = "0x1CD83D4", Length = "0x88")]
		[Token(Token = "0x6000057")]
		 set { } //Length: 136
	}

	[Token(Token = "0x17000015")]
	public int sortingLayerID
	{
		[Address(RVA = "0x1CD8B3C", Offset = "0x1CD8B3C", Length = "0x78")]
		[Token(Token = "0x6000061")]
		 get { } //Length: 120
		[Address(RVA = "0x1CD8BF0", Offset = "0x1CD8BF0", Length = "0x80")]
		[Token(Token = "0x6000062")]
		 set { } //Length: 128
	}

	[Token(Token = "0x17000013")]
	public int sortingOrder
	{
		[Address(RVA = "0x1CD8910", Offset = "0x1CD8910", Length = "0x78")]
		[Token(Token = "0x600005E")]
		 get { } //Length: 120
		[Address(RVA = "0x1CD89C4", Offset = "0x1CD89C4", Length = "0x80")]
		[Token(Token = "0x600005F")]
		 set { } //Length: 128
	}

	[Token(Token = "0x17000014")]
	public int targetDisplay
	{
		[Address(RVA = "0x1CD8A88", Offset = "0x1CD8A88", Length = "0x78")]
		[Token(Token = "0x6000060")]
		 get { } //Length: 120
	}

	[NativeProperty("Camera", False, TargetType::Function (0))]
	[Token(Token = "0x1700001C")]
	public Camera worldCamera
	{
		[Address(RVA = "0x1CD90FC", Offset = "0x1CD90FC", Length = "0x94")]
		[Token(Token = "0x600006D")]
		 get { } //Length: 148
	}

	[Address(RVA = "0x1CD94FC", Offset = "0x1CD94FC", Length = "0x8")]
	[Token(Token = "0x6000076")]
	public Canvas() { }

	[Address(RVA = "0x1CD7E0C", Offset = "0x1CD7E0C", Length = "0xB8")]
	[CompilerGenerated]
	[Token(Token = "0x600004F")]
	public static void add_preWillRenderCanvases(WillRenderCanvases value) { }

	[Address(RVA = "0x1CD7F7C", Offset = "0x1CD7F7C", Length = "0xBC")]
	[CompilerGenerated]
	[Token(Token = "0x6000051")]
	public static void add_willRenderCanvases(WillRenderCanvases value) { }

	[Address(RVA = "0x1CD93B4", Offset = "0x1CD93B4", Length = "0x68")]
	[RequiredByNativeCode]
	[Token(Token = "0x6000073")]
	private static void BeginRenderExtraOverlays(int displayIndex) { }

	[Address(RVA = "0x1CD9494", Offset = "0x1CD9494", Length = "0x68")]
	[RequiredByNativeCode]
	[Token(Token = "0x6000075")]
	private static void EndRenderExtraOverlays(int displayIndex) { }

	[Address(RVA = "0x1CD92DC", Offset = "0x1CD92DC", Length = "0x10")]
	[Token(Token = "0x6000070")]
	public static void ForceUpdateCanvases() { }

	[Address(RVA = "0x1CD8CB4", Offset = "0x1CD8CB4", Length = "0x78")]
	[Token(Token = "0x6000063")]
	public AdditionalCanvasShaderChannels get_additionalShaderChannels() { }

	[Address(RVA = "0x1CD8D2C", Offset = "0x1CD8D2C", Length = "0x3C")]
	[Token(Token = "0x6000087")]
	private static AdditionalCanvasShaderChannels get_additionalShaderChannels_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x1CD8F04", Offset = "0x1CD8F04", Length = "0x48")]
	[CompilerGenerated]
	[Token(Token = "0x6000066")]
	internal static Action<Int32> get_externBeginRenderOverlays() { }

	[Address(RVA = "0x1CD902C", Offset = "0x1CD902C", Length = "0x48")]
	[CompilerGenerated]
	[Token(Token = "0x600006A")]
	internal static Action<Int32> get_externEndRenderOverlays() { }

	[Address(RVA = "0x1CD8F98", Offset = "0x1CD8F98", Length = "0x48")]
	[CompilerGenerated]
	[Token(Token = "0x6000068")]
	internal static Action<Int32, Int32> get_externRenderOverlaysBefore() { }

	[Address(RVA = "0x1CD826C", Offset = "0x1CD826C", Length = "0x78")]
	[Token(Token = "0x6000055")]
	public bool get_isRootCanvas() { }

	[Address(RVA = "0x1CD82E4", Offset = "0x1CD82E4", Length = "0x3C")]
	[Token(Token = "0x6000079")]
	private static bool get_isRootCanvas_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x1CD8798", Offset = "0x1CD8798", Length = "0x78")]
	[Token(Token = "0x600005C")]
	public bool get_overrideSorting() { }

	[Address(RVA = "0x1CD8810", Offset = "0x1CD8810", Length = "0x3C")]
	[Token(Token = "0x6000080")]
	private static bool get_overrideSorting_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x1CD8630", Offset = "0x1CD8630", Length = "0x78")]
	[Token(Token = "0x600005A")]
	public bool get_pixelPerfect() { }

	[Address(RVA = "0x1CD86A8", Offset = "0x1CD86A8", Length = "0x3C")]
	[Token(Token = "0x600007E")]
	private static bool get_pixelPerfect_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x1CD84A8", Offset = "0x1CD84A8", Length = "0x78")]
	[Token(Token = "0x6000058")]
	public float get_referencePixelsPerUnit() { }

	[Address(RVA = "0x1CD8520", Offset = "0x1CD8520", Length = "0x3C")]
	[Token(Token = "0x600007C")]
	private static float get_referencePixelsPerUnit_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x1CD8E38", Offset = "0x1CD8E38", Length = "0x88")]
	[Token(Token = "0x6000065")]
	public Vector2 get_renderingDisplaySize() { }

	[Address(RVA = "0x1CD8EC0", Offset = "0x1CD8EC0", Length = "0x44")]
	[Token(Token = "0x6000089")]
	private static void get_renderingDisplaySize_Injected(IntPtr _unity_self, out Vector2 ret) { }

	[Address(RVA = "0x1CD80F4", Offset = "0x1CD80F4", Length = "0x78")]
	[Token(Token = "0x6000053")]
	public RenderMode get_renderMode() { }

	[Address(RVA = "0x1CD816C", Offset = "0x1CD816C", Length = "0x3C")]
	[Token(Token = "0x6000077")]
	private static RenderMode get_renderMode_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x1CD86E4", Offset = "0x1CD86E4", Length = "0x78")]
	[Token(Token = "0x600005B")]
	public int get_renderOrder() { }

	[Address(RVA = "0x1CD875C", Offset = "0x1CD875C", Length = "0x3C")]
	[Token(Token = "0x600007F")]
	private static int get_renderOrder_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x1CD8D68", Offset = "0x1CD8D68", Length = "0x94")]
	[Token(Token = "0x6000064")]
	public Canvas get_rootCanvas() { }

	[Address(RVA = "0x1CD8DFC", Offset = "0x1CD8DFC", Length = "0x3C")]
	[Token(Token = "0x6000088")]
	private static IntPtr get_rootCanvas_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x1CD8320", Offset = "0x1CD8320", Length = "0x78")]
	[Token(Token = "0x6000056")]
	public float get_scaleFactor() { }

	[Address(RVA = "0x1CD8398", Offset = "0x1CD8398", Length = "0x3C")]
	[Token(Token = "0x600007A")]
	private static float get_scaleFactor_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x1CD8B3C", Offset = "0x1CD8B3C", Length = "0x78")]
	[Token(Token = "0x6000061")]
	public int get_sortingLayerID() { }

	[Address(RVA = "0x1CD8BB4", Offset = "0x1CD8BB4", Length = "0x3C")]
	[Token(Token = "0x6000085")]
	private static int get_sortingLayerID_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x1CD8910", Offset = "0x1CD8910", Length = "0x78")]
	[Token(Token = "0x600005E")]
	public int get_sortingOrder() { }

	[Address(RVA = "0x1CD8988", Offset = "0x1CD8988", Length = "0x3C")]
	[Token(Token = "0x6000082")]
	private static int get_sortingOrder_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x1CD8A88", Offset = "0x1CD8A88", Length = "0x78")]
	[Token(Token = "0x6000060")]
	public int get_targetDisplay() { }

	[Address(RVA = "0x1CD8B00", Offset = "0x1CD8B00", Length = "0x3C")]
	[Token(Token = "0x6000084")]
	private static int get_targetDisplay_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x1CD90FC", Offset = "0x1CD90FC", Length = "0x94")]
	[Token(Token = "0x600006D")]
	public Camera get_worldCamera() { }

	[Address(RVA = "0x1CD9190", Offset = "0x1CD9190", Length = "0x3C")]
	[Token(Token = "0x600008A")]
	private static IntPtr get_worldCamera_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x1CD91CC", Offset = "0x1CD91CC", Length = "0x60")]
	[FreeFunction("UI::GetDefaultUIMaterial")]
	[Token(Token = "0x600006E")]
	public static Material GetDefaultCanvasMaterial() { }

	[Address(RVA = "0x1CD922C", Offset = "0x1CD922C", Length = "0x28")]
	[Token(Token = "0x600008B")]
	private static IntPtr GetDefaultCanvasMaterial_Injected() { }

	[Address(RVA = "0x1CD9254", Offset = "0x1CD9254", Length = "0x60")]
	[FreeFunction("UI::GetETC1SupportedCanvasMaterial")]
	[Token(Token = "0x600006F")]
	public static Material GetETC1SupportedCanvasMaterial() { }

	[Address(RVA = "0x1CD92B4", Offset = "0x1CD92B4", Length = "0x28")]
	[Token(Token = "0x600008C")]
	private static IntPtr GetETC1SupportedCanvasMaterial_Injected() { }

	[Address(RVA = "0x1CD7EC4", Offset = "0x1CD7EC4", Length = "0xB8")]
	[CompilerGenerated]
	[Token(Token = "0x6000050")]
	public static void remove_preWillRenderCanvases(WillRenderCanvases value) { }

	[Address(RVA = "0x1CD8038", Offset = "0x1CD8038", Length = "0xBC")]
	[CompilerGenerated]
	[Token(Token = "0x6000052")]
	public static void remove_willRenderCanvases(WillRenderCanvases value) { }

	[Address(RVA = "0x1CD941C", Offset = "0x1CD941C", Length = "0x78")]
	[RequiredByNativeCode]
	[Token(Token = "0x6000074")]
	private static void RenderExtraOverlaysBefore(int displayIndex, int sortingOrder) { }

	[Address(RVA = "0x1CD92EC", Offset = "0x1CD92EC", Length = "0x64")]
	[RequiredByNativeCode]
	[Token(Token = "0x6000071")]
	private static void SendPreWillRenderCanvases() { }

	[Address(RVA = "0x1CD9350", Offset = "0x1CD9350", Length = "0x64")]
	[RequiredByNativeCode]
	[Token(Token = "0x6000072")]
	private static void SendWillRenderCanvases() { }

	[Address(RVA = "0x1CD8F4C", Offset = "0x1CD8F4C", Length = "0x4C")]
	[CompilerGenerated]
	[Token(Token = "0x6000067")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule"})]
	internal static void set_externBeginRenderOverlays(Action<Int32> value) { }

	[Address(RVA = "0x1CD9074", Offset = "0x1CD9074", Length = "0x4C")]
	[CompilerGenerated]
	[Token(Token = "0x600006B")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule"})]
	internal static void set_externEndRenderOverlays(Action<Int32> value) { }

	[Address(RVA = "0x1CD8FE0", Offset = "0x1CD8FE0", Length = "0x4C")]
	[CompilerGenerated]
	[Token(Token = "0x6000069")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule"})]
	internal static void set_externRenderOverlaysBefore(Action<Int32, Int32> value) { }

	[Address(RVA = "0x1CD884C", Offset = "0x1CD884C", Length = "0x80")]
	[Token(Token = "0x600005D")]
	public void set_overrideSorting(bool value) { }

	[Address(RVA = "0x1CD88CC", Offset = "0x1CD88CC", Length = "0x44")]
	[Token(Token = "0x6000081")]
	private static void set_overrideSorting_Injected(IntPtr _unity_self, bool value) { }

	[Address(RVA = "0x1CD855C", Offset = "0x1CD855C", Length = "0x88")]
	[Token(Token = "0x6000059")]
	public void set_referencePixelsPerUnit(float value) { }

	[Address(RVA = "0x1CD85E4", Offset = "0x1CD85E4", Length = "0x4C")]
	[Token(Token = "0x600007D")]
	private static void set_referencePixelsPerUnit_Injected(IntPtr _unity_self, float value) { }

	[Address(RVA = "0x1CD81A8", Offset = "0x1CD81A8", Length = "0x80")]
	[Token(Token = "0x6000054")]
	public void set_renderMode(RenderMode value) { }

	[Address(RVA = "0x1CD8228", Offset = "0x1CD8228", Length = "0x44")]
	[Token(Token = "0x6000078")]
	private static void set_renderMode_Injected(IntPtr _unity_self, RenderMode value) { }

	[Address(RVA = "0x1CD83D4", Offset = "0x1CD83D4", Length = "0x88")]
	[Token(Token = "0x6000057")]
	public void set_scaleFactor(float value) { }

	[Address(RVA = "0x1CD845C", Offset = "0x1CD845C", Length = "0x4C")]
	[Token(Token = "0x600007B")]
	private static void set_scaleFactor_Injected(IntPtr _unity_self, float value) { }

	[Address(RVA = "0x1CD8BF0", Offset = "0x1CD8BF0", Length = "0x80")]
	[Token(Token = "0x6000062")]
	public void set_sortingLayerID(int value) { }

	[Address(RVA = "0x1CD8C70", Offset = "0x1CD8C70", Length = "0x44")]
	[Token(Token = "0x6000086")]
	private static void set_sortingLayerID_Injected(IntPtr _unity_self, int value) { }

	[Address(RVA = "0x1CD89C4", Offset = "0x1CD89C4", Length = "0x80")]
	[Token(Token = "0x600005F")]
	public void set_sortingOrder(int value) { }

	[Address(RVA = "0x1CD8A44", Offset = "0x1CD8A44", Length = "0x44")]
	[Token(Token = "0x6000083")]
	private static void set_sortingOrder_Injected(IntPtr _unity_self, int value) { }

	[Address(RVA = "0x1CD90C0", Offset = "0x1CD90C0", Length = "0x3C")]
	[FreeFunction("UI::CanvasManager::SetExternalCanvasEnabled")]
	[Token(Token = "0x600006C")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule"})]
	internal static void SetExternalCanvasEnabled(bool enabled) { }

}

