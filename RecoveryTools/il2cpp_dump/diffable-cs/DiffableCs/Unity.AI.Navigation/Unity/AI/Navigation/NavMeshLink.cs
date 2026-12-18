namespace Unity.AI.Navigation;

[AddComponentMenu("Navigation/NavMesh Link", 33)]
[DefaultExecutionOrder(-101)]
[ExecuteAlways]
[HelpURL("https://docs.unity3d.com/Packages/com.unity.ai.navigation@2.0/manual/NavMeshLink.html")]
[Token(Token = "0x2000005")]
public class NavMeshLink : MonoBehaviour
{
	[Token(Token = "0x400001E")]
	private static readonly List<NavMeshLink> s_Tracked; //Field offset: 0x0
	[FieldOffset(Offset = "0x20")]
	[HideInInspector]
	[SerializeField]
	[Token(Token = "0x400000A")]
	private byte m_SerializedVersion; //Field offset: 0x20
	[FieldOffset(Offset = "0x24")]
	[SerializeField]
	[Token(Token = "0x400000B")]
	private int m_AgentTypeID; //Field offset: 0x24
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	[Token(Token = "0x400000C")]
	private Vector3 m_StartPoint; //Field offset: 0x28
	[FieldOffset(Offset = "0x34")]
	[SerializeField]
	[Token(Token = "0x400000D")]
	private Vector3 m_EndPoint; //Field offset: 0x34
	[FieldOffset(Offset = "0x40")]
	[SerializeField]
	[Token(Token = "0x400000E")]
	private Transform m_StartTransform; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[SerializeField]
	[Token(Token = "0x400000F")]
	private Transform m_EndTransform; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[SerializeField]
	[Token(Token = "0x4000010")]
	private bool m_Activated; //Field offset: 0x50
	[FieldOffset(Offset = "0x54")]
	[SerializeField]
	[Token(Token = "0x4000011")]
	private float m_Width; //Field offset: 0x54
	[FieldOffset(Offset = "0x58")]
	[Min(0)]
	[SerializeField]
	[Token(Token = "0x4000012")]
	private float m_CostModifier; //Field offset: 0x58
	[FieldOffset(Offset = "0x5C")]
	[SerializeField]
	[Token(Token = "0x4000013")]
	private bool m_IsOverridingCost; //Field offset: 0x5C
	[FieldOffset(Offset = "0x5D")]
	[SerializeField]
	[Token(Token = "0x4000014")]
	private bool m_Bidirectional; //Field offset: 0x5D
	[FieldOffset(Offset = "0x5E")]
	[SerializeField]
	[Token(Token = "0x4000015")]
	private bool m_AutoUpdatePosition; //Field offset: 0x5E
	[FieldOffset(Offset = "0x60")]
	[SerializeField]
	[Token(Token = "0x4000016")]
	private int m_Area; //Field offset: 0x60
	[FieldOffset(Offset = "0x64")]
	[Token(Token = "0x4000017")]
	private NavMeshLinkInstance m_LinkInstance; //Field offset: 0x64
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x4000018")]
	private bool m_StartTransformWasEmpty; //Field offset: 0x68
	[FieldOffset(Offset = "0x69")]
	[Token(Token = "0x4000019")]
	private bool m_EndTransformWasEmpty; //Field offset: 0x69
	[FieldOffset(Offset = "0x6C")]
	[Token(Token = "0x400001A")]
	private Vector3 m_LastStartWorldPosition; //Field offset: 0x6C
	[FieldOffset(Offset = "0x78")]
	[Token(Token = "0x400001B")]
	private Vector3 m_LastEndWorldPosition; //Field offset: 0x78
	[FieldOffset(Offset = "0x84")]
	[Token(Token = "0x400001C")]
	private Vector3 m_LastPosition; //Field offset: 0x84
	[FieldOffset(Offset = "0x90")]
	[Token(Token = "0x400001D")]
	private Quaternion m_LastRotation; //Field offset: 0x90

