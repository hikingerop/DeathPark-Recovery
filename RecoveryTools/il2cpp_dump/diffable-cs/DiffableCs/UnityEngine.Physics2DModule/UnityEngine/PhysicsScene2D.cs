namespace UnityEngine;

[NativeHeader("Modules/Physics2D/Public/PhysicsSceneHandle2D.h")]
[Token(Token = "0x2000002")]
public struct PhysicsScene2D : IEquatable<PhysicsScene2D>
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000001")]
	private int m_Handle; //Field offset: 0x0

	[Address(RVA = "0x1AA5D88", Offset = "0x1AA5D88", Length = "0x78")]
	[Token(Token = "0x6000003")]
	public virtual bool Equals(object other) { }

	[Address(RVA = "0x1AA5E00", Offset = "0x1AA5E00", Length = "0x10")]
	[Token(Token = "0x6000004")]
	public override bool Equals(PhysicsScene2D other) { }

	[Address(RVA = "0x1AA5D80", Offset = "0x1AA5D80", Length = "0x8")]
	[Token(Token = "0x6000002")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x1AA6594", Offset = "0x1AA6594", Length = "0x1C")]
	[Token(Token = "0x600000C")]
	public int GetRayIntersection(Ray ray, float distance, RaycastHit2D[] results, int layerMask = -5) { }

	[Address(RVA = "0x1AA65B0", Offset = "0x1AA65B0", Length = "0x134")]
	[NativeMethod("GetRayIntersectionArray_Binding")]
	[StaticAccessor("PhysicsQuery2D", StaticAccessorType::DoubleColon (2))]
	[Token(Token = "0x600000D")]
	private static int GetRayIntersectionArray_Internal(PhysicsScene2D physicsScene, Vector3 origin, Vector3 direction, float distance, int layerMask, RaycastHit2D[] results) { }

	[Address(RVA = "0x1AA66E4", Offset = "0x1AA66E4", Length = "0x7C")]
	[Token(Token = "0x6000011")]
	private static int GetRayIntersectionArray_Internal_Injected(in PhysicsScene2D physicsScene, in Vector3 origin, in Vector3 direction, float distance, int layerMask, ref ManagedSpanWrapper results) { }

	[Address(RVA = "0x1AA5E10", Offset = "0x1AA5E10", Length = "0xA4")]
	[Token(Token = "0x6000005")]
	public RaycastHit2D Raycast(Vector2 origin, Vector2 direction, float distance, int layerMask = -5) { }

	[Address(RVA = "0x1AA6044", Offset = "0x1AA6044", Length = "0x4C")]
	[Token(Token = "0x6000006")]
	public RaycastHit2D Raycast(Vector2 origin, Vector2 direction, float distance, ContactFilter2D contactFilter) { }

	[Address(RVA = "0x1AA6090", Offset = "0x1AA6090", Length = "0x30")]
	[Token(Token = "0x6000007")]
	public int Raycast(Vector2 origin, Vector2 direction, float distance, ContactFilter2D contactFilter, RaycastHit2D[] results) { }

	[Address(RVA = "0x1AA61EC", Offset = "0x1AA61EC", Length = "0x30")]
	[Token(Token = "0x6000008")]
	public int Raycast(Vector2 origin, Vector2 direction, float distance, ContactFilter2D contactFilter, List<RaycastHit2D> results) { }

	[Address(RVA = "0x1AA5FB0", Offset = "0x1AA5FB0", Length = "0x94")]
	[NativeMethod("Raycast_Binding")]
	[StaticAccessor("PhysicsQuery2D", StaticAccessorType::DoubleColon (2))]
	[Token(Token = "0x6000009")]
	private static RaycastHit2D Raycast_Internal(PhysicsScene2D physicsScene, Vector2 origin, Vector2 direction, float distance, ContactFilter2D contactFilter) { }

	[Address(RVA = "0x1AA6420", Offset = "0x1AA6420", Length = "0x7C")]
	[Token(Token = "0x600000E")]
	private static void Raycast_Internal_Injected(in PhysicsScene2D physicsScene, in Vector2 origin, in Vector2 direction, float distance, in ContactFilter2D contactFilter, out RaycastHit2D ret) { }

	[Address(RVA = "0x1AA60C0", Offset = "0x1AA60C0", Length = "0x12C")]
	[NativeMethod("RaycastArray_Binding")]
	[StaticAccessor("PhysicsQuery2D", StaticAccessorType::DoubleColon (2))]
	[Token(Token = "0x600000A")]
	private static int RaycastArray_Internal(PhysicsScene2D physicsScene, Vector2 origin, Vector2 direction, float distance, ContactFilter2D contactFilter, RaycastHit2D[] results) { }

	[Address(RVA = "0x1AA649C", Offset = "0x1AA649C", Length = "0x7C")]
	[Token(Token = "0x600000F")]
	private static int RaycastArray_Internal_Injected(in PhysicsScene2D physicsScene, in Vector2 origin, in Vector2 direction, float distance, in ContactFilter2D contactFilter, ref ManagedSpanWrapper results) { }

	[Address(RVA = "0x1AA621C", Offset = "0x1AA621C", Length = "0x204")]
	[NativeMethod("RaycastList_Binding")]
	[StaticAccessor("PhysicsQuery2D", StaticAccessorType::DoubleColon (2))]
	[Token(Token = "0x600000B")]
	private static int RaycastList_Internal(PhysicsScene2D physicsScene, Vector2 origin, Vector2 direction, float distance, ContactFilter2D contactFilter, List<RaycastHit2D> results) { }

	[Address(RVA = "0x1AA6518", Offset = "0x1AA6518", Length = "0x7C")]
	[Token(Token = "0x6000010")]
	private static int RaycastList_Internal_Injected(in PhysicsScene2D physicsScene, in Vector2 origin, in Vector2 direction, float distance, in ContactFilter2D contactFilter, ref BlittableListWrapper results) { }

	[Address(RVA = "0x1AA5CA8", Offset = "0x1AA5CA8", Length = "0xD8")]
	[Token(Token = "0x6000001")]
	public virtual string ToString() { }

}

