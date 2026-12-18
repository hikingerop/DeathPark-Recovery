namespace UnityEngine;

[NativeHeader("Runtime/Graphics/Mesh/MeshFilter.h")]
[RequireComponent(typeof(Transform))]
[Token(Token = "0x20000DE")]
public sealed class MeshFilter : Component
{

	[Token(Token = "0x170000FC")]
	public Mesh mesh
	{
		[Address(RVA = "0x1A0DD38", Offset = "0x1A0DD38", Length = "0xB4")]
		[NativeName("SetInstantiatedMesh")]
		[Token(Token = "0x600052B")]
		 set { } //Length: 180
	}

	[Token(Token = "0x170000FB")]
	public Mesh sharedMesh
	{
		[Address(RVA = "0x1A0DB70", Offset = "0x1A0DB70", Length = "0x94")]
		[Token(Token = "0x6000529")]
		 get { } //Length: 148
		[Address(RVA = "0x1A0DC40", Offset = "0x1A0DC40", Length = "0xB4")]
		[Token(Token = "0x600052A")]
		 set { } //Length: 180
	}

	[Address(RVA = "0x1A0DE30", Offset = "0x1A0DE30", Length = "0x8")]
	[Token(Token = "0x600052C")]
	public MeshFilter() { }

	[Address(RVA = "0x1A0DB6C", Offset = "0x1A0DB6C", Length = "0x4")]
	[RequiredByNativeCode]
	[Token(Token = "0x6000528")]
	private void DontStripMeshFilter() { }

	[Address(RVA = "0x1A0DB70", Offset = "0x1A0DB70", Length = "0x94")]
	[Token(Token = "0x6000529")]
	public Mesh get_sharedMesh() { }

	[Address(RVA = "0x1A0DC04", Offset = "0x1A0DC04", Length = "0x3C")]
	[Token(Token = "0x600052D")]
	private static IntPtr get_sharedMesh_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x1A0DD38", Offset = "0x1A0DD38", Length = "0xB4")]
	[NativeName("SetInstantiatedMesh")]
	[Token(Token = "0x600052B")]
	public void set_mesh(Mesh value) { }

	[Address(RVA = "0x1A0DDEC", Offset = "0x1A0DDEC", Length = "0x44")]
	[Token(Token = "0x600052F")]
	private static void set_mesh_Injected(IntPtr _unity_self, IntPtr value) { }

	[Address(RVA = "0x1A0DC40", Offset = "0x1A0DC40", Length = "0xB4")]
	[Token(Token = "0x600052A")]
	public void set_sharedMesh(Mesh value) { }

	[Address(RVA = "0x1A0DCF4", Offset = "0x1A0DCF4", Length = "0x44")]
	[Token(Token = "0x600052E")]
	private static void set_sharedMesh_Injected(IntPtr _unity_self, IntPtr value) { }

}

