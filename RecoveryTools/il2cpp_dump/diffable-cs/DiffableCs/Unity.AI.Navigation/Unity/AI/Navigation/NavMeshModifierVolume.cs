namespace Unity.AI.Navigation;

[AddComponentMenu("Navigation/NavMesh Modifier Volume", 31)]
[ExecuteAlways]
[HelpURL("https://docs.unity3d.com/Packages/com.unity.ai.navigation@2.0/manual/NavMeshModifierVolume.html")]
[Token(Token = "0x2000007")]
public class NavMeshModifierVolume : MonoBehaviour
{
	[Token(Token = "0x400002F")]
	private static readonly List<NavMeshModifierVolume> s_NavMeshModifiers; //Field offset: 0x0
	[FieldOffset(Offset = "0x20")]
	[HideInInspector]
	[SerializeField]
	[Token(Token = "0x400002A")]
	private byte m_SerializedVersion; //Field offset: 0x20
	[FieldOffset(Offset = "0x24")]
	[SerializeField]
	[Token(Token = "0x400002B")]
	private Vector3 m_Size; //Field offset: 0x24
	[FieldOffset(Offset = "0x30")]
	[SerializeField]
	[Token(Token = "0x400002C")]
	private Vector3 m_Center; //Field offset: 0x30
	[FieldOffset(Offset = "0x3C")]
	[SerializeField]
	[Token(Token = "0x400002D")]
	private int m_Area; //Field offset: 0x3C
	[FieldOffset(Offset = "0x40")]
	[SerializeField]
	[Token(Token = "0x400002E")]
	private List<Int32> m_AffectedAgents; //Field offset: 0x40

	[Token(Token = "0x1700001A")]
	public static List<NavMeshModifierVolume> activeModifiers
	{
		[Address(RVA = "0x17A11A0", Offset = "0x17A11A0", Length = "0x58")]
		[Token(Token = "0x600004E")]
		 get { } //Length: 88
	}

	[Token(Token = "0x17000019")]
	public int area
	{
		[Address(RVA = "0x17A1190", Offset = "0x17A1190", Length = "0x8")]
		[Token(Token = "0x600004C")]
		 get { } //Length: 8
		[Address(RVA = "0x17A1198", Offset = "0x17A1198", Length = "0x8")]
		[Token(Token = "0x600004D")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000018")]
	public Vector3 center
	{
		[Address(RVA = "0x17A1178", Offset = "0x17A1178", Length = "0xC")]
		[Token(Token = "0x600004A")]
		 get { } //Length: 12
		[Address(RVA = "0x17A1184", Offset = "0x17A1184", Length = "0xC")]
		[Token(Token = "0x600004B")]
		 set { } //Length: 12
	}

	[Token(Token = "0x17000017")]
	public Vector3 size
	{
		[Address(RVA = "0x17A1160", Offset = "0x17A1160", Length = "0xC")]
		[Token(Token = "0x6000048")]
		 get { } //Length: 12
		[Address(RVA = "0x17A116C", Offset = "0x17A116C", Length = "0xC")]
		[Token(Token = "0x6000049")]
		 set { } //Length: 12
	}

	[Address(RVA = "0x17A15A8", Offset = "0x17A15A8", Length = "0x8C")]
	[Token(Token = "0x6000054")]
	private static NavMeshModifierVolume() { }

	[Address(RVA = "0x17A14D8", Offset = "0x17A14D8", Length = "0xD0")]
	[Token(Token = "0x6000053")]
	public NavMeshModifierVolume() { }

	[Address(RVA = "0x17A140C", Offset = "0x17A140C", Length = "0xCC")]
	[Token(Token = "0x6000052")]
	public bool AffectsAgentType(int agentTypeID) { }

	[Address(RVA = "0x17A11F8", Offset = "0x17A11F8", Length = "0xC4")]
	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType::BeforeSceneLoad (1))]
	[Token(Token = "0x600004F")]
	private static void ClearNavMeshModifiers() { }

	[Address(RVA = "0x17A11A0", Offset = "0x17A11A0", Length = "0x58")]
	[Token(Token = "0x600004E")]
	public static List<NavMeshModifierVolume> get_activeModifiers() { }

	[Address(RVA = "0x17A1190", Offset = "0x17A1190", Length = "0x8")]
	[Token(Token = "0x600004C")]
	public int get_area() { }

	[Address(RVA = "0x17A1178", Offset = "0x17A1178", Length = "0xC")]
	[Token(Token = "0x600004A")]
	public Vector3 get_center() { }

	[Address(RVA = "0x17A1160", Offset = "0x17A1160", Length = "0xC")]
	[Token(Token = "0x6000048")]
	public Vector3 get_size() { }

	[Address(RVA = "0x17A138C", Offset = "0x17A138C", Length = "0x80")]
	[Token(Token = "0x6000051")]
	private void OnDisable() { }

	[Address(RVA = "0x17A12BC", Offset = "0x17A12BC", Length = "0xD0")]
	[Token(Token = "0x6000050")]
	private void OnEnable() { }

	[Address(RVA = "0x17A1198", Offset = "0x17A1198", Length = "0x8")]
	[Token(Token = "0x600004D")]
	public void set_area(int value) { }

	[Address(RVA = "0x17A1184", Offset = "0x17A1184", Length = "0xC")]
	[Token(Token = "0x600004B")]
	public void set_center(Vector3 value) { }

	[Address(RVA = "0x17A116C", Offset = "0x17A116C", Length = "0xC")]
	[Token(Token = "0x6000049")]
	public void set_size(Vector3 value) { }

}

