namespace UnityEngine.UIElements;

[HelpURL("UIE-VisualTree-landing")]
[Token(Token = "0x20004C5")]
public class VisualTreeAsset : ScriptableObject
{
	[CompilerGenerated]
	[Token(Token = "0x20004CC")]
	private sealed class <>c__DisplayClass76_0
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000FA5")]
		public VisualElementAsset childVea; //Field offset: 0x10

		[Address(RVA = "0x1BB83A8", Offset = "0x1BB83A8", Length = "0x8")]
		[Token(Token = "0x6002337")]
		public <>c__DisplayClass76_0() { }

		[Address(RVA = "0x1BB83B0", Offset = "0x1BB83B0", Length = "0x20")]
		[Token(Token = "0x6002338")]
		internal bool <CloneSetupRecursively>b__0(SlotUsageEntry u) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x20004CD")]
	private struct <>c__DisplayClass82_0
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000FA6")]
		public VisualElementAsset asset; //Field offset: 0x0

	}

	[CompilerGenerated]
	[Token(Token = "0x20004CE")]
	private sealed class <get_stylesheets>d__31 : IEnumerable<StyleSheet>, IEnumerable, IEnumerator<StyleSheet>, IEnumerator, IDisposable
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000FA7")]
		private int <>1__state; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000FA8")]
		private StyleSheet <>2__current; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000FA9")]
		private int <>l__initialThreadId; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000FAA")]
		public VisualTreeAsset <>4__this; //Field offset: 0x28
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4000FAB")]
		private HashSet<StyleSheet> <sent>5__1; //Field offset: 0x30
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x4000FAC")]
		private Enumerator<VisualElementAsset> <>s__2; //Field offset: 0x38
		[FieldOffset(Offset = "0x50")]
		[Token(Token = "0x4000FAD")]
		private VisualElementAsset <vea>5__3; //Field offset: 0x50
		[FieldOffset(Offset = "0x58")]
		[Token(Token = "0x4000FAE")]
		private Enumerator<StyleSheet> <>s__4; //Field offset: 0x58
		[FieldOffset(Offset = "0x70")]
		[Token(Token = "0x4000FAF")]
		private StyleSheet <stylesheet>5__5; //Field offset: 0x70
		[FieldOffset(Offset = "0x78")]
		[Token(Token = "0x4000FB0")]
		private Enumerator<String> <>s__6; //Field offset: 0x78
		[FieldOffset(Offset = "0x90")]
		[Token(Token = "0x4000FB1")]
		private string <stylesheetPath>5__7; //Field offset: 0x90
		[FieldOffset(Offset = "0x98")]
		[Token(Token = "0x4000FB2")]
		private StyleSheet <stylesheet>5__8; //Field offset: 0x98

		[Token(Token = "0x1700094E")]
		private override StyleSheet System.Collections.Generic.IEnumerator<UnityEngine.UIElements.StyleSheet>.Current
		{
			[Address(RVA = "0x1BB8D24", Offset = "0x1BB8D24", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x600233F")]
			private get { } //Length: 8
		}

		[Token(Token = "0x1700094F")]
		private override object System.Collections.IEnumerator.Current
		{
			[Address(RVA = "0x1BB8D64", Offset = "0x1BB8D64", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x6002341")]
			private get { } //Length: 8
		}

		[Address(RVA = "0x1BB83D0", Offset = "0x1BB83D0", Length = "0x34")]
		[DebuggerHidden]
		[Token(Token = "0x6002339")]
		public <get_stylesheets>d__31(int <>1__state) { }

		[Address(RVA = "0x1BB8CD4", Offset = "0x1BB8CD4", Length = "0x50")]
		[Token(Token = "0x600233C")]
		private void <>m__Finally1() { }

		[Address(RVA = "0x1BB8C34", Offset = "0x1BB8C34", Length = "0x50")]
		[Token(Token = "0x600233D")]
		private void <>m__Finally2() { }

		[Address(RVA = "0x1BB8C84", Offset = "0x1BB8C84", Length = "0x50")]
		[Token(Token = "0x600233E")]
		private void <>m__Finally3() { }

		[Address(RVA = "0x1BB84DC", Offset = "0x1BB84DC", Length = "0x758")]
		[Token(Token = "0x600233B")]
		private override bool MoveNext() { }

		[Address(RVA = "0x1BB8D6C", Offset = "0x1BB8D6C", Length = "0x9C")]
		[DebuggerHidden]
		[Token(Token = "0x6002342")]
		private override IEnumerator<StyleSheet> System.Collections.Generic.IEnumerable<UnityEngine.UIElements.StyleSheet>.GetEnumerator() { }

		[Address(RVA = "0x1BB8D24", Offset = "0x1BB8D24", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x600233F")]
		private override StyleSheet System.Collections.Generic.IEnumerator<UnityEngine.UIElements.StyleSheet>.get_Current() { }

		[Address(RVA = "0x1BB8E08", Offset = "0x1BB8E08", Length = "0x4")]
		[DebuggerHidden]
		[Token(Token = "0x6002343")]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[Address(RVA = "0x1BB8D64", Offset = "0x1BB8D64", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x6002341")]
		private override object System.Collections.IEnumerator.get_Current() { }

		[Address(RVA = "0x1BB8D2C", Offset = "0x1BB8D2C", Length = "0x38")]
		[DebuggerHidden]
		[Token(Token = "0x6002340")]
		private override void System.Collections.IEnumerator.Reset() { }

		[Address(RVA = "0x1BB8404", Offset = "0x1BB8404", Length = "0xD8")]
		[DebuggerHidden]
		[Token(Token = "0x600233A")]
		private override void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	[Token(Token = "0x20004CF")]
	private sealed class <get_templateDependencies>d__27 : IEnumerable<VisualTreeAsset>, IEnumerable, IEnumerator<VisualTreeAsset>, IEnumerator, IDisposable
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000FB3")]
		private int <>1__state; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000FB4")]
		private VisualTreeAsset <>2__current; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000FB5")]
		private int <>l__initialThreadId; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000FB6")]
		public VisualTreeAsset <>4__this; //Field offset: 0x28
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4000FB7")]
		private HashSet<VisualTreeAsset> <sent>5__1; //Field offset: 0x30
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x4000FB8")]
		private Enumerator<UsingEntry> <>s__2; //Field offset: 0x38
		[FieldOffset(Offset = "0x60")]
		[Token(Token = "0x4000FB9")]
		private UsingEntry <entry>5__3; //Field offset: 0x60
		[FieldOffset(Offset = "0x78")]
		[Token(Token = "0x4000FBA")]
		private VisualTreeAsset <vta>5__4; //Field offset: 0x78

		[Token(Token = "0x17000950")]
		private override VisualTreeAsset System.Collections.Generic.IEnumerator<UnityEngine.UIElements.VisualTreeAsset>.Current
		{
			[Address(RVA = "0x1BB93EC", Offset = "0x1BB93EC", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x6002348")]
			private get { } //Length: 8
		}

		[Token(Token = "0x17000951")]
		private override object System.Collections.IEnumerator.Current
		{
			[Address(RVA = "0x1BB942C", Offset = "0x1BB942C", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x600234A")]
			private get { } //Length: 8
		}

		[Address(RVA = "0x1BB8E0C", Offset = "0x1BB8E0C", Length = "0x34")]
		[DebuggerHidden]
		[Token(Token = "0x6002344")]
		public <get_templateDependencies>d__27(int <>1__state) { }

		[Address(RVA = "0x1BB939C", Offset = "0x1BB939C", Length = "0x50")]
		[Token(Token = "0x6002347")]
		private void <>m__Finally1() { }

		[Address(RVA = "0x1BB8E6C", Offset = "0x1BB8E6C", Length = "0x530")]
		[Token(Token = "0x6002346")]
		private override bool MoveNext() { }

		[Address(RVA = "0x1BB9434", Offset = "0x1BB9434", Length = "0x9C")]
		[DebuggerHidden]
		[Token(Token = "0x600234B")]
		private override IEnumerator<VisualTreeAsset> System.Collections.Generic.IEnumerable<UnityEngine.UIElements.VisualTreeAsset>.GetEnumerator() { }

		[Address(RVA = "0x1BB93EC", Offset = "0x1BB93EC", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x6002348")]
		private override VisualTreeAsset System.Collections.Generic.IEnumerator<UnityEngine.UIElements.VisualTreeAsset>.get_Current() { }

		[Address(RVA = "0x1BB94D0", Offset = "0x1BB94D0", Length = "0x4")]
		[DebuggerHidden]
		[Token(Token = "0x600234C")]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[Address(RVA = "0x1BB942C", Offset = "0x1BB942C", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x600234A")]
		private override object System.Collections.IEnumerator.get_Current() { }

		[Address(RVA = "0x1BB93F4", Offset = "0x1BB93F4", Length = "0x38")]
		[DebuggerHidden]
		[Token(Token = "0x6002349")]
		private override void System.Collections.IEnumerator.Reset() { }

		[Address(RVA = "0x1BB8E40", Offset = "0x1BB8E40", Length = "0x2C")]
		[DebuggerHidden]
		[Token(Token = "0x6002345")]
		private override void System.IDisposable.Dispose() { }

	}

	[Token(Token = "0x20004CB")]
	private struct AssetEntry
	{
		[FieldOffset(Offset = "0x0")]
		[SerializeField]
		[Token(Token = "0x4000FA0")]
		private string m_Path; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[SerializeField]
		[Token(Token = "0x4000FA1")]
		private string m_TypeFullName; //Field offset: 0x8
		[FieldOffset(Offset = "0x10")]
		[SerializeField]
		[Token(Token = "0x4000FA2")]
		private LazyLoadReference<Object> m_AssetReference; //Field offset: 0x10
		[FieldOffset(Offset = "0x14")]
		[SerializeField]
		[Token(Token = "0x4000FA3")]
		private int m_InstanceID; //Field offset: 0x14
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000FA4")]
		private Type m_CachedType; //Field offset: 0x18

		[Token(Token = "0x1700094D")]
		public object asset
		{
			[Address(RVA = "0x1BB8284", Offset = "0x1BB8284", Length = "0x7C")]
			[Token(Token = "0x6002335")]
			 get { } //Length: 124
		}

		[Token(Token = "0x1700094C")]
		public string path
		{
			[Address(RVA = "0x1BB827C", Offset = "0x1BB827C", Length = "0x8")]
			[Token(Token = "0x6002334")]
			 get { } //Length: 8
		}

		[Token(Token = "0x1700094B")]
		public Type type
		{
			[Address(RVA = "0x1BB81F0", Offset = "0x1BB81F0", Length = "0x8C")]
			[Token(Token = "0x6002333")]
			 get { } //Length: 140
		}

		[Address(RVA = "0x1BB8300", Offset = "0x1BB8300", Length = "0xA8")]
		[Token(Token = "0x6002336")]
		public AssetEntry(string path, Type type, object asset) { }

		[Address(RVA = "0x1BB8284", Offset = "0x1BB8284", Length = "0x7C")]
		[Token(Token = "0x6002335")]
		public object get_asset() { }

		[Address(RVA = "0x1BB827C", Offset = "0x1BB827C", Length = "0x8")]
		[Token(Token = "0x6002334")]
		public string get_path() { }

		[Address(RVA = "0x1BB81F0", Offset = "0x1BB81F0", Length = "0x8C")]
		[Token(Token = "0x6002333")]
		public Type get_type() { }

	}

	[Token(Token = "0x20004C8")]
	public struct SlotDefinition
	{
		[FieldOffset(Offset = "0x0")]
		[SerializeField]
		[Token(Token = "0x4000F9A")]
		public string name; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[SerializeField]
		[Token(Token = "0x4000F9B")]
		public int insertionPointId; //Field offset: 0x8

	}

	[Token(Token = "0x20004C9")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	public struct SlotUsageEntry
	{
		[FieldOffset(Offset = "0x0")]
		[SerializeField]
		[Token(Token = "0x4000F9C")]
		public string slotName; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[SerializeField]
		[Token(Token = "0x4000F9D")]
		public int assetId; //Field offset: 0x8

	}

	[Token(Token = "0x20004C6")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	public struct UsingEntry
	{
		[Token(Token = "0x4000F96")]
		[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
		internal static readonly IComparer<UsingEntry> comparer; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[SerializeField]
		[Token(Token = "0x4000F97")]
		public string alias; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[SerializeField]
		[Token(Token = "0x4000F98")]
		public string path; //Field offset: 0x8
		[FieldOffset(Offset = "0x10")]
		[SerializeField]
		[Token(Token = "0x4000F99")]
		public VisualTreeAsset asset; //Field offset: 0x10

		[Address(RVA = "0x1BB7E90", Offset = "0x1BB7E90", Length = "0x70")]
		[Token(Token = "0x600232D")]
		private static UsingEntry() { }

		[Address(RVA = "0x1BB7E84", Offset = "0x1BB7E84", Length = "0xC")]
		[Token(Token = "0x600232C")]
		public UsingEntry(string alias, string path) { }

	}

	[Token(Token = "0x20004C7")]
	private class UsingEntryComparer : IComparer<UsingEntry>
	{

		[Address(RVA = "0x1BB7F00", Offset = "0x1BB7F00", Length = "0x8")]
		[Token(Token = "0x600232F")]
		public UsingEntryComparer() { }

		[Address(RVA = "0x1BB7F08", Offset = "0x1BB7F08", Length = "0x10")]
		[Token(Token = "0x600232E")]
		public override int Compare(UsingEntry x, UsingEntry y) { }

	}

	[Token(Token = "0x20004CA")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	public struct UxmlObjectEntry
	{
		[FieldOffset(Offset = "0x0")]
		[SerializeField]
		[Token(Token = "0x4000F9E")]
		public int parentId; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[SerializeField]
		[Token(Token = "0x4000F9F")]
		public List<UxmlObjectAsset> uxmlObjectAssets; //Field offset: 0x8

		[Address(RVA = "0x1BB7F18", Offset = "0x1BB7F18", Length = "0xC")]
		[Token(Token = "0x6002330")]
		public UxmlObjectEntry(int parentId, List<UxmlObjectAsset> uxmlObjectAssets) { }

		[Address(RVA = "0x1BB7F24", Offset = "0x1BB7F24", Length = "0x1E0")]
		[Token(Token = "0x6002331")]
		public UxmlObjectAsset GetField(string fieldName) { }

		[Address(RVA = "0x1BB8104", Offset = "0x1BB8104", Length = "0xEC")]
		[Token(Token = "0x6002332")]
		public virtual string ToString() { }

	}

	[Token(Token = "0x4000F85")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal static string LinkedVEAInTemplatePropertyName; //Field offset: 0x0
	[Token(Token = "0x4000F86")]
	internal static string NoRegisteredFactoryErrorMessage; //Field offset: 0x8
	[Token(Token = "0x4000F8A")]
	private static readonly Dictionary<String, VisualElement> s_TemporarySlotInsertionPoints; //Field offset: 0x10
	[Token(Token = "0x4000F8B")]
	private static readonly List<Int32> s_VeaIdsPath; //Field offset: 0x18
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	[Token(Token = "0x4000F87")]
	private bool m_ImportedWithErrors; //Field offset: 0x18
	[FieldOffset(Offset = "0x19")]
	[SerializeField]
	[Token(Token = "0x4000F88")]
	private bool m_HasUpdatedUrls; //Field offset: 0x19
	[FieldOffset(Offset = "0x1A")]
	[SerializeField]
	[Token(Token = "0x4000F89")]
	private bool m_ImportedWithWarnings; //Field offset: 0x1A
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	[Token(Token = "0x4000F8C")]
	private List<UsingEntry> m_Usings; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	[Token(Token = "0x4000F8D")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal StyleSheet inlineSheet; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[SerializeField]
	[Token(Token = "0x4000F8E")]
	internal List<VisualElementAsset> m_VisualElementAssets; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[SerializeField]
	[Token(Token = "0x4000F8F")]
	internal List<TemplateAsset> m_TemplateAssets; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[SerializeField]
	[Token(Token = "0x4000F90")]
	private List<UxmlObjectEntry> m_UxmlObjectEntries; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[SerializeField]
	[Token(Token = "0x4000F91")]
	private List<Int32> m_UxmlObjectIds; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[SerializeField]
	[Token(Token = "0x4000F92")]
	private List<AssetEntry> m_AssetEntries; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[SerializeField]
	[Token(Token = "0x4000F93")]
	private List<SlotDefinition> m_Slots; //Field offset: 0x58
	[FieldOffset(Offset = "0x60")]
	[SerializeField]
	[Token(Token = "0x4000F94")]
	private int m_ContentContainerId; //Field offset: 0x60
	[FieldOffset(Offset = "0x64")]
	[SerializeField]
	[Token(Token = "0x4000F95")]
	private int m_ContentHash; //Field offset: 0x64

	[Token(Token = "0x17000949")]
	internal int contentContainerId
	{
		[Address(RVA = "0x1BB5FA8", Offset = "0x1BB5FA8", Length = "0x8")]
		[Token(Token = "0x6002315")]
		[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
		internal get { } //Length: 8
		[Address(RVA = "0x1BB5FB0", Offset = "0x1BB5FB0", Length = "0x8")]
		[Token(Token = "0x6002316")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x1700094A")]
	public int contentHash
	{
		[Address(RVA = "0x1BB7B34", Offset = "0x1BB7B34", Length = "0x8")]
		[Token(Token = "0x6002327")]
		 get { } //Length: 8
		[Address(RVA = "0x1BB7B3C", Offset = "0x1BB7B3C", Length = "0x8")]
		[Token(Token = "0x6002328")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700093E")]
	public internal bool importedWithErrors
	{
		[Address(RVA = "0x1BB3E54", Offset = "0x1BB3E54", Length = "0x8")]
		[Token(Token = "0x60022F5")]
		 get { } //Length: 8
		[Address(RVA = "0x1BB3E5C", Offset = "0x1BB3E5C", Length = "0x8")]
		[Token(Token = "0x60022F6")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x17000940")]
	public internal bool importedWithWarnings
	{
		[Address(RVA = "0x1BB3E74", Offset = "0x1BB3E74", Length = "0x8")]
		[Token(Token = "0x60022F9")]
		 get { } //Length: 8
		[Address(RVA = "0x1BB3E7C", Offset = "0x1BB3E7C", Length = "0x8")]
		[Token(Token = "0x60022FA")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x1700093F")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal bool importerWithUpdatedUrls
	{
		[Address(RVA = "0x1BB3E64", Offset = "0x1BB3E64", Length = "0x8")]
		[Token(Token = "0x60022F7")]
		internal get { } //Length: 8
		[Address(RVA = "0x1BB3E6C", Offset = "0x1BB3E6C", Length = "0x8")]
		[Token(Token = "0x60022F8")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x17000948")]
	internal List<SlotDefinition> slots
	{
		[Address(RVA = "0x1BB5FA0", Offset = "0x1BB5FA0", Length = "0x8")]
		[Token(Token = "0x6002314")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x17000943")]
	public IEnumerable<StyleSheet> stylesheets
	{
		[Address(RVA = "0x1BB40EC", Offset = "0x1BB40EC", Length = "0x68")]
		[IteratorStateMachine(typeof(<get_stylesheets>d__31))]
		[Token(Token = "0x60022FE")]
		 get { } //Length: 104
	}

	[Token(Token = "0x17000945")]
	internal List<TemplateAsset> templateAssets
	{
		[Address(RVA = "0x1BB415C", Offset = "0x1BB415C", Length = "0x8")]
		[Token(Token = "0x6002300")]
		[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
		internal get { } //Length: 8
	}

	[Token(Token = "0x17000942")]
	public IEnumerable<VisualTreeAsset> templateDependencies
	{
		[Address(RVA = "0x1BB4084", Offset = "0x1BB4084", Length = "0x68")]
		[IteratorStateMachine(typeof(<get_templateDependencies>d__27))]
		[Token(Token = "0x60022FD")]
		 get { } //Length: 104
	}

	[Token(Token = "0x17000941")]
	internal List<UsingEntry> usings
	{
		[Address(RVA = "0x1BB407C", Offset = "0x1BB407C", Length = "0x8")]
		[Token(Token = "0x60022FC")]
		[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
		internal get { } //Length: 8
	}

	[Token(Token = "0x17000946")]
	internal List<UxmlObjectEntry> uxmlObjectEntries
	{
		[Address(RVA = "0x1BB4164", Offset = "0x1BB4164", Length = "0x8")]
		[Token(Token = "0x6002301")]
		[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
		internal get { } //Length: 8
	}

	[Token(Token = "0x17000947")]
	internal List<Int32> uxmlObjectIds
	{
		[Address(RVA = "0x1BB416C", Offset = "0x1BB416C", Length = "0x8")]
		[Token(Token = "0x6002302")]
		[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
		internal get { } //Length: 8
	}

	[Token(Token = "0x17000944")]
	internal List<VisualElementAsset> visualElementAssets
	{
		[Address(RVA = "0x1BB4154", Offset = "0x1BB4154", Length = "0x8")]
		[Token(Token = "0x60022FF")]
		[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
		internal get { } //Length: 8
	}

	[Address(RVA = "0x1BB7D58", Offset = "0x1BB7D58", Length = "0x12C")]
	[Token(Token = "0x600232A")]
	private static VisualTreeAsset() { }

	[Address(RVA = "0x1BB7B44", Offset = "0x1BB7B44", Length = "0x214")]
	[Token(Token = "0x6002329")]
	public VisualTreeAsset() { }

	[Address(RVA = "0x1BB79CC", Offset = "0x1BB79CC", Length = "0x168")]
	[CompilerGenerated]
	[Token(Token = "0x600232B")]
	internal static VisualElement <Create>g__CreateError|82_0(ref <>c__DisplayClass82_0 unnamed_param_0) { }

	[Address(RVA = "0x1BB4B54", Offset = "0x1BB4B54", Length = "0x274")]
	[Token(Token = "0x6002305")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal UxmlObjectAsset AddUxmlObject(UxmlAsset parent, string fieldUxmlName, string fullTypeName, UxmlNamespaceDefinition xmlNamespace = null) { }

	[Address(RVA = "0x1BB57C8", Offset = "0x1BB57C8", Length = "0x248")]
	[Token(Token = "0x600230C")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal bool AssetEntryExists(string path, Type type) { }

	[Address(RVA = "0x1BB6390", Offset = "0x1BB6390", Length = "0x6C")]
	[Token(Token = "0x6002325")]
	private static void AssignClassListFromAssetToElement(VisualElementAsset asset, VisualElement element) { }

	[Address(RVA = "0x1BB63FC", Offset = "0x1BB63FC", Length = "0x1C8")]
	[Token(Token = "0x6002326")]
	private static void AssignStyleSheetFromAssetToElement(VisualElementAsset asset, VisualElement element) { }

	[Address(RVA = "0x1BB65C4", Offset = "0x1BB65C4", Length = "0xAEC")]
	[Token(Token = "0x600231E")]
	private VisualElement CloneSetupRecursively(VisualElementAsset root, Dictionary<Int32, List`1<VisualElementAsset>> idToChildren, CreationContext context) { }

	[Address(RVA = "0x1BB617C", Offset = "0x1BB617C", Length = "0x4")]
	[Token(Token = "0x6002319")]
	public TemplateContainer CloneTree() { }

	[Address(RVA = "0x1BB6180", Offset = "0x1BB6180", Length = "0x20")]
	[Token(Token = "0x600231A")]
	public TemplateContainer CloneTree(string bindingPath) { }

	[Address(RVA = "0x1BAC834", Offset = "0x1BAC834", Length = "0x7EC")]
	[Token(Token = "0x600231D")]
	internal void CloneTree(VisualElement target, CreationContext cc) { }

	[Address(RVA = "0x1BB61B8", Offset = "0x1BB61B8", Length = "0x1D8")]
	[Token(Token = "0x600231C")]
	public void CloneTree(VisualElement target, out int firstElementIndex, out int elementAddedCount) { }

	[Address(RVA = "0x1BB61A0", Offset = "0x1BB61A0", Length = "0x18")]
	[Token(Token = "0x600231B")]
	public void CloneTree(VisualElement target) { }

	[Address(RVA = "0x1BB5030", Offset = "0x1BB5030", Length = "0x3E0")]
	[Token(Token = "0x6002309")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal void CollectUxmlObjectAssets(UxmlAsset parent, string fieldName, List<UxmlObjectAsset> foundEntries) { }

	[Address(RVA = "0x1BB77D0", Offset = "0x1BB77D0", Length = "0x34")]
	[Token(Token = "0x600231F")]
	internal static int CompareForOrder(VisualElementAsset a, VisualElementAsset b) { }

	[Address(RVA = "0x1BB70B0", Offset = "0x1BB70B0", Length = "0x658")]
	[Token(Token = "0x6002324")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal static VisualElement Create(VisualElementAsset asset, CreationContext ctx) { }

	[Address(RVA = "0x1BB5FA8", Offset = "0x1BB5FA8", Length = "0x8")]
	[Token(Token = "0x6002315")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal int get_contentContainerId() { }

	[Address(RVA = "0x1BB7B34", Offset = "0x1BB7B34", Length = "0x8")]
	[Token(Token = "0x6002327")]
	public int get_contentHash() { }

	[Address(RVA = "0x1BB3E54", Offset = "0x1BB3E54", Length = "0x8")]
	[Token(Token = "0x60022F5")]
	public bool get_importedWithErrors() { }

	[Address(RVA = "0x1BB3E74", Offset = "0x1BB3E74", Length = "0x8")]
	[Token(Token = "0x60022F9")]
	public bool get_importedWithWarnings() { }

	[Address(RVA = "0x1BB3E64", Offset = "0x1BB3E64", Length = "0x8")]
	[Token(Token = "0x60022F7")]
	internal bool get_importerWithUpdatedUrls() { }

	[Address(RVA = "0x1BB5FA0", Offset = "0x1BB5FA0", Length = "0x8")]
	[Token(Token = "0x6002314")]
	internal List<SlotDefinition> get_slots() { }

	[Address(RVA = "0x1BB40EC", Offset = "0x1BB40EC", Length = "0x68")]
	[IteratorStateMachine(typeof(<get_stylesheets>d__31))]
	[Token(Token = "0x60022FE")]
	public IEnumerable<StyleSheet> get_stylesheets() { }

	[Address(RVA = "0x1BB415C", Offset = "0x1BB415C", Length = "0x8")]
	[Token(Token = "0x6002300")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal List<TemplateAsset> get_templateAssets() { }

	[Address(RVA = "0x1BB4084", Offset = "0x1BB4084", Length = "0x68")]
	[IteratorStateMachine(typeof(<get_templateDependencies>d__27))]
	[Token(Token = "0x60022FD")]
	public IEnumerable<VisualTreeAsset> get_templateDependencies() { }

	[Address(RVA = "0x1BB407C", Offset = "0x1BB407C", Length = "0x8")]
	[Token(Token = "0x60022FC")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal List<UsingEntry> get_usings() { }

	[Address(RVA = "0x1BB4164", Offset = "0x1BB4164", Length = "0x8")]
	[Token(Token = "0x6002301")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal List<UxmlObjectEntry> get_uxmlObjectEntries() { }

	[Address(RVA = "0x1BB416C", Offset = "0x1BB416C", Length = "0x8")]
	[Token(Token = "0x6002302")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal List<Int32> get_uxmlObjectIds() { }

	[Address(RVA = "0x1BB4154", Offset = "0x1BB4154", Length = "0x8")]
	[Token(Token = "0x60022FF")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal List<VisualElementAsset> get_visualElementAssets() { }

	[Address(RVA = "0x1BB0700", Offset = "0x1BB0700", Length = "0x250")]
	[Token(Token = "0x6002310")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal object GetAsset(string path, Type type) { }

	[Address(RVA = "0xF5ED14", Offset = "0xF5ED14", Length = "0xA0")]
	[Token(Token = "0x600230F")]
	internal T GetAsset(string path) { }

	[Address(RVA = "0x1BB0518", Offset = "0x1BB0518", Length = "0x1E8")]
	[Token(Token = "0x6002311")]
	internal Type GetAssetType(string path) { }

	[Address(RVA = "0x1BB3E84", Offset = "0x1BB3E84", Length = "0x1F8")]
	[Token(Token = "0x60022FB")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal int GetNextChildSerialNumber() { }

	[Address(RVA = "0x1BB4DC8", Offset = "0x1BB4DC8", Length = "0x68")]
	[Token(Token = "0x6002306")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal int GetNextUxmlAssetId(int parentId) { }

	[Address(RVA = "0x1BB497C", Offset = "0x1BB497C", Length = "0x1D8")]
	[Token(Token = "0x6002312")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal UxmlObjectEntry GetUxmlObjectEntry(int id) { }

	[Address(RVA = "0x1BB5B74", Offset = "0x1BB5B74", Length = "0x42C")]
	[Token(Token = "0x6002313")]
	internal IBaseUxmlObjectFactory GetUxmlObjectFactory(UxmlObjectAsset uxmlObjectAsset) { }

	[Address(RVA = "0xF5EDB4", Offset = "0xF5EDB4", Length = "0x474")]
	[Token(Token = "0x600230B")]
	internal List<T> GetUxmlObjects(IUxmlAttributes asset, CreationContext cc) { }

	[Address(RVA = "0x1BB5FB8", Offset = "0x1BB5FB8", Length = "0x1A4")]
	[Token(Token = "0x6002317")]
	public TemplateContainer Instantiate() { }

	[Address(RVA = "0x1BB615C", Offset = "0x1BB615C", Length = "0x20")]
	[Token(Token = "0x6002318")]
	public TemplateContainer Instantiate(string bindingPath) { }

	[Address(RVA = "0x1BB5A10", Offset = "0x1BB5A10", Length = "0xA0")]
	[Token(Token = "0x600230D")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal void RegisterAssetEntry(string path, Type type, object asset) { }

	[Address(RVA = "0x1BB4814", Offset = "0x1BB4814", Length = "0x168")]
	[Token(Token = "0x6002304")]
	internal void RegisterUxmlObject(UxmlObjectAsset uxmlObjectAsset) { }

	[Address(RVA = "0x1BB4174", Offset = "0x1BB4174", Length = "0x74")]
	[Token(Token = "0x6002303")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal void RemoveElementAndDependencies(VisualElementAsset asset) { }

	[Address(RVA = "0x1BB7958", Offset = "0x1BB7958", Length = "0x74")]
	[Token(Token = "0x6002322")]
	private void RemoveUsingEntry(UsingEntry entry) { }

	[Address(RVA = "0x1BB4E30", Offset = "0x1BB4E30", Length = "0x200")]
	[Token(Token = "0x6002307")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal void RemoveUxmlObject(int id, bool onlyIfIsField = false) { }

	[Address(RVA = "0x1BB41E8", Offset = "0x1BB41E8", Length = "0x62C")]
	[Token(Token = "0x6002308")]
	private void RemoveUxmlObjectEntryDependencies(int parentId) { }

	[Address(RVA = "0x1BAC6D4", Offset = "0x1BAC6D4", Length = "0x160")]
	[Token(Token = "0x6002323")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal VisualTreeAsset ResolveTemplate(string templateName) { }

	[Address(RVA = "0x1BB5FB0", Offset = "0x1BB5FB0", Length = "0x8")]
	[Token(Token = "0x6002316")]
	internal void set_contentContainerId(int value) { }

	[Address(RVA = "0x1BB7B3C", Offset = "0x1BB7B3C", Length = "0x8")]
	[Token(Token = "0x6002328")]
	public void set_contentHash(int value) { }

	[Address(RVA = "0x1BB3E5C", Offset = "0x1BB3E5C", Length = "0x8")]
	[Token(Token = "0x60022F6")]
	internal void set_importedWithErrors(bool value) { }

	[Address(RVA = "0x1BB3E7C", Offset = "0x1BB3E7C", Length = "0x8")]
	[Token(Token = "0x60022FA")]
	internal void set_importedWithWarnings(bool value) { }

	[Address(RVA = "0x1BB3E6C", Offset = "0x1BB3E6C", Length = "0x8")]
	[Token(Token = "0x60022F8")]
	internal void set_importerWithUpdatedUrls(bool value) { }

	[Address(RVA = "0x1BB5410", Offset = "0x1BB5410", Length = "0x3B8")]
	[Token(Token = "0x600230A")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal void SetUxmlObjectAssets(UxmlAsset parent, string fieldName, List<UxmlObjectAsset> entries) { }

	[Address(RVA = "0x1BB5AB0", Offset = "0x1BB5AB0", Length = "0xC4")]
	[Token(Token = "0x600230E")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal void TransferAssetEntries(VisualTreeAsset otherVta) { }

	[Address(RVA = "0x1BB7708", Offset = "0x1BB7708", Length = "0xC8")]
	[Token(Token = "0x6002320")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal bool TryGetSlotInsertionPoint(int insertionPointId, out string slotName) { }

	[Address(RVA = "0x1BB7804", Offset = "0x1BB7804", Length = "0x154")]
	[Token(Token = "0x6002321")]
	internal bool TryGetUsingEntry(string templateName, out UsingEntry entry) { }

}

