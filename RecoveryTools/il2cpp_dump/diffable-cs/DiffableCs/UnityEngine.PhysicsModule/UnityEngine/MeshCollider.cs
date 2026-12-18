namespace UnityEngine;

[NativeHeader("Modules/Physics/MeshCollider.h")]
[NativeHeader("Runtime/Graphics/Mesh/Mesh.h")]
[RequireComponent(typeof(Transform))]
[Token(Token = "0x200000E")]
public class MeshCollider : Collider
{

	[Token(Token = "0x17000012")]
	public bool convex
	{
		[Address(RVA = "0x1AABD58", Offset = "0x1AABD58", Length = "0x78")]
		[Token(Token = "0x600005D")]
		 get { } //Length: 120
		[Address(RVA = "0x1AABE0C", Offset = "0x1AABE0C", Length = "0x80")]
		[Token(Token = "0x600005E")]
		 set { } //Length: 128
	}

	[Token(Token = "0x17000011")]
	public Mesh sharedMesh
	{
		[Address(RVA = "0x1AABB90", Offset = "0x1AABB90", Length = "0x94")]
		[Token(Token = "0x600005B")]
		 get { } //Length: 148
		[Address(RVA = "0x1AABC60", Offset = "0x1AABC60", Length = "0xB4")]
		[Token(Token = "0x600005C")]
		 set { } //Length: 180
	}

	[Address(RVA = "0x1AABD58", Offset = "0x1AABD58", Length = "0x78")]
	[Token(Token = "0x600005D")]
	public bool get_convex() { }

	[Address(RVA = "0x1AABDD0", Offset = "0x1AABDD0", Length = "0x3C")]
	[Token(Token = "0x6000061")]
	private static bool get_convex_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x1AABB90", Offset = "0x1AABB90", Length = "0x94")]
	[Token(Token = "0x600005B")]
	public Mesh get_sharedMesh() { }

	[Address(RVA = "0x1AABC24", Offset = "0x1AABC24", Length = "0x3C")]
	[Token(Token = "0x600005F")]
	private static IntPtr get_sharedMesh_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x1AABE0C", Offset = "0x1AABE0C", Length = "0x80")]
	[Token(Token = "0x600005E")]
	public void set_convex(bool value) { }

	[Address(RVA = "0x1AABE8C", Offset = "0x1AABE8C", Length = "0x44")]
	[Token(Token = "0x6000062")]
	private static void set_convex_Injected(IntPtr _unity_self, bool value) { }

	[Address(RVA = "0x1AABC60", Offset = "0x1AABC60", Length = "0xB4")]
	[Token(Token = "0x600005C")]
	public void set_sharedMesh(Mesh value) { }

	[Address(RVA = "0x1AABD14", Offset = "0x1AABD14", Length = "0x44")]
	[Token(Token = "0x6000060")]
	private static void set_sharedMesh_Injected(IntPtr _unity_self, IntPtr value) { }

}

