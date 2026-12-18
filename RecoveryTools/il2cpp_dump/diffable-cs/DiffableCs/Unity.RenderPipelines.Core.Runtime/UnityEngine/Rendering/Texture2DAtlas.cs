namespace UnityEngine.Rendering;

[Token(Token = "0x200019D")]
public class Texture2DAtlas
{
	[Token(Token = "0x200019E")]
	private enum BlitType
	{
		Default = 0,
		CubeTo2DOctahedral = 1,
		SingleChannel = 2,
		CubeTo2DOctahedralSingleChannel = 3,
	}

	[Token(Token = "0x40007F4")]
	const int kGPUTexInvalid = 0; //Field offset: 0x0
	[Token(Token = "0x40007F5")]
	const int kGPUTexValidMip0 = 1; //Field offset: 0x0
	[Token(Token = "0x40007F6")]
	const int kGPUTexValidMipAll = 2; //Field offset: 0x0
	[Token(Token = "0x4000801")]
	private static readonly Vector4 fullScaleOffset; //Field offset: 0x0
	[Token(Token = "0x4000802")]
	private static readonly int s_MaxMipLevelPadding; //Field offset: 0x10
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40007F7")]
	 RTHandle m_AtlasTexture; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40007F8")]
	 int m_Width; //Field offset: 0x18
	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x40007F9")]
	 int m_Height; //Field offset: 0x1C
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40007FA")]
	 GraphicsFormat m_Format; //Field offset: 0x20
	[FieldOffset(Offset = "0x24")]
	[Token(Token = "0x40007FB")]
	 bool m_UseMipMaps; //Field offset: 0x24
	[FieldOffset(Offset = "0x25")]
	[Token(Token = "0x40007FC")]
	private bool m_IsAtlasTextureOwner; //Field offset: 0x25
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40007FD")]
	private AtlasAllocator m_AtlasAllocator; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x40007FE")]
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"scaleOffset", "size"})]
	private Dictionary<Int32, ValueTuple`2<Vector4, Vector2Int>> m_AllocationCache; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x40007FF")]
	private Dictionary<Int32, Int32> m_IsGPUTextureUpToDate; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000800")]
	private Dictionary<Int32, Int32> m_TextureHashes; //Field offset: 0x40

	[Token(Token = "0x1700017C")]
	public RTHandle AtlasTexture
	{
		[Address(RVA = "0x193E8E4", Offset = "0x193E8E4", Length = "0x8")]
		[Token(Token = "0x6000BB3")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700017B")]
	public static int maxMipLevelPadding
	{
		[Address(RVA = "0x193E88C", Offset = "0x193E88C", Length = "0x58")]
		[Token(Token = "0x6000BB2")]
		 get { } //Length: 88
	}

	[Address(RVA = "0x194022C", Offset = "0x194022C", Length = "0x60")]
	[Token(Token = "0x6000BD2")]
	private static Texture2DAtlas() { }

	[Address(RVA = "0x1937274", Offset = "0x1937274", Length = "0x274")]
	[Token(Token = "0x6000BB4")]
	public Texture2DAtlas(int width, int height, GraphicsFormat format, FilterMode filterMode = 0, bool powerOfTwoPadding = false, string name = "", bool useMipMap = true) { }

	[Address(RVA = "0x193FDE0", Offset = "0x193FDE0", Length = "0xA0")]
	[Token(Token = "0x6000BCE")]
	public override bool AddTexture(CommandBuffer cmd, ref Vector4 scaleOffset, Texture texture) { }

	[Address(RVA = "0x19382B8", Offset = "0x19382B8", Length = "0x1D8")]
	[Token(Token = "0x6000BC1")]
	public override bool AllocateTexture(CommandBuffer cmd, ref Vector4 scaleOffset, Texture texture, int width, int height, int overrideInstanceID = -1) { }

	[Address(RVA = "0x193F3B8", Offset = "0x193F3B8", Length = "0x19C")]
	[Token(Token = "0x6000BC3")]
	public override bool AllocateTextureWithoutBlit(int instanceId, int width, int height, ref Vector4 scaleOffset) { }

	[Address(RVA = "0x193F35C", Offset = "0x193F35C", Length = "0x5C")]
	[Token(Token = "0x6000BC2")]
	public bool AllocateTextureWithoutBlit(Texture texture, int width, int height, ref Vector4 scaleOffset) { }

	[Address(RVA = "0x193ED64", Offset = "0x193ED64", Length = "0x294")]
	[Token(Token = "0x6000BBB")]
	private void Blit2DTexture(CommandBuffer cmd, Vector4 scaleOffset, Texture texture, Vector4 sourceScaleOffset, bool blitMips, BlitType blitType) { }

	[Address(RVA = "0x193F1F0", Offset = "0x193F1F0", Length = "0x16C")]
	[Token(Token = "0x6000BC0")]
	public override void BlitCubeTexture2D(CommandBuffer cmd, Vector4 scaleOffset, Texture texture, bool blitMips = true, int overrideInstanceID = -1) { }

	[Address(RVA = "0x193F1E4", Offset = "0x193F1E4", Length = "0xC")]
	[Token(Token = "0x6000BBF")]
	public override void BlitOctahedralTexture(CommandBuffer cmd, Vector4 scaleOffset, Texture texture, Vector4 sourceScaleOffset, bool blitMips = true, int overrideInstanceID = -1) { }

	[Address(RVA = "0x193F064", Offset = "0x193F064", Length = "0x180")]
	[Token(Token = "0x6000BBE")]
	public override void BlitTexture(CommandBuffer cmd, Vector4 scaleOffset, Texture texture, Vector4 sourceScaleOffset, bool blitMips = true, int overrideInstanceID = -1) { }

	[Address(RVA = "0x193E960", Offset = "0x193E960", Length = "0x1BC")]
	[Token(Token = "0x6000BB7")]
	public void ClearTarget(CommandBuffer cmd) { }

	[Address(RVA = "0x19400B0", Offset = "0x19400B0", Length = "0x17C")]
	[Token(Token = "0x6000BD1")]
	internal bool EnsureTextureSlot(out bool isUploadNeeded, ref Vector4 scaleBias, int key, int width, int height) { }

	[Address(RVA = "0x193E8E4", Offset = "0x193E8E4", Length = "0x8")]
	[Token(Token = "0x6000BB3")]
	public RTHandle get_AtlasTexture() { }

	[Address(RVA = "0x193E88C", Offset = "0x193E88C", Length = "0x58")]
	[Token(Token = "0x6000BB2")]
	public static int get_maxMipLevelPadding() { }

	[Address(RVA = "0x1938740", Offset = "0x1938740", Length = "0x78")]
	[Token(Token = "0x6000BCA")]
	internal Vector2Int GetCachedTextureSize(int id) { }

	[Address(RVA = "0x193F554", Offset = "0x193F554", Length = "0x80")]
	[Token(Token = "0x6000BC4")]
	 int GetTextureHash(Texture textureA, Texture textureB) { }

	[Address(RVA = "0x19386F8", Offset = "0x19386F8", Length = "0x48")]
	[Token(Token = "0x6000BC6")]
	public int GetTextureID(Texture textureA, Texture textureB) { }

	[Address(RVA = "0x193857C", Offset = "0x193857C", Length = "0x18")]
	[Token(Token = "0x6000BC5")]
	public int GetTextureID(Texture texture) { }

	[Address(RVA = "0x1937A94", Offset = "0x1937A94", Length = "0x8C")]
	[Token(Token = "0x6000BB8")]
	 int GetTextureMipmapCount(int width, int height) { }

	[Address(RVA = "0x1937C50", Offset = "0x1937C50", Length = "0xCC")]
	[Token(Token = "0x6000BB9")]
	 bool Is2D(Texture texture) { }

	[Address(RVA = "0x193F5D4", Offset = "0x193F5D4", Length = "0x34")]
	[Token(Token = "0x6000BC7")]
	public bool IsCached(out Vector4 scaleOffset, Texture textureA, Texture textureB) { }

	[Address(RVA = "0x193F608", Offset = "0x193F608", Length = "0x3C")]
	[Token(Token = "0x6000BC8")]
	public bool IsCached(out Vector4 scaleOffset, Texture texture) { }

	[Address(RVA = "0x19387B8", Offset = "0x19387B8", Length = "0x8C")]
	[Token(Token = "0x6000BC9")]
	public bool IsCached(out Vector4 scaleOffset, int id) { }

	[Address(RVA = "0x193EB1C", Offset = "0x193EB1C", Length = "0x248")]
	[Token(Token = "0x6000BBA")]
	 bool IsSingleChannelBlit(Texture source, Texture destination) { }

	[Address(RVA = "0x193EFF8", Offset = "0x193EFF8", Length = "0x6C")]
	[Token(Token = "0x6000BBD")]
	 void MarkGPUTextureInvalid(int instanceId) { }

	[Address(RVA = "0x1937D1C", Offset = "0x1937D1C", Length = "0x7C")]
	[Token(Token = "0x6000BBC")]
	 void MarkGPUTextureValid(int instanceId, bool mipAreValid = false) { }

	[Address(RVA = "0x193F644", Offset = "0x193F644", Length = "0x28C")]
	[Token(Token = "0x6000BCB")]
	public override bool NeedsUpdate(Texture texture, bool needMips = false) { }

	[Address(RVA = "0x193F8D0", Offset = "0x193F8D0", Length = "0xEC")]
	[Token(Token = "0x6000BCC")]
	public override bool NeedsUpdate(int id, int updateCount, bool needMips = false) { }

	[Address(RVA = "0x193F9BC", Offset = "0x193F9BC", Length = "0x424")]
	[Token(Token = "0x6000BCD")]
	public override bool NeedsUpdate(Texture textureA, Texture textureB, bool needMips = false) { }

	[Address(RVA = "0x193E8EC", Offset = "0x193E8EC", Length = "0x74")]
	[Token(Token = "0x6000BB5")]
	public void Release() { }

	[Address(RVA = "0x1938E64", Offset = "0x1938E64", Length = "0x80")]
	[Token(Token = "0x6000BB6")]
	public void ResetAllocator() { }

	[Address(RVA = "0x193FE80", Offset = "0x193FE80", Length = "0x17C")]
	[Token(Token = "0x6000BCF")]
	public override bool UpdateTexture(CommandBuffer cmd, Texture oldTexture, Texture newTexture, ref Vector4 scaleOffset, Vector4 sourceScaleOffset, bool updateIfNeeded = true, bool blitMips = true) { }

	[Address(RVA = "0x193FFFC", Offset = "0x193FFFC", Length = "0xB4")]
	[Token(Token = "0x6000BD0")]
	public override bool UpdateTexture(CommandBuffer cmd, Texture texture, ref Vector4 scaleOffset, bool updateIfNeeded = true, bool blitMips = true) { }

}

