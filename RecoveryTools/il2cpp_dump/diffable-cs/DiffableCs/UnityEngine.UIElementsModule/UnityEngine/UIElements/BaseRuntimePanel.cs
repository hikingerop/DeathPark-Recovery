namespace UnityEngine.UIElements;

[Token(Token = "0x2000295")]
internal abstract class BaseRuntimePanel : Panel
{
	[CompilerGenerated]
	[Token(Token = "0x2000296")]
	private sealed class <>c
	{
		[Token(Token = "0x4000A76")]
		public static readonly <>c <>9; //Field offset: 0x0

		[Address(RVA = "0x1CBECE0", Offset = "0x1CBECE0", Length = "0x5C")]
		[Token(Token = "0x600121E")]
		private static <>c() { }

		[Address(RVA = "0x1CBED3C", Offset = "0x1CBED3C", Length = "0x8")]
		[Token(Token = "0x600121F")]
		public <>c() { }

		[Address(RVA = "0x1CBED44", Offset = "0x1CBED44", Length = "0x4")]
		[Token(Token = "0x6001220")]
		internal Vector2 <.cctor>b__52_0(Vector2 p) { }

	}

	[Token(Token = "0x4000A69")]
	private static int s_CurrentRuntimePanelCounter; //Field offset: 0x0
	[Token(Token = "0x4000A74")]
	internal static readonly Func<Vector2, Vector2> DefaultScreenToPanelSpace; //Field offset: 0x8
	[FieldOffset(Offset = "0x1B8")]
	[Token(Token = "0x4000A68")]
	private GameObject m_SelectableGameObject; //Field offset: 0x1B8
	[FieldOffset(Offset = "0x1C0")]
	[Token(Token = "0x4000A6A")]
	internal readonly int m_RuntimePanelCreationIndex; //Field offset: 0x1C0
	[FieldOffset(Offset = "0x1C4")]
	[Token(Token = "0x4000A6B")]
	private float m_SortingPriority; //Field offset: 0x1C4
	[FieldOffset(Offset = "0x1C8")]
	[Token(Token = "0x4000A6C")]
	internal int resolvedSortingIndex; //Field offset: 0x1C8
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x1D0")]
	[Token(Token = "0x4000A6D")]
	private Action destroyed; //Field offset: 0x1D0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x1D8")]
	[Token(Token = "0x4000A6E")]
	private Action drawsInCamerasChanged; //Field offset: 0x1D8
	[FieldOffset(Offset = "0x1E0")]
	[Token(Token = "0x4000A6F")]
	private bool m_DrawsInCameras; //Field offset: 0x1E0
	[FieldOffset(Offset = "0x1E4")]
	[Token(Token = "0x4000A70")]
	private float m_PixelsPerUnit; //Field offset: 0x1E4
	[FieldOffset(Offset = "0x1E8")]
	[Token(Token = "0x4000A71")]
	internal RenderTexture targetTexture; //Field offset: 0x1E8
	[FieldOffset(Offset = "0x1F0")]
	[Token(Token = "0x4000A72")]
	internal int worldSpaceLayer; //Field offset: 0x1F0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x1F4")]
	[Token(Token = "0x4000A73")]
	private int <targetDisplay>k__BackingField; //Field offset: 0x1F4
	[FieldOffset(Offset = "0x1F8")]
	[Token(Token = "0x4000A75")]
	private Func<Vector2, Vector2> m_ScreenToPanelSpace; //Field offset: 0x1F8

	[Token(Token = "0x1400002B")]
	public event Action destroyed
	{
		[Address(RVA = "0x1CA662C", Offset = "0x1CA662C", Length = "0x9C")]
		[CompilerGenerated]
		[Token(Token = "0x6001203")]
		 add { } //Length: 156
		[Address(RVA = "0x1CA66C8", Offset = "0x1CA66C8", Length = "0x9C")]
		[CompilerGenerated]
		[Token(Token = "0x6001204")]
		 remove { } //Length: 156
	}

	[Token(Token = "0x1400002C")]
	internal event Action drawsInCamerasChanged
	{
		[Address(RVA = "0x1CA67B0", Offset = "0x1CA67B0", Length = "0x9C")]
		[CompilerGenerated]
		[Token(Token = "0x6001207")]
		internal add { } //Length: 156
		[Address(RVA = "0x1CA684C", Offset = "0x1CA684C", Length = "0x9C")]
		[CompilerGenerated]
		[Token(Token = "0x6001208")]
		internal remove { } //Length: 156
	}

