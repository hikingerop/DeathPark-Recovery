namespace Unity.AI.Navigation;

[AddComponentMenu("Navigation/NavMesh Modifier", 32)]
[DefaultExecutionOrder(-103)]
[ExecuteAlways]
[HelpURL("https://docs.unity3d.com/Packages/com.unity.ai.navigation@2.0/manual/NavMeshModifier.html")]
[Token(Token = "0x2000006")]
public class NavMeshModifier : MonoBehaviour
{
	[Token(Token = "0x4000027")]
	private static bool s_RebuildNavMeshModifiers; //Field offset: 0x0
	[Token(Token = "0x4000028")]
	private static List<NavMeshModifier> s_NavMeshModifiers; //Field offset: 0x8
	[Token(Token = "0x4000029")]
	private static readonly HashSet<NavMeshModifier> s_NavMeshModifiersSet; //Field offset: 0x10
	[FieldOffset(Offset = "0x20")]
	[HideInInspector]
	[SerializeField]
	[Token(Token = "0x400001F")]
	private byte m_SerializedVersion; //Field offset: 0x20
	[FieldOffset(Offset = "0x21")]
	[SerializeField]
	[Token(Token = "0x4000020")]
	private bool m_OverrideArea; //Field offset: 0x21
	[FieldOffset(Offset = "0x24")]
	[SerializeField]
	[Token(Token = "0x4000021")]
	private int m_Area; //Field offset: 0x24
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	[Token(Token = "0x4000022")]
	private bool m_OverrideGenerateLinks; //Field offset: 0x28
	[FieldOffset(Offset = "0x29")]
	[SerializeField]
	[Token(Token = "0x4000023")]
	private bool m_GenerateLinks; //Field offset: 0x29
	[FieldOffset(Offset = "0x2A")]
	[SerializeField]
	[Token(Token = "0x4000024")]
	private bool m_IgnoreFromBuild; //Field offset: 0x2A
	[FieldOffset(Offset = "0x2B")]
	[SerializeField]
	[Token(Token = "0x4000025")]
	private bool m_ApplyToChildren; //Field offset: 0x2B
	[FieldOffset(Offset = "0x30")]
	[SerializeField]
	[Token(Token = "0x4000026")]
	private List<Int32> m_AffectedAgents; //Field offset: 0x30

	[Token(Token = "0x17000016")]
	public static List<NavMeshModifier> activeModifiers
	{
		[Address(RVA = "0x17A0BE4", Offset = "0x17A0BE4", Length = "0xBC")]
		[Token(Token = "0x600003F")]
		 get { } //Length: 188
	}

