namespace UnityEngine.UIElements.UIR;

[Token(Token = "0x2000527")]
internal class GradientSettingsAtlas : IDisposable
{
	[Token(Token = "0x2000528")]
	private struct RawTexture
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4001144")]
		public Color32[] rgba; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4001145")]
		public int width; //Field offset: 0x8
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4001146")]
		public int height; //Field offset: 0xC

		[Address(RVA = "0x1BCE494", Offset = "0x1BCE494", Length = "0xB8")]
		[Token(Token = "0x60024FA")]
		public void WriteRawFloat4Packed(float f0, float f1, float f2, float f3, int destX, int destY) { }

		[Address(RVA = "0x1BCE54C", Offset = "0x1BCE54C", Length = "0x80")]
		[Token(Token = "0x60024F9")]
		public void WriteRawInt2Packed(int v0, int v1, int destX, int destY) { }

	}

	[Token(Token = "0x400113A")]
	private static ProfilerMarker s_MarkerWrite; //Field offset: 0x0
	[Token(Token = "0x400113B")]
	private static ProfilerMarker s_MarkerCommit; //Field offset: 0x8
	[Token(Token = "0x4001141")]
	private static int s_TextureCounter; //Field offset: 0x10
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400113C")]
	private readonly int m_Length; //Field offset: 0x10
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x400113D")]
	private readonly int m_ElemWidth; //Field offset: 0x14
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400113E")]
	private BestFitAllocator m_Allocator; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400113F")]
	private Texture2D m_Atlas; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4001140")]
	private RawTexture m_RawAtlas; //Field offset: 0x28
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4001142")]
	private bool <disposed>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x39")]
	[Token(Token = "0x4001143")]
	private bool <MustCommit>k__BackingField; //Field offset: 0x39

	[Token(Token = "0x17000984")]
	public Texture2D atlas
	{
		[Address(RVA = "0x1BCE050", Offset = "0x1BCE050", Length = "0x8")]
		[Token(Token = "0x60024F1")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000983")]
	protected private bool disposed
	{
		[Address(RVA = "0x1BCDE74", Offset = "0x1BCDE74", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60024EB")]
		 get { } //Length: 8
		[Address(RVA = "0x1BCDE7C", Offset = "0x1BCDE7C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60024EC")]
		private set { } //Length: 8
	}

	[Token(Token = "0x17000982")]
	internal int length
	{
		[Address(RVA = "0x1BCDE6C", Offset = "0x1BCDE6C", Length = "0x8")]
		[Token(Token = "0x60024EA")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x17000985")]
	public private bool MustCommit
	{
		[Address(RVA = "0x1BCE5CC", Offset = "0x1BCE5CC", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60024F4")]
		 get { } //Length: 8
		[Address(RVA = "0x1BCE5D4", Offset = "0x1BCE5D4", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60024F5")]
		private set { } //Length: 8
	}

	[Address(RVA = "0x1BCE7A0", Offset = "0x1BCE7A0", Length = "0xB8")]
	[Token(Token = "0x60024F8")]
	private static GradientSettingsAtlas() { }

	[Address(RVA = "0x1BCDF68", Offset = "0x1BCDF68", Length = "0x30")]
	[Token(Token = "0x60024EF")]
	public GradientSettingsAtlas(int length = 4096) { }

	[Address(RVA = "0x1BCE058", Offset = "0x1BCE058", Length = "0xE4")]
	[Token(Token = "0x60024F2")]
	public Alloc Add(int count) { }

	[Address(RVA = "0x1BCE5DC", Offset = "0x1BCE5DC", Length = "0x64")]
	[Token(Token = "0x60024F6")]
	public void Commit() { }

	[Address(RVA = "0x1BCDE84", Offset = "0x1BCDE84", Length = "0x6C")]
	[Token(Token = "0x60024ED")]
	public override void Dispose() { }

	[Address(RVA = "0x1BCDEF0", Offset = "0x1BCDEF0", Length = "0x78")]
	[Token(Token = "0x60024EE")]
	protected override void Dispose(bool disposing) { }

	[Address(RVA = "0x1BCE050", Offset = "0x1BCE050", Length = "0x8")]
	[Token(Token = "0x60024F1")]
	public Texture2D get_atlas() { }

	[Address(RVA = "0x1BCDE74", Offset = "0x1BCDE74", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60024EB")]
	protected bool get_disposed() { }

	[Address(RVA = "0x1BCDE6C", Offset = "0x1BCDE6C", Length = "0x8")]
	[Token(Token = "0x60024EA")]
	internal int get_length() { }

	[Address(RVA = "0x1BCE5CC", Offset = "0x1BCE5CC", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60024F4")]
	public bool get_MustCommit() { }

	[Address(RVA = "0x1BCE640", Offset = "0x1BCE640", Length = "0x160")]
	[Token(Token = "0x60024F7")]
	private void PrepareAtlas() { }

	[Address(RVA = "0x1BCDF98", Offset = "0x1BCDF98", Length = "0xB8")]
	[Token(Token = "0x60024F0")]
	public void Reset() { }

	[Address(RVA = "0x1BCDE7C", Offset = "0x1BCDE7C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60024EC")]
	private void set_disposed(bool value) { }

	[Address(RVA = "0x1BCE5D4", Offset = "0x1BCE5D4", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60024F5")]
	private void set_MustCommit(bool value) { }

	[Address(RVA = "0x1BCE13C", Offset = "0x1BCE13C", Length = "0x358")]
	[Token(Token = "0x60024F3")]
	public void Write(Alloc alloc, GradientSettings[] settings, GradientRemap remap) { }

}

