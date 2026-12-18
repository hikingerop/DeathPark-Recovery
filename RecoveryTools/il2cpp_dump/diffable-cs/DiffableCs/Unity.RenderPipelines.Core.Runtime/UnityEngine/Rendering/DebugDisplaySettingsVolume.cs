namespace UnityEngine.Rendering;

[Token(Token = "0x2000074")]
public class DebugDisplaySettingsVolume : IDebugDisplaySettingsData, IDebugDisplaySettingsQuery
{
	[DisplayInfo(name = "Volume", order = 2147483647)]
	[Token(Token = "0x200007F")]
	public class SettingsPanel : DebugDisplaySettingsPanel<DebugDisplaySettingsVolume>
	{
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000189")]
		private Table m_VolumeTable; //Field offset: 0x28

		[Address(RVA = "0x18EBFE0", Offset = "0x18EBFE0", Length = "0x174")]
		[Token(Token = "0x600054C")]
		public SettingsPanel(DebugDisplaySettingsVolume data) { }

		[Address(RVA = "0x18EC644", Offset = "0x18EC644", Length = "0x4")]
		[CompilerGenerated]
		[Token(Token = "0x600054E")]
		private void <.ctor>b__0_0(Field<Object> _, object __) { }

		[Address(RVA = "0x18EC648", Offset = "0x18EC648", Length = "0x4")]
		[CompilerGenerated]
		[Token(Token = "0x600054F")]
		private void <.ctor>b__0_1(Field<Int32> _, int __) { }

		[Address(RVA = "0x18EC154", Offset = "0x18EC154", Length = "0x2A4")]
		[Token(Token = "0x600054D")]
		private void Refresh() { }

	}

	[Token(Token = "0x2000076")]
	private static class Strings
	{
		[Token(Token = "0x4000167")]
		public static readonly string none; //Field offset: 0x0
		[Token(Token = "0x4000168")]
		public static readonly string camera; //Field offset: 0x8
		[Token(Token = "0x4000169")]
		public static readonly string parameter; //Field offset: 0x10
		[Token(Token = "0x400016A")]
		public static readonly string component; //Field offset: 0x18
		[Token(Token = "0x400016B")]
		public static readonly string debugViewNotSupported; //Field offset: 0x20
		[Token(Token = "0x400016C")]
		public static readonly string parameterNotOverrided; //Field offset: 0x28
		[Token(Token = "0x400016D")]
		public static readonly string volumeInfo; //Field offset: 0x30
		[Token(Token = "0x400016E")]
		public static readonly string gameObject; //Field offset: 0x38
		[Token(Token = "0x400016F")]
		public static readonly string resultValue; //Field offset: 0x40
		[Token(Token = "0x4000170")]
		public static readonly string resultValueTooltip; //Field offset: 0x48
		[Token(Token = "0x4000171")]
		public static readonly string globalDefaultValue; //Field offset: 0x50
		[Token(Token = "0x4000172")]
		public static readonly string globalDefaultValueTooltip; //Field offset: 0x58
		[Token(Token = "0x4000173")]
		public static readonly string qualityLevelValue; //Field offset: 0x60
		[Token(Token = "0x4000174")]
		public static readonly string qualityLevelValueTooltip; //Field offset: 0x68
		[Token(Token = "0x4000175")]
		public static readonly string global; //Field offset: 0x70
		[Token(Token = "0x4000176")]
		public static readonly string local; //Field offset: 0x78
		[Token(Token = "0x4000177")]
		public static readonly string volumeProfile; //Field offset: 0x80

		[Address(RVA = "0x18E80F0", Offset = "0x18E80F0", Length = "0x268")]
		[Token(Token = "0x600052C")]
		private static Strings() { }

	}

	[Token(Token = "0x2000075")]
	private static class Styles
	{
		[Token(Token = "0x4000165")]
		public static readonly GUIContent none; //Field offset: 0x0
		[Token(Token = "0x4000166")]
		public static readonly GUIContent editorCamera; //Field offset: 0x8

