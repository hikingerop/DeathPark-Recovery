namespace UnityEngine;

[NativeHeader("Physics2DScriptingClasses.h")]
[NativeHeader("Modules/Physics2D/PhysicsManager2D.h")]
[NativeHeader("Physics2DScriptingClasses.h")]
[StaticAccessor("GetPhysicsManager2D()", StaticAccessorType::Arrow (1))]
[Token(Token = "0x2000003")]
public class Physics2D
{
	[Token(Token = "0x4000002")]
	private static List<Rigidbody2D> m_LastDisabledRigidbody2D; //Field offset: 0x0

	[Token(Token = "0x17000001")]
	public static PhysicsScene2D defaultPhysicsScene
	{
		[Address(RVA = "0x1AA6760", Offset = "0x1AA6760", Length = "0x8")]
		[Token(Token = "0x6000012")]
		 get { } //Length: 8
	}

	[StaticAccessor("GetPhysics2DSettings()")]
	[Token(Token = "0x17000002")]
	public static Vector2 gravity
	{
		[Address(RVA = "0x1AA6768", Offset = "0x1AA6768", Length = "0x78")]
		[Token(Token = "0x6000013")]
		 set { } //Length: 120
	}

	[StaticAccessor("GetPhysics2DSettings()")]
	[Token(Token = "0x17000003")]
	public static bool queriesHitTriggers
	{
		[Address(RVA = "0x1AA681C", Offset = "0x1AA681C", Length = "0x28")]
		[Token(Token = "0x6000014")]
		 get { } //Length: 40
	}

	[Address(RVA = "0x1AA7410", Offset = "0x1AA7410", Length = "0x8C")]
	[Token(Token = "0x6000024")]
	private static Physics2D() { }

	[Address(RVA = "0x1AA6760", Offset = "0x1AA6760", Length = "0x8")]
	[Token(Token = "0x6000012")]
	public static PhysicsScene2D get_defaultPhysicsScene() { }

	[Address(RVA = "0x1AA681C", Offset = "0x1AA681C", Length = "0x28")]
	[Token(Token = "0x6000014")]
	public static bool get_queriesHitTriggers() { }

	[Address(RVA = "0x1AA718C", Offset = "0x1AA718C", Length = "0x80")]
	[RequiredByNativeCode]
	[Token(Token = "0x600001F")]
	public static RaycastHit2D[] GetRayIntersectionAll(Ray ray, float distance, int layerMask = -5) { }

	[Address(RVA = "0x1AA7118", Offset = "0x1AA7118", Length = "0x74")]
	[ExcludeFromDocs]
	[Token(Token = "0x600001E")]
	public static RaycastHit2D[] GetRayIntersectionAll(Ray ray, float distance) { }

	[Address(RVA = "0x1AA6F44", Offset = "0x1AA6F44", Length = "0x6C")]
	[ExcludeFromDocs]
	[Token(Token = "0x600001D")]
	public static RaycastHit2D[] GetRayIntersectionAll(Ray ray) { }

	[Address(RVA = "0x1AA6FB0", Offset = "0x1AA6FB0", Length = "0x168")]
	[NativeMethod("GetRayIntersectionAll_Binding")]
	[StaticAccessor("PhysicsQuery2D", StaticAccessorType::DoubleColon (2))]
	[Token(Token = "0x6000020")]
	private static RaycastHit2D[] GetRayIntersectionAll_Internal(PhysicsScene2D physicsScene, Vector3 origin, Vector3 direction, float distance, int layerMask) { }

	[Address(RVA = "0x1AA720C", Offset = "0x1AA720C", Length = "0x7C")]
	[Token(Token = "0x6000026")]
	private static void GetRayIntersectionAll_Internal_Injected(in PhysicsScene2D physicsScene, in Vector3 origin, in Vector3 direction, float distance, int layerMask, out BlittableArrayWrapper ret) { }

	[Address(RVA = "0x1AA7288", Offset = "0x1AA7288", Length = "0x88")]
	[ExcludeFromDocs]
	[RequiredByNativeCode]
	[Token(Token = "0x6000021")]
	public static int GetRayIntersectionNonAlloc(Ray ray, RaycastHit2D[] results, float distance, int layerMask = -5) { }

