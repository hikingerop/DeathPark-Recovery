namespace UnityEngine.UIElements;

[Token(Token = "0x200048C")]
[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
internal class TemplateAsset : VisualElementAsset
{
	[Token(Token = "0x200048D")]
	internal struct AttributeOverride
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000F2E")]
		public string m_ElementName; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000F2F")]
		public String[] m_NamesPath; //Field offset: 0x8
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000F30")]
		public string m_AttributeName; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000F31")]
		public string m_Value; //Field offset: 0x18

		[Address(RVA = "0x1BAD028", Offset = "0x1BAD028", Length = "0x32C")]
		[Token(Token = "0x6002240")]
		public bool NamesPathMatchesElementNamesPath(IList<String> elementNamesPath) { }

	}

	[Token(Token = "0x200048E")]
	internal struct UxmlSerializedDataOverride
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000F32")]
		public int m_ElementId; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000F33")]
		public List<Int32> m_ElementIdsPath; //Field offset: 0x8
		[FieldOffset(Offset = "0x10")]
		[SerializeReference]
		[Token(Token = "0x4000F34")]
		public UxmlSerializedData m_SerializedData; //Field offset: 0x10

	}

	[FieldOffset(Offset = "0x90")]
	[SerializeField]
	[Token(Token = "0x4000F2A")]
	private string m_TemplateAlias; //Field offset: 0x90
	[FieldOffset(Offset = "0x98")]
	[SerializeField]
	[Token(Token = "0x4000F2B")]
	private List<AttributeOverride> m_AttributeOverrides; //Field offset: 0x98
	[FieldOffset(Offset = "0xA0")]
	[SerializeField]
	[Token(Token = "0x4000F2C")]
	private List<UxmlSerializedDataOverride> m_SerializedDataOverride; //Field offset: 0xA0
	[FieldOffset(Offset = "0xA8")]
	[SerializeField]
	[Token(Token = "0x4000F2D")]
	private List<SlotUsageEntry> m_SlotUsages; //Field offset: 0xA8

	[Token(Token = "0x1700091B")]
	public List<AttributeOverride> attributeOverrides
	{
		[Address(RVA = "0x1BABA58", Offset = "0x1BABA58", Length = "0x8")]
		[Token(Token = "0x600223C")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700091C")]
	public List<UxmlSerializedDataOverride> serializedDataOverrides
	{
		[Address(RVA = "0x1BABA60", Offset = "0x1BABA60", Length = "0x8")]
		[Token(Token = "0x600223D")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700091D")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal List<SlotUsageEntry> slotUsages
	{
		[Address(RVA = "0x1BAD020", Offset = "0x1BAD020", Length = "0x8")]
		[Token(Token = "0x600223F")]
		[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
		internal get { } //Length: 8
	}

	[Address(RVA = "0x1BABA58", Offset = "0x1BABA58", Length = "0x8")]
	[Token(Token = "0x600223C")]
	public List<AttributeOverride> get_attributeOverrides() { }

	[Address(RVA = "0x1BABA60", Offset = "0x1BABA60", Length = "0x8")]
	[Token(Token = "0x600223D")]
	public List<UxmlSerializedDataOverride> get_serializedDataOverrides() { }

	[Address(RVA = "0x1BAD020", Offset = "0x1BAD020", Length = "0x8")]
	[Token(Token = "0x600223F")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal List<SlotUsageEntry> get_slotUsages() { }

	[Address(RVA = "0x1BABA68", Offset = "0x1BABA68", Length = "0x6B0")]
	[Token(Token = "0x600223E")]
	internal virtual VisualElement Instantiate(CreationContext cc) { }

}

