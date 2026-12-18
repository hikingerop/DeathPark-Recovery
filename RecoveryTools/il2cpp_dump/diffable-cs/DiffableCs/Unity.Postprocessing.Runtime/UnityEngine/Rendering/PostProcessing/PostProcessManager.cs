namespace UnityEngine.Rendering.PostProcessing;

[Token(Token = "0x200006F")]
public sealed class PostProcessManager
{
	[CompilerGenerated]
	[Token(Token = "0x2000070")]
	private sealed class <>c
	{
		[Token(Token = "0x40001D4")]
		public static readonly <>c <>9; //Field offset: 0x0
		[Token(Token = "0x40001D5")]
		public static Func<Type, Boolean> <>9__12_0; //Field offset: 0x8

		[Address(RVA = "0x17CD864", Offset = "0x17CD864", Length = "0x5C")]
		[Token(Token = "0x600016F")]
		private static <>c() { }

		[Address(RVA = "0x17CD8C0", Offset = "0x17CD8C0", Length = "0x8")]
		[Token(Token = "0x6000170")]
		public <>c() { }

		[Address(RVA = "0x17CD8C8", Offset = "0x17CD8C8", Length = "0xA4")]
		[Token(Token = "0x6000171")]
		internal bool <ReloadBaseTypes>b__12_0(Type t) { }

	}

	[Token(Token = "0x40001CC")]
	private static PostProcessManager s_Instance; //Field offset: 0x0
	[Token(Token = "0x40001CD")]
	private const int k_MaxLayerCount = 32; //Field offset: 0x0
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40001CE")]
	private readonly Dictionary<Int32, List`1<PostProcessVolume>> m_SortedVolumes; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40001CF")]
	private readonly List<PostProcessVolume> m_Volumes; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40001D0")]
	private readonly Dictionary<Int32, Boolean> m_SortNeeded; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40001D1")]
	private readonly List<PostProcessEffectSettings> m_BaseSettings; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x40001D2")]
	private readonly List<Collider> m_TempColliders; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x40001D3")]
	public readonly Dictionary<Type, PostProcessAttribute> settingsTypes; //Field offset: 0x38

	[Token(Token = "0x1700000E")]
	public static PostProcessManager instance
	{
		[Address(RVA = "0x17C4164", Offset = "0x17C4164", Length = "0x74")]
		[Token(Token = "0x600015C")]
		 get { } //Length: 116
	}

	[Address(RVA = "0x17CAEA8", Offset = "0x17CAEA8", Length = "0x1E0")]
	[Token(Token = "0x600015D")]
	private PostProcessManager() { }

	[Address(RVA = "0x17CB56C", Offset = "0x17CB56C", Length = "0x258")]
	[Token(Token = "0x600015E")]
	private void CleanBaseTypes() { }

	[Address(RVA = "0x17C4164", Offset = "0x17C4164", Length = "0x74")]
	[Token(Token = "0x600015C")]
	public static PostProcessManager get_instance() { }

	[Address(RVA = "0x17CB7C4", Offset = "0x17CB7C4", Length = "0x660")]
	[Token(Token = "0x6000160")]
	public void GetActiveVolumes(PostProcessLayer layer, List<PostProcessVolume> results, bool skipDisabled = true, bool skipZeroWeight = true) { }

	[Address(RVA = "0x17CC28C", Offset = "0x17CC28C", Length = "0xC8")]
	[Token(Token = "0x6000161")]
	public PostProcessVolume GetHighestPriorityVolume(PostProcessLayer layer) { }

	[Address(RVA = "0x17CC354", Offset = "0x17CC354", Length = "0x228")]
	[Token(Token = "0x6000162")]
	public PostProcessVolume GetHighestPriorityVolume(LayerMask mask) { }

	[Address(RVA = "0x17CBE24", Offset = "0x17CBE24", Length = "0x3F0")]
	[Token(Token = "0x600016C")]
	private List<PostProcessVolume> GrabVolumes(LayerMask mask) { }

	[Address(RVA = "0x17CD85C", Offset = "0x17CD85C", Length = "0x8")]
	[Token(Token = "0x600016E")]
	private static bool IsVolumeRenderedByCamera(PostProcessVolume volume, Camera camera) { }

	[Address(RVA = "0x17CC57C", Offset = "0x17CC57C", Length = "0x140")]
	[Token(Token = "0x6000163")]
	public PostProcessVolume QuickVolume(int layer, float priority, PostProcessEffectSettings[] settings) { }

	[Address(RVA = "0x17CD058", Offset = "0x17CD058", Length = "0x340")]
	[Token(Token = "0x6000166")]
	private void Register(PostProcessVolume volume, int layer) { }

	[Address(RVA = "0x17CD398", Offset = "0x17CD398", Length = "0x48")]
	[Token(Token = "0x6000167")]
	internal void Register(PostProcessVolume volume) { }

	[Address(RVA = "0x17CB088", Offset = "0x17CB088", Length = "0x4E4")]
	[Token(Token = "0x600015F")]
	private void ReloadBaseTypes() { }

	[Address(RVA = "0x17CD430", Offset = "0x17CD430", Length = "0x2E8")]
	[Token(Token = "0x600016A")]
	private void ReplaceData(PostProcessLayer postProcessLayer) { }

	[Address(RVA = "0x17CCA50", Offset = "0x17CCA50", Length = "0x29C")]
	[Token(Token = "0x6000164")]
	internal void SetLayerDirty(int layer) { }

	[Address(RVA = "0x17CD718", Offset = "0x17CD718", Length = "0x144")]
	[Token(Token = "0x600016D")]
	private static void SortByPriority(List<PostProcessVolume> volumes) { }

	[Address(RVA = "0x17CCD2C", Offset = "0x17CCD2C", Length = "0x32C")]
	[Token(Token = "0x6000168")]
	private void Unregister(PostProcessVolume volume, int layer) { }

	[Address(RVA = "0x17CD3E0", Offset = "0x17CD3E0", Length = "0x50")]
	[Token(Token = "0x6000169")]
	internal void Unregister(PostProcessVolume volume) { }

	[Address(RVA = "0x17C7EF8", Offset = "0x17C7EF8", Length = "0x674")]
	[Token(Token = "0x600016B")]
	internal void UpdateSettings(PostProcessLayer postProcessLayer, Camera camera) { }

	[Address(RVA = "0x17CCCEC", Offset = "0x17CCCEC", Length = "0x40")]
	[Token(Token = "0x6000165")]
	internal void UpdateVolumeLayer(PostProcessVolume volume, int prevLayer, int newLayer) { }

}

