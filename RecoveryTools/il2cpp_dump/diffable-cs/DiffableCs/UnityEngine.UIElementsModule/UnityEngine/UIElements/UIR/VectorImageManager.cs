namespace UnityEngine.UIElements.UIR;

[Token(Token = "0x200056C")]
internal class VectorImageManager : IDisposable
{
	[Token(Token = "0x4001319")]
	public static List<VectorImageManager> instances; //Field offset: 0x0
	[Token(Token = "0x400131A")]
	private static ProfilerMarker s_MarkerRegister; //Field offset: 0x8
	[Token(Token = "0x400131B")]
	private static ProfilerMarker s_MarkerUnregister; //Field offset: 0x10
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400131C")]
	private readonly AtlasBase m_Atlas; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400131D")]
	private Dictionary<VectorImage, VectorImageRenderInfo> m_Registered; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400131E")]
	private VectorImageRenderInfoPool m_RenderInfoPool; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x400131F")]
	private GradientRemapPool m_GradientRemapPool; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4001320")]
	private GradientSettingsAtlas m_GradientSettingsAtlas; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4001321")]
	private bool m_LoggedExhaustedSettingsAtlas; //Field offset: 0x38
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x39")]
	[Token(Token = "0x4001322")]
	private bool <disposed>k__BackingField; //Field offset: 0x39

	[Token(Token = "0x170009BD")]
	public Texture2D atlas
	{
		[Address(RVA = "0x1BE5D24", Offset = "0x1BE5D24", Length = "0x14")]
		[Token(Token = "0x600267C")]
		 get { } //Length: 20
	}

	[Token(Token = "0x170009BE")]
	protected private bool disposed
	{
		[Address(RVA = "0x1BE5EA4", Offset = "0x1BE5EA4", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600267E")]
		 get { } //Length: 8
		[Address(RVA = "0x1BE5EAC", Offset = "0x1BE5EAC", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600267F")]
		private set { } //Length: 8
	}

	[Address(RVA = "0x1BE6514", Offset = "0x1BE6514", Length = "0x10C")]
	[Token(Token = "0x6002685")]
	private static VectorImageManager() { }

	[Address(RVA = "0x1BE5D38", Offset = "0x1BE5D38", Length = "0x16C")]
	[Token(Token = "0x600267D")]
	public VectorImageManager(AtlasBase atlas) { }

	[Address(RVA = "0x1BE6060", Offset = "0x1BE6060", Length = "0x104")]
	[Token(Token = "0x6002683")]
	public GradientRemap AddUser(VectorImage vi, VisualElement context) { }

	[Address(RVA = "0x1BE6038", Offset = "0x1BE6038", Length = "0x28")]
	[Token(Token = "0x6002682")]
	public void Commit() { }

	[Address(RVA = "0x1BE5EB4", Offset = "0x1BE5EB4", Length = "0x6C")]
	[Token(Token = "0x6002680")]
	public override void Dispose() { }

	[Address(RVA = "0x1BE5F20", Offset = "0x1BE5F20", Length = "0x118")]
	[Token(Token = "0x6002681")]
	protected override void Dispose(bool disposing) { }

	[Address(RVA = "0x1BE5D24", Offset = "0x1BE5D24", Length = "0x14")]
	[Token(Token = "0x600267C")]
	public Texture2D get_atlas() { }

	[Address(RVA = "0x1BE5EA4", Offset = "0x1BE5EA4", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600267E")]
	protected bool get_disposed() { }

	[Address(RVA = "0x1BE6164", Offset = "0x1BE6164", Length = "0x3B0")]
	[Token(Token = "0x6002684")]
	private VectorImageRenderInfo Register(VectorImage vi, VisualElement context) { }

	[Address(RVA = "0x1BE5EAC", Offset = "0x1BE5EAC", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600267F")]
	private void set_disposed(bool value) { }

}

