namespace UnityEngine;

[NativeHeader("Modules/Physics/PhysicsQuery.h")]
[NativeHeader("Modules/Physics/Public/PhysicsSceneHandle.h")]
[Token(Token = "0x2000016")]
public struct PhysicsScene : IEquatable<PhysicsScene>
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000062")]
	private int m_index; //Field offset: 0x0
	[FieldOffset(Offset = "0x4")]
	[Token(Token = "0x4000063")]
	private int m_version; //Field offset: 0x4

	[Address(RVA = "0x1AAC124", Offset = "0x1AAC124", Length = "0x78")]
	[Token(Token = "0x6000078")]
	public virtual bool Equals(object other) { }

	[Address(RVA = "0x1AAC19C", Offset = "0x1AAC19C", Length = "0x10")]
	[Token(Token = "0x6000079")]
	public override bool Equals(PhysicsScene other) { }

	[Address(RVA = "0x1AAC1AC", Offset = "0x1AAC1AC", Length = "0x8")]
	[Token(Token = "0x600007A")]
	internal static PhysicsScene GetDefaultScene() { }

	[Address(RVA = "0x1AAC0A0", Offset = "0x1AAC0A0", Length = "0x84")]
	[Token(Token = "0x6000077")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x1AAC29C", Offset = "0x1AAC29C", Length = "0x7C")]
	[FreeFunction("Physics::Raycast")]
	[Token(Token = "0x600007E")]
	private static bool Internal_Raycast(PhysicsScene physicsScene, Ray ray, float maxDistance, ref RaycastHit hit, int layerMask, QueryTriggerInteraction queryTriggerInteraction) { }

	[Address(RVA = "0x1AAC318", Offset = "0x1AAC318", Length = "0x7C")]
	[Token(Token = "0x6000082")]
	private static bool Internal_Raycast_Injected(in PhysicsScene physicsScene, in Ray ray, float maxDistance, ref RaycastHit hit, int layerMask, QueryTriggerInteraction queryTriggerInteraction) { }

	[Address(RVA = "0x1AAC394", Offset = "0x1AAC394", Length = "0x108")]
	[FreeFunction("Physics::RaycastNonAlloc")]
	[Token(Token = "0x6000080")]
	private static int Internal_RaycastNonAlloc(PhysicsScene physicsScene, Ray ray, RaycastHit[] raycastHits, float maxDistance, int mask, QueryTriggerInteraction queryTriggerInteraction) { }

	[Address(RVA = "0x1AAC49C", Offset = "0x1AAC49C", Length = "0x7C")]
	[Token(Token = "0x6000083")]
	private static int Internal_RaycastNonAlloc_Injected(in PhysicsScene physicsScene, in Ray ray, ref ManagedSpanWrapper raycastHits, float maxDistance, int mask, QueryTriggerInteraction queryTriggerInteraction) { }

	[Address(RVA = "0x1AAC1B4", Offset = "0x1AAC1B4", Length = "0x7C")]
	[FreeFunction("Physics::RaycastTest")]
	[Token(Token = "0x600007C")]
	private static bool Internal_RaycastTest(PhysicsScene physicsScene, Ray ray, float maxDistance, int layerMask, QueryTriggerInteraction queryTriggerInteraction) { }

	[Address(RVA = "0x1AAC230", Offset = "0x1AAC230", Length = "0x6C")]
	[Token(Token = "0x6000081")]
	private static bool Internal_RaycastTest_Injected(in PhysicsScene physicsScene, in Ray ray, float maxDistance, int layerMask, QueryTriggerInteraction queryTriggerInteraction) { }

	[Address(RVA = "0x1AAC094", Offset = "0x1AAC094", Length = "0xC")]
	[Token(Token = "0x6000076")]
	public static bool op_Equality(PhysicsScene lhs, PhysicsScene rhs) { }

	[Address(RVA = "0x1AA8EA8", Offset = "0x1AA8EA8", Length = "0x1D0")]
	[Token(Token = "0x600007B")]
	public bool Raycast(Vector3 origin, Vector3 direction, float maxDistance = Infinity, int layerMask = -5, QueryTriggerInteraction queryTriggerInteraction = 0) { }

	[Address(RVA = "0x1AA9394", Offset = "0x1AA9394", Length = "0x1EC")]
	[Token(Token = "0x600007D")]
	public bool Raycast(Vector3 origin, Vector3 direction, out RaycastHit hitInfo, float maxDistance = Infinity, int layerMask = -5, QueryTriggerInteraction queryTriggerInteraction = 0) { }

	[Address(RVA = "0x1AAA604", Offset = "0x1AAA604", Length = "0x238")]
	[Token(Token = "0x600007F")]
	public int Raycast(Vector3 origin, Vector3 direction, RaycastHit[] raycastHits, float maxDistance = Infinity, int layerMask = -5, QueryTriggerInteraction queryTriggerInteraction = 0) { }

	[Address(RVA = "0x1AAC000", Offset = "0x1AAC000", Length = "0x94")]
	[Token(Token = "0x6000075")]
	public virtual string ToString() { }

}

