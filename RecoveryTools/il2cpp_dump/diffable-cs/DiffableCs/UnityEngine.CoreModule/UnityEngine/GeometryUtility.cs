namespace UnityEngine;

[NativeHeader("Runtime/Graphics/GraphicsScriptBindings.h")]
[StaticAccessor("GeometryUtilityScripting", StaticAccessorType::DoubleColon (2))]
[Token(Token = "0x20000AD")]
public sealed class GeometryUtility
{

	[Address(RVA = "0x19FE074", Offset = "0x19FE074", Length = "0x60")]
	[Token(Token = "0x60002DA")]
	public static Plane[] CalculateFrustumPlanes(Camera camera) { }

	[Address(RVA = "0x19FE0D4", Offset = "0x19FE0D4", Length = "0x80")]
	[Token(Token = "0x60002DB")]
	public static void CalculateFrustumPlanes(Camera camera, Plane[] planes) { }

	[Address(RVA = "0x19FE154", Offset = "0x19FE154", Length = "0xDC")]
	[Token(Token = "0x60002DC")]
	public static void CalculateFrustumPlanes(Matrix4x4 worldToProjectionMatrix, Plane[] planes) { }

	[Address(RVA = "0x19FE230", Offset = "0x19FE230", Length = "0x114")]
	[NativeName("ExtractPlanes")]
	[Token(Token = "0x60002DE")]
	private static void Internal_ExtractPlanes(out Plane[] planes, Matrix4x4 worldToProjectionMatrix) { }

	[Address(RVA = "0x19FE464", Offset = "0x19FE464", Length = "0x44")]
	[Token(Token = "0x60002E0")]
	private static void Internal_ExtractPlanes_Injected(out BlittableArrayWrapper planes, in Matrix4x4 worldToProjectionMatrix) { }

	[Address(RVA = "0x19FE344", Offset = "0x19FE344", Length = "0xDC")]
	[Token(Token = "0x60002DD")]
	public static bool TestPlanesAABB(Plane[] planes, Bounds bounds) { }

	[Address(RVA = "0x19FE420", Offset = "0x19FE420", Length = "0x44")]
	[Token(Token = "0x60002DF")]
	private static bool TestPlanesAABB_Injected(ref ManagedSpanWrapper planes, in Bounds bounds) { }

}

