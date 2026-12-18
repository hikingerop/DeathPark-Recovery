namespace UnityEngine.UIElements;

[Token(Token = "0x20004D0")]
public struct CreationContext : IEquatable<CreationContext>
{
	[Token(Token = "0x20004D1")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	public struct AttributeOverrideRange
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000FC3")]
		internal readonly VisualTreeAsset sourceAsset; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000FC4")]
		internal readonly List<AttributeOverride> attributeOverrides; //Field offset: 0x8

		[Address(RVA = "0x1BB9C28", Offset = "0x1BB9C28", Length = "0x8")]
		[Token(Token = "0x6002365")]
		public AttributeOverrideRange(VisualTreeAsset sourceAsset, List<AttributeOverride> attributeOverrides) { }

	}

	[Token(Token = "0x20004D2")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	public struct SerializedDataOverrideRange
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000FC5")]
		internal readonly VisualTreeAsset sourceAsset; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000FC6")]
		internal readonly int templateId; //Field offset: 0x8
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000FC7")]
		internal readonly List<UxmlSerializedDataOverride> attributeOverrides; //Field offset: 0x10

		[Address(RVA = "0x1BB9C30", Offset = "0x1BB9C30", Length = "0x10")]
		[Token(Token = "0x6002366")]
		public SerializedDataOverrideRange(VisualTreeAsset sourceAsset, List<UxmlSerializedDataOverride> attributeOverrides, int templateId) { }

	}

	[Token(Token = "0x4000FBB")]
	public static readonly CreationContext Default; //Field offset: 0x0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000FBC")]
	private VisualElement <target>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x4000FBD")]
	private List<Int32> <veaIdsPath>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000FBE")]
	private VisualTreeAsset <visualTreeAsset>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000FBF")]
	private Dictionary<String, VisualElement> <slotInsertionPoints>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000FC0")]
	private List<AttributeOverrideRange> <attributeOverrides>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000FC1")]
	private List<SerializedDataOverrideRange> <serializedDataOverrides>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000FC2")]
	private List<String> <namesPath>k__BackingField; //Field offset: 0x30

	[Token(Token = "0x17000956")]
	internal List<AttributeOverrideRange> attributeOverrides
	{
		[Address(RVA = "0x1BB9514", Offset = "0x1BB9514", Length = "0x8")]
		[CompilerGenerated]
		[IsReadOnly]
		[Token(Token = "0x6002355")]
		internal get { } //Length: 8
		[Address(RVA = "0x1BB951C", Offset = "0x1BB951C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6002356")]
		private set { } //Length: 8
	}

	[Token(Token = "0x17000959")]
	internal bool hasOverrides
	{
		[Address(RVA = "0x1BB9544", Offset = "0x1BB9544", Length = "0xB0")]
		[Token(Token = "0x600235B")]
		internal get { } //Length: 176
	}

	[Token(Token = "0x17000958")]
	internal List<String> namesPath
	{
		[Address(RVA = "0x1BB9534", Offset = "0x1BB9534", Length = "0x8")]
		[CompilerGenerated]
		[IsReadOnly]
		[Token(Token = "0x6002359")]
		internal get { } //Length: 8
		[Address(RVA = "0x1BB953C", Offset = "0x1BB953C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600235A")]
		private set { } //Length: 8
	}

	[Token(Token = "0x17000957")]
	internal List<SerializedDataOverrideRange> serializedDataOverrides
	{
		[Address(RVA = "0x1BB9524", Offset = "0x1BB9524", Length = "0x8")]
		[CompilerGenerated]
		[IsReadOnly]
		[Token(Token = "0x6002357")]
		internal get { } //Length: 8
		[Address(RVA = "0x1BB952C", Offset = "0x1BB952C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6002358")]
		private set { } //Length: 8
	}

	[Token(Token = "0x17000955")]
	public private Dictionary<String, VisualElement> slotInsertionPoints
	{
		[Address(RVA = "0x1BB9504", Offset = "0x1BB9504", Length = "0x8")]
		[CompilerGenerated]
		[IsReadOnly]
		[Token(Token = "0x6002353")]
		 get { } //Length: 8
		[Address(RVA = "0x1BB950C", Offset = "0x1BB950C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6002354")]
		private set { } //Length: 8
	}

