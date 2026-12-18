namespace UnityEngine.UIElements;

[AddComponentMenu("UI Toolkit/UI Document")]
[DefaultExecutionOrder(-100)]
[DisallowMultipleComponent]
[ExecuteAlways]
[HelpURL("UIE-get-started-with-runtime-ui")]
[Token(Token = "0x2000262")]
public sealed class UIDocument : MonoBehaviour
{
	[Token(Token = "0x2000263")]
	public enum WorldSpaceSizeMode
	{
		Dynamic = 0,
		Fixed = 1,
	}

	[Token(Token = "0x4000961")]
	internal const string k_RootStyleClassName = "unity-ui-document__root"; //Field offset: 0x0
	[Token(Token = "0x4000962")]
	internal const string k_VisualElementNameSuffix = "-container"; //Field offset: 0x0
	[Token(Token = "0x4000963")]
	private const int k_DefaultSortingOrder = 0; //Field offset: 0x0
	[Token(Token = "0x4000964")]
	private static int s_CurrentUIDocumentCounter; //Field offset: 0x0
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000965")]
	internal readonly int m_UIDocumentCreationIndex; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	[Token(Token = "0x4000966")]
	private PanelSettings m_PanelSettings; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000967")]
	private PanelSettings m_PreviousPanelSettings; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[SerializeField]
	[Token(Token = "0x4000968")]
	private UIDocument m_ParentUI; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000969")]
	private UIDocumentList m_ChildrenContent; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x400096A")]
	private List<UIDocument> m_ChildrenContentCopy; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[SerializeField]
	[Token(Token = "0x400096B")]
	private VisualTreeAsset sourceAsset; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x400096C")]
	private VisualElement m_RootVisualElement; //Field offset: 0x58
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x400096D")]
	private RuntimePanel m_RuntimePanel; //Field offset: 0x60
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x400096E")]
	private int m_FirstChildInsertIndex; //Field offset: 0x68
	[FieldOffset(Offset = "0x6C")]
	[SerializeField]
	[Token(Token = "0x400096F")]
	private float m_SortingOrder; //Field offset: 0x6C
	[FieldOffset(Offset = "0x70")]
	[SerializeField]
	[Token(Token = "0x4000970")]
	private WorldSpaceSizeMode m_WorldSpaceSizeMode; //Field offset: 0x70
	[FieldOffset(Offset = "0x74")]
	[SerializeField]
	[Token(Token = "0x4000971")]
	private float m_WorldSpaceWidth; //Field offset: 0x74
	[FieldOffset(Offset = "0x78")]
	[SerializeField]
	[Token(Token = "0x4000972")]
	private float m_WorldSpaceHeight; //Field offset: 0x78
	[FieldOffset(Offset = "0x7C")]
	[Token(Token = "0x4000973")]
	private bool m_RootHasWorldTransform; //Field offset: 0x7C