		[Address(RVA = "0x18E8028", Offset = "0x18E8028", Length = "0xC8")]
		[Token(Token = "0x600052B")]
		private static Styles() { }

	}

	[Token(Token = "0x2000077")]
	public static class WidgetFactory
	{
		[CompilerGenerated]
		[Token(Token = "0x2000079")]
		private sealed class <>c
		{
			[Token(Token = "0x400017D")]
			public static readonly <>c <>9; //Field offset: 0x0
			[Token(Token = "0x400017E")]
			public static Func<Object> <>9__9_2; //Field offset: 0x8

			[Address(RVA = "0x18EA83C", Offset = "0x18EA83C", Length = "0x5C")]
			[Token(Token = "0x6000537")]
			private static <>c() { }

			[Address(RVA = "0x18EA898", Offset = "0x18EA898", Length = "0x8")]
			[Token(Token = "0x6000538")]
			public <>c() { }

			[Address(RVA = "0x18EA8B8", Offset = "0x18EA8B8", Length = "0x18")]
			[Token(Token = "0x600053A")]
			internal object <.cctor>b__11_0() { }

			[Address(RVA = "0x18EA8A0", Offset = "0x18EA8A0", Length = "0x18")]
			[Token(Token = "0x6000539")]
			internal object <GenerateTableColumns>b__9_2() { }

		}

		[CompilerGenerated]
		[Token(Token = "0x200007A")]
		private sealed class <>c__DisplayClass0_0
		{
			[FieldOffset(Offset = "0x10")]
			[Token(Token = "0x400017F")]
			public SettingsPanel panel; //Field offset: 0x10

			[Address(RVA = "0x18E8924", Offset = "0x18E8924", Length = "0x8")]
			[Token(Token = "0x600053B")]
			public <>c__DisplayClass0_0() { }

			[Address(RVA = "0x18EA8D0", Offset = "0x18EA8D0", Length = "0xF0")]
			[Token(Token = "0x600053C")]
			internal int <CreateComponentSelector>b__0() { }

			[Address(RVA = "0x18EA9C0", Offset = "0x18EA9C0", Length = "0x104")]
			[Token(Token = "0x600053D")]
			internal void <CreateComponentSelector>b__1(int value) { }

			[Address(RVA = "0x18EAAC4", Offset = "0x18EAAC4", Length = "0x84")]
			[Token(Token = "0x600053E")]
			internal int <CreateComponentSelector>b__2() { }

			[Address(RVA = "0x18EAB48", Offset = "0x18EAB48", Length = "0x90")]
			[Token(Token = "0x600053F")]
			internal void <CreateComponentSelector>b__3(int value) { }

		}

		[CompilerGenerated]
		[Token(Token = "0x200007B")]
		private sealed class <>c__DisplayClass1_0
		{
			[FieldOffset(Offset = "0x10")]
			[Token(Token = "0x4000180")]
			public SettingsPanel panel; //Field offset: 0x10

			[Address(RVA = "0x18E8AFC", Offset = "0x18E8AFC", Length = "0x8")]
			[Token(Token = "0x6000540")]
			public <>c__DisplayClass1_0() { }

			[Address(RVA = "0x18EABD8", Offset = "0x18EABD8", Length = "0xF4")]
			[Token(Token = "0x6000541")]
			internal object <CreateCameraSelector>b__0() { }

			[Address(RVA = "0x18EACCC", Offset = "0x18EACCC", Length = "0x224")]
			[Token(Token = "0x6000542")]
			internal void <CreateCameraSelector>b__1(object value) { }

			[Address(RVA = "0x18EAEF0", Offset = "0x18EAEF0", Length = "0xF4")]
			[Token(Token = "0x6000543")]
			internal IEnumerable<Object> <CreateCameraSelector>b__2() { }

		}

