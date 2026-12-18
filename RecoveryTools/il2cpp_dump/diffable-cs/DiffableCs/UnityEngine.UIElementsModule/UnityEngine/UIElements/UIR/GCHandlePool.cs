namespace UnityEngine.UIElements.UIR;

[Token(Token = "0x2000511")]
internal class GCHandlePool : IDisposable
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40010A2")]
	private List<GCHandle> m_Handles; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40010A3")]
	private int m_UsedHandlesCount; //Field offset: 0x18
	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x40010A4")]
	private readonly int k_AllocBatchSize; //Field offset: 0x1C
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40010A5")]
	private bool <disposed>k__BackingField; //Field offset: 0x20

	[Token(Token = "0x17000978")]
	internal bool disposed
	{
		[Address(RVA = "0x1BC3EB8", Offset = "0x1BC3EB8", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6002470")]
		internal get { } //Length: 8
		[Address(RVA = "0x1BC3EC0", Offset = "0x1BC3EC0", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6002471")]
		private set { } //Length: 8
	}

	[Address(RVA = "0x1BC3BAC", Offset = "0x1BC3BAC", Length = "0x98")]
	[Token(Token = "0x600246C")]
	public GCHandlePool(int capacity = 256, int allocBatchSize = 64) { }

	[Address(RVA = "0x1BC3EC8", Offset = "0x1BC3EC8", Length = "0x64")]
	[Token(Token = "0x6002472")]
	public override void Dispose() { }

	[Address(RVA = "0x1BC3F2C", Offset = "0x1BC3F2C", Length = "0x1D8")]
	[Token(Token = "0x6002473")]
	private void Dispose(bool disposing) { }

	[Address(RVA = "0x1BC3C44", Offset = "0x1BC3C44", Length = "0x160")]
	[Token(Token = "0x600246D")]
	public GCHandle Get(object target) { }

	[Address(RVA = "0x1BC3EB8", Offset = "0x1BC3EB8", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6002470")]
	internal bool get_disposed() { }

	[Address(RVA = "0x1BC3DA4", Offset = "0x1BC3DA4", Length = "0x20")]
	[Token(Token = "0x600246E")]
	public IntPtr GetIntPtr(object target) { }

	[Address(RVA = "0x1BC3DC4", Offset = "0x1BC3DC4", Length = "0xF4")]
	[Token(Token = "0x600246F")]
	public void ReturnAll() { }

	[Address(RVA = "0x1BC3EC0", Offset = "0x1BC3EC0", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6002471")]
	private void set_disposed(bool value) { }

}