	[Token(Token = "0x17000321")]
	internal int firstChildInserIndex
	{
		[Address(RVA = "0x1C9B2E4", Offset = "0x1C9B2E4", Length = "0x8")]
		[Token(Token = "0x60010B9")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x1700031D")]
	public PanelSettings panelSettings
	{
		[Address(RVA = "0x1C9AB18", Offset = "0x1C9AB18", Length = "0x8")]
		[Token(Token = "0x60010B2")]
		 get { } //Length: 8
		[Address(RVA = "0x1C9AB20", Offset = "0x1C9AB20", Length = "0x308")]
		[Token(Token = "0x60010B3")]
		 set { } //Length: 776
	}

	[Token(Token = "0x1700031E")]
	public private UIDocument parentUI
	{
		[Address(RVA = "0x1C9AE28", Offset = "0x1C9AE28", Length = "0x8")]
		[Token(Token = "0x60010B4")]
		 get { } //Length: 8
		[Address(RVA = "0x1C9AE30", Offset = "0x1C9AE30", Length = "0x8")]
		[Token(Token = "0x60010B5")]
		private set { } //Length: 8
	}

	[Token(Token = "0x17000325")]
	private float pixelsPerUnit
	{
		[Address(RVA = "0x1C9C35C", Offset = "0x1C9C35C", Length = "0x18")]
		[Token(Token = "0x60010CA")]
		private get { } //Length: 24
	}

	[Token(Token = "0x17000320")]
	public VisualElement rootVisualElement
	{
		[Address(RVA = "0x1C9AB10", Offset = "0x1C9AB10", Length = "0x8")]
		[Token(Token = "0x60010B8")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000324")]
	public IRuntimePanel runtimePanel
	{
		[Address(RVA = "0x1C9B6A0", Offset = "0x1C9B6A0", Length = "0x18")]
		[Token(Token = "0x60010C2")]
		 get { } //Length: 24
	}

	[Token(Token = "0x17000323")]
	public float sortingOrder
	{
		[Address(RVA = "0x1C9B2F4", Offset = "0x1C9B2F4", Length = "0x8")]
		[Token(Token = "0x60010BB")]
		 get { } //Length: 8
		[Address(RVA = "0x1C9B2FC", Offset = "0x1C9B2FC", Length = "0x18")]
		[Token(Token = "0x60010BC")]
		 set { } //Length: 24
	}

	[Token(Token = "0x1700031F")]
	public VisualTreeAsset visualTreeAsset
	{
		[Address(RVA = "0x1C9AE38", Offset = "0x1C9AE38", Length = "0x8")]
		[Token(Token = "0x60010B6")]
		 get { } //Length: 8
		[Address(RVA = "0x1C9AE40", Offset = "0x1C9AE40", Length = "0x8")]
		[Token(Token = "0x60010B7")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000322")]
	internal WorldSpaceSizeMode worldSpaceSizeMode
	{
		[Address(RVA = "0x1C9B2EC", Offset = "0x1C9B2EC", Length = "0x8")]
		[Token(Token = "0x60010BA")]
		internal get { } //Length: 8
	}

	[Address(RVA = "0x1C9B3EC", Offset = "0x1C9B3EC", Length = "0x80")]
	[Token(Token = "0x60010BE")]
	private UIDocument() { }

	[Address(RVA = "0x1C9CC84", Offset = "0x1C9CC84", Length = "0x88")]
	[Token(Token = "0x60010D0")]
	private void AddChildAndInsertContentToVisualTree(UIDocument child) { }

	[Address(RVA = "0x1C9B7A4", Offset = "0x1C9B7A4", Length = "0x148")]
	[Token(Token = "0x60010C6")]
	private void AddOrRemoveRendererComponent() { }

	[Address(RVA = "0x1C9B318", Offset = "0x1C9B318", Length = "0xD4")]
	[Token(Token = "0x60010D5")]
	private void AddRootVisualElementToTree() { }

	[Address(RVA = "0x1C9B314", Offset = "0x1C9B314", Length = "0x4")]
	[Token(Token = "0x60010BD")]
	internal void ApplySortingOrder() { }

	[Address(RVA = "0x1C9B46C", Offset = "0x1C9B46C", Length = "0x4")]
	[Token(Token = "0x60010BF")]
	private void Awake() { }

	[Address(RVA = "0x1C9BFB8", Offset = "0x1C9BFB8", Length = "0x30C")]
	[Token(Token = "0x60010C9")]
	private void ClearTransform() { }

	[Address(RVA = "0x1C9C44C", Offset = "0x1C9C44C", Length = "0x3B4")]
	[Token(Token = "0x60010CB")]
	private void ComputeTransform(Transform transform, out Matrix4x4 matrix) { }

	[Address(RVA = "0x1C9CAA8", Offset = "0x1C9CAA8", Length = "0xD8")]
	[Token(Token = "0x60010CE")]
	private UIDocument FindUIDocumentParent() { }

	[Address(RVA = "0x1C9B2E4", Offset = "0x1C9B2E4", Length = "0x8")]
	[Token(Token = "0x60010B9")]
	internal int get_firstChildInserIndex() { }

	[Address(RVA = "0x1C9AB18", Offset = "0x1C9AB18", Length = "0x8")]
	[Token(Token = "0x60010B2")]
	public PanelSettings get_panelSettings() { }

	[Address(RVA = "0x1C9AE28", Offset = "0x1C9AE28", Length = "0x8")]
	[Token(Token = "0x60010B4")]
	public UIDocument get_parentUI() { }

	[Address(RVA = "0x1C9C35C", Offset = "0x1C9C35C", Length = "0x18")]
	[Token(Token = "0x60010CA")]
	private float get_pixelsPerUnit() { }

	[Address(RVA = "0x1C9AB10", Offset = "0x1C9AB10", Length = "0x8")]
	[Token(Token = "0x60010B8")]
	public VisualElement get_rootVisualElement() { }

	[Address(RVA = "0x1C9B6A0", Offset = "0x1C9B6A0", Length = "0x18")]
	[Token(Token = "0x60010C2")]
	public IRuntimePanel get_runtimePanel() { }

	[Address(RVA = "0x1C9B2F4", Offset = "0x1C9B2F4", Length = "0x8")]
	[Token(Token = "0x60010BB")]
	public float get_sortingOrder() { }

	[Address(RVA = "0x1C9AE38", Offset = "0x1C9AE38", Length = "0x8")]
	[Token(Token = "0x60010B6")]
	public VisualTreeAsset get_visualTreeAsset() { }

	[Address(RVA = "0x1C9B2EC", Offset = "0x1C9B2EC", Length = "0x8")]
	[Token(Token = "0x60010BA")]
	internal WorldSpaceSizeMode get_worldSpaceSizeMode() { }

	[Address(RVA = "0x1C9B6B8", Offset = "0x1C9B6B8", Length = "0xEC")]
	[Token(Token = "0x60010C3")]
	private void LateUpdate() { }

	[Address(RVA = "0x1C9D264", Offset = "0x1C9D264", Length = "0x84")]
	[Token(Token = "0x60010D7")]
	private void OnDisable() { }

	[Address(RVA = "0x1C9B500", Offset = "0x1C9B500", Length = "0x10C")]
	[Token(Token = "0x60010C0")]
	private void OnEnable() { }

	[Address(RVA = "0x1C9D2E8", Offset = "0x1C9D2E8", Length = "0x2B0")]
	[Token(Token = "0x60010D8")]
	private void OnTransformChildrenChanged() { }

	[Address(RVA = "0x1C9D63C", Offset = "0x1C9D63C", Length = "0x4")]
	[Token(Token = "0x60010D9")]
	private void OnTransformParentChanged() { }

	[Address(RVA = "0x1C9D598", Offset = "0x1C9D598", Length = "0xA4")]
	[Token(Token = "0x60010DA")]
	internal void ReactToHierarchyChanged() { }

	[Address(RVA = "0x1C9AE48", Offset = "0x1C9AE48", Length = "0x49C")]
	[Token(Token = "0x60010D2")]
	private void RecreateUI() { }

	[Address(RVA = "0x1C9CA98", Offset = "0x1C9CA98", Length = "0x10")]
	[Token(Token = "0x60010D1")]
	private void RemoveChild(UIDocument child) { }

	[Address(RVA = "0x1C9CD0C", Offset = "0x1C9CD0C", Length = "0xCC")]
	[Token(Token = "0x60010D6")]
	private void RemoveFromHierarchy() { }

	[Address(RVA = "0x1C9CB80", Offset = "0x1C9CB80", Length = "0x104")]
	[Token(Token = "0x60010CF")]
	internal void Reset() { }

	[Address(RVA = "0x1C9B60C", Offset = "0x1C9B60C", Length = "0x94")]
	[Token(Token = "0x60010C1")]
	private void ResolveRuntimePanel() { }

	[Address(RVA = "0x1C9C37C", Offset = "0x1C9C37C", Length = "0xD0")]
	[Token(Token = "0x60010C5")]
	private Bounds SanitizeRendererBounds(Bounds b) { }

	[Address(RVA = "0x1C9AB20", Offset = "0x1C9AB20", Length = "0x308")]
	[Token(Token = "0x60010B3")]
	public void set_panelSettings(PanelSettings value) { }

	[Address(RVA = "0x1C9AE30", Offset = "0x1C9AE30", Length = "0x8")]
	[Token(Token = "0x60010B5")]
	private void set_parentUI(UIDocument value) { }

	[Address(RVA = "0x1C9B2FC", Offset = "0x1C9B2FC", Length = "0x18")]
	[Token(Token = "0x60010BC")]
	public void set_sortingOrder(float value) { }

	[Address(RVA = "0x1C9AE40", Offset = "0x1C9AE40", Length = "0x8")]
	[Token(Token = "0x60010B7")]
	public void set_visualTreeAsset(VisualTreeAsset value) { }

	[Address(RVA = "0x1C9C808", Offset = "0x1C9C808", Length = "0x290")]
	[Token(Token = "0x60010CC")]
	private static void SetNoTransform(VisualElement visualElement) { }

	[Address(RVA = "0x1C9B8EC", Offset = "0x1C9B8EC", Length = "0x41C")]
	[Token(Token = "0x60010C8")]
	private void SetTransform() { }

	[Address(RVA = "0x1C9B470", Offset = "0x1C9B470", Length = "0x90")]
	[Token(Token = "0x60010CD")]
	private void SetupFromHierarchy() { }

	[Address(RVA = "0x1C9CDD8", Offset = "0x1C9CDD8", Length = "0xF4")]
	[Token(Token = "0x60010D3")]
	private void SetupRootClassList() { }

	[Address(RVA = "0x1C9C2C4", Offset = "0x1C9C2C4", Length = "0x98")]
	[Token(Token = "0x60010C7")]
	private void UpdateCutRenderChainFlag() { }

	[Address(RVA = "0x1C9BD08", Offset = "0x1C9BD08", Length = "0x2B0")]
	[Token(Token = "0x60010C4")]
	private void UpdateRenderer() { }

	[Address(RVA = "0x1C9CECC", Offset = "0x1C9CECC", Length = "0x398")]
	[Token(Token = "0x60010D4")]
	private void UpdateWorldSpaceSize() { }

}