	[Token(Token = "0x1700000B")]
	public bool activated
	{
		[Address(RVA = "0x179FAF4", Offset = "0x179FAF4", Length = "0x8")]
		[Token(Token = "0x6000017")]
		 get { } //Length: 8
		[Address(RVA = "0x179FAFC", Offset = "0x179FAFC", Length = "0x14")]
		[Token(Token = "0x6000018")]
		 set { } //Length: 20
	}

	[Token(Token = "0x17000001")]
	public int agentTypeID
	{
		[Address(RVA = "0x179F424", Offset = "0x179F424", Length = "0x8")]
		[Token(Token = "0x6000003")]
		 get { } //Length: 8
		[Address(RVA = "0x179F42C", Offset = "0x179F42C", Length = "0x18")]
		[Token(Token = "0x6000004")]
		 set { } //Length: 24
	}

	[Token(Token = "0x1700000A")]
	public int area
	{
		[Address(RVA = "0x179FAD4", Offset = "0x179FAD4", Length = "0x8")]
		[Token(Token = "0x6000015")]
		 get { } //Length: 8
		[Address(RVA = "0x179FADC", Offset = "0x179FADC", Length = "0x18")]
		[Token(Token = "0x6000016")]
		 set { } //Length: 24
	}

	[Token(Token = "0x17000009")]
	public bool autoUpdate
	{
		[Address(RVA = "0x179F740", Offset = "0x179F740", Length = "0x8")]
		[Token(Token = "0x6000013")]
		 get { } //Length: 8
		[Address(RVA = "0x179F748", Offset = "0x179F748", Length = "0xA4")]
		[Token(Token = "0x6000014")]
		 set { } //Length: 164
	}

	[Obsolete("autoUpdatePositions has been deprecated. Use autoUpdate instead. (UnityUpgradable) -> autoUpdate")]
	[Token(Token = "0x1700000D")]
	public bool autoUpdatePositions
	{
		[Address(RVA = "0x17A09B8", Offset = "0x17A09B8", Length = "0x8")]
		[Token(Token = "0x600002A")]
		 get { } //Length: 8
		[Address(RVA = "0x17A09C0", Offset = "0x17A09C0", Length = "0x4")]
		[Token(Token = "0x600002B")]
		 set { } //Length: 4
	}

	[Token(Token = "0x17000008")]
	public bool bidirectional
	{
		[Address(RVA = "0x179F71C", Offset = "0x179F71C", Length = "0x8")]
		[Token(Token = "0x6000011")]
		 get { } //Length: 8
		[Address(RVA = "0x179F724", Offset = "0x179F724", Length = "0x1C")]
		[Token(Token = "0x6000012")]
		 set { } //Length: 28
	}

	[Obsolete("biDirectional has been deprecated. Use bidirectional instead. (UnityUpgradable) -> bidirectional")]
	[Token(Token = "0x1700000E")]
	public bool biDirectional
	{
		[Address(RVA = "0x17A09C4", Offset = "0x17A09C4", Length = "0x8")]
		[Token(Token = "0x600002C")]
		 get { } //Length: 8
		[Address(RVA = "0x17A09CC", Offset = "0x17A09CC", Length = "0x1C")]
		[Token(Token = "0x600002D")]
		 set { } //Length: 28
	}

	[Token(Token = "0x17000007")]
	public float costModifier
	{
		[Address(RVA = "0x179F694", Offset = "0x179F694", Length = "0x18")]
		[Token(Token = "0x600000F")]
		 get { } //Length: 24
		[Address(RVA = "0x179F6AC", Offset = "0x179F6AC", Length = "0x70")]
		[Token(Token = "0x6000010")]
		 set { } //Length: 112
	}

