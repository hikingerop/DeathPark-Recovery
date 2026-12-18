namespace UnityEngine.Rendering;

[Token(Token = "0x2000095")]
public class DebugUI
{
	[Token(Token = "0x20000B4")]
	internal class BitField : EnumField<Enum>
	{
		[FieldOffset(Offset = "0x70")]
		[Token(Token = "0x4000246")]
		private Type m_EnumType; //Field offset: 0x70

		[Token(Token = "0x1700008F")]
		public Type enumType
		{
			[Address(RVA = "0x18F7284", Offset = "0x18F7284", Length = "0x8")]
			[Token(Token = "0x600067D")]
			 get { } //Length: 8
			[Address(RVA = "0x18F728C", Offset = "0x18F728C", Length = "0x5C")]
			[Token(Token = "0x600067E")]
			 set { } //Length: 92
		}

		[Address(RVA = "0x18F72E8", Offset = "0x18F72E8", Length = "0x6C")]
		[Token(Token = "0x600067F")]
		public BitField() { }

		[Address(RVA = "0x18F7284", Offset = "0x18F7284", Length = "0x8")]
		[Token(Token = "0x600067D")]
		public Type get_enumType() { }

		[Address(RVA = "0x18F728C", Offset = "0x18F728C", Length = "0x5C")]
		[Token(Token = "0x600067E")]
		public void set_enumType(Type value) { }

	}

	[Token(Token = "0x20000A7")]
	internal class BoolField : Field<Boolean>
	{

		[Address(RVA = "0x18F602C", Offset = "0x18F602C", Length = "0x48")]
		[Token(Token = "0x6000645")]
		public BoolField() { }

	}

	[Token(Token = "0x20000A2")]
	internal class Button : Widget
	{
		[CompilerGenerated]
		[FieldOffset(Offset = "0x48")]
		[Token(Token = "0x4000218")]
		private Action <action>k__BackingField; //Field offset: 0x48