	[Token(Token = "0x17000371")]
	internal bool drawsInCameras
	{
		[Address(RVA = "0x1C9C374", Offset = "0x1C9C374", Length = "0x8")]
		[Token(Token = "0x600120A")]
		internal get { } //Length: 8
		[Address(RVA = "0x1C9987C", Offset = "0x1C9987C", Length = "0x30")]
		[Token(Token = "0x600120B")]
		internal set { } //Length: 48
	}

	[Token(Token = "0x17000372")]
	internal float pixelsPerUnit
	{
		[Address(RVA = "0x1C9C800", Offset = "0x1C9C800", Length = "0x8")]
		[Token(Token = "0x600120C")]
		internal get { } //Length: 8
		[Address(RVA = "0x1C998AC", Offset = "0x1C998AC", Length = "0x8")]
		[Token(Token = "0x600120D")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x17000375")]
	internal int screenRenderingHeight
	{
		[Address(RVA = "0x1CA696C", Offset = "0x1CA696C", Length = "0x58")]
		[Token(Token = "0x6001211")]
		internal get { } //Length: 88
	}

	[Token(Token = "0x17000374")]
	internal int screenRenderingWidth
	{
		[Address(RVA = "0x1CA6914", Offset = "0x1CA6914", Length = "0x58")]
		[Token(Token = "0x6001210")]
		internal get { } //Length: 88
	}

	[Token(Token = "0x17000376")]
	public Func<Vector2, Vector2> screenToPanelSpace
	{
		[Address(RVA = "0x1CA6BEC", Offset = "0x1CA6BEC", Length = "0x8")]
		[Token(Token = "0x6001216")]
		 get { } //Length: 8
		[Address(RVA = "0x1C99924", Offset = "0x1C99924", Length = "0x78")]
		[Token(Token = "0x6001217")]
		 set { } //Length: 120
	}

	[Token(Token = "0x1700036F")]
	public override GameObject selectableGameObject
	{
		[Address(RVA = "0x1CA6214", Offset = "0x1CA6214", Length = "0x8")]
		[Token(Token = "0x60011FF")]
		 get { } //Length: 8
		[Address(RVA = "0x1CA621C", Offset = "0x1CA621C", Length = "0x9C")]
		[Token(Token = "0x6001200")]
		 set { } //Length: 156
	}

	[Token(Token = "0x17000370")]
	public float sortingPriority
	{
		[Address(RVA = "0x1CA6624", Offset = "0x1CA6624", Length = "0x8")]
		[Token(Token = "0x6001201")]
		 get { } //Length: 8
		[Address(RVA = "0x1C9A1CC", Offset = "0x1C9A1CC", Length = "0xFC")]
		[Token(Token = "0x6001202")]
		 set { } //Length: 252
	}

	[Token(Token = "0x17000373")]
	internal int targetDisplay
	{
		[Address(RVA = "0x1CA6904", Offset = "0x1CA6904", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600120E")]
		internal get { } //Length: 8
		[Address(RVA = "0x1CA690C", Offset = "0x1CA690C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600120F")]
		internal set { } //Length: 8
	}

	[Address(RVA = "0x1CA6EB8", Offset = "0x1CA6EB8", Length = "0xD0")]
	[Token(Token = "0x600121D")]
	private static BaseRuntimePanel() { }

	[Address(RVA = "0x1C9A770", Offset = "0x1C9A770", Length = "0xD8")]
	[Token(Token = "0x6001205")]
	protected BaseRuntimePanel(ScriptableObject ownerObject, EventDispatcher dispatcher = null) { }

	[Address(RVA = "0x1CA662C", Offset = "0x1CA662C", Length = "0x9C")]
	[CompilerGenerated]
	[Token(Token = "0x6001203")]
	public void add_destroyed(Action value) { }

	[Address(RVA = "0x1CA67B0", Offset = "0x1CA67B0", Length = "0x9C")]
	[CompilerGenerated]
	[Token(Token = "0x6001207")]
	internal void add_drawsInCamerasChanged(Action value) { }

	[Address(RVA = "0x1CA62B8", Offset = "0x1CA62B8", Length = "0x36C")]
	[Token(Token = "0x600121A")]
	private void AssignPanelToComponents(BaseRuntimePanel panel) { }

	[Address(RVA = "0x1CA6764", Offset = "0x1CA6764", Length = "0x4C")]
	[Token(Token = "0x6001206")]
	protected virtual void Dispose(bool disposing) { }

	[Address(RVA = "0x1C9C374", Offset = "0x1C9C374", Length = "0x8")]
	[Token(Token = "0x600120A")]
	internal bool get_drawsInCameras() { }

	[Address(RVA = "0x1C9C800", Offset = "0x1C9C800", Length = "0x8")]
	[Token(Token = "0x600120C")]
	internal float get_pixelsPerUnit() { }

	[Address(RVA = "0x1CA696C", Offset = "0x1CA696C", Length = "0x58")]
	[Token(Token = "0x6001211")]
	internal int get_screenRenderingHeight() { }

	[Address(RVA = "0x1CA6914", Offset = "0x1CA6914", Length = "0x58")]
	[Token(Token = "0x6001210")]
	internal int get_screenRenderingWidth() { }

	[Address(RVA = "0x1CA6BEC", Offset = "0x1CA6BEC", Length = "0x8")]
	[Token(Token = "0x6001216")]
	public Func<Vector2, Vector2> get_screenToPanelSpace() { }

	[Address(RVA = "0x1CA6214", Offset = "0x1CA6214", Length = "0x8")]
	[Token(Token = "0x60011FF")]
	public override GameObject get_selectableGameObject() { }

	[Address(RVA = "0x1CA6624", Offset = "0x1CA6624", Length = "0x8")]
	[Token(Token = "0x6001201")]
	public float get_sortingPriority() { }

	[Address(RVA = "0x1CA6904", Offset = "0x1CA6904", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600120E")]
	internal int get_targetDisplay() { }

	[Address(RVA = "0x1C99A5C", Offset = "0x1C99A5C", Length = "0xC0")]
	[Token(Token = "0x6001213")]
	internal static int getScreenRenderingHeight(int display) { }

	[Address(RVA = "0x1C9999C", Offset = "0x1C9999C", Length = "0xC0")]
	[Token(Token = "0x6001214")]
	internal static int getScreenRenderingWidth(int display) { }

	[Address(RVA = "0x1CA68E8", Offset = "0x1CA68E8", Length = "0x1C")]
	[Token(Token = "0x6001209")]
	private void InvokeDrawsInCamerasChanged() { }

	[Address(RVA = "0x1CA6E18", Offset = "0x1CA6E18", Length = "0xA0")]
	[Token(Token = "0x600121C")]
	internal void PointerEntersPanel(int pointerId, Vector2 position) { }

	[Address(RVA = "0x1CA6D60", Offset = "0x1CA6D60", Length = "0xB8")]
	[Token(Token = "0x600121B")]
	internal void PointerLeavesPanel(int pointerId, Vector2 position) { }

	[Address(RVA = "0x1CA66C8", Offset = "0x1CA66C8", Length = "0x9C")]
	[CompilerGenerated]
	[Token(Token = "0x6001204")]
	public void remove_destroyed(Action value) { }

	[Address(RVA = "0x1CA684C", Offset = "0x1CA684C", Length = "0x9C")]
	[CompilerGenerated]
	[Token(Token = "0x6001208")]
	internal void remove_drawsInCamerasChanged(Action value) { }

	[Address(RVA = "0x1CA69C4", Offset = "0x1CA69C4", Length = "0x228")]
	[Token(Token = "0x6001215")]
	public virtual void Render() { }

	[Address(RVA = "0x1CA6BF4", Offset = "0x1CA6BF4", Length = "0x50")]
	[Token(Token = "0x6001218")]
	internal Vector2 ScreenToPanel(Vector2 screen) { }

	[Address(RVA = "0x1CA6C44", Offset = "0x1CA6C44", Length = "0x11C")]
	[Token(Token = "0x6001219")]
	internal bool ScreenToPanel(Vector2 screenPosition, Vector2 screenDelta, out Vector2 panelPosition, out Vector2 panelDelta, bool allowOutside = false) { }

	[Address(RVA = "0x1C9987C", Offset = "0x1C9987C", Length = "0x30")]
	[Token(Token = "0x600120B")]
	internal void set_drawsInCameras(bool value) { }

	[Address(RVA = "0x1C998AC", Offset = "0x1C998AC", Length = "0x8")]
	[Token(Token = "0x600120D")]
	internal void set_pixelsPerUnit(float value) { }

	[Address(RVA = "0x1C99924", Offset = "0x1C99924", Length = "0x78")]
	[Token(Token = "0x6001217")]
	public void set_screenToPanelSpace(Func<Vector2, Vector2> value) { }

	[Address(RVA = "0x1CA621C", Offset = "0x1CA621C", Length = "0x9C")]
	[Token(Token = "0x6001200")]
	public override void set_selectableGameObject(GameObject value) { }

	[Address(RVA = "0x1C9A1CC", Offset = "0x1C9A1CC", Length = "0xFC")]
	[Token(Token = "0x6001202")]
	public void set_sortingPriority(float value) { }

	[Address(RVA = "0x1CA690C", Offset = "0x1CA690C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600120F")]
	internal void set_targetDisplay(int value) { }

	[Address(RVA = "0x1C9A8CC", Offset = "0x1C9A8CC", Length = "0x108")]
	[Token(Token = "0x6001212")]
	internal override void Update() { }

}