		[CompilerGenerated]
		[Token(Token = "0x200007C")]
		private sealed class <>c__DisplayClass7_0
		{
			[FieldOffset(Offset = "0x10")]
			[Token(Token = "0x4000181")]
			public DebugDisplaySettingsVolume data; //Field offset: 0x10
			[FieldOffset(Offset = "0x18")]
			[Token(Token = "0x4000182")]
			public float timer; //Field offset: 0x18
			[FieldOffset(Offset = "0x1C")]
			[Token(Token = "0x4000183")]
			public float refreshRate; //Field offset: 0x1C
			[FieldOffset(Offset = "0x20")]
			[Token(Token = "0x4000184")]
			public Table table; //Field offset: 0x20
			[FieldOffset(Offset = "0x28")]
			[Token(Token = "0x4000185")]
			public Volume[] volumes; //Field offset: 0x28

			[Address(RVA = "0x18E987C", Offset = "0x18E987C", Length = "0x8")]
			[Token(Token = "0x6000544")]
			public <>c__DisplayClass7_0() { }

			[Address(RVA = "0x18EB098", Offset = "0x18EB098", Length = "0xD9C")]
			[Token(Token = "0x6000546")]
			internal bool <CreateVolumeTable>b__0() { }

			[Address(RVA = "0x18EAFE4", Offset = "0x18EAFE4", Length = "0xB4")]
			[Token(Token = "0x6000545")]
			internal bool <CreateVolumeTable>b__1() { }

		}

		[CompilerGenerated]
		[Token(Token = "0x200007D")]
		private sealed class <>c__DisplayClass9_0
		{
			[FieldOffset(Offset = "0x10")]
			[Token(Token = "0x4000186")]
			public DebugDisplaySettingsVolume data; //Field offset: 0x10

			[Address(RVA = "0x18EBE34", Offset = "0x18EBE34", Length = "0x8")]
			[Token(Token = "0x6000547")]
			public <>c__DisplayClass9_0() { }

		}

		[CompilerGenerated]
		[Token(Token = "0x200007E")]
		private sealed class <>c__DisplayClass9_1
		{
			[FieldOffset(Offset = "0x10")]
			[Token(Token = "0x4000187")]
			public VolumeParameterChain chain; //Field offset: 0x10
			[FieldOffset(Offset = "0x38")]
			[Token(Token = "0x4000188")]
			public <>c__DisplayClass9_0 CS$<>8__locals1; //Field offset: 0x38

			[Address(RVA = "0x18EBE3C", Offset = "0x18EBE3C", Length = "0x8")]
			[Token(Token = "0x6000548")]
			public <>c__DisplayClass9_1() { }

			[Address(RVA = "0x18EBE44", Offset = "0x18EBE44", Length = "0x18C")]
			[Token(Token = "0x6000549")]
			internal object <GenerateTableColumns>b__0() { }

			[Address(RVA = "0x18EBFD0", Offset = "0x18EBFD0", Length = "0x8")]
			[Token(Token = "0x600054A")]
			internal object <GenerateTableColumns>b__1() { }

			[Address(RVA = "0x18EBFD8", Offset = "0x18EBFD8", Length = "0x8")]
			[Token(Token = "0x600054B")]
			internal object <GenerateTableColumns>b__3() { }

		}

		[Token(Token = "0x2000078")]
		private struct VolumeParameterChain
		{
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000179")]
			public NameAndTooltip nameAndTooltip; //Field offset: 0x0
			[FieldOffset(Offset = "0x10")]
			[Token(Token = "0x400017A")]
			public VolumeProfile volumeProfile; //Field offset: 0x10
			[FieldOffset(Offset = "0x18")]
			[Token(Token = "0x400017B")]
			public VolumeComponent volumeComponent; //Field offset: 0x18
			[FieldOffset(Offset = "0x20")]
			[Token(Token = "0x400017C")]
			public Volume volume; //Field offset: 0x20

		}

		[Token(Token = "0x4000178")]
		private static Value s_EmptyDebugUIValue; //Field offset: 0x0

		[Address(RVA = "0x18EA744", Offset = "0x18EA744", Length = "0xF8")]
		[Token(Token = "0x6000536")]
		private static WidgetFactory() { }

