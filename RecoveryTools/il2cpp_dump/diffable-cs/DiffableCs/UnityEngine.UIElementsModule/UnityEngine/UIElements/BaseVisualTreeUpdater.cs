namespace UnityEngine.UIElements;

[Token(Token = "0x2000508")]
internal abstract class BaseVisualTreeUpdater : IVisualTreeUpdater, IDisposable
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400108B")]
	private long frameCount; //Field offset: 0x10
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400108C")]
	private Action<BaseVisualElementPanel> panelChanged; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400108D")]
	private BaseVisualElementPanel m_Panel; //Field offset: 0x20

	[Token(Token = "0x14000030")]
	public event Action<BaseVisualElementPanel> panelChanged
	{
		[Address(RVA = "0x1BC2520", Offset = "0x1BC2520", Length = "0xB0")]
		[CompilerGenerated]
		[Token(Token = "0x600242E")]
		 add { } //Length: 176
		[Address(RVA = "0x1BC25D0", Offset = "0x1BC25D0", Length = "0xB0")]
		[CompilerGenerated]
		[Token(Token = "0x600242F")]
		 remove { } //Length: 176
	}

	[Token(Token = "0x17000973")]
	public override BaseVisualElementPanel panel
	{
		[Address(RVA = "0x1BBE55C", Offset = "0x1BBE55C", Length = "0x8")]
		[Token(Token = "0x6002430")]
		 get { } //Length: 8
		[Address(RVA = "0x1BC2680", Offset = "0x1BC2680", Length = "0x20")]
		[Token(Token = "0x6002431")]
		 set { } //Length: 32
	}

	[Token(Token = "0x17000975")]
	public abstract ProfilerMarker profilerMarker
	{
		[Token(Token = "0x6002433")]
		 get { } //Length: 0
	}

	[Token(Token = "0x17000972")]
	private override long UnityEngine.UIElements.IVisualTreeUpdater.FrameCount
	{
		[Address(RVA = "0x1BC2510", Offset = "0x1BC2510", Length = "0x8")]
		[Token(Token = "0x600242C")]
		private get { } //Length: 8
		[Address(RVA = "0x1BC2518", Offset = "0x1BC2518", Length = "0x8")]
		[Token(Token = "0x600242D")]
		private set { } //Length: 8
	}

	[Token(Token = "0x17000974")]
	public VisualElement visualTree
	{
		[Address(RVA = "0x1BBFF6C", Offset = "0x1BBFF6C", Length = "0x20")]
		[Token(Token = "0x6002432")]
		 get { } //Length: 32
	}

	[Address(RVA = "0x1BBE630", Offset = "0x1BBE630", Length = "0x8")]
	[Token(Token = "0x6002438")]
	protected BaseVisualTreeUpdater() { }

	[Address(RVA = "0x1BC2520", Offset = "0x1BC2520", Length = "0xB0")]
	[CompilerGenerated]
	[Token(Token = "0x600242E")]
	public void add_panelChanged(Action<BaseVisualElementPanel> value) { }

	[Address(RVA = "0x1BC26A0", Offset = "0x1BC26A0", Length = "0x70")]
	[Token(Token = "0x6002434")]
	public override void Dispose() { }

	[Address(RVA = "0x1BC2710", Offset = "0x1BC2710", Length = "0x4")]
	[Token(Token = "0x6002435")]
	protected override void Dispose(bool disposing) { }

	[Address(RVA = "0x1BBE55C", Offset = "0x1BBE55C", Length = "0x8")]
	[Token(Token = "0x6002430")]
	public override BaseVisualElementPanel get_panel() { }

	[Token(Token = "0x6002433")]
	public abstract ProfilerMarker get_profilerMarker() { }

	[Address(RVA = "0x1BBFF6C", Offset = "0x1BBFF6C", Length = "0x20")]
	[Token(Token = "0x6002432")]
	public VisualElement get_visualTree() { }

	[Token(Token = "0x6002437")]
	public abstract void OnVersionChanged(VisualElement ve, VersionChangeType versionChangeType) { }

	[Address(RVA = "0x1BC25D0", Offset = "0x1BC25D0", Length = "0xB0")]
	[CompilerGenerated]
	[Token(Token = "0x600242F")]
	public void remove_panelChanged(Action<BaseVisualElementPanel> value) { }

	[Address(RVA = "0x1BC2680", Offset = "0x1BC2680", Length = "0x20")]
	[Token(Token = "0x6002431")]
	public override void set_panel(BaseVisualElementPanel value) { }

	[Address(RVA = "0x1BC2510", Offset = "0x1BC2510", Length = "0x8")]
	[Token(Token = "0x600242C")]
	private override long UnityEngine.UIElements.IVisualTreeUpdater.get_FrameCount() { }

	[Address(RVA = "0x1BC2518", Offset = "0x1BC2518", Length = "0x8")]
	[Token(Token = "0x600242D")]
	private override void UnityEngine.UIElements.IVisualTreeUpdater.set_FrameCount(long value) { }

	[Token(Token = "0x6002436")]
	public abstract void Update() { }

}

