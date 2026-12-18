namespace UnityEngine.UIElements;

[HelpURL("UIE-USS")]
[Token(Token = "0x200043D")]
public class StyleSheet : ScriptableObject
{
	[Token(Token = "0x200043E")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	public struct ImportStruct
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000DE5")]
		public StyleSheet styleSheet; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000DE6")]
		public String[] mediaQueries; //Field offset: 0x8

	}

	[Token(Token = "0x200043F")]
	public enum OrderedSelectorType
	{
		None = -1,
		Name = 0,
		Type = 1,
		Class = 2,
		Length = 3,
	}

	[Token(Token = "0x4000DE4")]
	private static string kCustomPropertyMarker; //Field offset: 0x0
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	[Token(Token = "0x4000DD2")]
	private bool m_ImportedWithErrors; //Field offset: 0x18
	[FieldOffset(Offset = "0x19")]
	[SerializeField]
	[Token(Token = "0x4000DD3")]
	private bool m_ImportedWithWarnings; //Field offset: 0x19
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	[Token(Token = "0x4000DD4")]
	private StyleRule[] m_Rules; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	[Token(Token = "0x4000DD5")]
	private StyleComplexSelector[] m_ComplexSelectors; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[SerializeField]
	[Token(Token = "0x4000DD6")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal Single[] floats; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[SerializeField]
	[Token(Token = "0x4000DD7")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal Dimension[] dimensions; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[SerializeField]
	[Token(Token = "0x4000DD8")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal Color[] colors; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[SerializeField]
	[Token(Token = "0x4000DD9")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal String[] strings; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[SerializeField]
	[Token(Token = "0x4000DDA")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal Object[] assets; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[SerializeField]
	[Token(Token = "0x4000DDB")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal ImportStruct[] imports; //Field offset: 0x58
	[FieldOffset(Offset = "0x60")]
	[SerializeField]
	[Token(Token = "0x4000DDC")]
	private List<StyleSheet> m_FlattenedImportedStyleSheets; //Field offset: 0x60
	[FieldOffset(Offset = "0x68")]
	[SerializeField]
	[Token(Token = "0x4000DDD")]
	private int m_ContentHash; //Field offset: 0x68
	[FieldOffset(Offset = "0x70")]
	[SerializeField]
	[Token(Token = "0x4000DDE")]
	internal ScalableImage[] scalableImages; //Field offset: 0x70
	[FieldOffset(Offset = "0x78")]
	[Token(Token = "0x4000DDF")]
	internal Dictionary<String, StyleComplexSelector>[] tables; //Field offset: 0x78
	[FieldOffset(Offset = "0x80")]
	[Token(Token = "0x4000DE0")]
	internal int nonEmptyTablesMask; //Field offset: 0x80
	[FieldOffset(Offset = "0x88")]
	[Token(Token = "0x4000DE1")]
	internal StyleComplexSelector firstRootSelector; //Field offset: 0x88
	[FieldOffset(Offset = "0x90")]
	[Token(Token = "0x4000DE2")]
	internal StyleComplexSelector firstWildCardSelector; //Field offset: 0x90
	[FieldOffset(Offset = "0x98")]
	[Token(Token = "0x4000DE3")]
	private bool m_IsDefaultStyleSheet; //Field offset: 0x98

	[Token(Token = "0x17000889")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal StyleComplexSelector[] complexSelectors
	{
		[Address(RVA = "0x1B8BED0", Offset = "0x1B8BED0", Length = "0x8")]
		[Token(Token = "0x6001F99")]
		internal get { } //Length: 8
		[Address(RVA = "0x1B8BED8", Offset = "0x1B8BED8", Length = "0x8")]
		[Token(Token = "0x6001F9A")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x1700088B")]
	public int contentHash
	{
		[Address(RVA = "0x1B8BEE8", Offset = "0x1B8BEE8", Length = "0x8")]
		[Token(Token = "0x6001F9C")]
		 get { } //Length: 8
		[Address(RVA = "0x1B8BEF0", Offset = "0x1B8BEF0", Length = "0x8")]
		[Token(Token = "0x6001F9D")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700088A")]
	internal List<StyleSheet> flattenedRecursiveImports
	{
		[Address(RVA = "0x1B8BEE0", Offset = "0x1B8BEE0", Length = "0x8")]
		[Token(Token = "0x6001F9B")]
		[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
		internal get { } //Length: 8
	}

	[Token(Token = "0x17000886")]
	public internal bool importedWithErrors
	{
		[Address(RVA = "0x1B8B874", Offset = "0x1B8B874", Length = "0x8")]
		[Token(Token = "0x6001F93")]
		 get { } //Length: 8
		[Address(RVA = "0x1B8B87C", Offset = "0x1B8B87C", Length = "0x8")]
		[Token(Token = "0x6001F94")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x17000887")]
	public internal bool importedWithWarnings
	{
		[Address(RVA = "0x1B8B884", Offset = "0x1B8B884", Length = "0x8")]
		[Token(Token = "0x6001F95")]
		 get { } //Length: 8
		[Address(RVA = "0x1B8B88C", Offset = "0x1B8B88C", Length = "0x8")]
		[Token(Token = "0x6001F96")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x1700088C")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal bool isDefaultStyleSheet
	{
		[Address(RVA = "0x1B8BEF8", Offset = "0x1B8BEF8", Length = "0x8")]
		[Token(Token = "0x6001F9E")]
		internal get { } //Length: 8
		[Address(RVA = "0x1B8BF00", Offset = "0x1B8BF00", Length = "0x1B8")]
		[Token(Token = "0x6001F9F")]
		internal set { } //Length: 440
	}

	[Token(Token = "0x17000888")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal StyleRule[] rules
	{
		[Address(RVA = "0x1B8B894", Offset = "0x1B8B894", Length = "0x8")]
		[Token(Token = "0x6001F97")]
		internal get { } //Length: 8
		[Address(RVA = "0x1B8B89C", Offset = "0x1B8B89C", Length = "0x8")]
		[Token(Token = "0x6001F98")]
		internal set { } //Length: 8
	}

	[Address(RVA = "0x1B8CE84", Offset = "0x1B8CE84", Length = "0x60")]
	[Token(Token = "0x6001FBD")]
	private static StyleSheet() { }

	[Address(RVA = "0x1B8CE7C", Offset = "0x1B8CE7C", Length = "0x8")]
	[Token(Token = "0x6001FBC")]
	public StyleSheet() { }

	[Address(RVA = "0xF53C74", Offset = "0xF53C74", Length = "0x2B8")]
	[Token(Token = "0x6001FA1")]
	private T CheckAccess(T[] list, StyleValueType type, StyleValueHandle handle) { }

	[Address(RVA = "0x1B8C238", Offset = "0x1B8C238", Length = "0xC4")]
	[Token(Token = "0x6001FBB")]
	private static bool CustomStartsWith(string originalString, string pattern) { }

	[Address(RVA = "0x1B8C138", Offset = "0x1B8C138", Length = "0x100")]
	[Token(Token = "0x6001FA4")]
	private void FlattenImportedStyleSheetsRecursive(StyleSheet sheet) { }

	[Address(RVA = "0x1B8C0BC", Offset = "0x1B8C0BC", Length = "0x7C")]
	[Token(Token = "0x6001FA3")]
	internal void FlattenImportedStyleSheetsRecursive() { }

	[Address(RVA = "0x1B8BED0", Offset = "0x1B8BED0", Length = "0x8")]
	[Token(Token = "0x6001F99")]
	internal StyleComplexSelector[] get_complexSelectors() { }

	[Address(RVA = "0x1B8BEE8", Offset = "0x1B8BEE8", Length = "0x8")]
	[Token(Token = "0x6001F9C")]
	public int get_contentHash() { }

	[Address(RVA = "0x1B8BEE0", Offset = "0x1B8BEE0", Length = "0x8")]
	[Token(Token = "0x6001F9B")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal List<StyleSheet> get_flattenedRecursiveImports() { }

	[Address(RVA = "0x1B8B874", Offset = "0x1B8B874", Length = "0x8")]
	[Token(Token = "0x6001F93")]
	public bool get_importedWithErrors() { }

	[Address(RVA = "0x1B8B884", Offset = "0x1B8B884", Length = "0x8")]
	[Token(Token = "0x6001F95")]
	public bool get_importedWithWarnings() { }

	[Address(RVA = "0x1B8BEF8", Offset = "0x1B8BEF8", Length = "0x8")]
	[Token(Token = "0x6001F9E")]
	internal bool get_isDefaultStyleSheet() { }

	[Address(RVA = "0x1B8B894", Offset = "0x1B8B894", Length = "0x8")]
	[Token(Token = "0x6001F97")]
	internal StyleRule[] get_rules() { }

	[Address(RVA = "0x1B8C0B8", Offset = "0x1B8C0B8", Length = "0x4")]
	[Token(Token = "0x6001FA2")]
	internal override void OnEnable() { }

	[Address(RVA = "0x1B8CA48", Offset = "0x1B8CA48", Length = "0x6C")]
	[Token(Token = "0x6001FB5")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal object ReadAssetReference(StyleValueHandle handle) { }

	[Address(RVA = "0x1B8C618", Offset = "0x1B8C618", Length = "0x78")]
	[Token(Token = "0x6001FAB")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal Color ReadColor(StyleValueHandle handle) { }

	[Address(RVA = "0x1B8C478", Offset = "0x1B8C478", Length = "0xC0")]
	[Token(Token = "0x6001FA9")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal Dimension ReadDimension(StyleValueHandle handle) { }

	[Address(RVA = "0x1B8C7CC", Offset = "0x1B8C7CC", Length = "0x6C")]
	[Token(Token = "0x6001FAF")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal string ReadEnum(StyleValueHandle handle) { }

	[Address(RVA = "0x1B8C304", Offset = "0x1B8C304", Length = "0xAC")]
	[Token(Token = "0x6001FA7")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal float ReadFloat(StyleValueHandle handle) { }

	[Address(RVA = "0x1B8CB88", Offset = "0x1B8CB88", Length = "0x8")]
	[Token(Token = "0x6001FB8")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal StyleValueFunction ReadFunction(StyleValueHandle handle) { }

	[Address(RVA = "0x1B8CB90", Offset = "0x1B8CB90", Length = "0x188")]
	[Token(Token = "0x6001FB9")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal string ReadFunctionName(StyleValueHandle handle) { }

	[Address(RVA = "0x1B8C2FC", Offset = "0x1B8C2FC", Length = "0x8")]
	[Token(Token = "0x6001FA6")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal StyleValueKeyword ReadKeyword(StyleValueHandle handle) { }

	[Address(RVA = "0x1B8CAB4", Offset = "0x1B8CAB4", Length = "0x6C")]
	[Token(Token = "0x6001FB6")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal string ReadMissingAssetReferenceUrl(StyleValueHandle handle) { }

	[Address(RVA = "0x1B8C974", Offset = "0x1B8C974", Length = "0x6C")]
	[Token(Token = "0x6001FB3")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal string ReadResourcePath(StyleValueHandle handle) { }

	[Address(RVA = "0x1B8CE08", Offset = "0x1B8CE08", Length = "0x74")]
	[Token(Token = "0x6001FBA")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal ScalableImage ReadScalableImage(StyleValueHandle handle) { }

	[Address(RVA = "0x1B8C6F8", Offset = "0x1B8C6F8", Length = "0x6C")]
	[Token(Token = "0x6001FAD")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal string ReadString(StyleValueHandle handle) { }

	[Address(RVA = "0x1B8C8A0", Offset = "0x1B8C8A0", Length = "0x6C")]
	[Token(Token = "0x6001FB1")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal string ReadVariable(StyleValueHandle handle) { }

	[Address(RVA = "0x1B8BED8", Offset = "0x1B8BED8", Length = "0x8")]
	[Token(Token = "0x6001F9A")]
	internal void set_complexSelectors(StyleComplexSelector[] value) { }

	[Address(RVA = "0x1B8BEF0", Offset = "0x1B8BEF0", Length = "0x8")]
	[Token(Token = "0x6001F9D")]
	public void set_contentHash(int value) { }

	[Address(RVA = "0x1B8B87C", Offset = "0x1B8B87C", Length = "0x8")]
	[Token(Token = "0x6001F94")]
	internal void set_importedWithErrors(bool value) { }

	[Address(RVA = "0x1B8B88C", Offset = "0x1B8B88C", Length = "0x8")]
	[Token(Token = "0x6001F96")]
	internal void set_importedWithWarnings(bool value) { }

	[Address(RVA = "0x1B8BF00", Offset = "0x1B8BF00", Length = "0x1B8")]
	[Token(Token = "0x6001F9F")]
	internal void set_isDefaultStyleSheet(bool value) { }

	[Address(RVA = "0x1B8B89C", Offset = "0x1B8B89C", Length = "0x8")]
	[Token(Token = "0x6001F98")]
	internal void set_rules(StyleRule[] value) { }

	[Address(RVA = "0x1B8B8A4", Offset = "0x1B8B8A4", Length = "0x62C")]
	[Token(Token = "0x6001FA5")]
	private void SetupReferences() { }

	[Address(RVA = "0xF53F2C", Offset = "0xF53F2C", Length = "0x204")]
	[Token(Token = "0x6001FA0")]
	private bool TryCheckAccess(T[] list, StyleValueType type, StyleValueHandle handle, out T value) { }

	[Address(RVA = "0x1B8CB20", Offset = "0x1B8CB20", Length = "0x68")]
	[Token(Token = "0x6001FB7")]
	internal bool TryReadAssetReference(StyleValueHandle handle, out object value) { }

	[Address(RVA = "0x1B8C690", Offset = "0x1B8C690", Length = "0x68")]
	[Token(Token = "0x6001FAC")]
	internal bool TryReadColor(StyleValueHandle handle, out Color value) { }

	[Address(RVA = "0x1B8C538", Offset = "0x1B8C538", Length = "0xE0")]
	[Token(Token = "0x6001FAA")]
	internal bool TryReadDimension(StyleValueHandle handle, out Dimension value) { }

	[Address(RVA = "0x1B8C838", Offset = "0x1B8C838", Length = "0x68")]
	[Token(Token = "0x6001FB0")]
	internal bool TryReadEnum(StyleValueHandle handle, out string value) { }

	[Address(RVA = "0x1B8C3B8", Offset = "0x1B8C3B8", Length = "0xC0")]
	[Token(Token = "0x6001FA8")]
	internal bool TryReadFloat(StyleValueHandle handle, out float value) { }

	[Address(RVA = "0x1B8C9E0", Offset = "0x1B8C9E0", Length = "0x68")]
	[Token(Token = "0x6001FB4")]
	internal bool TryReadResourcePath(StyleValueHandle handle, out string value) { }

	[Address(RVA = "0x1B8C764", Offset = "0x1B8C764", Length = "0x68")]
	[Token(Token = "0x6001FAE")]
	internal bool TryReadString(StyleValueHandle handle, out string value) { }

	[Address(RVA = "0x1B8C90C", Offset = "0x1B8C90C", Length = "0x68")]
	[Token(Token = "0x6001FB2")]
	internal bool TryReadVariable(StyleValueHandle handle, out string value) { }

}

