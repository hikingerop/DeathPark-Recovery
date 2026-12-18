namespace UnityEngine.Experimental.Rendering;

[Token(Token = "0x2000010")]
internal class XROcclusionMesh
{
	[Token(Token = "0x4000047")]
	private static readonly ProfilingSampler k_OcclusionMeshProfilingSampler; //Field offset: 0x0
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000043")]
	private XRPass m_Pass; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000044")]
	private Mesh m_CombinedMesh; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000045")]
	private Material m_Material; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000046")]
	private int m_CombinedMeshHashCode; //Field offset: 0x28

	[Token(Token = "0x1700000A")]
	internal bool hasValidOcclusionMesh
	{
		[Address(RVA = "0x18D94AC", Offset = "0x18D94AC", Length = "0x44")]
		[Token(Token = "0x600003A")]
		internal get { } //Length: 68
	}

	[Address(RVA = "0x18D9B04", Offset = "0x18D9B04", Length = "0x90")]
	[Token(Token = "0x6000040")]
	private static XROcclusionMesh() { }

	[Address(RVA = "0x18D947C", Offset = "0x18D947C", Length = "0x28")]
	[Token(Token = "0x6000038")]
	internal XROcclusionMesh(XRPass xrPass) { }

	[Address(RVA = "0x18D97B8", Offset = "0x18D97B8", Length = "0x34C")]
	[Token(Token = "0x600003F")]
	private void CreateOcclusionMeshCombined() { }

	[Address(RVA = "0x18D94AC", Offset = "0x18D94AC", Length = "0x44")]
	[Token(Token = "0x600003A")]
	internal bool get_hasValidOcclusionMesh() { }

	[Address(RVA = "0x18D94F0", Offset = "0x18D94F0", Length = "0x48")]
	[Token(Token = "0x600003D")]
	private bool IsOcclusionMeshSupported() { }

	[Address(RVA = "0x18D95C4", Offset = "0x18D95C4", Length = "0x54")]
	[Token(Token = "0x600003B")]
	internal void RenderOcclusionMesh(CommandBuffer cmd, float occlusionMeshScale, bool yFlip = false) { }

	[Address(RVA = "0x18D94A4", Offset = "0x18D94A4", Length = "0x8")]
	[Token(Token = "0x6000039")]
	internal void SetMaterial(Material mat) { }

	[Address(RVA = "0x18D96C4", Offset = "0x18D96C4", Length = "0xF4")]
	[Token(Token = "0x600003E")]
	private bool TryGetOcclusionMeshCombinedHashCode(out int hashCode) { }

	[Address(RVA = "0x18D967C", Offset = "0x18D967C", Length = "0x48")]
	[Token(Token = "0x600003C")]
	internal void UpdateCombinedMesh() { }

}

