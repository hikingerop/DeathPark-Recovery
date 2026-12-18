namespace UnityEngine.Rendering;

[Token(Token = "0x200018B")]
public class BufferedRTHandleSystem : IDisposable
{
	[CompilerGenerated]
	[Token(Token = "0x200018C")]
	private struct <>c__DisplayClass12_0
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40007A0")]
		public BufferedRTHandleSystem <>4__this; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40007A1")]
		public GraphicsFormat format; //Field offset: 0x8

	}

	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400079D")]
	private Dictionary<Int32, RTHandle[]> m_RTHandles; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400079E")]
	private RTHandleSystem m_RTHandleSystem; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400079F")]
	private bool m_DisposedValue; //Field offset: 0x20

	[Token(Token = "0x17000159")]
	public int maxHeight
	{
		[Address(RVA = "0x19354B8", Offset = "0x19354B8", Length = "0x18")]
		[Token(Token = "0x6000AEF")]
		 get { } //Length: 24
	}

	[Token(Token = "0x17000158")]
	public int maxWidth
	{
		[Address(RVA = "0x19354A0", Offset = "0x19354A0", Length = "0x18")]
		[Token(Token = "0x6000AEE")]
		 get { } //Length: 24
	}

	[Token(Token = "0x1700015A")]
	public RTHandleProperties rtHandleProperties
	{
		[Address(RVA = "0x19354D0", Offset = "0x19354D0", Length = "0x24")]
		[Token(Token = "0x6000AF0")]
		 get { } //Length: 36
	}

	[Address(RVA = "0x1936F9C", Offset = "0x1936F9C", Length = "0xA4")]
	[Token(Token = "0x6000AFE")]
	public BufferedRTHandleSystem() { }

	[Address(RVA = "0x1935DF8", Offset = "0x1935DF8", Length = "0x168")]
	[CompilerGenerated]
	[Token(Token = "0x6000AFF")]
	private RTHandle <AllocBuffer>g__Alloc|12_0(ref RenderTextureDescriptor d, FilterMode fMode, TextureWrapMode wMode, bool isShadow, int aniso, float mipBias, string n, ref <>c__DisplayClass12_0 unnamed_param_7) { }

	[Address(RVA = "0x1935928", Offset = "0x1935928", Length = "0x194")]
	[Token(Token = "0x6000AF3")]
	public void AllocBuffer(int bufferId, Func<RTHandleSystem, Int32, RTHandle> allocator, int bufferCount) { }

	[Address(RVA = "0x1935BD0", Offset = "0x1935BD0", Length = "0x21C")]
	[Token(Token = "0x6000AF4")]
	public void AllocBuffer(int bufferId, int bufferCount, ref RenderTextureDescriptor descriptor, FilterMode filterMode = 0, TextureWrapMode wrapMode = 0, bool isShadowMap = false, int anisoLevel = 1, float mipMapBias = 0, string name = "") { }

	[Address(RVA = "0x19369D4", Offset = "0x19369D4", Length = "0x28")]
	[Token(Token = "0x6000AF9")]
	public Vector2 CalculateRatioAgainstMaxSize(int width, int height) { }

	[Address(RVA = "0x19355C4", Offset = "0x19355C4", Length = "0x364")]
	[Token(Token = "0x6000AF2")]
	public void ClearBuffers(CommandBuffer cmd) { }

	[Address(RVA = "0x1936F94", Offset = "0x1936F94", Length = "0x8")]
	[Token(Token = "0x6000AFC")]
	public override void Dispose() { }

	[Address(RVA = "0x1936BF8", Offset = "0x1936BF8", Length = "0x44")]
	[Token(Token = "0x6000AFB")]
	private void Dispose(bool disposing) { }

	[Address(RVA = "0x19354B8", Offset = "0x19354B8", Length = "0x18")]
	[Token(Token = "0x6000AEF")]
	public int get_maxHeight() { }

	[Address(RVA = "0x19354A0", Offset = "0x19354A0", Length = "0x18")]
	[Token(Token = "0x6000AEE")]
	public int get_maxWidth() { }

	[Address(RVA = "0x19354D0", Offset = "0x19354D0", Length = "0x24")]
	[Token(Token = "0x6000AF0")]
	public RTHandleProperties get_rtHandleProperties() { }

	[Address(RVA = "0x19354F4", Offset = "0x19354F4", Length = "0xD0")]
	[Token(Token = "0x6000AF1")]
	public RTHandle GetFrameRT(int bufferId, int frameIndex) { }

	[Address(RVA = "0x1936924", Offset = "0x1936924", Length = "0xB0")]
	[Token(Token = "0x6000AF8")]
	public int GetNumFramesAllocated(int bufferId) { }

	[Address(RVA = "0x1936C3C", Offset = "0x1936C3C", Length = "0x350")]
	[Token(Token = "0x6000AFD")]
	public void ReleaseAll() { }

	[Address(RVA = "0x1935F60", Offset = "0x1935F60", Length = "0xF8")]
	[Token(Token = "0x6000AF5")]
	public void ReleaseBuffer(int bufferId) { }

	[Address(RVA = "0x19368FC", Offset = "0x19368FC", Length = "0x1C")]
	[Token(Token = "0x6000AF7")]
	public void ResetReferenceSize(int width, int height) { }

	[Address(RVA = "0x19360A4", Offset = "0x19360A4", Length = "0x850")]
	[Token(Token = "0x6000AFA")]
	private void Swap() { }

	[Address(RVA = "0x1936068", Offset = "0x1936068", Length = "0x3C")]
	[Token(Token = "0x6000AF6")]
	public void SwapAndSetReferenceSize(int width, int height) { }

}

