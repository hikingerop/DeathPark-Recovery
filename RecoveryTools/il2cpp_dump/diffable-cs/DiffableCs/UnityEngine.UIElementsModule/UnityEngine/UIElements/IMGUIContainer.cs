namespace UnityEngine.UIElements;

[Token(Token = "0x200026A")]
public class IMGUIContainer : VisualElement, IDisposable
{
	[Token(Token = "0x200026D")]
	private struct GUIGlobals
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000999")]
		public Matrix4x4 matrix; //Field offset: 0x0
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x400099A")]
		public Color color; //Field offset: 0x40
		[FieldOffset(Offset = "0x50")]
		[Token(Token = "0x400099B")]
		public Color contentColor; //Field offset: 0x50
		[FieldOffset(Offset = "0x60")]
		[Token(Token = "0x400099C")]
		public Color backgroundColor; //Field offset: 0x60
		[FieldOffset(Offset = "0x70")]
		[Token(Token = "0x400099D")]
		public bool enabled; //Field offset: 0x70
		[FieldOffset(Offset = "0x71")]
		[Token(Token = "0x400099E")]
		public bool changed; //Field offset: 0x71
		[FieldOffset(Offset = "0x74")]
		[Token(Token = "0x400099F")]
		public int displayIndex; //Field offset: 0x74
		[FieldOffset(Offset = "0x78")]
		[Token(Token = "0x40009A0")]
		public float pixelsPerPoint; //Field offset: 0x78

	}

	[Obsolete("UxmlFactory is deprecated and will be removed. Use UxmlElementAttribute instead.", False)]
	[Token(Token = "0x200026B")]
	internal class UxmlFactory : UxmlFactory<IMGUIContainer, UxmlTraits>
	{

		[Address(RVA = "0x1CA1A30", Offset = "0x1CA1A30", Length = "0x48")]
		[Token(Token = "0x6001118")]
		public UxmlFactory() { }

	}

	[Obsolete("UxmlTraits is deprecated and will be removed. Use UxmlElementAttribute instead.", False)]
	[Token(Token = "0x200026C")]
	internal class UxmlTraits : UxmlTraits
	{

		[Address(RVA = "0x1CA1A78", Offset = "0x1CA1A78", Length = "0x98")]
		[Token(Token = "0x6001119")]
		public UxmlTraits() { }

	}

	[Token(Token = "0x400097D")]
	internal static readonly BindingId cullingEnabledProperty; //Field offset: 0x0
	[Token(Token = "0x400097E")]
	internal static readonly BindingId contextTypeProperty; //Field offset: 0x98
	[Token(Token = "0x4000990")]
	public static readonly string ussClassName; //Field offset: 0x130
	[Token(Token = "0x4000991")]
	internal static readonly string ussFoldoutChildDepthClassName; //Field offset: 0x138
	[Token(Token = "0x4000992")]
	internal static readonly List<String> ussFoldoutChildDepthClassNames; //Field offset: 0x140
	[Token(Token = "0x4000994")]
	private static readonly ProfilerMarker k_OnGUIMarker; //Field offset: 0x148
	[Token(Token = "0x4000995")]
	private static readonly ProfilerMarker k_ImmediateCallbackMarker; //Field offset: 0x150
	[Token(Token = "0x4000996")]
	private static Event s_DefaultMeasureEvent; //Field offset: 0x158
	[Token(Token = "0x4000997")]
	private static Event s_MeasureEvent; //Field offset: 0x160
	[Token(Token = "0x4000998")]
	private static Event s_CurrentEvent; //Field offset: 0x168
	[FieldOffset(Offset = "0x4A8")]
	[Token(Token = "0x400097F")]
	private Action m_OnGUIHandler; //Field offset: 0x4A8
	[FieldOffset(Offset = "0x4B0")]
	[Token(Token = "0x4000980")]
	private ObjectGUIState m_ObjectGUIState; //Field offset: 0x4B0
	[FieldOffset(Offset = "0x4B8")]
	[Token(Token = "0x4000981")]
	internal bool useOwnerObjectGUIState; //Field offset: 0x4B8
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x4BC")]
	[Token(Token = "0x4000982")]
	private Rect <lastWorldClip>k__BackingField; //Field offset: 0x4BC
	[FieldOffset(Offset = "0x4CC")]
	[Token(Token = "0x4000983")]
	private bool m_CullingEnabled; //Field offset: 0x4CC
	[FieldOffset(Offset = "0x4CD")]
	[Token(Token = "0x4000984")]
	private bool m_IsFocusDelegated; //Field offset: 0x4CD
	[FieldOffset(Offset = "0x4CE")]
	[Token(Token = "0x4000985")]
	private bool m_RefreshCachedLayout; //Field offset: 0x4CE
	[FieldOffset(Offset = "0x4D0")]
	[Token(Token = "0x4000986")]
	private LayoutCache m_Cache; //Field offset: 0x4D0
	[FieldOffset(Offset = "0x4D8")]
	[Token(Token = "0x4000987")]
	private Rect m_CachedClippingRect; //Field offset: 0x4D8
	[FieldOffset(Offset = "0x4E8")]
	[Token(Token = "0x4000988")]
	private Matrix4x4 m_CachedTransform; //Field offset: 0x4E8
	[FieldOffset(Offset = "0x528")]
	[Token(Token = "0x4000989")]
	private ContextType m_ContextType; //Field offset: 0x528
	[FieldOffset(Offset = "0x52C")]
	[Token(Token = "0x400098A")]
	private bool lostFocus; //Field offset: 0x52C
	[FieldOffset(Offset = "0x52D")]
	[Token(Token = "0x400098B")]
	private bool receivedFocus; //Field offset: 0x52D
	[FieldOffset(Offset = "0x530")]
	[Token(Token = "0x400098C")]
	private FocusChangeDirection focusChangeDirection; //Field offset: 0x530
	[FieldOffset(Offset = "0x538")]
	[Token(Token = "0x400098D")]
	private bool hasFocusableControls; //Field offset: 0x538
	[FieldOffset(Offset = "0x53C")]
	[Token(Token = "0x400098E")]
	private int newKeyboardFocusControlID; //Field offset: 0x53C
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x540")]
	[Token(Token = "0x400098F")]
	private bool <focusOnlyIfHasFocusableControls>k__BackingField; //Field offset: 0x540
	[FieldOffset(Offset = "0x544")]
	[Token(Token = "0x4000993")]
	private GUIGlobals m_GUIGlobals; //Field offset: 0x544

	[Token(Token = "0x1700032A")]
	private LayoutCache cache
	{
		[Address(RVA = "0x1C9E528", Offset = "0x1C9E528", Length = "0x68")]
		[Token(Token = "0x60010F5")]
		private get { } //Length: 104
	}

	[Token(Token = "0x1700032F")]
	public virtual bool canGrabFocus
	{
		[Address(RVA = "0x1C9E674", Offset = "0x1C9E674", Length = "0x20")]
		[Token(Token = "0x60010FB")]
		 get { } //Length: 32
	}

	[CreateProperty]
	[Token(Token = "0x1700032D")]
	public ContextType contextType
	{
		[Address(RVA = "0x1C9E5E0", Offset = "0x1C9E5E0", Length = "0x8")]
		[Token(Token = "0x60010F8")]
		 get { } //Length: 8
		[Address(RVA = "0x1C9E5E8", Offset = "0x1C9E5E8", Length = "0x84")]
		[Token(Token = "0x60010F9")]
		 set { } //Length: 132
	}

	[CreateProperty]
	[Token(Token = "0x17000329")]
	public bool cullingEnabled
	{
		[Address(RVA = "0x1C9E490", Offset = "0x1C9E490", Length = "0x8")]
		[Token(Token = "0x60010F3")]
		 get { } //Length: 8
		[Address(RVA = "0x1C9E498", Offset = "0x1C9E498", Length = "0x90")]
		[Token(Token = "0x60010F4")]
		 set { } //Length: 144
	}

	[Token(Token = "0x1700032E")]
	internal bool focusOnlyIfHasFocusableControls
	{
		[Address(RVA = "0x1C9E66C", Offset = "0x1C9E66C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60010FA")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x17000327")]
	internal ObjectGUIState guiState
	{
		[Address(RVA = "0x1C9E3B4", Offset = "0x1C9E3B4", Length = "0xB4")]
		[Token(Token = "0x60010F0")]
		internal get { } //Length: 180
	}

	[Token(Token = "0x17000328")]
	internal Rect lastWorldClip
	{
		[Address(RVA = "0x1C9E468", Offset = "0x1C9E468", Length = "0x14")]
		[CompilerGenerated]
		[Token(Token = "0x60010F1")]
		internal get { } //Length: 20
		[Address(RVA = "0x1C9E47C", Offset = "0x1C9E47C", Length = "0x14")]
		[CompilerGenerated]
		[Token(Token = "0x60010F2")]
		internal set { } //Length: 20
	}

	[Token(Token = "0x1700032C")]
	private float layoutMeasuredHeight
	{
		[Address(RVA = "0x1C9E5B8", Offset = "0x1C9E5B8", Length = "0x28")]
		[Token(Token = "0x60010F7")]
		private get { } //Length: 40
	}

	[Token(Token = "0x1700032B")]
	private float layoutMeasuredWidth
	{
		[Address(RVA = "0x1C9E590", Offset = "0x1C9E590", Length = "0x28")]
		[Token(Token = "0x60010F6")]
		private get { } //Length: 40
	}

	[Token(Token = "0x17000326")]
	public Action onGUIHandler
	{
		[Address(RVA = "0x1C9E354", Offset = "0x1C9E354", Length = "0x8")]
		[Token(Token = "0x60010EE")]
		 get { } //Length: 8
		[Address(RVA = "0x1C9E35C", Offset = "0x1C9E35C", Length = "0x58")]
		[Token(Token = "0x60010EF")]
		 set { } //Length: 88
	}

	[Address(RVA = "0x1C9E694", Offset = "0x1C9E694", Length = "0x3EC")]
	[Token(Token = "0x60010FC")]
	private static IMGUIContainer() { }

	[Address(RVA = "0x1C9EA88", Offset = "0x1C9EA88", Length = "0x250")]
	[Token(Token = "0x60010FE")]
	public IMGUIContainer(Action onGUIHandler) { }

	[Address(RVA = "0x1C9EA80", Offset = "0x1C9EA80", Length = "0x8")]
	[Token(Token = "0x60010FD")]
	public IMGUIContainer() { }

	[Address(RVA = "0x1CA1A24", Offset = "0x1CA1A24", Length = "0xC")]
	[CompilerGenerated]
	[Token(Token = "0x6001117")]
	private void <DoOnGUI>b__59_0() { }

	[Address(RVA = "0x1CA199C", Offset = "0x1CA199C", Length = "0x70")]
	[Token(Token = "0x6001115")]
	public override void Dispose() { }

	[Address(RVA = "0x1CA1A0C", Offset = "0x1CA1A0C", Length = "0x18")]
	[Token(Token = "0x6001116")]
	protected override void Dispose(bool disposeManaged) { }

	[Address(RVA = "0x1C9FE6C", Offset = "0x1C9FE6C", Length = "0x394")]
	[Token(Token = "0x6001104")]
	private void DoIMGUIRepaint() { }

	[Address(RVA = "0x1CA1760", Offset = "0x1CA1760", Length = "0x23C")]
	[Token(Token = "0x6001112")]
	protected private virtual Vector2 DoMeasure(float desiredWidth, MeasureMode widthMode, float desiredHeight, MeasureMode heightMode) { }

	[Address(RVA = "0x1C9F0B8", Offset = "0x1C9F0B8", Length = "0xDA0")]
	[Token(Token = "0x6001102")]
	private void DoOnGUI(Event evt, Matrix4x4 parentTransform, Rect clippingRect, bool isComputingLayout, Rect layoutSize, Action onGUIHandler, bool canAffectFocus = true) { }

	[Address(RVA = "0x1C9E528", Offset = "0x1C9E528", Length = "0x68")]
	[Token(Token = "0x60010F5")]
	private LayoutCache get_cache() { }

	[Address(RVA = "0x1C9E674", Offset = "0x1C9E674", Length = "0x20")]
	[Token(Token = "0x60010FB")]
	public virtual bool get_canGrabFocus() { }

	[Address(RVA = "0x1C9E5E0", Offset = "0x1C9E5E0", Length = "0x8")]
	[Token(Token = "0x60010F8")]
	public ContextType get_contextType() { }

	[Address(RVA = "0x1C9E490", Offset = "0x1C9E490", Length = "0x8")]
	[Token(Token = "0x60010F3")]
	public bool get_cullingEnabled() { }

	[Address(RVA = "0x1C9E66C", Offset = "0x1C9E66C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60010FA")]
	internal bool get_focusOnlyIfHasFocusableControls() { }

	[Address(RVA = "0x1C9E3B4", Offset = "0x1C9E3B4", Length = "0xB4")]
	[Token(Token = "0x60010F0")]
	internal ObjectGUIState get_guiState() { }

	[Address(RVA = "0x1C9E468", Offset = "0x1C9E468", Length = "0x14")]
	[CompilerGenerated]
	[Token(Token = "0x60010F1")]
	internal Rect get_lastWorldClip() { }

	[Address(RVA = "0x1C9E5B8", Offset = "0x1C9E5B8", Length = "0x28")]
	[Token(Token = "0x60010F7")]
	private float get_layoutMeasuredHeight() { }

	[Address(RVA = "0x1C9E590", Offset = "0x1C9E590", Length = "0x28")]
	[Token(Token = "0x60010F6")]
	private float get_layoutMeasuredWidth() { }

	[Address(RVA = "0x1C9E354", Offset = "0x1C9E354", Length = "0x8")]
	[Token(Token = "0x60010EE")]
	public Action get_onGUIHandler() { }

	[Address(RVA = "0x1CA0EC8", Offset = "0x1CA0EC8", Length = "0x38")]
	[Token(Token = "0x6001113")]
	private Rect GetCurrentClipRect() { }

	[Address(RVA = "0x1CA0FC8", Offset = "0x1CA0FC8", Length = "0x100")]
	[Token(Token = "0x6001114")]
	private static void GetCurrentTransformAndClip(IMGUIContainer container, Event evt, out Matrix4x4 transform, out Rect clipRect) { }

	[Address(RVA = "0x1CA1184", Offset = "0x1CA1184", Length = "0x46C")]
	[EventInterest(EventInterestOptionsInternal::TriggeredByOS (426094))]
	[EventInterest(new IL2CPP_TYPE_IL2CPP_TYPE_INDEX[] {typeof(NavigationMoveEvent), typeof(NavigationSubmitEvent), typeof(NavigationCancelEvent), typeof(BlurEvent), typeof(FocusEvent), typeof(DetachFromPanelEvent), typeof(AttachToPanelEvent)})]
	[Token(Token = "0x6001110")]
	protected virtual void HandleEventBubbleUp(EventBase evt) { }

	[Address(RVA = "0x1CA1178", Offset = "0x1CA1178", Length = "0xC")]
	[EventInterest(new IL2CPP_TYPE_IL2CPP_TYPE_INDEX[] {typeof(NavigationMoveEvent), typeof(NavigationSubmitEvent), typeof(NavigationCancelEvent), typeof(BlurEvent), typeof(FocusEvent), typeof(DetachFromPanelEvent), typeof(AttachToPanelEvent)})]
	[EventInterest(EventInterestOptionsInternal::TriggeredByOS (426094))]
	[Token(Token = "0x600110F")]
	internal virtual void HandleEventBubbleUpDisabled(EventBase evt) { }

	[Address(RVA = "0x1CA0924", Offset = "0x1CA0924", Length = "0xC")]
	[Token(Token = "0x600110C")]
	internal bool HandleIMGUIEvent(Event e, bool canAffectFocus) { }

	[Address(RVA = "0x1CA0200", Offset = "0x1CA0200", Length = "0x334")]
	[Token(Token = "0x600110E")]
	private bool HandleIMGUIEvent(Event e, Matrix4x4 worldTransform, Rect clippingRect, Action onGUIHandler, bool canAffectFocus) { }

	[Address(RVA = "0x1CA0F00", Offset = "0x1CA0F00", Length = "0xC8")]
	[Token(Token = "0x600110D")]
	internal bool HandleIMGUIEvent(Event e, Action onGUIHandler, bool canAffectFocus) { }

	[Address(RVA = "0x1CA0930", Offset = "0x1CA0930", Length = "0x114")]
	[Token(Token = "0x6001108")]
	private bool IsContainerCapturingTheMouse() { }

	[Address(RVA = "0x1CA0DFC", Offset = "0x1CA0DFC", Length = "0xCC")]
	[Token(Token = "0x600110B")]
	private static bool IsDockAreaMouseUp(EventBase evt) { }

	[Address(RVA = "0x1CA0C48", Offset = "0x1CA0C48", Length = "0x1B4")]
	[Token(Token = "0x600110A")]
	private bool IsEventInsideLocalWindow(EventBase evt) { }

	[Address(RVA = "0x1CA0A44", Offset = "0x1CA0A44", Length = "0x204")]
	[Token(Token = "0x6001109")]
	private bool IsLocalEvent(EventBase evt) { }

	[Address(RVA = "0x1C9FE58", Offset = "0x1C9FE58", Length = "0x14")]
	[Token(Token = "0x6001103")]
	public void MarkDirtyLayout() { }

	[Address(RVA = "0x1C9ECD8", Offset = "0x1C9ECD8", Length = "0x15C")]
	[Token(Token = "0x60010FF")]
	private void OnGenerateVisualContent(MeshGenerationContext mgc) { }

	[Address(RVA = "0x1C9EF6C", Offset = "0x1C9EF6C", Length = "0x14C")]
	[Token(Token = "0x6001101")]
	private void RestoreGlobals() { }

	[Address(RVA = "0x1C9EE34", Offset = "0x1C9EE34", Length = "0x138")]
	[Token(Token = "0x6001100")]
	private void SaveGlobals() { }

	[Address(RVA = "0x1CA0534", Offset = "0x1CA0534", Length = "0x264")]
	[Token(Token = "0x6001105")]
	internal bool SendEventToIMGUI(EventBase evt, bool canAffectFocus = true, bool verifyBounds = true) { }

	[Address(RVA = "0x1CA0798", Offset = "0x1CA0798", Length = "0xFC")]
	[Token(Token = "0x6001106")]
	private bool SendEventToIMGUIRaw(EventBase evt, bool canAffectFocus, bool verifyBounds) { }

	[Address(RVA = "0x1C9E5E8", Offset = "0x1C9E5E8", Length = "0x84")]
	[Token(Token = "0x60010F9")]
	public void set_contextType(ContextType value) { }

	[Address(RVA = "0x1C9E498", Offset = "0x1C9E498", Length = "0x90")]
	[Token(Token = "0x60010F4")]
	public void set_cullingEnabled(bool value) { }

	[Address(RVA = "0x1C9E47C", Offset = "0x1C9E47C", Length = "0x14")]
	[CompilerGenerated]
	[Token(Token = "0x60010F2")]
	internal void set_lastWorldClip(Rect value) { }

	[Address(RVA = "0x1C9E35C", Offset = "0x1C9E35C", Length = "0x58")]
	[Token(Token = "0x60010EF")]
	public void set_onGUIHandler(Action value) { }

	[Address(RVA = "0x1CA15F0", Offset = "0x1CA15F0", Length = "0x170")]
	[Token(Token = "0x6001111")]
	private void SetFoldoutDepthClass() { }

	[Address(RVA = "0x1CA0894", Offset = "0x1CA0894", Length = "0x90")]
	[Token(Token = "0x6001107")]
	private bool VerifyBounds(EventBase evt) { }

}

