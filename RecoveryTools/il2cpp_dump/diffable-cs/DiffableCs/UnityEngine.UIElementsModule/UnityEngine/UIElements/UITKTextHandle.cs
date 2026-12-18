namespace UnityEngine.UIElements;

[Token(Token = "0x2000451")]
internal class UITKTextHandle : TextHandle
{
	[Token(Token = "0x4000E39")]
	private static TextLib s_TextLib; //Field offset: 0x0
	[Token(Token = "0x4000E40")]
	internal static readonly float k_MinPadding; //Field offset: 0x8
	[FieldOffset(Offset = "0xB0")]
	[Token(Token = "0x4000E36")]
	internal ATGTextEventHandler m_ATGTextEventHandler; //Field offset: 0xB0
	[FieldOffset(Offset = "0xB8")]
	[Token(Token = "0x4000E37")]
	private List<ValueTuple`3<Int32, TagType, String>> m_Links; //Field offset: 0xB8
	[FieldOffset(Offset = "0xC0")]
	[Token(Token = "0x4000E38")]
	internal Color atgHyperlinkColor; //Field offset: 0xC0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0xD0")]
	[Token(Token = "0x4000E3A")]
	private Vector2 <MeasuredSizes>k__BackingField; //Field offset: 0xD0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0xD8")]
	[Token(Token = "0x4000E3B")]
	private Vector2 <RoundedSizes>k__BackingField; //Field offset: 0xD8
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0xE0")]
	[Token(Token = "0x4000E3C")]
	private Vector2 <ATGMeasuredSizes>k__BackingField; //Field offset: 0xE0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0xE8")]
	[Token(Token = "0x4000E3D")]
	private Vector2 <ATGRoundedSizes>k__BackingField; //Field offset: 0xE8
	[FieldOffset(Offset = "0xF0")]
	[Token(Token = "0x4000E3E")]
	internal TextEventHandler m_TextEventHandler; //Field offset: 0xF0
	[FieldOffset(Offset = "0xF8")]
	[Token(Token = "0x4000E3F")]
	protected TextElement m_TextElement; //Field offset: 0xF8
	[FieldOffset(Offset = "0x100")]
	[Token(Token = "0x4000E41")]
	private bool wasAdvancedTextEnabledForElement; //Field offset: 0x100

	[Token(Token = "0x1700089B")]
	public Vector2 ATGMeasuredSizes
	{
		[Address(RVA = "0x1B91AA0", Offset = "0x1B91AA0", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6002012")]
		 get { } //Length: 8
		[Address(RVA = "0x1B91AA8", Offset = "0x1B91AA8", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6002013")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700089C")]
	public Vector2 ATGRoundedSizes
	{
		[Address(RVA = "0x1B91AB0", Offset = "0x1B91AB0", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6002014")]
		 get { } //Length: 8
		[Address(RVA = "0x1B91AB8", Offset = "0x1B91AB8", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6002015")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700089D")]
	public virtual bool IsPlaceholder
	{
		[Address(RVA = "0x1B92D2C", Offset = "0x1B92D2C", Length = "0x38")]
		[Token(Token = "0x6002023")]
		 get { } //Length: 56
	}

	[Token(Token = "0x17000897")]
	private List<ValueTuple`3<Int32, TagType, String>> Links
	{
		[Address(RVA = "0x1B90508", Offset = "0x1B90508", Length = "0x78")]
		[Token(Token = "0x6002001")]
		private get { } //Length: 120
	}

