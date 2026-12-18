namespace UnityEngine;

[NativeHeader("Runtime/Export/Gizmos/Gizmos.bindings.h")]
[StaticAccessor("GizmoBindings", StaticAccessorType::DoubleColon (2))]
[Token(Token = "0x20000B4")]
public sealed class Gizmos
{

	[Token(Token = "0x170000A2")]
	public static Matrix4x4 matrix
	{
		[Address(RVA = "0x1A00944", Offset = "0x1A00944", Length = "0x3C")]
		[Token(Token = "0x600034B")]
		 set { } //Length: 60
	}

	[Address(RVA = "0x1A00650", Offset = "0x1A00650", Length = "0x50")]
	[NativeThrows]
	[Token(Token = "0x6000348")]
	public static void DrawCube(Vector3 center, Vector3 size) { }

	[Address(RVA = "0x1A006A0", Offset = "0x1A006A0", Length = "0x44")]
	[Token(Token = "0x6000352")]
	private static void DrawCube_Injected(in Vector3 center, in Vector3 size) { }

	[Address(RVA = "0x1A00AC0", Offset = "0x1A00AC0", Length = "0x18")]
	[Token(Token = "0x600034D")]
	public static void DrawMesh(Mesh mesh, Vector3 position, Quaternion rotation, Vector3 scale) { }

	[Address(RVA = "0x1A006E4", Offset = "0x1A006E4", Length = "0xC4")]
	[NativeThrows]
	[Token(Token = "0x6000349")]
	public static void DrawMesh(Mesh mesh, int submeshIndex, Vector3 position, Quaternion rotation, Vector3 scale) { }

	[Address(RVA = "0x1A009BC", Offset = "0x1A009BC", Length = "0x104")]
	[ExcludeFromDocs]
	[Token(Token = "0x600034C")]
	public static void DrawMesh(Mesh mesh) { }

	[Address(RVA = "0x1A007A8", Offset = "0x1A007A8", Length = "0x6C")]
	[Token(Token = "0x6000353")]
	private static void DrawMesh_Injected(IntPtr mesh, int submeshIndex, in Vector3 position, in Quaternion rotation, in Vector3 scale) { }

	[Address(RVA = "0x1A0051C", Offset = "0x1A0051C", Length = "0x54")]
	[NativeThrows]
	[Token(Token = "0x6000346")]
	public static void DrawSphere(Vector3 center, float radius) { }

	[Address(RVA = "0x1A00570", Offset = "0x1A00570", Length = "0x4C")]
	[Token(Token = "0x6000350")]
	private static void DrawSphere_Injected(in Vector3 center, float radius) { }

	[Address(RVA = "0x1A005BC", Offset = "0x1A005BC", Length = "0x50")]
	[NativeThrows]
	[Token(Token = "0x6000347")]
	public static void DrawWireCube(Vector3 center, Vector3 size) { }

	[Address(RVA = "0x1A0060C", Offset = "0x1A0060C", Length = "0x44")]
	[Token(Token = "0x6000351")]
	private static void DrawWireCube_Injected(in Vector3 center, in Vector3 size) { }

	[Address(RVA = "0x1A00814", Offset = "0x1A00814", Length = "0xC4")]
	[NativeThrows]
	[Token(Token = "0x600034A")]
	public static void DrawWireMesh(Mesh mesh, int submeshIndex, Vector3 position, Quaternion rotation, Vector3 scale) { }

	[Address(RVA = "0x1A00AD8", Offset = "0x1A00AD8", Length = "0x18")]
	[Token(Token = "0x600034E")]
	public static void DrawWireMesh(Mesh mesh, Vector3 position, Quaternion rotation, Vector3 scale) { }

	[Address(RVA = "0x1A008D8", Offset = "0x1A008D8", Length = "0x6C")]
	[Token(Token = "0x6000354")]
	private static void DrawWireMesh_Injected(IntPtr mesh, int submeshIndex, in Vector3 position, in Quaternion rotation, in Vector3 scale) { }

	[Address(RVA = "0x1A0047C", Offset = "0x1A0047C", Length = "0x54")]
	[NativeThrows]
	[Token(Token = "0x6000345")]
	public static void DrawWireSphere(Vector3 center, float radius) { }

	[Address(RVA = "0x1A004D0", Offset = "0x1A004D0", Length = "0x4C")]
	[Token(Token = "0x600034F")]
	private static void DrawWireSphere_Injected(in Vector3 center, float radius) { }

	[Address(RVA = "0x1A00944", Offset = "0x1A00944", Length = "0x3C")]
	[Token(Token = "0x600034B")]
	public static void set_matrix(Matrix4x4 value) { }

	[Address(RVA = "0x1A00980", Offset = "0x1A00980", Length = "0x3C")]
	[Token(Token = "0x6000355")]
	private static void set_matrix_Injected(in Matrix4x4 value) { }

}