		[Address(RVA = "0x18E892C", Offset = "0x18E892C", Length = "0x1D0")]
		[Token(Token = "0x600052E")]
		public static ObjectPopupField CreateCameraSelector(SettingsPanel panel, Action<Field`1<Object>, Object> refresh) { }

		[Address(RVA = "0x18E8358", Offset = "0x18E8358", Length = "0x5CC")]
		[Token(Token = "0x600052D")]
		public static EnumField CreateComponentSelector(SettingsPanel panel, Action<Field`1<Int32>, Int32> refresh) { }

		[Address(RVA = "0x18E8B04", Offset = "0x18E8B04", Length = "0x54")]
		[Token(Token = "0x600052F")]
		private static Widget CreateVolumeParameterWidget(string name, bool isResultParameter, VolumeParameter param, Func<Boolean> isHiddenCallback = null) { }

		[Address(RVA = "0x18E9610", Offset = "0x18E9610", Length = "0x26C")]
		[Token(Token = "0x6000532")]
		public static Table CreateVolumeTable(DebugDisplaySettingsVolume data) { }

		[Address(RVA = "0x18E9B04", Offset = "0x18E9B04", Length = "0x87C")]
		[Token(Token = "0x6000534")]
		private static void GenerateTableColumns(Table table, DebugDisplaySettingsVolume data, List<VolumeParameterChain> resolutionChain) { }

		[Address(RVA = "0x18E9884", Offset = "0x18E9884", Length = "0x280")]
		[Token(Token = "0x6000535")]
		private static void GenerateTableRows(Table table, List<VolumeParameterChain> resolutionChain) { }

		[Address(RVA = "0x18E8DB8", Offset = "0x18E8DB8", Length = "0x858")]
		[Token(Token = "0x6000531")]
		private static List<VolumeParameterChain> GetResolutionChain(DebugDisplaySettingsVolume data) { }

		[Address(RVA = "0x18E8B58", Offset = "0x18E8B58", Length = "0x260")]
		[Token(Token = "0x6000530")]
		private static VolumeComponent GetSelectedVolumeComponent(VolumeProfile profile, Type selectedType) { }

		[Address(RVA = "0x18EA380", Offset = "0x18EA380", Length = "0x3C4")]
		[Token(Token = "0x6000533")]
		private static void SetTableColumnVisibility(DebugDisplaySettingsVolume data, Table table) { }

	}

	[Token(Token = "0x4000164")]
	private const string k_PanelTitle = "Volume"; //Field offset: 0x0
	[CompilerGenerated]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000161")]
	private readonly IVolumeDebugSettings <volumeDebugSettings>k__BackingField; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000162")]
	internal int volumeComponentEnumIndex; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000163")]
	internal Dictionary<String, VolumeComponent> debugState; //Field offset: 0x20

	[Token(Token = "0x17000052")]
	public override bool AreAnySettingsActive
	{
		[Address(RVA = "0x18E7FC4", Offset = "0x18E7FC4", Length = "0x8")]
		[Token(Token = "0x6000529")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000051")]
	public IVolumeDebugSettings volumeDebugSettings
	{
		[Address(RVA = "0x18E7F34", Offset = "0x18E7F34", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000527")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x18E7F3C", Offset = "0x18E7F3C", Length = "0x88")]
	[Token(Token = "0x6000528")]
	public DebugDisplaySettingsVolume(IVolumeDebugSettings volumeDebugSettings) { }

	[Address(RVA = "0x18E7FCC", Offset = "0x18E7FCC", Length = "0x5C")]
	[Token(Token = "0x600052A")]
	public override IDebugDisplaySettingsPanelDisposable CreatePanel() { }

	[Address(RVA = "0x18E7FC4", Offset = "0x18E7FC4", Length = "0x8")]
	[Token(Token = "0x6000529")]
	public override bool get_AreAnySettingsActive() { }

	[Address(RVA = "0x18E7F34", Offset = "0x18E7F34", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000527")]
	public IVolumeDebugSettings get_volumeDebugSettings() { }

}