	[Token(Token = "0x17000899")]
	public Vector2 MeasuredSizes
	{
		[Address(RVA = "0x1B91A80", Offset = "0x1B91A80", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600200E")]
		 get { } //Length: 8
		[Address(RVA = "0x1B91A88", Offset = "0x1B91A88", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600200F")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700089A")]
	public Vector2 RoundedSizes
	{
		[Address(RVA = "0x1B91A90", Offset = "0x1B91A90", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6002010")]
		 get { } //Length: 8
		[Address(RVA = "0x1B91A98", Offset = "0x1B91A98", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6002011")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000898")]
	protected private TextLib textLib
	{
		[Address(RVA = "0x1B91874", Offset = "0x1B91874", Length = "0x64")]
		[Token(Token = "0x600200B")]
		private get { } //Length: 100
	}

	[Address(RVA = "0x1B92DB0", Offset = "0x1B92DB0", Length = "0x4C")]
	[Token(Token = "0x6002025")]
	private static UITKTextHandle() { }

	[Address(RVA = "0x1B919A0", Offset = "0x1B919A0", Length = "0xB0")]
	[Token(Token = "0x600200D")]
	public UITKTextHandle(TextElement te) { }

	[Address(RVA = "0x1B923D4", Offset = "0x1B923D4", Length = "0x80")]
	[Token(Token = "0x600201C")]
	public virtual void AddTextInfoToPermanentCache() { }

	[Address(RVA = "0x1B8F444", Offset = "0x1B8F444", Length = "0x190")]
	[Token(Token = "0x6002006")]
	internal ValueTuple<TagType, String> ATGFindIntersectingLink(Vector2 point) { }

	[Address(RVA = "0x1B90580", Offset = "0x1B90580", Length = "0x1A8")]
	[Token(Token = "0x6002002")]
	public void ComputeNativeTextSize(in RenderedText textToMeasure, float width, float height) { }

	[Address(RVA = "0x1B91CC0", Offset = "0x1B91CC0", Length = "0x3C")]
	[Token(Token = "0x6002017")]
	public void ComputeSettingsAndUpdate() { }

	[Address(RVA = "0x1B91AC0", Offset = "0x1B91AC0", Length = "0xF4")]
	[Token(Token = "0x6002016")]
	public Vector2 ComputeTextSize(in RenderedText textToMeasure, float width, float height) { }

	[Address(RVA = "0x1B90728", Offset = "0x1B90728", Length = "0x44C")]
	[Token(Token = "0x6002008")]
	internal bool ConvertUssToNativeTextGenerationSettings() { }

	[Address(RVA = "0x1B924F4", Offset = "0x1B924F4", Length = "0x500")]
	[Token(Token = "0x600201E")]
	internal override bool ConvertUssToTextGenerationSettings() { }

	[Address(RVA = "0x1B91AA0", Offset = "0x1B91AA0", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6002012")]
	public Vector2 get_ATGMeasuredSizes() { }

	[Address(RVA = "0x1B91AB0", Offset = "0x1B91AB0", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6002014")]
	public Vector2 get_ATGRoundedSizes() { }

	[Address(RVA = "0x1B92D2C", Offset = "0x1B92D2C", Length = "0x38")]
	[Token(Token = "0x6002023")]
	public virtual bool get_IsPlaceholder() { }

	[Address(RVA = "0x1B90508", Offset = "0x1B90508", Length = "0x78")]
	[Token(Token = "0x6002001")]
	private List<ValueTuple`3<Int32, TagType, String>> get_Links() { }

	[Address(RVA = "0x1B91A80", Offset = "0x1B91A80", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600200E")]
	public Vector2 get_MeasuredSizes() { }

	[Address(RVA = "0x1B91A90", Offset = "0x1B91A90", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6002010")]
	public Vector2 get_RoundedSizes() { }

	[Address(RVA = "0x1B91874", Offset = "0x1B91874", Length = "0x64")]
	[Token(Token = "0x600200B")]
	protected private TextLib get_textLib() { }

	[Address(RVA = "0x1B91598", Offset = "0x1B91598", Length = "0x214")]
	[Token(Token = "0x6002009")]
	private TextAsset GetICUAsset() { }

	[Address(RVA = "0x1B917AC", Offset = "0x1B917AC", Length = "0xC8")]
	[Token(Token = "0x600200A")]
	internal static TextAsset GetICUAssetStaticFalback() { }

	[Address(RVA = "0x1B92454", Offset = "0x1B92454", Length = "0xA0")]
	[Token(Token = "0x600201D")]
	private TextOverflowMode GetTextOverflowMode() { }

	[Address(RVA = "0x1B913B0", Offset = "0x1B913B0", Length = "0x1E8")]
	[Token(Token = "0x6002020")]
	internal float GetVertexPadding(FontAsset fontAsset) { }

	[Address(RVA = "0x1B91DC0", Offset = "0x1B91DC0", Length = "0x10")]
	[Token(Token = "0x6002018")]
	public void HandleATag() { }

	[Address(RVA = "0x1B91DE0", Offset = "0x1B91DE0", Length = "0x10")]
	[Token(Token = "0x600201A")]
	public void HandleLinkAndATagCallbacks() { }

	[Address(RVA = "0x1B91DD0", Offset = "0x1B91DD0", Length = "0x10")]
	[Token(Token = "0x6002019")]
	public void HandleLinkTag() { }

	[Address(RVA = "0x1B90E6C", Offset = "0x1B90E6C", Length = "0x224")]
	[Token(Token = "0x6002005")]
	private ValueTuple<Boolean, Boolean> hasLinkAndHyperlink() { }

	[Address(RVA = "0x1B918D8", Offset = "0x1B918D8", Length = "0xC8")]
	[Token(Token = "0x600200C")]
	protected private void InitTextLib() { }

	[Address(RVA = "0x1B92A38", Offset = "0x1B92A38", Length = "0x8")]
	[Token(Token = "0x6002021")]
	internal virtual bool IsAdvancedTextEnabledForElement() { }

	[Address(RVA = "0x1B92D64", Offset = "0x1B92D64", Length = "0x4C")]
	[Token(Token = "0x6002024")]
	public bool IsElided() { }

	[Address(RVA = "0x1B90DC0", Offset = "0x1B90DC0", Length = "0xAC")]
	[Token(Token = "0x6002004")]
	public void ProcessMeshInfos(NativeTextInfo textInfo) { }

	[Address(RVA = "0x1B92A40", Offset = "0x1B92A40", Length = "0x178")]
	[Token(Token = "0x6002022")]
	internal void ReleaseResourcesIfPossible() { }

	[Address(RVA = "0x1B91AA8", Offset = "0x1B91AA8", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6002013")]
	public void set_ATGMeasuredSizes(Vector2 value) { }

	[Address(RVA = "0x1B91AB8", Offset = "0x1B91AB8", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6002015")]
	public void set_ATGRoundedSizes(Vector2 value) { }

	[Address(RVA = "0x1B91A88", Offset = "0x1B91A88", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600200F")]
	public void set_MeasuredSizes(Vector2 value) { }

	[Address(RVA = "0x1B91A98", Offset = "0x1B91A98", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6002011")]
	public void set_RoundedSizes(Vector2 value) { }

	[Address(RVA = "0x1B9133C", Offset = "0x1B9133C", Length = "0x30")]
	[Token(Token = "0x600201F")]
	internal bool TextLibraryCanElide() { }

	[Address(RVA = "0x1B91090", Offset = "0x1B91090", Length = "0x70")]
	[Token(Token = "0x6002007")]
	internal void UpdateATGTextEventHandler() { }

	[Address(RVA = "0x1B91CFC", Offset = "0x1B91CFC", Length = "0xC4")]
	[Token(Token = "0x600201B")]
	public void UpdateMesh() { }

	[Address(RVA = "0x1B90B74", Offset = "0x1B90B74", Length = "0x24C")]
	[Token(Token = "0x6002003")]
	public ValueTuple<NativeTextInfo, Boolean> UpdateNative(bool generateNativeSettings = true) { }

}