	[Address(RVA = "0x1AA7310", Offset = "0x1AA7310", Length = "0x7C")]
	[EditorBrowsable(EditorBrowsableState::Never (1))]
	[ExcludeFromDocs]
	[Obsolete("Physics2D.GetRayIntersectionNonAlloc is deprecated. Use Physics2D.GetRayIntersection instead.", False)]
	[Token(Token = "0x6000022")]
	public static int GetRayIntersectionNonAlloc(Ray ray, RaycastHit2D[] results) { }

	[Address(RVA = "0x1AA738C", Offset = "0x1AA738C", Length = "0x84")]
	[EditorBrowsable(EditorBrowsableState::Never (1))]
	[ExcludeFromDocs]
	[Obsolete("Physics2D.GetRayIntersectionNonAlloc is deprecated. Use Physics2D.GetRayIntersection instead.", False)]
	[Token(Token = "0x6000023")]
	public static int GetRayIntersectionNonAlloc(Ray ray, RaycastHit2D[] results, float distance) { }

	[Address(RVA = "0x1AA6D00", Offset = "0x1AA6D00", Length = "0xBC")]
	[ExcludeFromDocs]
	[Token(Token = "0x600001A")]
	public static int Raycast(Vector2 origin, Vector2 direction, ContactFilter2D contactFilter, RaycastHit2D[] results) { }

	[Address(RVA = "0x1AA6DBC", Offset = "0x1AA6DBC", Length = "0xC4")]
	[Token(Token = "0x600001B")]
	public static int Raycast(Vector2 origin, Vector2 direction, ContactFilter2D contactFilter, RaycastHit2D[] results, float distance) { }

	[Address(RVA = "0x1AA6B00", Offset = "0x1AA6B00", Length = "0xFC")]
	[ExcludeFromDocs]
	[Token(Token = "0x6000018")]
	public static RaycastHit2D Raycast(Vector2 origin, Vector2 direction, float distance, int layerMask, float minDepth) { }

	[Address(RVA = "0x1AA6A04", Offset = "0x1AA6A04", Length = "0xFC")]
	[ExcludeFromDocs]
	[RequiredByNativeCode]
	[Token(Token = "0x6000017")]
	public static RaycastHit2D Raycast(Vector2 origin, Vector2 direction, float distance, int layerMask) { }

	[Address(RVA = "0x1AA6924", Offset = "0x1AA6924", Length = "0xE0")]
	[ExcludeFromDocs]
	[Token(Token = "0x6000016")]
	public static RaycastHit2D Raycast(Vector2 origin, Vector2 direction, float distance) { }

	[Address(RVA = "0x1AA6844", Offset = "0x1AA6844", Length = "0xE0")]
	[ExcludeFromDocs]
	[Token(Token = "0x6000015")]
	public static RaycastHit2D Raycast(Vector2 origin, Vector2 direction) { }

	[Address(RVA = "0x1AA6BFC", Offset = "0x1AA6BFC", Length = "0x104")]
	[Token(Token = "0x6000019")]
	public static RaycastHit2D Raycast(Vector2 origin, Vector2 direction, float distance, int layerMask, float minDepth, float maxDepth) { }

	[Address(RVA = "0x1AA6E80", Offset = "0x1AA6E80", Length = "0xC4")]
	[Token(Token = "0x600001C")]
	public static int Raycast(Vector2 origin, Vector2 direction, ContactFilter2D contactFilter, List<RaycastHit2D> results, float distance = Infinity) { }

	[Address(RVA = "0x1AA6768", Offset = "0x1AA6768", Length = "0x78")]
	[Token(Token = "0x6000013")]
	public static void set_gravity(Vector2 value) { }

	[Address(RVA = "0x1AA67E0", Offset = "0x1AA67E0", Length = "0x3C")]
	[Token(Token = "0x6000025")]
	private static void set_gravity_Injected(in Vector2 value) { }

}