	[Obsolete("costOverride has been deprecated. Use costModifier instead. (UnityUpgradable) -> costModifier")]
	[Token(Token = "0x1700000F")]
	public float costOverride
	{
		[Address(RVA = "0x17A09E8", Offset = "0x17A09E8", Length = "0x18")]
		[Token(Token = "0x600002E")]
		 get { } //Length: 24
		[Address(RVA = "0x17A0A00", Offset = "0x17A0A00", Length = "0x4")]
		[Token(Token = "0x600002F")]
		 set { } //Length: 4
	}

	[Token(Token = "0x17000003")]
	public Vector3 endPoint
	{
		[Address(RVA = "0x179F4CC", Offset = "0x179F4CC", Length = "0xC")]
		[Token(Token = "0x6000007")]
		 get { } //Length: 12
		[Address(RVA = "0x179F4D8", Offset = "0x179F4D8", Length = "0x48")]
		[Token(Token = "0x6000008")]
		 set { } //Length: 72
	}

	[Token(Token = "0x17000005")]
	public Transform endTransform
	{
		[Address(RVA = "0x179F5B4", Offset = "0x179F5B4", Length = "0x8")]
		[Token(Token = "0x600000B")]
		 get { } //Length: 8
		[Address(RVA = "0x179F5BC", Offset = "0x179F5BC", Length = "0x8C")]
		[Token(Token = "0x600000C")]
		 set { } //Length: 140
	}

	[Token(Token = "0x1700000C")]
	public bool occupied
	{
		[Address(RVA = "0x179FB10", Offset = "0x179FB10", Length = "0xC")]
		[Token(Token = "0x6000019")]
		 get { } //Length: 12
	}

	[Token(Token = "0x17000002")]
	public Vector3 startPoint
	{
		[Address(RVA = "0x179F478", Offset = "0x179F478", Length = "0xC")]
		[Token(Token = "0x6000005")]
		 get { } //Length: 12
		[Address(RVA = "0x179F484", Offset = "0x179F484", Length = "0x48")]
		[Token(Token = "0x6000006")]
		 set { } //Length: 72
	}

	[Token(Token = "0x17000004")]
	public Transform startTransform
	{
		[Address(RVA = "0x179F520", Offset = "0x179F520", Length = "0x8")]
		[Token(Token = "0x6000009")]
		 get { } //Length: 8
		[Address(RVA = "0x179F528", Offset = "0x179F528", Length = "0x8C")]
		[Token(Token = "0x600000A")]
		 set { } //Length: 140
	}

	[Token(Token = "0x17000006")]
	public float width
	{
		[Address(RVA = "0x179F648", Offset = "0x179F648", Length = "0x8")]
		[Token(Token = "0x600000D")]
		 get { } //Length: 8
		[Address(RVA = "0x179F650", Offset = "0x179F650", Length = "0x44")]
		[Token(Token = "0x600000E")]
		 set { } //Length: 68
	}

	[Address(RVA = "0x17A0AF8", Offset = "0x17A0AF8", Length = "0x8C")]
	[Token(Token = "0x6000032")]
	private static NavMeshLink() { }

	[Address(RVA = "0x17A0A08", Offset = "0x17A0A08", Length = "0xF0")]
	[Token(Token = "0x6000031")]
	public NavMeshLink() { }

	[Address(RVA = "0x179FE30", Offset = "0x179FE30", Length = "0x1E4")]
	[Token(Token = "0x6000024")]
	private void AddLink() { }

	[Address(RVA = "0x179F7EC", Offset = "0x179F7EC", Length = "0x184")]
	[Token(Token = "0x6000020")]
	private static void AddTracking(NavMeshLink link) { }

	[Address(RVA = "0x179FDAC", Offset = "0x179FDAC", Length = "0x4")]
	[Token(Token = "0x600001C")]
	private void Awake() { }

