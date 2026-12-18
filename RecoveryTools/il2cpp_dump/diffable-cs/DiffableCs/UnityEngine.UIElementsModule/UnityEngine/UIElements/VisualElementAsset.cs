namespace UnityEngine.UIElements;

[Token(Token = "0x20004C3")]
[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
internal class VisualElementAsset : UxmlAsset, ISerializationCallbackReceiver
{
	[FieldOffset(Offset = "0x48")]
	[SerializeField]
	[Token(Token = "0x4000F7A")]
	private string m_Name; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[SerializeField]
	[Token(Token = "0x4000F7B")]
	private int m_RuleIndex; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[SerializeField]
	[Token(Token = "0x4000F7C")]
	private string m_Text; //Field offset: 0x58
	[FieldOffset(Offset = "0x60")]
	[SerializeField]
	[Token(Token = "0x4000F7D")]
	private PickingMode m_PickingMode; //Field offset: 0x60
	[FieldOffset(Offset = "0x68")]
	[SerializeField]
	[Token(Token = "0x4000F7E")]
	private String[] m_Classes; //Field offset: 0x68
	[FieldOffset(Offset = "0x70")]
	[SerializeField]
	[Token(Token = "0x4000F7F")]
	private List<String> m_StylesheetPaths; //Field offset: 0x70
	[FieldOffset(Offset = "0x78")]
	[SerializeField]
	[Token(Token = "0x4000F80")]
	private List<StyleSheet> m_Stylesheets; //Field offset: 0x78
	[FieldOffset(Offset = "0x80")]
	[SerializeReference]
	[Token(Token = "0x4000F81")]
	internal UxmlSerializedData m_SerializedData; //Field offset: 0x80
	[FieldOffset(Offset = "0x88")]
	[SerializeField]
	[Token(Token = "0x4000F82")]
	private bool m_SkipClone; //Field offset: 0x88

	[Token(Token = "0x17000936")]
	public String[] classes
	{
		[Address(RVA = "0x1BB1D48", Offset = "0x1BB1D48", Length = "0x8")]
		[Token(Token = "0x60022E3")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000938")]
	public bool hasStylesheetPaths
	{
		[Address(RVA = "0x1BB1DC8", Offset = "0x1BB1DC8", Length = "0x10")]
		[Token(Token = "0x60022E5")]
		 get { } //Length: 16
	}

	[Token(Token = "0x1700093A")]
	public bool hasStylesheets
	{
		[Address(RVA = "0x1BB1E50", Offset = "0x1BB1E50", Length = "0x10")]
		[Token(Token = "0x60022E7")]
		 get { } //Length: 16
	}

	[Token(Token = "0x17000935")]
	public int ruleIndex
	{
		[Address(RVA = "0x1BB1D40", Offset = "0x1BB1D40", Length = "0x8")]
		[Token(Token = "0x60022E2")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700093B")]
	public UxmlSerializedData serializedData
	{
		[Address(RVA = "0x1BB1E60", Offset = "0x1BB1E60", Length = "0x8")]
		[Token(Token = "0x60022E8")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700093C")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal bool skipClone
	{
		[Address(RVA = "0x1BB1E68", Offset = "0x1BB1E68", Length = "0x8")]
		[Token(Token = "0x60022E9")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x17000937")]
	public List<String> stylesheetPaths
	{
		[Address(RVA = "0x1BB1D50", Offset = "0x1BB1D50", Length = "0x78")]
		[Token(Token = "0x60022E4")]
		 get { } //Length: 120
	}

	[Token(Token = "0x17000939")]
	public List<StyleSheet> stylesheets
	{
		[Address(RVA = "0x1BB1DD8", Offset = "0x1BB1DD8", Length = "0x78")]
		[Token(Token = "0x60022E6")]
		 get { } //Length: 120
	}

	[Address(RVA = "0x1BB1D48", Offset = "0x1BB1D48", Length = "0x8")]
	[Token(Token = "0x60022E3")]
	public String[] get_classes() { }

	[Address(RVA = "0x1BB1DC8", Offset = "0x1BB1DC8", Length = "0x10")]
	[Token(Token = "0x60022E5")]
	public bool get_hasStylesheetPaths() { }

	[Address(RVA = "0x1BB1E50", Offset = "0x1BB1E50", Length = "0x10")]
	[Token(Token = "0x60022E7")]
	public bool get_hasStylesheets() { }

	[Address(RVA = "0x1BB1D40", Offset = "0x1BB1D40", Length = "0x8")]
	[Token(Token = "0x60022E2")]
	public int get_ruleIndex() { }

	[Address(RVA = "0x1BB1E60", Offset = "0x1BB1E60", Length = "0x8")]
	[Token(Token = "0x60022E8")]
	public UxmlSerializedData get_serializedData() { }

	[Address(RVA = "0x1BB1E68", Offset = "0x1BB1E68", Length = "0x8")]
	[Token(Token = "0x60022E9")]
	internal bool get_skipClone() { }

	[Address(RVA = "0x1BB1D50", Offset = "0x1BB1D50", Length = "0x78")]
	[Token(Token = "0x60022E4")]
	public List<String> get_stylesheetPaths() { }

	[Address(RVA = "0x1BB1DD8", Offset = "0x1BB1DD8", Length = "0x78")]
	[Token(Token = "0x60022E6")]
	public List<StyleSheet> get_stylesheets() { }

	[Address(RVA = "0x1BB1FFC", Offset = "0x1BB1FFC", Length = "0x130")]
	[Token(Token = "0x60022EC")]
	private static bool IdsPathMatchesAttributeOverrideIdsPath(List<Int32> idsPath, List<Int32> attributeOverrideIdsPath, int templateId) { }

	[Address(RVA = "0x1BAC118", Offset = "0x1BAC118", Length = "0x5BC")]
	[Token(Token = "0x60022ED")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal override VisualElement Instantiate(CreationContext cc) { }

	[Address(RVA = "0x1BB1E74", Offset = "0x1BB1E74", Length = "0x188")]
	[Token(Token = "0x60022EB")]
	public override void OnAfterDeserialize() { }

	[Address(RVA = "0x1BB1E70", Offset = "0x1BB1E70", Length = "0x4")]
	[Token(Token = "0x60022EA")]
	public override void OnBeforeSerialize() { }

	[Address(RVA = "0x1BB212C", Offset = "0x1BB212C", Length = "0x88")]
	[Token(Token = "0x60022EE")]
	public virtual string ToString() { }

}

