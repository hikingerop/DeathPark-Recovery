namespace UnityEngine;

[NativeHeader("Modules/Physics/PhysicsQuery.h")]
[NativeHeader("Modules/Physics/PhysicsManager.h")]
[StaticAccessor("GetPhysicsManager()", StaticAccessorType::Dot (0))]
[Token(Token = "0x200000B")]
public class Physics
{
	[Token(Token = "0x200000C")]
	internal sealed class ContactEventDelegate : MulticastDelegate
	{

		[Address(RVA = "0x1AABAF0", Offset = "0x1AABAF0", Length = "0x8C")]
		[Token(Token = "0x6000059")]
		public ContactEventDelegate(object object, IntPtr method) { }

		[Address(RVA = "0x1AABB7C", Offset = "0x1AABB7C", Length = "0x14")]
		[Token(Token = "0x600005A")]
		public override void Invoke(PhysicsScene scene, ReadOnly<ContactPairHeader> headerArray) { }

	}

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[Token(Token = "0x400001F")]
	private static Action<PhysicsScene, NativeArray`1<ModifiableContactPair>> ContactModifyEvent; //Field offset: 0x0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[Token(Token = "0x4000020")]
	private static Action<PhysicsScene, NativeArray`1<ModifiableContactPair>> ContactModifyEventCCD; //Field offset: 0x8
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[Token(Token = "0x4000021")]
	private static Action<PhysicsScene, IntPtr, Int32, Boolean> GenericContactModifyEvent; //Field offset: 0x10
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[Token(Token = "0x4000022")]
	private static ContactEventDelegate ContactEvent; //Field offset: 0x18
	[Token(Token = "0x4000023")]
	private static readonly Collision s_ReusableCollision; //Field offset: 0x20