	[Token(Token = "0x17000952")]
	public private VisualElement target
	{
		[Address(RVA = "0x1BB94D4", Offset = "0x1BB94D4", Length = "0x8")]
		[CompilerGenerated]
		[IsReadOnly]
		[Token(Token = "0x600234D")]
		 get { } //Length: 8
		[Address(RVA = "0x1BB94DC", Offset = "0x1BB94DC", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600234E")]
		private set { } //Length: 8
	}

	[Token(Token = "0x17000953")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal List<Int32> veaIdsPath
	{
		[Address(RVA = "0x1BB94E4", Offset = "0x1BB94E4", Length = "0x8")]
		[CompilerGenerated]
		[IsReadOnly]
		[Token(Token = "0x600234F")]
		[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
		internal get { } //Length: 8
		[Address(RVA = "0x1BB94EC", Offset = "0x1BB94EC", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6002350")]
		private set { } //Length: 8
	}

	[Token(Token = "0x17000954")]
	public private VisualTreeAsset visualTreeAsset
	{
		[Address(RVA = "0x1BB94F4", Offset = "0x1BB94F4", Length = "0x8")]
		[CompilerGenerated]
		[IsReadOnly]
		[Token(Token = "0x6002351")]
		 get { } //Length: 8
		[Address(RVA = "0x1BB94FC", Offset = "0x1BB94FC", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6002352")]
		private set { } //Length: 8
	}

	[Address(RVA = "0x1BB9BD4", Offset = "0x1BB9BD4", Length = "0x54")]
	[Token(Token = "0x6002364")]
	private static CreationContext() { }

	[Address(RVA = "0x1BB97F0", Offset = "0x1BB97F0", Length = "0x9C")]
	[Token(Token = "0x6002360")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal CreationContext(Dictionary<String, VisualElement> slotInsertionPoints, List<AttributeOverrideRange> attributeOverrides, List<SerializedDataOverrideRange> serializedDataOverrides, VisualTreeAsset vta, VisualElement target, List<Int32> veaIdsPath, List<String> namesPath) { }

	[Address(RVA = "0x1BB9754", Offset = "0x1BB9754", Length = "0x9C")]
	[Token(Token = "0x600235F")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal CreationContext(Dictionary<String, VisualElement> slotInsertionPoints, List<AttributeOverrideRange> attributeOverrides, VisualTreeAsset vta, VisualElement target) { }

	[Address(RVA = "0x1BB9660", Offset = "0x1BB9660", Length = "0x80")]
	[Token(Token = "0x600235E")]
	internal CreationContext(Dictionary<String, VisualElement> slotInsertionPoints, VisualTreeAsset vta, VisualElement target) { }

	[Address(RVA = "0x1BB96E0", Offset = "0x1BB96E0", Length = "0x74")]
	[Token(Token = "0x600235D")]
	internal CreationContext(Dictionary<String, VisualElement> slotInsertionPoints, List<AttributeOverrideRange> attributeOverrides) { }

	[Address(RVA = "0x1BB95F4", Offset = "0x1BB95F4", Length = "0x6C")]
	[Token(Token = "0x600235C")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal CreationContext(VisualTreeAsset vta) { }

	[Address(RVA = "0x1BB9954", Offset = "0x1BB9954", Length = "0x158")]
	[Token(Token = "0x6002362")]
	public override bool Equals(CreationContext other) { }

	[Address(RVA = "0x1BB988C", Offset = "0x1BB988C", Length = "0xC8")]
	[Token(Token = "0x6002361")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x1BB9514", Offset = "0x1BB9514", Length = "0x8")]
	[CompilerGenerated]
	[IsReadOnly]
	[Token(Token = "0x6002355")]
	internal List<AttributeOverrideRange> get_attributeOverrides() { }

	[Address(RVA = "0x1BB9544", Offset = "0x1BB9544", Length = "0xB0")]
	[Token(Token = "0x600235B")]
	internal bool get_hasOverrides() { }

	[Address(RVA = "0x1BB9534", Offset = "0x1BB9534", Length = "0x8")]
	[CompilerGenerated]
	[IsReadOnly]
	[Token(Token = "0x6002359")]
	internal List<String> get_namesPath() { }

	[Address(RVA = "0x1BB9524", Offset = "0x1BB9524", Length = "0x8")]
	[CompilerGenerated]
	[IsReadOnly]
	[Token(Token = "0x6002357")]
	internal List<SerializedDataOverrideRange> get_serializedDataOverrides() { }

	[Address(RVA = "0x1BB9504", Offset = "0x1BB9504", Length = "0x8")]
	[CompilerGenerated]
	[IsReadOnly]
	[Token(Token = "0x6002353")]
	public Dictionary<String, VisualElement> get_slotInsertionPoints() { }

	[Address(RVA = "0x1BB94D4", Offset = "0x1BB94D4", Length = "0x8")]
	[CompilerGenerated]
	[IsReadOnly]
	[Token(Token = "0x600234D")]
	public VisualElement get_target() { }

	[Address(RVA = "0x1BB94E4", Offset = "0x1BB94E4", Length = "0x8")]
	[CompilerGenerated]
	[IsReadOnly]
	[Token(Token = "0x600234F")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal List<Int32> get_veaIdsPath() { }

	[Address(RVA = "0x1BB94F4", Offset = "0x1BB94F4", Length = "0x8")]
	[CompilerGenerated]
	[IsReadOnly]
	[Token(Token = "0x6002351")]
	public VisualTreeAsset get_visualTreeAsset() { }

	[Address(RVA = "0x1BB9AAC", Offset = "0x1BB9AAC", Length = "0x128")]
	[Token(Token = "0x6002363")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x1BB951C", Offset = "0x1BB951C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6002356")]
	private void set_attributeOverrides(List<AttributeOverrideRange> value) { }

	[Address(RVA = "0x1BB953C", Offset = "0x1BB953C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600235A")]
	private void set_namesPath(List<String> value) { }

	[Address(RVA = "0x1BB952C", Offset = "0x1BB952C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6002358")]
	private void set_serializedDataOverrides(List<SerializedDataOverrideRange> value) { }

	[Address(RVA = "0x1BB950C", Offset = "0x1BB950C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6002354")]
	private void set_slotInsertionPoints(Dictionary<String, VisualElement> value) { }

	[Address(RVA = "0x1BB94DC", Offset = "0x1BB94DC", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600234E")]
	private void set_target(VisualElement value) { }

	[Address(RVA = "0x1BB94EC", Offset = "0x1BB94EC", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6002350")]
	private void set_veaIdsPath(List<Int32> value) { }

	[Address(RVA = "0x1BB94FC", Offset = "0x1BB94FC", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6002352")]
	private void set_visualTreeAsset(VisualTreeAsset value) { }

}