	[Token(Token = "0x17000015")]
	public bool applyToChildren
	{
		[Address(RVA = "0x17A0BD4", Offset = "0x17A0BD4", Length = "0x8")]
		[Token(Token = "0x600003D")]
		 get { } //Length: 8
		[Address(RVA = "0x17A0BDC", Offset = "0x17A0BDC", Length = "0x8")]
		[Token(Token = "0x600003E")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000011")]
	public int area
	{
		[Address(RVA = "0x17A0B94", Offset = "0x17A0B94", Length = "0x8")]
		[Token(Token = "0x6000035")]
		 get { } //Length: 8
		[Address(RVA = "0x17A0B9C", Offset = "0x17A0B9C", Length = "0x8")]
		[Token(Token = "0x6000036")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000013")]
	public bool generateLinks
	{
		[Address(RVA = "0x17A0BB4", Offset = "0x17A0BB4", Length = "0x8")]
		[Token(Token = "0x6000039")]
		 get { } //Length: 8
		[Address(RVA = "0x17A0BBC", Offset = "0x17A0BBC", Length = "0x8")]
		[Token(Token = "0x600003A")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000014")]
	public bool ignoreFromBuild
	{
		[Address(RVA = "0x17A0BC4", Offset = "0x17A0BC4", Length = "0x8")]
		[Token(Token = "0x600003B")]
		 get { } //Length: 8
		[Address(RVA = "0x17A0BCC", Offset = "0x17A0BCC", Length = "0x8")]
		[Token(Token = "0x600003C")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000010")]
	public bool overrideArea
	{
		[Address(RVA = "0x17A0B84", Offset = "0x17A0B84", Length = "0x8")]
		[Token(Token = "0x6000033")]
		 get { } //Length: 8
		[Address(RVA = "0x17A0B8C", Offset = "0x17A0B8C", Length = "0x8")]
		[Token(Token = "0x6000034")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000012")]
	public bool overrideGenerateLinks
	{
		[Address(RVA = "0x17A0BA4", Offset = "0x17A0BA4", Length = "0x8")]
		[Token(Token = "0x6000037")]
		 get { } //Length: 8
		[Address(RVA = "0x17A0BAC", Offset = "0x17A0BAC", Length = "0x8")]
		[Token(Token = "0x6000038")]
		 set { } //Length: 8
	}

	[Address(RVA = "0x17A1074", Offset = "0x17A1074", Length = "0xEC")]
	[Token(Token = "0x6000047")]
	private static NavMeshModifier() { }

	[Address(RVA = "0x17A0FB4", Offset = "0x17A0FB4", Length = "0xC0")]
	[Token(Token = "0x6000046")]
	public NavMeshModifier() { }

	[Address(RVA = "0x17A0EE8", Offset = "0x17A0EE8", Length = "0xCC")]
	[Token(Token = "0x6000045")]
	public bool AffectsAgentType(int agentTypeID) { }

	[Address(RVA = "0x17A0CA0", Offset = "0x17A0CA0", Length = "0xF0")]
	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType::BeforeSceneLoad (1))]
	[Token(Token = "0x6000040")]
	private static void ClearNavMeshModifiers() { }

	[Address(RVA = "0x17A0BE4", Offset = "0x17A0BE4", Length = "0xBC")]
	[Token(Token = "0x600003F")]
	public static List<NavMeshModifier> get_activeModifiers() { }

	[Address(RVA = "0x17A0BD4", Offset = "0x17A0BD4", Length = "0x8")]
	[Token(Token = "0x600003D")]
	public bool get_applyToChildren() { }

	[Address(RVA = "0x17A0B94", Offset = "0x17A0B94", Length = "0x8")]
	[Token(Token = "0x6000035")]
	public int get_area() { }

	[Address(RVA = "0x17A0BB4", Offset = "0x17A0BB4", Length = "0x8")]
	[Token(Token = "0x6000039")]
	public bool get_generateLinks() { }

	[Address(RVA = "0x17A0BC4", Offset = "0x17A0BC4", Length = "0x8")]
	[Token(Token = "0x600003B")]
	public bool get_ignoreFromBuild() { }

	[Address(RVA = "0x17A0B84", Offset = "0x17A0B84", Length = "0x8")]
	[Token(Token = "0x6000033")]
	public bool get_overrideArea() { }

	[Address(RVA = "0x17A0BA4", Offset = "0x17A0BA4", Length = "0x8")]
	[Token(Token = "0x6000037")]
	public bool get_overrideGenerateLinks() { }

	[Address(RVA = "0x17A0E3C", Offset = "0x17A0E3C", Length = "0x4")]
	[Token(Token = "0x6000042")]
	private void OnDisable() { }

	[Address(RVA = "0x17A0D90", Offset = "0x17A0D90", Length = "0x4")]
	[Token(Token = "0x6000041")]
	private void OnEnable() { }

	[Address(RVA = "0x17A0D94", Offset = "0x17A0D94", Length = "0xA8")]
	[Token(Token = "0x6000043")]
	private void RegisterModifier() { }

	[Address(RVA = "0x17A0BDC", Offset = "0x17A0BDC", Length = "0x8")]
	[Token(Token = "0x600003E")]
	public void set_applyToChildren(bool value) { }

	[Address(RVA = "0x17A0B9C", Offset = "0x17A0B9C", Length = "0x8")]
	[Token(Token = "0x6000036")]
	public void set_area(int value) { }

	[Address(RVA = "0x17A0BBC", Offset = "0x17A0BBC", Length = "0x8")]
	[Token(Token = "0x600003A")]
	public void set_generateLinks(bool value) { }

	[Address(RVA = "0x17A0BCC", Offset = "0x17A0BCC", Length = "0x8")]
	[Token(Token = "0x600003C")]
	public void set_ignoreFromBuild(bool value) { }

	[Address(RVA = "0x17A0B8C", Offset = "0x17A0B8C", Length = "0x8")]
	[Token(Token = "0x6000034")]
	public void set_overrideArea(bool value) { }

	[Address(RVA = "0x17A0BAC", Offset = "0x17A0BAC", Length = "0x8")]
	[Token(Token = "0x6000038")]
	public void set_overrideGenerateLinks(bool value) { }

	[Address(RVA = "0x17A0E40", Offset = "0x17A0E40", Length = "0xA8")]
	[Token(Token = "0x6000044")]
	private void UnregisterModifier() { }

}

