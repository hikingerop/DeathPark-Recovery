namespace UnityEngine.Rendering;

[Token(Token = "0x2000323")]
public abstract class RenderPipeline
{
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000987")]
	private bool <disposed>k__BackingField; //Field offset: 0x10

	[Token(Token = "0x170002A2")]
	public private bool disposed
	{
		[Address(RVA = "0x1A64900", Offset = "0x1A64900", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600119D")]
		 get { } //Length: 8
		[Address(RVA = "0x1A64908", Offset = "0x1A64908", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600119E")]
		private set { } //Length: 8
	}

	[Address(RVA = "0x1A64910", Offset = "0x1A64910", Length = "0x78")]
	[Token(Token = "0x600119F")]
	internal void Dispose() { }

	[Address(RVA = "0x1A64988", Offset = "0x1A64988", Length = "0x4")]
	[Token(Token = "0x60011A0")]
	protected override void Dispose(bool disposing) { }

	[Address(RVA = "0x1A64900", Offset = "0x1A64900", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600119D")]
	public bool get_disposed() { }

	[Address(RVA = "0xF4EC74", Offset = "0xF4EC74", Length = "0x160")]
	[Token(Token = "0x600119C")]
	internal void InternalProcessRenderRequests(ScriptableRenderContext context, Camera camera, RequestData renderRequest) { }

	[Address(RVA = "0x1A64888", Offset = "0x1A64888", Length = "0x78")]
	[Token(Token = "0x600119B")]
	internal void InternalRender(ScriptableRenderContext context, List<Camera> cameras) { }

	[Address(RVA = "0xF4EDD4", Offset = "0xF4EDD4", Length = "0x4")]
	[Token(Token = "0x6001199")]
	protected override void ProcessRenderRequests(ScriptableRenderContext context, Camera camera, RequestData renderRequest) { }

	[Token(Token = "0x6001198")]
	protected abstract void Render(ScriptableRenderContext context, Camera[] cameras) { }

	[Address(RVA = "0x1A64810", Offset = "0x1A64810", Length = "0x78")]
	[Token(Token = "0x600119A")]
	protected override void Render(ScriptableRenderContext context, List<Camera> cameras) { }

	[Address(RVA = "0x1A64908", Offset = "0x1A64908", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600119E")]
	private void set_disposed(bool value) { }

}

