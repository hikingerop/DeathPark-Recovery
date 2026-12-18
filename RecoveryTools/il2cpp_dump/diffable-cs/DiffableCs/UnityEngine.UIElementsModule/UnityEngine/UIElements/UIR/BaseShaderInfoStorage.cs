namespace UnityEngine.UIElements.UIR;

[Token(Token = "0x2000554")]
internal abstract class BaseShaderInfoStorage : IDisposable
{
	[Token(Token = "0x400129A")]
	protected static int s_TextureCounter; //Field offset: 0x0
	[Token(Token = "0x400129B")]
	internal static ProfilerMarker s_MarkerCopyTexture; //Field offset: 0x8
	[Token(Token = "0x400129C")]
	internal static ProfilerMarker s_MarkerGetTextureData; //Field offset: 0x10
	[Token(Token = "0x400129D")]
	internal static ProfilerMarker s_MarkerUpdateTexture; //Field offset: 0x18
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400129E")]
	private bool <disposed>k__BackingField; //Field offset: 0x10

	[Token(Token = "0x170009AF")]
	protected private bool disposed
	{
		[Address(RVA = "0x1BE11E4", Offset = "0x1BE11E4", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60025FC")]
		 get { } //Length: 8
		[Address(RVA = "0x1BE11EC", Offset = "0x1BE11EC", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60025FD")]
		private set { } //Length: 8
	}

	[Token(Token = "0x170009AE")]
	public abstract Texture2D texture
	{
		[Token(Token = "0x60025F8")]
		 get { } //Length: 0
	}

	[Address(RVA = "0x1BE1280", Offset = "0x1BE1280", Length = "0xF4")]
	[Token(Token = "0x6002601")]
	private static BaseShaderInfoStorage() { }

	[Address(RVA = "0x1BE1278", Offset = "0x1BE1278", Length = "0x8")]
	[Token(Token = "0x6002600")]
	protected BaseShaderInfoStorage() { }

	[Token(Token = "0x60025F9")]
	public abstract bool AllocateRect(int width, int height, out RectInt uvs) { }

	[Address(RVA = "0x1BE11F4", Offset = "0x1BE11F4", Length = "0x6C")]
	[Token(Token = "0x60025FE")]
	public override void Dispose() { }

	[Address(RVA = "0x1BE1260", Offset = "0x1BE1260", Length = "0x18")]
	[Token(Token = "0x60025FF")]
	protected override void Dispose(bool disposing) { }

	[Address(RVA = "0x1BE11E4", Offset = "0x1BE11E4", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60025FC")]
	protected bool get_disposed() { }

	[Token(Token = "0x60025F8")]
	public abstract Texture2D get_texture() { }

	[Address(RVA = "0x1BE11EC", Offset = "0x1BE11EC", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60025FD")]
	private void set_disposed(bool value) { }

	[Token(Token = "0x60025FA")]
	public abstract void SetTexel(int x, int y, Color color) { }

	[Token(Token = "0x60025FB")]
	public abstract void UpdateTexture() { }

}

