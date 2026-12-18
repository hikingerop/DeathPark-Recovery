namespace UnityEngine.Rendering;

[Token(Token = "0x20001E4")]
internal class VolumeCollection
{
	[Token(Token = "0x400093C")]
	internal const int k_MaxLayerCount = 32; //Field offset: 0x0
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400093D")]
	private readonly Dictionary<Int32, List`1<Volume>> m_SortedVolumes; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400093E")]
	private readonly List<Volume> m_Volumes; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400093F")]
	private readonly Dictionary<Int32, Boolean> m_SortNeeded; //Field offset: 0x20

	[Token(Token = "0x170001CB")]
	public int count
	{
		[Address(RVA = "0x1957068", Offset = "0x1957068", Length = "0x48")]
		[Token(Token = "0x6000DEA")]
		 get { } //Length: 72
	}

	[Address(RVA = "0x19580D4", Offset = "0x19580D4", Length = "0x10C")]
	[Token(Token = "0x6000DF2")]
	public VolumeCollection() { }

	[Address(RVA = "0x1957BDC", Offset = "0x1957BDC", Length = "0xF8")]
	[Token(Token = "0x6000DED")]
	public bool ChangeLayer(Volume volume, int previousLayerIndex, int currentLayerIndex) { }

	[Address(RVA = "0x1957068", Offset = "0x1957068", Length = "0x48")]
	[Token(Token = "0x6000DEA")]
	public int get_count() { }

	[Address(RVA = "0x1957E18", Offset = "0x1957E18", Length = "0x2BC")]
	[Token(Token = "0x6000DEF")]
	public List<Volume> GrabVolumes(LayerMask mask) { }

	[Address(RVA = "0xF5F494", Offset = "0xF5F494", Length = "0x580")]
	[Token(Token = "0x6000DF1")]
	public bool IsComponentActiveInMask(LayerMask layerMask) { }

	[Address(RVA = "0x19570B0", Offset = "0x19570B0", Length = "0x4B8")]
	[Token(Token = "0x6000DEB")]
	public bool Register(Volume volume, int layer) { }

	[Address(RVA = "0x1957568", Offset = "0x1957568", Length = "0x29C")]
	[Token(Token = "0x6000DF0")]
	public void SetLayerIndexDirty(int layerIndex) { }

	[Address(RVA = "0x1957CD4", Offset = "0x1957CD4", Length = "0x144")]
	[Token(Token = "0x6000DEE")]
	internal static void SortByPriority(List<Volume> volumes) { }

	[Address(RVA = "0x1957804", Offset = "0x1957804", Length = "0x3D8")]
	[Token(Token = "0x6000DEC")]
	public bool Unregister(Volume volume, int layer) { }

}

