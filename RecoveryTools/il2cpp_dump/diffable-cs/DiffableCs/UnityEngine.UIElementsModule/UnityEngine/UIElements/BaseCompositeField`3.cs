namespace UnityEngine.UIElements;

[MovedFrom(True, "UnityEditor.UIElements", "UnityEditor.UIElementsModule", null)]
[Token(Token = "0x2000071")]
public abstract class BaseCompositeField : BaseField<TValueType>
{
	[CompilerGenerated]
	[Token(Token = "0x2000074")]
	private sealed class <>c__DisplayClass18_0
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400022D")]
		public FieldDescription<TValueType, TField, TFieldValue> desc; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400022E")]
		public TField field; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400022F")]
		public BaseCompositeField<TValueType, TField, TFieldValue> <>4__this; //Field offset: 0x0

		[Address(RVA = "0xF6C864", Offset = "0xF6C864", Length = "0x8")]
		[Token(Token = "0x600041E")]
		public <>c__DisplayClass18_0() { }

		[Address(RVA = "0xF6C86C", Offset = "0xF6C86C", Length = "0x298")]
		[Token(Token = "0x600041F")]
		internal TFieldValue <.ctor>b__0(TFieldValue newValue) { }

		[Address(RVA = "0xF6CB04", Offset = "0xF6CB04", Length = "0x444")]
		[Token(Token = "0x6000420")]
		internal void <.ctor>b__1(ChangeEvent<TFieldValue> e) { }

	}

	[Token(Token = "0x2000072")]
	public struct FieldDescription
	{
		[Token(Token = "0x2000073")]
		internal sealed class WriteDelegate : MulticastDelegate
		{

			[Address(RVA = "0x10CAA48", Offset = "0x10CAA48", Length = "0xA4")]
			[Token(Token = "0x600041C")]
			public WriteDelegate(object object, IntPtr method) { }

			[Address(RVA = "0x10CAAEC", Offset = "0x10CAAEC", Length = "0x14")]
			[Token(Token = "0x600041D")]
			public override void Invoke(ref TValueType val, TFieldValue fieldValue) { }

		}

		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000229")]
		internal readonly string name; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400022A")]
		internal readonly string ussName; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400022B")]
		internal readonly Func<TValueType, TFieldValue> read; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400022C")]
		internal readonly WriteDelegate<TValueType, TField, TFieldValue> write; //Field offset: 0x0

		[Address(RVA = "0xFE8B04", Offset = "0xFE8B04", Length = "0xC")]
		[Token(Token = "0x600041B")]
		public FieldDescription(string name, string ussName, Func<TValueType, TFieldValue> read, WriteDelegate<TValueType, TField, TFieldValue> write) { }

	}

	[Token(Token = "0x4000220")]
	public static readonly string ussClassName; //Field offset: 0x0
	[Token(Token = "0x4000221")]
	public static readonly string labelUssClassName; //Field offset: 0x0
	[Token(Token = "0x4000222")]
	public static readonly string inputUssClassName; //Field offset: 0x0
	[Token(Token = "0x4000223")]
	public static readonly string spacerUssClassName; //Field offset: 0x0
	[Token(Token = "0x4000224")]
	public static readonly string multilineVariantUssClassName; //Field offset: 0x0
	[Token(Token = "0x4000225")]
	public static readonly string fieldGroupUssClassName; //Field offset: 0x0
	[Token(Token = "0x4000226")]
	public static readonly string fieldUssClassName; //Field offset: 0x0
	[Token(Token = "0x4000227")]
	public static readonly string firstFieldVariantUssClassName; //Field offset: 0x0
	[Token(Token = "0x4000228")]
	public static readonly string twoLinesVariantUssClassName; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400021D")]
	private List<TField> m_Fields; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400021E")]
	private bool m_ShouldUpdateDisplay; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400021F")]
	private bool m_ForceUpdateDisplay; //Field offset: 0x0

	[Address(RVA = "0xF8F51C", Offset = "0xF8F51C", Length = "0x6AC")]
	[Token(Token = "0x600041A")]
	private static BaseCompositeField`3() { }

	[Address(RVA = "0xF8E554", Offset = "0xF8E554", Length = "0x8D4")]
	[Token(Token = "0x6000415")]
	protected BaseCompositeField`3(string label, int fieldsByLine) { }

	[Token(Token = "0x6000414")]
	internal abstract FieldDescription<TValueType, TField, TFieldValue>[] DescribeFields() { }

	[Address(RVA = "0xF8E474", Offset = "0xF8E474", Length = "0xE0")]
	[Token(Token = "0x6000413")]
	private VisualElement GetSpacer() { }

	[Address(RVA = "0xF8F2D0", Offset = "0xF8F2D0", Length = "0x6C")]
	[Token(Token = "0x6000418")]
	internal virtual void OnViewDataReady() { }

	[Address(RVA = "0xF8F050", Offset = "0xF8F050", Length = "0x280")]
	[Token(Token = "0x6000417")]
	public virtual void SetValueWithoutNotify(TValueType newValue) { }

	[Address(RVA = "0xF8EE28", Offset = "0xF8EE28", Length = "0x228")]
	[Token(Token = "0x6000416")]
	private void UpdateDisplay() { }

	[Address(RVA = "0xF8F33C", Offset = "0xF8F33C", Length = "0x1E0")]
	[Token(Token = "0x6000419")]
	protected virtual void UpdateMixedValueContent() { }

}