		[Token(Token = "0x17000079")]
		public Action action
		{
			[Address(RVA = "0x18F5DF8", Offset = "0x18F5DF8", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x600062C")]
			 get { } //Length: 8
			[Address(RVA = "0x18F5E00", Offset = "0x18F5E00", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x600062D")]
			 set { } //Length: 8
		}

		[Address(RVA = "0x18F5E08", Offset = "0x18F5E08", Length = "0x8")]
		[Token(Token = "0x600062E")]
		public Button() { }

		[Address(RVA = "0x18F5DF8", Offset = "0x18F5DF8", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600062C")]
		public Action get_action() { }

		[Address(RVA = "0x18F5E00", Offset = "0x18F5E00", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600062D")]
		public void set_action(Action value) { }

	}

	[Token(Token = "0x20000B5")]
	internal class ColorField : Field<Color>
	{
		[FieldOffset(Offset = "0x60")]
		[Token(Token = "0x4000247")]
		public bool hdr; //Field offset: 0x60
		[FieldOffset(Offset = "0x61")]
		[Token(Token = "0x4000248")]
		public bool showAlpha; //Field offset: 0x61
		[FieldOffset(Offset = "0x62")]
		[Token(Token = "0x4000249")]
		public bool showPicker; //Field offset: 0x62
		[FieldOffset(Offset = "0x64")]
		[Token(Token = "0x400024A")]
		public float incStep; //Field offset: 0x64
		[FieldOffset(Offset = "0x68")]
		[Token(Token = "0x400024B")]
		public float incStepMult; //Field offset: 0x68
		[FieldOffset(Offset = "0x6C")]
		[Token(Token = "0x400024C")]
		public int decimals; //Field offset: 0x6C

		[Address(RVA = "0x18F673C", Offset = "0x18F673C", Length = "0x64")]
		[Token(Token = "0x6000681")]
		public ColorField() { }

		[Address(RVA = "0x18F7354", Offset = "0x18F7354", Length = "0x58")]
		[Token(Token = "0x6000680")]
		public virtual Color ValidateValue(Color value) { }

	}

	[Token(Token = "0x2000096")]
	internal class Container : Widget, IContainer
	{
		[Token(Token = "0x40001FB")]
		private const string k_IDToken = "#"; //Field offset: 0x0
		[CompilerGenerated]
		[FieldOffset(Offset = "0x48")]
		[Token(Token = "0x40001FC")]
		private ObservableList<Widget> <children>k__BackingField; //Field offset: 0x48

		[Token(Token = "0x17000064")]
		public private override ObservableList<Widget> children
		{
			[Address(RVA = "0x18F4AE8", Offset = "0x18F4AE8", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x60005EF")]
			 get { } //Length: 8
			[Address(RVA = "0x18F4AF0", Offset = "0x18F4AF0", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x60005F0")]
			private set { } //Length: 8
		}

		[Token(Token = "0x17000063")]
		internal bool hideDisplayName
		{
			[Address(RVA = "0x18F4A74", Offset = "0x18F4A74", Length = "0x74")]
			[Token(Token = "0x60005EE")]
			internal get { } //Length: 116
		}

		[Token(Token = "0x17000065")]
		public internal virtual Panel panel
		{
			[Address(RVA = "0x18F4AF8", Offset = "0x18F4AF8", Length = "0x8")]
			[Token(Token = "0x60005F1")]
			 get { } //Length: 8
			[Address(RVA = "0x18F4B00", Offset = "0x18F4B00", Length = "0xD8")]
			[Token(Token = "0x60005F2")]
			internal set { } //Length: 216
		}

		[Address(RVA = "0x18F4BD8", Offset = "0x18F4BD8", Length = "0x90")]
		[Token(Token = "0x60005F3")]
		public Container() { }

		[Address(RVA = "0x18F4E44", Offset = "0x18F4E44", Length = "0xB4")]
		[Token(Token = "0x60005F4")]
		public Container(string id) { }

		[Address(RVA = "0x18F4C68", Offset = "0x18F4C68", Length = "0x1DC")]
		[Token(Token = "0x60005F5")]
		public Container(string displayName, ObservableList<Widget> children) { }

		[Address(RVA = "0x18F4F00", Offset = "0x18F4F00", Length = "0xC0")]
		[Token(Token = "0x60005F6")]
		internal virtual void GenerateQueryPath() { }

		[Address(RVA = "0x18F4AE8", Offset = "0x18F4AE8", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60005EF")]
		public override ObservableList<Widget> get_children() { }

		[Address(RVA = "0x18F4A74", Offset = "0x18F4A74", Length = "0x74")]
		[Token(Token = "0x60005EE")]
		internal bool get_hideDisplayName() { }

		[Address(RVA = "0x18F4AF8", Offset = "0x18F4AF8", Length = "0x8")]
		[Token(Token = "0x60005F1")]
		public virtual Panel get_panel() { }

		[Address(RVA = "0x18F5248", Offset = "0x18F5248", Length = "0x150")]
		[Token(Token = "0x60005F9")]
		public virtual int GetHashCode() { }

		[Address(RVA = "0x18F50A4", Offset = "0x18F50A4", Length = "0x68")]
		[Token(Token = "0x60005F7")]
		protected override void OnItemAdded(ObservableList<Widget> sender, ListChangedEventArgs<Widget> e) { }

		[Address(RVA = "0x18F51E0", Offset = "0x18F51E0", Length = "0x68")]
		[Token(Token = "0x60005F8")]
		protected override void OnItemRemoved(ObservableList<Widget> sender, ListChangedEventArgs<Widget> e) { }

		[Address(RVA = "0x18F4AF0", Offset = "0x18F4AF0", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60005F0")]
		private void set_children(ObservableList<Widget> value) { }

		[Address(RVA = "0x18F4B00", Offset = "0x18F4B00", Length = "0xD8")]
		[Token(Token = "0x60005F2")]
		internal virtual void set_panel(Panel value) { }

	}

	[Token(Token = "0x20000B0")]
	internal class EnumField : EnumField<Int32>
	{
		[CompilerGenerated]
		[Token(Token = "0x20000B1")]
		private sealed class <>c
		{
			[Token(Token = "0x4000242")]
			public static readonly <>c <>9; //Field offset: 0x0
			[Token(Token = "0x4000243")]
			public static Func<GUIContent, String> <>9__17_0; //Field offset: 0x8

			[Address(RVA = "0x18F70C4", Offset = "0x18F70C4", Length = "0x5C")]
			[Token(Token = "0x6000672")]
			private static <>c() { }

			[Address(RVA = "0x18F7120", Offset = "0x18F7120", Length = "0x8")]
			[Token(Token = "0x6000673")]
			public <>c() { }

			[Address(RVA = "0x18F7128", Offset = "0x18F7128", Length = "0x8C")]
			[Token(Token = "0x6000674")]
			internal string <InitQuickSeparators>b__17_0(GUIContent x) { }

		}

		[FieldOffset(Offset = "0x70")]
		[Token(Token = "0x400023E")]
		internal Int32[] quickSeparators; //Field offset: 0x70
		[FieldOffset(Offset = "0x78")]
		[Token(Token = "0x400023F")]
		private Int32[] m_Indexes; //Field offset: 0x78
		[CompilerGenerated]
		[FieldOffset(Offset = "0x80")]
		[Token(Token = "0x4000240")]
		private Func<Int32> <getIndex>k__BackingField; //Field offset: 0x80
		[CompilerGenerated]
		[FieldOffset(Offset = "0x88")]
		[Token(Token = "0x4000241")]
		private Action<Int32> <setIndex>k__BackingField; //Field offset: 0x88

		[Token(Token = "0x1700008B")]
		public Type autoEnum
		{
			[Address(RVA = "0x18F6C84", Offset = "0x18F6C84", Length = "0x60")]
			[Token(Token = "0x600066E")]
			 set { } //Length: 96
		}

		[Token(Token = "0x1700008A")]
		public int currentIndex
		{
			[Address(RVA = "0x18F6C24", Offset = "0x18F6C24", Length = "0x30")]
			[Token(Token = "0x600066C")]
			 get { } //Length: 48
			[Address(RVA = "0x18F6C54", Offset = "0x18F6C54", Length = "0x30")]
			[Token(Token = "0x600066D")]
			 set { } //Length: 48
		}

		[Token(Token = "0x17000088")]
		public Func<Int32> getIndex
		{
			[Address(RVA = "0x18F6C04", Offset = "0x18F6C04", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x6000668")]
			 get { } //Length: 8
			[Address(RVA = "0x18F6C0C", Offset = "0x18F6C0C", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x6000669")]
			 set { } //Length: 8
		}

		[Token(Token = "0x17000087")]
		internal Int32[] indexes
		{
			[Address(RVA = "0x18F6B90", Offset = "0x18F6B90", Length = "0x74")]
			[Token(Token = "0x6000667")]
			internal get { } //Length: 116
		}

		[Token(Token = "0x17000089")]
		public Action<Int32> setIndex
		{
			[Address(RVA = "0x18F6C14", Offset = "0x18F6C14", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x600066A")]
			 get { } //Length: 8
			[Address(RVA = "0x18F6C1C", Offset = "0x18F6C1C", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x600066B")]
			 set { } //Length: 8
		}

		[Address(RVA = "0x18F7058", Offset = "0x18F7058", Length = "0x6C")]
		[Token(Token = "0x6000671")]
		public EnumField() { }

		[Address(RVA = "0x18F6C24", Offset = "0x18F6C24", Length = "0x30")]
		[Token(Token = "0x600066C")]
		public int get_currentIndex() { }

		[Address(RVA = "0x18F6C04", Offset = "0x18F6C04", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000668")]
		public Func<Int32> get_getIndex() { }

		[Address(RVA = "0x18F6B90", Offset = "0x18F6B90", Length = "0x74")]
		[Token(Token = "0x6000667")]
		internal Int32[] get_indexes() { }

		[Address(RVA = "0x18F6C14", Offset = "0x18F6C14", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600066A")]
		public Action<Int32> get_setIndex() { }

		[Address(RVA = "0x18F6CE4", Offset = "0x18F6CE4", Length = "0x218")]
		[Token(Token = "0x600066F")]
		internal void InitQuickSeparators() { }

		[Address(RVA = "0x18F6C84", Offset = "0x18F6C84", Length = "0x60")]
		[Token(Token = "0x600066E")]
		public void set_autoEnum(Type value) { }

		[Address(RVA = "0x18F6C54", Offset = "0x18F6C54", Length = "0x30")]
		[Token(Token = "0x600066D")]
		public void set_currentIndex(int value) { }

		[Address(RVA = "0x18F6C0C", Offset = "0x18F6C0C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000669")]
		public void set_getIndex(Func<Int32> value) { }

		[Address(RVA = "0x18F6C1C", Offset = "0x18F6C1C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600066B")]
		public void set_setIndex(Action<Int32> value) { }

		[Address(RVA = "0x18F6EFC", Offset = "0x18F6EFC", Length = "0x15C")]
		[Token(Token = "0x6000670")]
		public virtual void SetValue(int value) { }

	}

	[Token(Token = "0x20000AE")]
	internal abstract class EnumField : Field<T>
	{
		[CompilerGenerated]
		[Token(Token = "0x20000AF")]
		private sealed class <>c
		{
			[Token(Token = "0x400023C")]
			public static readonly <>c<T> <>9; //Field offset: 0x0
			[Token(Token = "0x400023D")]
			public static Func<FieldInfo, Boolean> <>9__6_0; //Field offset: 0x0

			[Address(RVA = "0xF682A4", Offset = "0xF682A4", Length = "0xD8")]
			[Token(Token = "0x6000664")]
			private static <>c() { }

			[Address(RVA = "0xF6837C", Offset = "0xF6837C", Length = "0x8")]
			[Token(Token = "0x6000665")]
			public <>c() { }

			[Address(RVA = "0xF68384", Offset = "0xF68384", Length = "0xD0")]
			[Token(Token = "0x6000666")]
			internal bool <AutoFillFromType>b__6_0(FieldInfo fieldInfo) { }

		}

		[Token(Token = "0x400023B")]
		private static Regex s_NicifyRegEx; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400023A")]
		private Int32[] m_EnumValues; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000239")]
		public GUIContent[] enumNames; //Field offset: 0x0

		[Token(Token = "0x17000086")]
		public Int32[] enumValues
		{
			[Address(RVA = "0xFD40B0", Offset = "0xFD40B0", Length = "0x8")]
			[Token(Token = "0x600065F")]
			 get { } //Length: 8
			[Address(RVA = "0xFD40B8", Offset = "0xFD40B8", Length = "0x2F4")]
			[Token(Token = "0x6000660")]
			 set { } //Length: 756
		}

		[Address(RVA = "0xFD4C80", Offset = "0xFD4C80", Length = "0xE4")]
		[Token(Token = "0x6000663")]
		private static EnumField`1() { }

		[Address(RVA = "0xFD4C70", Offset = "0xFD4C70", Length = "0x10")]
		[Token(Token = "0x6000662")]
		protected EnumField`1() { }

		[Address(RVA = "0xFD43AC", Offset = "0xFD43AC", Length = "0x8C4")]
		[Token(Token = "0x6000661")]
		protected void AutoFillFromType(Type enumType) { }

		[Address(RVA = "0xFD40B0", Offset = "0xFD40B0", Length = "0x8")]
		[Token(Token = "0x600065F")]
		public Int32[] get_enumValues() { }

		[Address(RVA = "0xFD40B8", Offset = "0xFD40B8", Length = "0x2F4")]
		[Token(Token = "0x6000660")]
		public void set_enumValues(Int32[] value) { }

	}

	[Token(Token = "0x20000A6")]
	internal abstract class Field : Widget, IValueField
	{
		[CompilerGenerated]
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000220")]
		private Func<T> <getter>k__BackingField; //Field offset: 0x0
		[CompilerGenerated]
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000221")]
		private Action<T> <setter>k__BackingField; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000222")]
		public Action<Field`1<T>, T> onValueChanged; //Field offset: 0x0

		[Token(Token = "0x1700007D")]
		public Func<T> getter
		{
			[Address(RVA = "0xFEA228", Offset = "0xFEA228", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x600063A")]
			 get { } //Length: 8
			[Address(RVA = "0xFEA230", Offset = "0xFEA230", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x600063B")]
			 set { } //Length: 8
		}

		[Token(Token = "0x1700007E")]
		public Action<T> setter
		{
			[Address(RVA = "0xFEA238", Offset = "0xFEA238", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x600063C")]
			 get { } //Length: 8
			[Address(RVA = "0xFEA240", Offset = "0xFEA240", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x600063D")]
			 set { } //Length: 8
		}

		[Address(RVA = "0xFEA854", Offset = "0xFEA854", Length = "0x8")]
		[Token(Token = "0x6000644")]
		protected Field`1() { }

		[Address(RVA = "0xFEA228", Offset = "0xFEA228", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600063A")]
		public Func<T> get_getter() { }

		[Address(RVA = "0xFEA238", Offset = "0xFEA238", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600063C")]
		public Action<T> get_setter() { }

		[Address(RVA = "0xFEA40C", Offset = "0xFEA40C", Length = "0xB0")]
		[Token(Token = "0x6000641")]
		public T GetValue() { }

		[Address(RVA = "0xFEA230", Offset = "0xFEA230", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600063B")]
		public void set_getter(Func<T> value) { }

		[Address(RVA = "0xFEA240", Offset = "0xFEA240", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600063D")]
		public void set_setter(Action<T> value) { }

		[Address(RVA = "0xFEA4BC", Offset = "0xFEA4BC", Length = "0xDC")]
		[Token(Token = "0x6000642")]
		public override void SetValue(object value) { }

		[Address(RVA = "0xFEA598", Offset = "0xFEA598", Length = "0x2BC")]
		[Token(Token = "0x6000643")]
		public override void SetValue(T value) { }

		[Address(RVA = "0xFEA37C", Offset = "0xFEA37C", Length = "0x90")]
		[Token(Token = "0x6000640")]
		private override object UnityEngine.Rendering.DebugUI.IValueField.GetValue() { }

		[Address(RVA = "0xFEA248", Offset = "0xFEA248", Length = "0xFC")]
		[Token(Token = "0x600063E")]
		private override object UnityEngine.Rendering.DebugUI.IValueField.ValidateValue(object value) { }

		[Address(RVA = "0xFEA344", Offset = "0xFEA344", Length = "0x38")]
		[Token(Token = "0x600063F")]
		public override T ValidateValue(T value) { }

	}

	[Flags]
	[Token(Token = "0x200009D")]
	internal enum Flags
	{
		None = 0,
		EditorOnly = 2,
		RuntimeOnly = 4,
		EditorForceUpdate = 8,
		FrequentlyUsed = 16,
	}

	[Token(Token = "0x20000AB")]
	internal class FloatField : Field<Single>
	{
		[FieldOffset(Offset = "0x60")]
		[Token(Token = "0x400022C")]
		public Func<Single> min; //Field offset: 0x60
		[FieldOffset(Offset = "0x68")]
		[Token(Token = "0x400022D")]
		public Func<Single> max; //Field offset: 0x68
		[FieldOffset(Offset = "0x70")]
		[Token(Token = "0x400022E")]
		public float incStep; //Field offset: 0x70
		[FieldOffset(Offset = "0x74")]
		[Token(Token = "0x400022F")]
		public float incStepMult; //Field offset: 0x74
		[FieldOffset(Offset = "0x78")]
		[Token(Token = "0x4000230")]
		public int decimals; //Field offset: 0x78

		[Address(RVA = "0x18F62E4", Offset = "0x18F62E4", Length = "0x5C")]
		[Token(Token = "0x6000650")]
		public FloatField() { }

		[Address(RVA = "0x18F6274", Offset = "0x18F6274", Length = "0x70")]
		[Token(Token = "0x600064F")]
		public virtual float ValidateValue(float value) { }

	}

	[Token(Token = "0x2000097")]
	internal class Foldout : Container, IValueField
	{
		[Token(Token = "0x2000098")]
		internal struct ContextMenuItem
		{
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000204")]
			public string displayName; //Field offset: 0x0
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x4000205")]
			public Action action; //Field offset: 0x8

		}

		[FieldOffset(Offset = "0x50")]
		[Token(Token = "0x40001FD")]
		public bool opened; //Field offset: 0x50
		[FieldOffset(Offset = "0x51")]
		[Token(Token = "0x40001FE")]
		public bool isHeader; //Field offset: 0x51
		[FieldOffset(Offset = "0x58")]
		[Token(Token = "0x40001FF")]
		public List<ContextMenuItem> contextMenuItems; //Field offset: 0x58
		[FieldOffset(Offset = "0x60")]
		[Token(Token = "0x4000200")]
		private bool m_Dirty; //Field offset: 0x60
		[FieldOffset(Offset = "0x68")]
		[Token(Token = "0x4000201")]
		private String[] m_ColumnLabels; //Field offset: 0x68
		[FieldOffset(Offset = "0x70")]
		[Token(Token = "0x4000202")]
		private String[] m_ColumnTooltips; //Field offset: 0x70
		[FieldOffset(Offset = "0x78")]
		[Token(Token = "0x4000203")]
		private List<GUIContent> m_RowContents; //Field offset: 0x78

		[Token(Token = "0x17000067")]
		public String[] columnLabels
		{
			[Address(RVA = "0x18F53DC", Offset = "0x18F53DC", Length = "0x8")]
			[Token(Token = "0x60005FB")]
			 get { } //Length: 8
			[Address(RVA = "0x18EE0BC", Offset = "0x18EE0BC", Length = "0x10")]
			[Token(Token = "0x60005FC")]
			 set { } //Length: 16
		}

		[Token(Token = "0x17000068")]
		public String[] columnTooltips
		{
			[Address(RVA = "0x18F53E4", Offset = "0x18F53E4", Length = "0x8")]
			[Token(Token = "0x60005FD")]
			 get { } //Length: 8
			[Address(RVA = "0x18F53EC", Offset = "0x18F53EC", Length = "0x10")]
			[Token(Token = "0x60005FE")]
			 set { } //Length: 16
		}

		[Token(Token = "0x17000066")]
		public bool isReadOnly
		{
			[Address(RVA = "0x18F53D4", Offset = "0x18F53D4", Length = "0x8")]
			[Token(Token = "0x60005FA")]
			 get { } //Length: 8
		}

		[Token(Token = "0x17000069")]
		internal List<GUIContent> rowContents
		{
			[Address(RVA = "0x18F53FC", Offset = "0x18F53FC", Length = "0x270")]
			[Token(Token = "0x60005FF")]
			internal get { } //Length: 624
		}

		[Address(RVA = "0x18EE044", Offset = "0x18EE044", Length = "0x78")]
		[Token(Token = "0x6000600")]
		public Foldout() { }

		[Address(RVA = "0x18F566C", Offset = "0x18F566C", Length = "0xB0")]
		[Token(Token = "0x6000601")]
		public Foldout(string displayName, ObservableList<Widget> children, String[] columnLabels = null, String[] columnTooltips = null) { }

		[Address(RVA = "0x18F53DC", Offset = "0x18F53DC", Length = "0x8")]
		[Token(Token = "0x60005FB")]
		public String[] get_columnLabels() { }

		[Address(RVA = "0x18F53E4", Offset = "0x18F53E4", Length = "0x8")]
		[Token(Token = "0x60005FD")]
		public String[] get_columnTooltips() { }

		[Address(RVA = "0x18F53D4", Offset = "0x18F53D4", Length = "0x8")]
		[Token(Token = "0x60005FA")]
		public bool get_isReadOnly() { }

		[Address(RVA = "0x18F53FC", Offset = "0x18F53FC", Length = "0x270")]
		[Token(Token = "0x60005FF")]
		internal List<GUIContent> get_rowContents() { }

		[Address(RVA = "0x18F571C", Offset = "0x18F571C", Length = "0x8")]
		[Token(Token = "0x6000602")]
		public bool GetValue() { }

		[Address(RVA = "0x18EE0BC", Offset = "0x18EE0BC", Length = "0x10")]
		[Token(Token = "0x60005FC")]
		public void set_columnLabels(String[] value) { }

		[Address(RVA = "0x18F53EC", Offset = "0x18F53EC", Length = "0x10")]
		[Token(Token = "0x60005FE")]
		public void set_columnTooltips(String[] value) { }

		[Address(RVA = "0x18F574C", Offset = "0x18F574C", Length = "0x54")]
		[Token(Token = "0x6000604")]
		public override void SetValue(object value) { }

		[Address(RVA = "0x18F57A8", Offset = "0x18F57A8", Length = "0x8")]
		[Token(Token = "0x6000606")]
		public void SetValue(bool value) { }

		[Address(RVA = "0x18F5724", Offset = "0x18F5724", Length = "0x28")]
		[Token(Token = "0x6000603")]
		private override object UnityEngine.Rendering.DebugUI.IValueField.GetValue() { }

		[Address(RVA = "0x18F57A0", Offset = "0x18F57A0", Length = "0x8")]
		[Token(Token = "0x6000605")]
		public override object ValidateValue(object value) { }

	}

	[Token(Token = "0x2000099")]
	internal class HBox : Container
	{

		[Address(RVA = "0x18F57B0", Offset = "0x18F57B0", Length = "0x50")]
		[Token(Token = "0x6000607")]
		public HBox() { }

	}

	[Token(Token = "0x20000A8")]
	internal class HistoryBoolField : BoolField
	{
		[CompilerGenerated]
		[FieldOffset(Offset = "0x60")]
		[Token(Token = "0x4000223")]
		private Func<Boolean>[] <historyGetter>k__BackingField; //Field offset: 0x60

		[Token(Token = "0x17000080")]
		public int historyDepth
		{
			[Address(RVA = "0x18F6084", Offset = "0x18F6084", Length = "0x18")]
			[Token(Token = "0x6000648")]
			 get { } //Length: 24
		}

		[Token(Token = "0x1700007F")]
		public Func<Boolean>[] historyGetter
		{
			[Address(RVA = "0x18F6074", Offset = "0x18F6074", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x6000646")]
			 get { } //Length: 8
			[Address(RVA = "0x18F607C", Offset = "0x18F607C", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x6000647")]
			 set { } //Length: 8
		}

		[Address(RVA = "0x18F60E8", Offset = "0x18F60E8", Length = "0x4")]
		[Token(Token = "0x600064A")]
		public HistoryBoolField() { }

		[Address(RVA = "0x18F6084", Offset = "0x18F6084", Length = "0x18")]
		[Token(Token = "0x6000648")]
		public int get_historyDepth() { }

		[Address(RVA = "0x18F6074", Offset = "0x18F6074", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000646")]
		public Func<Boolean>[] get_historyGetter() { }

		[Address(RVA = "0x18F609C", Offset = "0x18F609C", Length = "0x4C")]
		[Token(Token = "0x6000649")]
		public bool GetHistoryValue(int historyIndex) { }

		[Address(RVA = "0x18F607C", Offset = "0x18F607C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000647")]
		public void set_historyGetter(Func<Boolean>[] value) { }

	}

	[Token(Token = "0x20000B3")]
	internal class HistoryEnumField : EnumField
	{
		[CompilerGenerated]
		[FieldOffset(Offset = "0x90")]
		[Token(Token = "0x4000245")]
		private Func<Int32>[] <historyIndexGetter>k__BackingField; //Field offset: 0x90

		[Token(Token = "0x1700008E")]
		public int historyDepth
		{
			[Address(RVA = "0x18F721C", Offset = "0x18F721C", Length = "0x18")]
			[Token(Token = "0x600067A")]
			 get { } //Length: 24
		}

		[Token(Token = "0x1700008D")]
		public Func<Int32>[] historyIndexGetter
		{
			[Address(RVA = "0x18F720C", Offset = "0x18F720C", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x6000678")]
			 get { } //Length: 8
			[Address(RVA = "0x18F7214", Offset = "0x18F7214", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x6000679")]
			 set { } //Length: 8
		}

		[Address(RVA = "0x18F7280", Offset = "0x18F7280", Length = "0x4")]
		[Token(Token = "0x600067C")]
		public HistoryEnumField() { }

		[Address(RVA = "0x18F721C", Offset = "0x18F721C", Length = "0x18")]
		[Token(Token = "0x600067A")]
		public int get_historyDepth() { }

		[Address(RVA = "0x18F720C", Offset = "0x18F720C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000678")]
		public Func<Int32>[] get_historyIndexGetter() { }

		[Address(RVA = "0x18F7234", Offset = "0x18F7234", Length = "0x4C")]
		[Token(Token = "0x600067B")]
		public int GetHistoryValue(int historyIndex) { }

		[Address(RVA = "0x18F7214", Offset = "0x18F7214", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000679")]
		public void set_historyIndexGetter(Func<Int32>[] value) { }

	}

	[Token(Token = "0x20000A0")]
	internal interface IContainer
	{

		[Token(Token = "0x17000076")]
		public ObservableList<Widget> children
		{
			[Token(Token = "0x6000625")]
			 get { } //Length: 0
		}

		[Token(Token = "0x17000077")]
		public string displayName
		{
			[Token(Token = "0x6000626")]
			 get { } //Length: 0
			[Token(Token = "0x6000627")]
			 set { } //Length: 0
		}

		[Token(Token = "0x17000078")]
		public string queryPath
		{
			[Token(Token = "0x6000628")]
			 get { } //Length: 0
		}

		[Token(Token = "0x6000625")]
		public ObservableList<Widget> get_children() { }

		[Token(Token = "0x6000626")]
		public string get_displayName() { }

		[Token(Token = "0x6000628")]
		public string get_queryPath() { }

		[Token(Token = "0x6000627")]
		public void set_displayName(string value) { }

	}

	[Token(Token = "0x20000A9")]
	internal class IntField : Field<Int32>
	{
		[FieldOffset(Offset = "0x60")]
		[Token(Token = "0x4000224")]
		public Func<Int32> min; //Field offset: 0x60
		[FieldOffset(Offset = "0x68")]
		[Token(Token = "0x4000225")]
		public Func<Int32> max; //Field offset: 0x68
		[FieldOffset(Offset = "0x70")]
		[Token(Token = "0x4000226")]
		public int incStep; //Field offset: 0x70
		[FieldOffset(Offset = "0x74")]
		[Token(Token = "0x4000227")]
		public int intStepMult; //Field offset: 0x74

		[Address(RVA = "0x18F615C", Offset = "0x18F615C", Length = "0x54")]
		[Token(Token = "0x600064C")]
		public IntField() { }

		[Address(RVA = "0x18F60EC", Offset = "0x18F60EC", Length = "0x70")]
		[Token(Token = "0x600064B")]
		public virtual int ValidateValue(int value) { }

	}

	[Token(Token = "0x20000A1")]
	internal interface IValueField
	{

		[Token(Token = "0x6000629")]
		public object GetValue() { }

		[Token(Token = "0x600062A")]
		public void SetValue(object value) { }

		[Token(Token = "0x600062B")]
		public object ValidateValue(object value) { }

	}

	[Obsolete("Mask field is not longer supported. Please use a BitField or implement your own Widget. #from(6000.2)", False)]
	[Token(Token = "0x20000C1")]
	internal class MaskField : EnumField<UInt32>
	{

		[Address(RVA = "0x18F7F70", Offset = "0x18F7F70", Length = "0x6C")]
		[Token(Token = "0x60006A7")]
		public MaskField() { }

		[Address(RVA = "0x18F7B20", Offset = "0x18F7B20", Length = "0x360")]
		[Token(Token = "0x60006A5")]
		public void Fill(String[] names) { }

		[Address(RVA = "0x18F7E80", Offset = "0x18F7E80", Length = "0xF0")]
		[Token(Token = "0x60006A6")]
		public virtual void SetValue(uint value) { }

	}

	[Token(Token = "0x20000BB")]
	internal class MessageBox : Widget
	{
		[Token(Token = "0x20000BC")]
		internal enum Style
		{
			Info = 0,
			Warning = 1,
			Error = 2,
		}

		[FieldOffset(Offset = "0x48")]
		[Token(Token = "0x4000258")]
		public Style style; //Field offset: 0x48
		[FieldOffset(Offset = "0x50")]
		[Token(Token = "0x4000259")]
		public Func<String> messageCallback; //Field offset: 0x50

		[Token(Token = "0x17000090")]
		public string message
		{
			[Address(RVA = "0x18F75D8", Offset = "0x18F75D8", Length = "0x34")]
			[Token(Token = "0x6000687")]
			 get { } //Length: 52
		}

		[Address(RVA = "0x18F760C", Offset = "0x18F760C", Length = "0x8")]
		[Token(Token = "0x6000688")]
		public MessageBox() { }

		[Address(RVA = "0x18F75D8", Offset = "0x18F75D8", Length = "0x34")]
		[Token(Token = "0x6000687")]
		public string get_message() { }

	}

	[Token(Token = "0x20000B9")]
	internal class ObjectField : Field<Object>
	{
		[FieldOffset(Offset = "0x60")]
		[Token(Token = "0x4000256")]
		public Type type; //Field offset: 0x60

		[Address(RVA = "0x18F74C0", Offset = "0x18F74C0", Length = "0x8C")]
		[Token(Token = "0x6000685")]
		public ObjectField() { }

	}

	[Token(Token = "0x20000BA")]
	internal class ObjectListField : Field<Object[]>
	{
		[FieldOffset(Offset = "0x60")]
		[Token(Token = "0x4000257")]
		public Type type; //Field offset: 0x60

		[Address(RVA = "0x18F754C", Offset = "0x18F754C", Length = "0x8C")]
		[Token(Token = "0x6000686")]
		public ObjectListField() { }

	}

	[Token(Token = "0x20000B2")]
	internal class ObjectPopupField : Field<Object>
	{
		[CompilerGenerated]
		[FieldOffset(Offset = "0x60")]
		[Token(Token = "0x4000244")]
		private Func<IEnumerable`1<Object>> <getObjects>k__BackingField; //Field offset: 0x60

		[Token(Token = "0x1700008C")]
		public Func<IEnumerable`1<Object>> getObjects
		{
			[Address(RVA = "0x18F71B4", Offset = "0x18F71B4", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x6000675")]
			 get { } //Length: 8
			[Address(RVA = "0x18F71BC", Offset = "0x18F71BC", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x6000676")]
			 set { } //Length: 8
		}

		[Address(RVA = "0x18F71C4", Offset = "0x18F71C4", Length = "0x48")]
		[Token(Token = "0x6000677")]
		public ObjectPopupField() { }

		[Address(RVA = "0x18F71B4", Offset = "0x18F71B4", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000675")]
		public Func<IEnumerable`1<Object>> get_getObjects() { }

		[Address(RVA = "0x18F71BC", Offset = "0x18F71BC", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000676")]
		public void set_getObjects(Func<IEnumerable`1<Object>> value) { }

	}

	[Token(Token = "0x20000BF")]
	internal class Panel : IContainer, IComparable<Panel>
	{
		[CompilerGenerated]
		[Token(Token = "0x20000C0")]
		private sealed class <>c
		{
			[Token(Token = "0x4000265")]
			public static readonly <>c <>9; //Field offset: 0x0
			[Token(Token = "0x4000266")]
			public static Action<Panel> <>9__29_0; //Field offset: 0x8

			[Address(RVA = "0x18F7AB8", Offset = "0x18F7AB8", Length = "0x5C")]
			[Token(Token = "0x60006A2")]
			private static <>c() { }

			[Address(RVA = "0x18F7B14", Offset = "0x18F7B14", Length = "0x8")]
			[Token(Token = "0x60006A3")]
			public <>c() { }

			[Address(RVA = "0x18F7B1C", Offset = "0x18F7B1C", Length = "0x4")]
			[Token(Token = "0x60006A4")]
			internal void <.ctor>b__29_0(Panel <p0>) { }

		}

		[CompilerGenerated]
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000260")]
		private Flags <flags>k__BackingField; //Field offset: 0x10
		[CompilerGenerated]
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000261")]
		private string <displayName>k__BackingField; //Field offset: 0x18
		[CompilerGenerated]
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000262")]
		private int <groupIndex>k__BackingField; //Field offset: 0x20
		[CompilerGenerated]
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000263")]
		private ObservableList<Widget> <children>k__BackingField; //Field offset: 0x28
		[CompilerGenerated]
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4000264")]
		private Action<Panel> onSetDirty; //Field offset: 0x30

		[Token(Token = "0x14000009")]
		public event Action<Panel> onSetDirty
		{
			[Address(RVA = "0x18F1138", Offset = "0x18F1138", Length = "0xB0")]
			[CompilerGenerated]
			[Token(Token = "0x600069A")]
			 add { } //Length: 176
			[Address(RVA = "0x18F0E4C", Offset = "0x18F0E4C", Length = "0xB0")]
			[CompilerGenerated]
			[Token(Token = "0x600069B")]
			 remove { } //Length: 176
		}

		[Token(Token = "0x17000099")]
		public private override ObservableList<Widget> children
		{
			[Address(RVA = "0x18F78DC", Offset = "0x18F78DC", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x6000698")]
			 get { } //Length: 8
			[Address(RVA = "0x18F78E4", Offset = "0x18F78E4", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x6000699")]
			private set { } //Length: 8
		}

		[Token(Token = "0x17000092")]
		public override string displayName
		{
			[Address(RVA = "0x18F7820", Offset = "0x18F7820", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x600068F")]
			 get { } //Length: 8
			[Address(RVA = "0x18F7828", Offset = "0x18F7828", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x6000690")]
			 set { } //Length: 8
		}

		[Token(Token = "0x17000098")]
		public bool editorForceUpdate
		{
			[Address(RVA = "0x18F78D0", Offset = "0x18F78D0", Length = "0xC")]
			[Token(Token = "0x6000697")]
			 get { } //Length: 12
		}

		[Token(Token = "0x17000091")]
		public Flags flags
		{
			[Address(RVA = "0x18F7810", Offset = "0x18F7810", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x600068D")]
			 get { } //Length: 8
			[Address(RVA = "0x18F7818", Offset = "0x18F7818", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x600068E")]
			 set { } //Length: 8
		}

		[Token(Token = "0x17000093")]
		public int groupIndex
		{
			[Address(RVA = "0x18F7830", Offset = "0x18F7830", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x6000691")]
			 get { } //Length: 8
			[Address(RVA = "0x18F7838", Offset = "0x18F7838", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x6000692")]
			 set { } //Length: 8
		}

		[Token(Token = "0x17000095")]
		public bool isEditorOnly
		{
			[Address(RVA = "0x18F7848", Offset = "0x18F7848", Length = "0xC")]
			[Token(Token = "0x6000694")]
			 get { } //Length: 12
		}

		[Token(Token = "0x17000097")]
		public bool isInactiveInEditor
		{
			[Address(RVA = "0x18F7860", Offset = "0x18F7860", Length = "0x70")]
			[Token(Token = "0x6000696")]
			 get { } //Length: 112
		}

		[Token(Token = "0x17000096")]
		public bool isRuntimeOnly
		{
			[Address(RVA = "0x18F7854", Offset = "0x18F7854", Length = "0xC")]
			[Token(Token = "0x6000695")]
			 get { } //Length: 12
		}

		[Token(Token = "0x17000094")]
		public override string queryPath
		{
			[Address(RVA = "0x18F7840", Offset = "0x18F7840", Length = "0x8")]
			[Token(Token = "0x6000693")]
			 get { } //Length: 8
		}

		[Address(RVA = "0x18F0F6C", Offset = "0x18F0F6C", Length = "0x1CC")]
		[Token(Token = "0x600069C")]
		public Panel() { }

		[Address(RVA = "0x18F1138", Offset = "0x18F1138", Length = "0xB0")]
		[CompilerGenerated]
		[Token(Token = "0x600069A")]
		public void add_onSetDirty(Action<Panel> value) { }

		[Address(RVA = "0x18F78DC", Offset = "0x18F78DC", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000698")]
		public override ObservableList<Widget> get_children() { }

		[Address(RVA = "0x18F7820", Offset = "0x18F7820", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600068F")]
		public override string get_displayName() { }

		[Address(RVA = "0x18F78D0", Offset = "0x18F78D0", Length = "0xC")]
		[Token(Token = "0x6000697")]
		public bool get_editorForceUpdate() { }

		[Address(RVA = "0x18F7810", Offset = "0x18F7810", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600068D")]
		public Flags get_flags() { }

		[Address(RVA = "0x18F7830", Offset = "0x18F7830", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000691")]
		public int get_groupIndex() { }

		[Address(RVA = "0x18F7848", Offset = "0x18F7848", Length = "0xC")]
		[Token(Token = "0x6000694")]
		public bool get_isEditorOnly() { }

		[Address(RVA = "0x18F7860", Offset = "0x18F7860", Length = "0x70")]
		[Token(Token = "0x6000696")]
		public bool get_isInactiveInEditor() { }

		[Address(RVA = "0x18F7854", Offset = "0x18F7854", Length = "0xC")]
		[Token(Token = "0x6000695")]
		public bool get_isRuntimeOnly() { }

		[Address(RVA = "0x18F7840", Offset = "0x18F7840", Length = "0x8")]
		[Token(Token = "0x6000693")]
		public override string get_queryPath() { }

		[Address(RVA = "0x18F799C", Offset = "0x18F799C", Length = "0xE8")]
		[Token(Token = "0x60006A0")]
		public virtual int GetHashCode() { }

		[Address(RVA = "0x18F78EC", Offset = "0x18F78EC", Length = "0x58")]
		[Token(Token = "0x600069D")]
		protected override void OnItemAdded(ObservableList<Widget> sender, ListChangedEventArgs<Widget> e) { }

		[Address(RVA = "0x18F7944", Offset = "0x18F7944", Length = "0x58")]
		[Token(Token = "0x600069E")]
		protected override void OnItemRemoved(ObservableList<Widget> sender, ListChangedEventArgs<Widget> e) { }

		[Address(RVA = "0x18F0E4C", Offset = "0x18F0E4C", Length = "0xB0")]
		[CompilerGenerated]
		[Token(Token = "0x600069B")]
		public void remove_onSetDirty(Action<Panel> value) { }

		[Address(RVA = "0x18F78E4", Offset = "0x18F78E4", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000699")]
		private void set_children(ObservableList<Widget> value) { }

		[Address(RVA = "0x18F7828", Offset = "0x18F7828", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000690")]
		public override void set_displayName(string value) { }

		[Address(RVA = "0x18F7818", Offset = "0x18F7818", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600068E")]
		public void set_flags(Flags value) { }

		[Address(RVA = "0x18F7838", Offset = "0x18F7838", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000692")]
		public void set_groupIndex(int value) { }

		[Address(RVA = "0x18F510C", Offset = "0x18F510C", Length = "0xD4")]
		[Token(Token = "0x600069F")]
		public void SetDirty() { }

		[Address(RVA = "0x18F7A84", Offset = "0x18F7A84", Length = "0x34")]
		[Token(Token = "0x60006A1")]
		private override int System.IComparable<UnityEngine.Rendering.DebugUI.Panel>.CompareTo(Panel other) { }

	}

	[Token(Token = "0x20000A4")]
	internal class ProgressBarValue : Value
	{
		[FieldOffset(Offset = "0x60")]
		[Token(Token = "0x400021C")]
		public float min; //Field offset: 0x60
		[FieldOffset(Offset = "0x64")]
		[Token(Token = "0x400021D")]
		public float max; //Field offset: 0x64

		[Address(RVA = "0x18EE13C", Offset = "0x18EE13C", Length = "0xC")]
		[Token(Token = "0x6000635")]
		public ProgressBarValue() { }

		[Address(RVA = "0x18F5F94", Offset = "0x18F5F94", Length = "0x10")]
		[CompilerGenerated]
		[Token(Token = "0x6000636")]
		internal static float <FormatString>g__Remap01|2_0(float v, float x0, float y0) { }

		[Address(RVA = "0x18F5EBC", Offset = "0x18F5EBC", Length = "0xD8")]
		[Token(Token = "0x6000634")]
		public virtual string FormatString(object value) { }

	}

	[Token(Token = "0x20000AC")]
	internal class RenderingLayerField : Field<RenderingLayerMask>, IContainer
	{
		[CompilerGenerated]
		[Token(Token = "0x20000AD")]
		private sealed class <>c__DisplayClass5_0
		{
			[FieldOffset(Offset = "0x10")]
			[Token(Token = "0x4000237")]
			public int index; //Field offset: 0x10
			[FieldOffset(Offset = "0x18")]
			[Token(Token = "0x4000238")]
			public RenderingLayerField <>4__this; //Field offset: 0x18

			[Address(RVA = "0x18F6734", Offset = "0x18F6734", Length = "0x8")]
			[Token(Token = "0x600065C")]
			public <>c__DisplayClass5_0() { }

			[Address(RVA = "0x18F6AF0", Offset = "0x18F6AF0", Length = "0x50")]
			[Token(Token = "0x600065D")]
			internal Color <Resize>b__0() { }

			[Address(RVA = "0x18F6B40", Offset = "0x18F6B40", Length = "0x50")]
			[Token(Token = "0x600065E")]
			internal void <Resize>b__1(Color value) { }

		}

		[Token(Token = "0x4000231")]
		private static readonly NameAndTooltip s_RenderingLayerColors; //Field offset: 0x0
		[FieldOffset(Offset = "0x60")]
		[Token(Token = "0x4000232")]
		private String[] m_RenderingLayersNames; //Field offset: 0x60
		[FieldOffset(Offset = "0x68")]
		[Token(Token = "0x4000233")]
		private int m_DefinedRenderingLayersCount; //Field offset: 0x68
		[FieldOffset(Offset = "0x70")]
		[Token(Token = "0x4000234")]
		private ObservableList<Widget> m_RenderingLayersColors; //Field offset: 0x70
		[CompilerGenerated]
		[FieldOffset(Offset = "0x78")]
		[Token(Token = "0x4000235")]
		private Func<Int32, Vector4> <getRenderingLayerColor>k__BackingField; //Field offset: 0x78
		[CompilerGenerated]
		[FieldOffset(Offset = "0x80")]
		[Token(Token = "0x4000236")]
		private Action<Vector4, Int32> <setRenderingLayerColor>k__BackingField; //Field offset: 0x80

		[Token(Token = "0x17000083")]
		public override ObservableList<Widget> children
		{
			[Address(RVA = "0x18F6810", Offset = "0x18F6810", Length = "0x70")]
			[Token(Token = "0x6000654")]
			 get { } //Length: 112
		}

		[Token(Token = "0x17000084")]
		public Func<Int32, Vector4> getRenderingLayerColor
		{
			[Address(RVA = "0x18F6880", Offset = "0x18F6880", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x6000655")]
			 get { } //Length: 8
			[Address(RVA = "0x18F6888", Offset = "0x18F6888", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x6000656")]
			 set { } //Length: 8
		}

		[Token(Token = "0x17000081")]
		private int maxRenderingLayerCount
		{
			[Address(RVA = "0x18F6340", Offset = "0x18F6340", Length = "0x50")]
			[Token(Token = "0x6000651")]
			private get { } //Length: 80
		}

		[Token(Token = "0x17000082")]
		public String[] renderingLayersNames
		{
			[Address(RVA = "0x18F67A0", Offset = "0x18F67A0", Length = "0x70")]
			[Token(Token = "0x6000653")]
			 get { } //Length: 112
		}

		[Token(Token = "0x17000085")]
		public Action<Vector4, Int32> setRenderingLayerColor
		{
			[Address(RVA = "0x18F6890", Offset = "0x18F6890", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x6000657")]
			 get { } //Length: 8
			[Address(RVA = "0x18F6898", Offset = "0x18F6898", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x6000658")]
			 set { } //Length: 8
		}

		[Address(RVA = "0x18F6A70", Offset = "0x18F6A70", Length = "0x80")]
		[Token(Token = "0x600065B")]
		private static RenderingLayerField() { }

		[Address(RVA = "0x18F6968", Offset = "0x18F6968", Length = "0x108")]
		[Token(Token = "0x600065A")]
		public RenderingLayerField() { }

		[Address(RVA = "0x18F68A0", Offset = "0x18F68A0", Length = "0xC8")]
		[Token(Token = "0x6000659")]
		internal virtual void GenerateQueryPath() { }

		[Address(RVA = "0x18F6810", Offset = "0x18F6810", Length = "0x70")]
		[Token(Token = "0x6000654")]
		public override ObservableList<Widget> get_children() { }

		[Address(RVA = "0x18F6880", Offset = "0x18F6880", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000655")]
		public Func<Int32, Vector4> get_getRenderingLayerColor() { }

		[Address(RVA = "0x18F6340", Offset = "0x18F6340", Length = "0x50")]
		[Token(Token = "0x6000651")]
		private int get_maxRenderingLayerCount() { }

		[Address(RVA = "0x18F67A0", Offset = "0x18F67A0", Length = "0x70")]
		[Token(Token = "0x6000653")]
		public String[] get_renderingLayersNames() { }

		[Address(RVA = "0x18F6890", Offset = "0x18F6890", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000657")]
		public Action<Vector4, Int32> get_setRenderingLayerColor() { }

		[Address(RVA = "0x18F6390", Offset = "0x18F6390", Length = "0x3A4")]
		[Token(Token = "0x6000652")]
		private void Resize() { }

		[Address(RVA = "0x18F6888", Offset = "0x18F6888", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000656")]
		public void set_getRenderingLayerColor(Func<Int32, Vector4> value) { }

		[Address(RVA = "0x18F6898", Offset = "0x18F6898", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000658")]
		public void set_setRenderingLayerColor(Action<Vector4, Int32> value) { }

	}

	[Token(Token = "0x20000BD")]
	internal class RuntimeDebugShadersMessageBox : MessageBox
	{
		[CompilerGenerated]
		[Token(Token = "0x20000BE")]
		private sealed class <>c
		{
			[Token(Token = "0x400025E")]
			public static readonly <>c <>9; //Field offset: 0x0
			[Token(Token = "0x400025F")]
			public static Func<Boolean> <>9__0_0; //Field offset: 0x8

			[Address(RVA = "0x18F7718", Offset = "0x18F7718", Length = "0x5C")]
			[Token(Token = "0x600068A")]
			private static <>c() { }

			[Address(RVA = "0x18F7774", Offset = "0x18F7774", Length = "0x8")]
			[Token(Token = "0x600068B")]
			public <>c() { }

			[Address(RVA = "0x18F777C", Offset = "0x18F777C", Length = "0x94")]
			[Token(Token = "0x600068C")]
			internal bool <.ctor>b__0_0() { }

		}


		[Address(RVA = "0x18F7614", Offset = "0x18F7614", Length = "0x104")]
		[Token(Token = "0x6000689")]
		public RuntimeDebugShadersMessageBox() { }

	}

	[Token(Token = "0x200009B")]
	internal class Table : Container
	{
		[Token(Token = "0x200009C")]
		internal class Row : Foldout
		{

			[Address(RVA = "0x18F5C2C", Offset = "0x18F5C2C", Length = "0x50")]
			[Token(Token = "0x6000610")]
			public Row() { }

		}

		[Token(Token = "0x4000206")]
		private static GUIStyle columnHeaderStyle; //Field offset: 0x0
		[FieldOffset(Offset = "0x50")]
		[Token(Token = "0x4000207")]
		public bool isReadOnly; //Field offset: 0x50
		[FieldOffset(Offset = "0x58")]
		[Token(Token = "0x4000208")]
		private Boolean[] m_Header; //Field offset: 0x58

		[Token(Token = "0x1700006A")]
		public Boolean[] VisibleColumns
		{
			[Address(RVA = "0x18F58EC", Offset = "0x18F58EC", Length = "0x23C")]
			[Token(Token = "0x600060C")]
			 get { } //Length: 572
		}

		[Address(RVA = "0x18F5BA4", Offset = "0x18F5BA4", Length = "0x88")]
		[Token(Token = "0x600060F")]
		private static Table() { }

		[Address(RVA = "0x18F5850", Offset = "0x18F5850", Length = "0x50")]
		[Token(Token = "0x6000609")]
		public Table() { }

		[Address(RVA = "0x18F58EC", Offset = "0x18F58EC", Length = "0x23C")]
		[Token(Token = "0x600060C")]
		public Boolean[] get_VisibleColumns() { }

		[Address(RVA = "0x18F5B28", Offset = "0x18F5B28", Length = "0x4C")]
		[Token(Token = "0x600060B")]
		public bool GetColumnVisibility(int index) { }

		[Address(RVA = "0x18F5B74", Offset = "0x18F5B74", Length = "0x18")]
		[Token(Token = "0x600060D")]
		protected virtual void OnItemAdded(ObservableList<Widget> sender, ListChangedEventArgs<Widget> e) { }

		[Address(RVA = "0x18F5B8C", Offset = "0x18F5B8C", Length = "0x18")]
		[Token(Token = "0x600060E")]
		protected virtual void OnItemRemoved(ObservableList<Widget> sender, ListChangedEventArgs<Widget> e) { }

		[Address(RVA = "0x18F58A0", Offset = "0x18F58A0", Length = "0x4C")]
		[Token(Token = "0x600060A")]
		public void SetColumnVisibility(int index, bool visible) { }

	}

	[Token(Token = "0x20000AA")]
	internal class UIntField : Field<UInt32>
	{
		[FieldOffset(Offset = "0x60")]
		[Token(Token = "0x4000228")]
		public Func<UInt32> min; //Field offset: 0x60
		[FieldOffset(Offset = "0x68")]
		[Token(Token = "0x4000229")]
		public Func<UInt32> max; //Field offset: 0x68
		[FieldOffset(Offset = "0x70")]
		[Token(Token = "0x400022A")]
		public uint incStep; //Field offset: 0x70
		[FieldOffset(Offset = "0x74")]
		[Token(Token = "0x400022B")]
		public uint intStepMult; //Field offset: 0x74

		[Address(RVA = "0x18F6220", Offset = "0x18F6220", Length = "0x54")]
		[Token(Token = "0x600064E")]
		public UIntField() { }

		[Address(RVA = "0x18F61B0", Offset = "0x18F61B0", Length = "0x70")]
		[Token(Token = "0x600064D")]
		public virtual uint ValidateValue(uint value) { }

	}

	[Token(Token = "0x20000A3")]
	internal class Value : Widget
	{
		[CompilerGenerated]
		[FieldOffset(Offset = "0x48")]
		[Token(Token = "0x4000219")]
		private Func<Object> <getter>k__BackingField; //Field offset: 0x48
		[FieldOffset(Offset = "0x50")]
		[Token(Token = "0x400021A")]
		public float refreshRate; //Field offset: 0x50
		[FieldOffset(Offset = "0x58")]
		[Token(Token = "0x400021B")]
		public string formatString; //Field offset: 0x58

		[Token(Token = "0x1700007A")]
		public Func<Object> getter
		{
			[Address(RVA = "0x18F5E10", Offset = "0x18F5E10", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x600062F")]
			 get { } //Length: 8
			[Address(RVA = "0x18F5E18", Offset = "0x18F5E18", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x6000630")]
			 set { } //Length: 8
		}

		[Address(RVA = "0x18EE0DC", Offset = "0x18EE0DC", Length = "0x60")]
		[Token(Token = "0x6000631")]
		public Value() { }

		[Address(RVA = "0x18F5E50", Offset = "0x18F5E50", Length = "0x6C")]
		[Token(Token = "0x6000633")]
		public override string FormatString(object value) { }

		[Address(RVA = "0x18F5E10", Offset = "0x18F5E10", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600062F")]
		public Func<Object> get_getter() { }

		[Address(RVA = "0x18F5E20", Offset = "0x18F5E20", Length = "0x30")]
		[Token(Token = "0x6000632")]
		public override object GetValue() { }

		[Address(RVA = "0x18F5E18", Offset = "0x18F5E18", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000630")]
		public void set_getter(Func<Object> value) { }

	}

	[Token(Token = "0x20000A5")]
	internal class ValueTuple : Widget
	{
		[FieldOffset(Offset = "0x48")]
		[Token(Token = "0x400021E")]
		public Value[] values; //Field offset: 0x48
		[FieldOffset(Offset = "0x50")]
		[Token(Token = "0x400021F")]
		public int pinnedElementIndex; //Field offset: 0x50

		[Token(Token = "0x1700007B")]
		public int numElements
		{
			[Address(RVA = "0x18F5FA4", Offset = "0x18F5FA4", Length = "0x18")]
			[Token(Token = "0x6000637")]
			 get { } //Length: 24
		}

		[Token(Token = "0x1700007C")]
		public float refreshRate
		{
			[Address(RVA = "0x18F5FBC", Offset = "0x18F5FBC", Length = "0x70")]
			[Token(Token = "0x6000638")]
			 get { } //Length: 112
		}

		[Address(RVA = "0x18EE0CC", Offset = "0x18EE0CC", Length = "0x10")]
		[Token(Token = "0x6000639")]
		public ValueTuple() { }

		[Address(RVA = "0x18F5FA4", Offset = "0x18F5FA4", Length = "0x18")]
		[Token(Token = "0x6000637")]
		public int get_numElements() { }

		[Address(RVA = "0x18F5FBC", Offset = "0x18F5FBC", Length = "0x70")]
		[Token(Token = "0x6000638")]
		public float get_refreshRate() { }

	}

	[Token(Token = "0x200009A")]
	internal class VBox : Container
	{

		[Address(RVA = "0x18F5800", Offset = "0x18F5800", Length = "0x50")]
		[Token(Token = "0x6000608")]
		public VBox() { }

	}

	[Token(Token = "0x20000B6")]
	internal class Vector2Field : Field<Vector2>
	{
		[FieldOffset(Offset = "0x60")]
		[Token(Token = "0x400024D")]
		public float incStep; //Field offset: 0x60
		[FieldOffset(Offset = "0x64")]
		[Token(Token = "0x400024E")]
		public float incStepMult; //Field offset: 0x64
		[FieldOffset(Offset = "0x68")]
		[Token(Token = "0x400024F")]
		public int decimals; //Field offset: 0x68

		[Address(RVA = "0x18F73AC", Offset = "0x18F73AC", Length = "0x5C")]
		[Token(Token = "0x6000682")]
		public Vector2Field() { }

	}

	[Token(Token = "0x20000B7")]
	internal class Vector3Field : Field<Vector3>
	{
		[FieldOffset(Offset = "0x60")]
		[Token(Token = "0x4000250")]
		public float incStep; //Field offset: 0x60
		[FieldOffset(Offset = "0x64")]
		[Token(Token = "0x4000251")]
		public float incStepMult; //Field offset: 0x64
		[FieldOffset(Offset = "0x68")]
		[Token(Token = "0x4000252")]
		public int decimals; //Field offset: 0x68

		[Address(RVA = "0x18F7408", Offset = "0x18F7408", Length = "0x5C")]
		[Token(Token = "0x6000683")]
		public Vector3Field() { }

	}

	[Token(Token = "0x20000B8")]
	internal class Vector4Field : Field<Vector4>
	{
		[FieldOffset(Offset = "0x60")]
		[Token(Token = "0x4000253")]
		public float incStep; //Field offset: 0x60
		[FieldOffset(Offset = "0x64")]
		[Token(Token = "0x4000254")]
		public float incStepMult; //Field offset: 0x64
		[FieldOffset(Offset = "0x68")]
		[Token(Token = "0x4000255")]
		public int decimals; //Field offset: 0x68

		[Address(RVA = "0x18F7464", Offset = "0x18F7464", Length = "0x5C")]
		[Token(Token = "0x6000684")]
		public Vector4Field() { }

	}

	[Token(Token = "0x200009E")]
	internal abstract class Widget
	{
		[Token(Token = "0x200009F")]
		internal struct NameAndTooltip
		{
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000216")]
			public string name; //Field offset: 0x0
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x4000217")]
			public string tooltip; //Field offset: 0x8

		}

		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400020F")]
		protected Panel m_Panel; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000210")]
		protected IContainer m_Parent; //Field offset: 0x18
		[CompilerGenerated]
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000211")]
		private Flags <flags>k__BackingField; //Field offset: 0x20
		[CompilerGenerated]
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000212")]
		private string <displayName>k__BackingField; //Field offset: 0x28
		[CompilerGenerated]
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4000213")]
		private string <tooltip>k__BackingField; //Field offset: 0x30
		[CompilerGenerated]
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x4000214")]
		private string <queryPath>k__BackingField; //Field offset: 0x38
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x4000215")]
		public Func<Boolean> isHiddenCallback; //Field offset: 0x40

		[Token(Token = "0x1700006E")]
		public override string displayName
		{
			[Address(RVA = "0x18F5CAC", Offset = "0x18F5CAC", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x6000617")]
			 get { } //Length: 8
			[Address(RVA = "0x18F5CB4", Offset = "0x18F5CB4", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x6000618")]
			 set { } //Length: 8
		}

		[Token(Token = "0x1700006D")]
		public Flags flags
		{
			[Address(RVA = "0x18F5C9C", Offset = "0x18F5C9C", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x6000615")]
			 get { } //Length: 8
			[Address(RVA = "0x18F5CA4", Offset = "0x18F5CA4", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x6000616")]
			 set { } //Length: 8
		}

		[Token(Token = "0x17000071")]
		public bool isEditorOnly
		{
			[Address(RVA = "0x18F5CDC", Offset = "0x18F5CDC", Length = "0xC")]
			[Token(Token = "0x600061D")]
			 get { } //Length: 12
		}

		[Token(Token = "0x17000074")]
		public bool isHidden
		{
			[Address(RVA = "0x18F5398", Offset = "0x18F5398", Length = "0x3C")]
			[Token(Token = "0x6000620")]
			 get { } //Length: 60
		}

		[Token(Token = "0x17000073")]
		public bool isInactiveInEditor
		{
			[Address(RVA = "0x18F5CF4", Offset = "0x18F5CF4", Length = "0x70")]
			[Token(Token = "0x600061F")]
			 get { } //Length: 112
		}

		[Token(Token = "0x17000072")]
		public bool isRuntimeOnly
		{
			[Address(RVA = "0x18F5CE8", Offset = "0x18F5CE8", Length = "0xC")]
			[Token(Token = "0x600061E")]
			 get { } //Length: 12
		}

		[Token(Token = "0x17000075")]
		public NameAndTooltip nameAndTooltip
		{
			[Address(RVA = "0x18F5DF0", Offset = "0x18F5DF0", Length = "0x8")]
			[Token(Token = "0x6000623")]
			 set { } //Length: 8
		}

		[Token(Token = "0x1700006B")]
		public internal override Panel panel
		{
			[Address(RVA = "0x18F5C7C", Offset = "0x18F5C7C", Length = "0x8")]
			[Token(Token = "0x6000611")]
			 get { } //Length: 8
			[Address(RVA = "0x18F5C84", Offset = "0x18F5C84", Length = "0x8")]
			[Token(Token = "0x6000612")]
			internal set { } //Length: 8
		}

		[Token(Token = "0x1700006C")]
		public internal override IContainer parent
		{
			[Address(RVA = "0x18F5C8C", Offset = "0x18F5C8C", Length = "0x8")]
			[Token(Token = "0x6000613")]
			 get { } //Length: 8
			[Address(RVA = "0x18F5C94", Offset = "0x18F5C94", Length = "0x8")]
			[Token(Token = "0x6000614")]
			internal set { } //Length: 8
		}

		[Token(Token = "0x17000070")]
		public private override string queryPath
		{
			[Address(RVA = "0x18F5CCC", Offset = "0x18F5CCC", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x600061B")]
			 get { } //Length: 8
			[Address(RVA = "0x18F5CD4", Offset = "0x18F5CD4", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x600061C")]
			private set { } //Length: 8
		}

		[Token(Token = "0x1700006F")]
		public string tooltip
		{
			[Address(RVA = "0x18F5CBC", Offset = "0x18F5CBC", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x6000619")]
			 get { } //Length: 8
			[Address(RVA = "0x18F5CC4", Offset = "0x18F5CC4", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x600061A")]
			 set { } //Length: 8
		}

		[Address(RVA = "0x18F4EF8", Offset = "0x18F4EF8", Length = "0x8")]
		[Token(Token = "0x6000624")]
		protected Widget() { }

		[Address(RVA = "0x18F4FC0", Offset = "0x18F4FC0", Length = "0xE4")]
		[Token(Token = "0x6000621")]
		internal override void GenerateQueryPath() { }

		[Address(RVA = "0x18F5CAC", Offset = "0x18F5CAC", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000617")]
		public override string get_displayName() { }

		[Address(RVA = "0x18F5C9C", Offset = "0x18F5C9C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000615")]
		public Flags get_flags() { }

		[Address(RVA = "0x18F5CDC", Offset = "0x18F5CDC", Length = "0xC")]
		[Token(Token = "0x600061D")]
		public bool get_isEditorOnly() { }

		[Address(RVA = "0x18F5398", Offset = "0x18F5398", Length = "0x3C")]
		[Token(Token = "0x6000620")]
		public bool get_isHidden() { }

		[Address(RVA = "0x18F5CF4", Offset = "0x18F5CF4", Length = "0x70")]
		[Token(Token = "0x600061F")]
		public bool get_isInactiveInEditor() { }

		[Address(RVA = "0x18F5CE8", Offset = "0x18F5CE8", Length = "0xC")]
		[Token(Token = "0x600061E")]
		public bool get_isRuntimeOnly() { }

		[Address(RVA = "0x18F5C7C", Offset = "0x18F5C7C", Length = "0x8")]
		[Token(Token = "0x6000611")]
		public override Panel get_panel() { }

		[Address(RVA = "0x18F5C8C", Offset = "0x18F5C8C", Length = "0x8")]
		[Token(Token = "0x6000613")]
		public override IContainer get_parent() { }

		[Address(RVA = "0x18F5CCC", Offset = "0x18F5CCC", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600061B")]
		public override string get_queryPath() { }

		[Address(RVA = "0x18F5CBC", Offset = "0x18F5CBC", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000619")]
		public string get_tooltip() { }

		[Address(RVA = "0x18F5D64", Offset = "0x18F5D64", Length = "0x8C")]
		[Token(Token = "0x6000622")]
		public virtual int GetHashCode() { }

		[Address(RVA = "0x18F5CB4", Offset = "0x18F5CB4", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000618")]
		public override void set_displayName(string value) { }

		[Address(RVA = "0x18F5CA4", Offset = "0x18F5CA4", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000616")]
		public void set_flags(Flags value) { }

		[Address(RVA = "0x18F5DF0", Offset = "0x18F5DF0", Length = "0x8")]
		[Token(Token = "0x6000623")]
		public void set_nameAndTooltip(NameAndTooltip value) { }

		[Address(RVA = "0x18F5C84", Offset = "0x18F5C84", Length = "0x8")]
		[Token(Token = "0x6000612")]
		internal override void set_panel(Panel value) { }

		[Address(RVA = "0x18F5C94", Offset = "0x18F5C94", Length = "0x8")]
		[Token(Token = "0x6000614")]
		internal override void set_parent(IContainer value) { }

		[Address(RVA = "0x18F5CD4", Offset = "0x18F5CD4", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600061C")]
		private void set_queryPath(string value) { }

		[Address(RVA = "0x18F5CC4", Offset = "0x18F5CC4", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600061A")]
		public void set_tooltip(string value) { }

	}


	[Address(RVA = "0x18F4A6C", Offset = "0x18F4A6C", Length = "0x8")]
	[Token(Token = "0x60005ED")]
	public DebugUI() { }

}