	[Token(Token = "0x1700000F")]
	public static PhysicsScene defaultPhysicsScene
	{
		[Address(RVA = "0x1AA8DC8", Offset = "0x1AA8DC8", Length = "0x8")]
		[Token(Token = "0x6000027")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700000E")]
	public static bool invokeCollisionCallbacks
	{
		[Address(RVA = "0x1AA8DA0", Offset = "0x1AA8DA0", Length = "0x28")]
		[Token(Token = "0x6000026")]
		 get { } //Length: 40
	}

	[Token(Token = "0x17000010")]
	public static bool reuseCollisionCallbacks
	{
		[Address(RVA = "0x1AAAD30", Offset = "0x1AAAD30", Length = "0x28")]
		[Token(Token = "0x6000049")]
		 get { } //Length: 40
	}

	[Address(RVA = "0x1AABA0C", Offset = "0x1AABA0C", Length = "0xE4")]
	[Token(Token = "0x6000052")]
	private static Physics() { }

	[Address(RVA = "0x1AA8DC8", Offset = "0x1AA8DC8", Length = "0x8")]
	[Token(Token = "0x6000027")]
	public static PhysicsScene get_defaultPhysicsScene() { }

	[Address(RVA = "0x1AA8DA0", Offset = "0x1AA8DA0", Length = "0x28")]
	[Token(Token = "0x6000026")]
	public static bool get_invokeCollisionCallbacks() { }

	[Address(RVA = "0x1AAAD30", Offset = "0x1AAAD30", Length = "0x28")]
	[Token(Token = "0x6000049")]
	public static bool get_reuseCollisionCallbacks() { }

	[Address(RVA = "0x1AAAE24", Offset = "0x1AAAE24", Length = "0x90")]
	[StaticAccessor("PhysicsManager", StaticAccessorType::DoubleColon (2))]
	[Token(Token = "0x600004B")]
	internal static Component GetBodyByInstanceID(int instanceID) { }

	[Address(RVA = "0x1AAAEB4", Offset = "0x1AAAEB4", Length = "0x3C")]
	[Token(Token = "0x6000055")]
	private static IntPtr GetBodyByInstanceID_Injected(int instanceID) { }

	[Address(RVA = "0x1AAAD58", Offset = "0x1AAAD58", Length = "0x90")]
	[StaticAccessor("PhysicsManager", StaticAccessorType::DoubleColon (2))]
	[Token(Token = "0x600004A")]
	internal static Collider GetColliderByInstanceID(int instanceID) { }

	[Address(RVA = "0x1AAADE8", Offset = "0x1AAADE8", Length = "0x3C")]
	[Token(Token = "0x6000054")]
	private static IntPtr GetColliderByInstanceID_Injected(int instanceID) { }

	[Address(RVA = "0x1AAB8D4", Offset = "0x1AAB8D4", Length = "0x120")]
	[Token(Token = "0x6000051")]
	private static Collision GetCollisionToReport(in ContactPairHeader header, in ContactPair pair, bool flipped) { }

	[Address(RVA = "0x1AA9CC8", Offset = "0x1AA9CC8", Length = "0x160")]
	[FreeFunction("Physics::RaycastAll")]
	[Token(Token = "0x6000038")]
	private static RaycastHit[] Internal_RaycastAll(PhysicsScene physicsScene, Ray ray, float maxDistance, int mask, QueryTriggerInteraction queryTriggerInteraction) { }

	[Address(RVA = "0x1AA9E28", Offset = "0x1AA9E28", Length = "0x7C")]
	[Token(Token = "0x6000053")]
	private static void Internal_RaycastAll_Injected(in PhysicsScene physicsScene, in Ray ray, float maxDistance, int mask, QueryTriggerInteraction queryTriggerInteraction, out BlittableArrayWrapper ret) { }

	[Address(RVA = "0x1AAB1CC", Offset = "0x1AAB1CC", Length = "0x234")]
	[RequiredByNativeCode]
	[Token(Token = "0x600004F")]
	private static void OnSceneContact(PhysicsScene scene, IntPtr buffer, int count) { }

	[Address(RVA = "0x1AA8BF4", Offset = "0x1AA8BF4", Length = "0xB8")]
	[RequiredByNativeCode]
	[Token(Token = "0x6000024")]
	private static void OnSceneContactModify(PhysicsScene scene, IntPtr buffer, int count, bool isCCD) { }

	[Address(RVA = "0x1AA8CAC", Offset = "0x1AA8CAC", Length = "0xF4")]
	[Token(Token = "0x6000025")]
	private static void PhysXOnSceneContactModify(PhysicsScene scene, IntPtr buffer, int count, bool isCCD) { }

	[Address(RVA = "0x1AA9884", Offset = "0x1AA9884", Length = "0x9C")]
	[ExcludeFromDocs]
	[Token(Token = "0x6000031")]
	public static bool Raycast(Ray ray, float maxDistance, int layerMask) { }

	[Address(RVA = "0x1AA8DD0", Offset = "0x1AA8DD0", Length = "0xD8")]
	[Token(Token = "0x6000028")]
	public static bool Raycast(Vector3 origin, Vector3 direction, float maxDistance, int layerMask, QueryTriggerInteraction queryTriggerInteraction) { }

	[Address(RVA = "0x1AA9078", Offset = "0x1AA9078", Length = "0xC4")]
	[ExcludeFromDocs]
	[Token(Token = "0x6000029")]
	public static bool Raycast(Vector3 origin, Vector3 direction, float maxDistance, int layerMask) { }

	[Address(RVA = "0x1AA913C", Offset = "0x1AA913C", Length = "0xC8")]
	[ExcludeFromDocs]
	[Token(Token = "0x600002A")]
	public static bool Raycast(Vector3 origin, Vector3 direction, float maxDistance) { }

	[Address(RVA = "0x1AA9204", Offset = "0x1AA9204", Length = "0xB8")]
	[ExcludeFromDocs]
	[Token(Token = "0x600002B")]
	public static bool Raycast(Vector3 origin, Vector3 direction) { }

	[Address(RVA = "0x1AA92BC", Offset = "0x1AA92BC", Length = "0xD8")]
	[Token(Token = "0x600002C")]
	public static bool Raycast(Vector3 origin, Vector3 direction, out RaycastHit hitInfo, float maxDistance, int layerMask, QueryTriggerInteraction queryTriggerInteraction) { }

	[Address(RVA = "0x1AA97EC", Offset = "0x1AA97EC", Length = "0x98")]
	[Token(Token = "0x6000030")]
	public static bool Raycast(Ray ray, float maxDistance, int layerMask, QueryTriggerInteraction queryTriggerInteraction) { }

	[Address(RVA = "0x1AA9580", Offset = "0x1AA9580", Length = "0xDC")]
	[ExcludeFromDocs]
	[RequiredByNativeCode]
	[Token(Token = "0x600002D")]
	public static bool Raycast(Vector3 origin, Vector3 direction, out RaycastHit hitInfo, float maxDistance, int layerMask) { }

	[Address(RVA = "0x1AA9C38", Offset = "0x1AA9C38", Length = "0x90")]
	[ExcludeFromDocs]
	[Token(Token = "0x6000037")]
	public static bool Raycast(Ray ray, out RaycastHit hitInfo) { }

	[Address(RVA = "0x1AA9B98", Offset = "0x1AA9B98", Length = "0xA0")]
	[ExcludeFromDocs]
	[Token(Token = "0x6000036")]
	public static bool Raycast(Ray ray, out RaycastHit hitInfo, float maxDistance) { }

	[Address(RVA = "0x1AA9AE0", Offset = "0x1AA9AE0", Length = "0xB8")]
	[ExcludeFromDocs]
	[Token(Token = "0x6000035")]
	public static bool Raycast(Ray ray, out RaycastHit hitInfo, float maxDistance, int layerMask) { }

	[Address(RVA = "0x1AA9A30", Offset = "0x1AA9A30", Length = "0xB0")]
	[Token(Token = "0x6000034")]
	public static bool Raycast(Ray ray, out RaycastHit hitInfo, float maxDistance, int layerMask, QueryTriggerInteraction queryTriggerInteraction) { }

	[Address(RVA = "0x1AA99A8", Offset = "0x1AA99A8", Length = "0x88")]
	[ExcludeFromDocs]
	[Token(Token = "0x6000033")]
	public static bool Raycast(Ray ray) { }

	[Address(RVA = "0x1AA9724", Offset = "0x1AA9724", Length = "0xC8")]
	[ExcludeFromDocs]
	[Token(Token = "0x600002F")]
	public static bool Raycast(Vector3 origin, Vector3 direction, out RaycastHit hitInfo) { }

	[Address(RVA = "0x1AA965C", Offset = "0x1AA965C", Length = "0xC8")]
	[ExcludeFromDocs]
	[Token(Token = "0x600002E")]
	public static bool Raycast(Vector3 origin, Vector3 direction, out RaycastHit hitInfo, float maxDistance) { }

	[Address(RVA = "0x1AA9920", Offset = "0x1AA9920", Length = "0x88")]
	[ExcludeFromDocs]
	[Token(Token = "0x6000032")]
	public static bool Raycast(Ray ray, float maxDistance) { }

	[Address(RVA = "0x1AAA368", Offset = "0x1AAA368", Length = "0xB0")]
	[ExcludeFromDocs]
	[RequiredByNativeCode]
	[Token(Token = "0x600003E")]
	public static RaycastHit[] RaycastAll(Ray ray, float maxDistance, int layerMask) { }

	[Address(RVA = "0x1AA9EA4", Offset = "0x1AA9EA4", Length = "0x210")]
	[Token(Token = "0x6000039")]
	public static RaycastHit[] RaycastAll(Vector3 origin, Vector3 direction, float maxDistance, int layerMask, QueryTriggerInteraction queryTriggerInteraction) { }

	[Address(RVA = "0x1AAA164", Offset = "0x1AAA164", Length = "0xAC")]
	[ExcludeFromDocs]
	[Token(Token = "0x600003B")]
	public static RaycastHit[] RaycastAll(Vector3 origin, Vector3 direction, float maxDistance) { }

	[Address(RVA = "0x1AAA210", Offset = "0x1AAA210", Length = "0xA4")]
	[ExcludeFromDocs]
	[Token(Token = "0x600003C")]
	public static RaycastHit[] RaycastAll(Vector3 origin, Vector3 direction) { }

	[Address(RVA = "0x1AAA2B4", Offset = "0x1AAA2B4", Length = "0xB4")]
	[Token(Token = "0x600003D")]
	public static RaycastHit[] RaycastAll(Ray ray, float maxDistance, int layerMask, QueryTriggerInteraction queryTriggerInteraction) { }

	[Address(RVA = "0x1AAA0B4", Offset = "0x1AAA0B4", Length = "0xB0")]
	[ExcludeFromDocs]
	[Token(Token = "0x600003A")]
	public static RaycastHit[] RaycastAll(Vector3 origin, Vector3 direction, float maxDistance, int layerMask) { }

	[Address(RVA = "0x1AAA418", Offset = "0x1AAA418", Length = "0xA4")]
	[ExcludeFromDocs]
	[Token(Token = "0x600003F")]
	public static RaycastHit[] RaycastAll(Ray ray, float maxDistance) { }

	[Address(RVA = "0x1AAA4BC", Offset = "0x1AAA4BC", Length = "0x9C")]
	[ExcludeFromDocs]
	[Token(Token = "0x6000040")]
	public static RaycastHit[] RaycastAll(Ray ray) { }

	[Address(RVA = "0x1AAA83C", Offset = "0x1AAA83C", Length = "0x98")]
	[ExcludeFromDocs]
	[RequiredByNativeCode]
	[Token(Token = "0x6000042")]
	public static int RaycastNonAlloc(Ray ray, RaycastHit[] results, float maxDistance, int layerMask) { }

	[Address(RVA = "0x1AAA8D4", Offset = "0x1AAA8D4", Length = "0x9C")]
	[ExcludeFromDocs]
	[Token(Token = "0x6000043")]
	public static int RaycastNonAlloc(Ray ray, RaycastHit[] results, float maxDistance) { }

	[Address(RVA = "0x1AAAC6C", Offset = "0x1AAAC6C", Length = "0xC4")]
	[ExcludeFromDocs]
	[Token(Token = "0x6000048")]
	public static int RaycastNonAlloc(Vector3 origin, Vector3 direction, RaycastHit[] results) { }

	[Address(RVA = "0x1AAABA8", Offset = "0x1AAABA8", Length = "0xC4")]
	[ExcludeFromDocs]
	[Token(Token = "0x6000047")]
	public static int RaycastNonAlloc(Vector3 origin, Vector3 direction, RaycastHit[] results, float maxDistance) { }

	[Address(RVA = "0x1AAAAD0", Offset = "0x1AAAAD0", Length = "0xD8")]
	[ExcludeFromDocs]
	[Token(Token = "0x6000046")]
	public static int RaycastNonAlloc(Vector3 origin, Vector3 direction, RaycastHit[] results, float maxDistance, int layerMask) { }

	[Address(RVA = "0x1AAA9FC", Offset = "0x1AAA9FC", Length = "0xD4")]
	[Token(Token = "0x6000045")]
	public static int RaycastNonAlloc(Vector3 origin, Vector3 direction, RaycastHit[] results, float maxDistance, int layerMask, QueryTriggerInteraction queryTriggerInteraction) { }

	[Address(RVA = "0x1AAA970", Offset = "0x1AAA970", Length = "0x8C")]
	[ExcludeFromDocs]
	[Token(Token = "0x6000044")]
	public static int RaycastNonAlloc(Ray ray, RaycastHit[] results) { }

	[Address(RVA = "0x1AAA558", Offset = "0x1AAA558", Length = "0xAC")]
	[Token(Token = "0x6000041")]
	public static int RaycastNonAlloc(Ray ray, RaycastHit[] results, float maxDistance, int layerMask, QueryTriggerInteraction queryTriggerInteraction) { }

	[Address(RVA = "0x1AAB400", Offset = "0x1AAB400", Length = "0x31C")]
	[Token(Token = "0x6000050")]
	private static void ReportContacts(ReadOnly<ContactPairHeader> array) { }

	[Address(RVA = "0x1AAAEF0", Offset = "0x1AAAEF0", Length = "0xB0")]
	[StaticAccessor("PhysicsManager", StaticAccessorType::DoubleColon (2))]
	[Token(Token = "0x600004C")]
	private static void SendOnCollisionEnter(Component component, Collision collision) { }

	[Address(RVA = "0x1AAAFA0", Offset = "0x1AAAFA0", Length = "0x44")]
	[Token(Token = "0x6000056")]
	private static void SendOnCollisionEnter_Injected(IntPtr component, Collision collision) { }

	[Address(RVA = "0x1AAB0D8", Offset = "0x1AAB0D8", Length = "0xB0")]
	[StaticAccessor("PhysicsManager", StaticAccessorType::DoubleColon (2))]
	[Token(Token = "0x600004E")]
	private static void SendOnCollisionExit(Component component, Collision collision) { }

	[Address(RVA = "0x1AAB188", Offset = "0x1AAB188", Length = "0x44")]
	[Token(Token = "0x6000058")]
	private static void SendOnCollisionExit_Injected(IntPtr component, Collision collision) { }

	[Address(RVA = "0x1AAAFE4", Offset = "0x1AAAFE4", Length = "0xB0")]
	[StaticAccessor("PhysicsManager", StaticAccessorType::DoubleColon (2))]
	[Token(Token = "0x600004D")]
	private static void SendOnCollisionStay(Component component, Collision collision) { }

	[Address(RVA = "0x1AAB094", Offset = "0x1AAB094", Length = "0x44")]
	[Token(Token = "0x6000057")]
	private static void SendOnCollisionStay_Injected(IntPtr component, Collision collision) { }

}