	[Address(RVA = "0x179FB1C", Offset = "0x179FB1C", Length = "0x184")]
	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType::BeforeSceneLoad (1))]
	[Token(Token = "0x600001A")]
	private static void ClearTrackedList() { }

	[Address(RVA = "0x179FAF4", Offset = "0x179FAF4", Length = "0x8")]
	[Token(Token = "0x6000017")]
	public bool get_activated() { }

	[Address(RVA = "0x179F424", Offset = "0x179F424", Length = "0x8")]
	[Token(Token = "0x6000003")]
	public int get_agentTypeID() { }

	[Address(RVA = "0x179FAD4", Offset = "0x179FAD4", Length = "0x8")]
	[Token(Token = "0x6000015")]
	public int get_area() { }

	[Address(RVA = "0x179F740", Offset = "0x179F740", Length = "0x8")]
	[Token(Token = "0x6000013")]
	public bool get_autoUpdate() { }

	[Address(RVA = "0x17A09B8", Offset = "0x17A09B8", Length = "0x8")]
	[Token(Token = "0x600002A")]
	public bool get_autoUpdatePositions() { }

	[Address(RVA = "0x179F71C", Offset = "0x179F71C", Length = "0x8")]
	[Token(Token = "0x6000011")]
	public bool get_bidirectional() { }

	[Address(RVA = "0x17A09C4", Offset = "0x17A09C4", Length = "0x8")]
	[Token(Token = "0x600002C")]
	public bool get_biDirectional() { }

	[Address(RVA = "0x179F694", Offset = "0x179F694", Length = "0x18")]
	[Token(Token = "0x600000F")]
	public float get_costModifier() { }

	[Address(RVA = "0x17A09E8", Offset = "0x17A09E8", Length = "0x18")]
	[Token(Token = "0x600002E")]
	public float get_costOverride() { }

	[Address(RVA = "0x179F4CC", Offset = "0x179F4CC", Length = "0xC")]
	[Token(Token = "0x6000007")]
	public Vector3 get_endPoint() { }

	[Address(RVA = "0x179F5B4", Offset = "0x179F5B4", Length = "0x8")]
	[Token(Token = "0x600000B")]
	public Transform get_endTransform() { }

	[Address(RVA = "0x179FB10", Offset = "0x179FB10", Length = "0xC")]
	[Token(Token = "0x6000019")]
	public bool get_occupied() { }

	[Address(RVA = "0x179F478", Offset = "0x179F478", Length = "0xC")]
	[Token(Token = "0x6000005")]
	public Vector3 get_startPoint() { }

	[Address(RVA = "0x179F520", Offset = "0x179F520", Length = "0x8")]
	[Token(Token = "0x6000009")]
	public Transform get_startTransform() { }

	[Address(RVA = "0x179F648", Offset = "0x179F648", Length = "0x8")]
	[Token(Token = "0x600000D")]
	public float get_width() { }

	[Address(RVA = "0x17A038C", Offset = "0x17A038C", Length = "0x1A0")]
	[Token(Token = "0x6000023")]
	internal void GetLocalPositions(out Vector3 localStartPosition, out Vector3 localEndPosition) { }

	[Address(RVA = "0x17A00FC", Offset = "0x17A00FC", Length = "0x188")]
	[Token(Token = "0x6000022")]
	internal void GetWorldPositions(out Vector3 worldStartPosition, out Vector3 worldEndPosition) { }

	[Address(RVA = "0x17A052C", Offset = "0x17A052C", Length = "0x29C")]
	[Token(Token = "0x6000026")]
	internal bool HaveTransformsChanged() { }

	[Address(RVA = "0x17A0284", Offset = "0x17A0284", Length = "0x108")]
	[Token(Token = "0x6000027")]
	internal Matrix4x4 LocalToWorldUnscaled() { }

	[Address(RVA = "0x17A07C8", Offset = "0x17A07C8", Length = "0x4")]
	[Token(Token = "0x6000028")]
	private void OnDidApplyAnimationProperties() { }

	[Address(RVA = "0x17A0014", Offset = "0x17A0014", Length = "0x60")]
	[Token(Token = "0x600001E")]
	private void OnDisable() { }

	[Address(RVA = "0x179FDB0", Offset = "0x179FDB0", Length = "0x80")]
	[Token(Token = "0x600001D")]
	private void OnEnable() { }

	[Address(RVA = "0x17A0074", Offset = "0x17A0074", Length = "0x88")]
	[Token(Token = "0x6000025")]
	internal void RecordEndpointTransforms() { }

	[Address(RVA = "0x179F970", Offset = "0x179F970", Length = "0x164")]
	[Token(Token = "0x6000021")]
	private static void RemoveTracking(NavMeshLink link) { }

	[Address(RVA = "0x179FAFC", Offset = "0x179FAFC", Length = "0x14")]
	[Token(Token = "0x6000018")]
	public void set_activated(bool value) { }

	[Address(RVA = "0x179F42C", Offset = "0x179F42C", Length = "0x18")]
	[Token(Token = "0x6000004")]
	public void set_agentTypeID(int value) { }

	[Address(RVA = "0x179FADC", Offset = "0x179FADC", Length = "0x18")]
	[Token(Token = "0x6000016")]
	public void set_area(int value) { }

	[Address(RVA = "0x179F748", Offset = "0x179F748", Length = "0xA4")]
	[Token(Token = "0x6000014")]
	public void set_autoUpdate(bool value) { }

	[Address(RVA = "0x17A09C0", Offset = "0x17A09C0", Length = "0x4")]
	[Token(Token = "0x600002B")]
	public void set_autoUpdatePositions(bool value) { }

	[Address(RVA = "0x179F724", Offset = "0x179F724", Length = "0x1C")]
	[Token(Token = "0x6000012")]
	public void set_bidirectional(bool value) { }

	[Address(RVA = "0x17A09CC", Offset = "0x17A09CC", Length = "0x1C")]
	[Token(Token = "0x600002D")]
	public void set_biDirectional(bool value) { }

	[Address(RVA = "0x179F6AC", Offset = "0x179F6AC", Length = "0x70")]
	[Token(Token = "0x6000010")]
	public void set_costModifier(float value) { }

	[Address(RVA = "0x17A0A00", Offset = "0x17A0A00", Length = "0x4")]
	[Token(Token = "0x600002F")]
	public void set_costOverride(float value) { }

	[Address(RVA = "0x179F4D8", Offset = "0x179F4D8", Length = "0x48")]
	[Token(Token = "0x6000008")]
	public void set_endPoint(Vector3 value) { }

	[Address(RVA = "0x179F5BC", Offset = "0x179F5BC", Length = "0x8C")]
	[Token(Token = "0x600000C")]
	public void set_endTransform(Transform value) { }

	[Address(RVA = "0x179F484", Offset = "0x179F484", Length = "0x48")]
	[Token(Token = "0x6000006")]
	public void set_startPoint(Vector3 value) { }

	[Address(RVA = "0x179F528", Offset = "0x179F528", Length = "0x8C")]
	[Token(Token = "0x600000A")]
	public void set_startTransform(Transform value) { }

	[Address(RVA = "0x179F650", Offset = "0x179F650", Length = "0x44")]
	[Token(Token = "0x600000E")]
	public void set_width(float value) { }

	[Address(RVA = "0x179F444", Offset = "0x179F444", Length = "0x34")]
	[Token(Token = "0x600001F")]
	public void UpdateLink() { }

	[Address(RVA = "0x17A0A04", Offset = "0x17A0A04", Length = "0x4")]
	[Obsolete("UpdatePositions() has been deprecated. Use UpdateLink() instead. (UnityUpgradable) -> UpdateLink(*)")]
	[Token(Token = "0x6000030")]
	public void UpdatePositions() { }

	[Address(RVA = "0x17A07CC", Offset = "0x17A07CC", Length = "0x1EC")]
	[Token(Token = "0x6000029")]
	private static void UpdateTrackedInstances() { }

	[Address(RVA = "0x179FCA0", Offset = "0x179FCA0", Length = "0x10C")]
	[Token(Token = "0x600001B")]
	private void UpgradeSerializedVersion() { }

}

