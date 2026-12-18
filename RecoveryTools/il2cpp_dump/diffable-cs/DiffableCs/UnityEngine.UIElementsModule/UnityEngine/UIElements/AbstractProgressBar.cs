namespace UnityEngine.UIElements;

[Token(Token = "0x200012A")]
public abstract class AbstractProgressBar : BindableElement, INotifyValueChanged<Single>
{
	[Obsolete("UxmlTraits is deprecated and will be removed. Use UxmlElementAttribute instead.", False)]
	[Token(Token = "0x200012B")]
	internal class UxmlTraits : UxmlTraits
	{
		[FieldOffset(Offset = "0x90")]
		[Token(Token = "0x40005CD")]
		private UxmlFloatAttributeDescription m_LowValue; //Field offset: 0x90
		[FieldOffset(Offset = "0x98")]
		[Token(Token = "0x40005CE")]
		private UxmlFloatAttributeDescription m_HighValue; //Field offset: 0x98
		[FieldOffset(Offset = "0xA0")]
		[Token(Token = "0x40005CF")]
		private UxmlFloatAttributeDescription m_Value; //Field offset: 0xA0
		[FieldOffset(Offset = "0xA8")]
		[Token(Token = "0x40005D0")]
		private UxmlStringAttributeDescription m_Title; //Field offset: 0xA8

		[Address(RVA = "0x1C4FDEC", Offset = "0x1C4FDEC", Length = "0x1DC")]
		[Token(Token = "0x6000943")]
		public UxmlTraits() { }

		[Address(RVA = "0x1C4FC10", Offset = "0x1C4FC10", Length = "0x1DC")]
		[Token(Token = "0x6000942")]
		public virtual void Init(VisualElement ve, IUxmlAttributes bag, CreationContext cc) { }

	}

	[Token(Token = "0x40005BD")]
	internal static readonly BindingId titleProperty; //Field offset: 0x0
	[Token(Token = "0x40005BE")]
	internal static readonly BindingId lowValueProperty; //Field offset: 0x98
	[Token(Token = "0x40005BF")]
	internal static readonly BindingId highValueProperty; //Field offset: 0x130
	[Token(Token = "0x40005C0")]
	internal static readonly BindingId valueProperty; //Field offset: 0x1C8
	[Token(Token = "0x40005C1")]
	public static readonly string ussClassName; //Field offset: 0x260
	[Token(Token = "0x40005C2")]
	public static readonly string containerUssClassName; //Field offset: 0x268
	[Token(Token = "0x40005C3")]
	public static readonly string titleUssClassName; //Field offset: 0x270
	[Token(Token = "0x40005C4")]
	public static readonly string titleContainerUssClassName; //Field offset: 0x278
	[Token(Token = "0x40005C5")]
	public static readonly string progressUssClassName; //Field offset: 0x280
	[Token(Token = "0x40005C6")]
	public static readonly string backgroundUssClassName; //Field offset: 0x288
	[FieldOffset(Offset = "0x4B8")]
	[Token(Token = "0x40005C7")]
	private readonly VisualElement m_Background; //Field offset: 0x4B8
	[FieldOffset(Offset = "0x4C0")]
	[Token(Token = "0x40005C8")]
	private readonly VisualElement m_Progress; //Field offset: 0x4C0
	[FieldOffset(Offset = "0x4C8")]
	[Token(Token = "0x40005C9")]
	private readonly Label m_Title; //Field offset: 0x4C8
	[FieldOffset(Offset = "0x4D0")]
	[Token(Token = "0x40005CA")]
	private float m_LowValue; //Field offset: 0x4D0
	[FieldOffset(Offset = "0x4D4")]
	[Token(Token = "0x40005CB")]
	private float m_HighValue; //Field offset: 0x4D4
	[FieldOffset(Offset = "0x4D8")]
	[Token(Token = "0x40005CC")]
	private float m_Value; //Field offset: 0x4D8

	[CreateProperty]
	[Token(Token = "0x1700018E")]
	public float highValue
	{
		[Address(RVA = "0x1C4F178", Offset = "0x1C4F178", Length = "0x8")]
		[Token(Token = "0x6000938")]
		 get { } //Length: 8
		[Address(RVA = "0x1C4F180", Offset = "0x1C4F180", Length = "0x104")]
		[Token(Token = "0x6000939")]
		 set { } //Length: 260
	}

	[CreateProperty]
	[Token(Token = "0x1700018D")]
	public float lowValue
	{
		[Address(RVA = "0x1C4EF4C", Offset = "0x1C4EF4C", Length = "0x8")]
		[Token(Token = "0x6000936")]
		 get { } //Length: 8
		[Address(RVA = "0x1C4EF54", Offset = "0x1C4EF54", Length = "0x104")]
		[Token(Token = "0x6000937")]
		 set { } //Length: 260
	}

	[CreateProperty]
	[Token(Token = "0x1700018C")]
	public string title
	{
		[Address(RVA = "0x1C4EE50", Offset = "0x1C4EE50", Length = "0x20")]
		[Token(Token = "0x6000934")]
		 get { } //Length: 32
		[Address(RVA = "0x1C4EE70", Offset = "0x1C4EE70", Length = "0xDC")]
		[Token(Token = "0x6000935")]
		 set { } //Length: 220
	}

	[CreateProperty]
	[Token(Token = "0x1700018F")]
	public override float value
	{
		[Address(RVA = "0x1C4F54C", Offset = "0x1C4F54C", Length = "0x8")]
		[Token(Token = "0x600093C")]
		 get { } //Length: 8
		[Address(RVA = "0x1C4F554", Offset = "0x1C4F554", Length = "0x26C")]
		[Token(Token = "0x600093D")]
		 set { } //Length: 620
	}

	[Address(RVA = "0x1C4F980", Offset = "0x1C4F980", Length = "0x290")]
	[Token(Token = "0x6000941")]
	private static AbstractProgressBar() { }

	[Address(RVA = "0x1C4F284", Offset = "0x1C4F284", Length = "0x2A4")]
	[Token(Token = "0x600093A")]
	public AbstractProgressBar() { }

	[Address(RVA = "0x1C4F7E8", Offset = "0x1C4F7E8", Length = "0x198")]
	[Token(Token = "0x6000940")]
	private float CalculateOppositeProgressWidth(float width) { }

	[Address(RVA = "0x1C4F178", Offset = "0x1C4F178", Length = "0x8")]
	[Token(Token = "0x6000938")]
	public float get_highValue() { }

	[Address(RVA = "0x1C4EF4C", Offset = "0x1C4EF4C", Length = "0x8")]
	[Token(Token = "0x6000936")]
	public float get_lowValue() { }

	[Address(RVA = "0x1C4EE50", Offset = "0x1C4EE50", Length = "0x20")]
	[Token(Token = "0x6000934")]
	public string get_title() { }

	[Address(RVA = "0x1C4F54C", Offset = "0x1C4F54C", Length = "0x8")]
	[Token(Token = "0x600093C")]
	public override float get_value() { }

	[Address(RVA = "0x1C4F528", Offset = "0x1C4F528", Length = "0x24")]
	[Token(Token = "0x600093B")]
	private void OnGeometryChanged(GeometryChangedEvent e) { }

	[Address(RVA = "0x1C4F180", Offset = "0x1C4F180", Length = "0x104")]
	[Token(Token = "0x6000939")]
	public void set_highValue(float value) { }

	[Address(RVA = "0x1C4EF54", Offset = "0x1C4EF54", Length = "0x104")]
	[Token(Token = "0x6000937")]
	public void set_lowValue(float value) { }

	[Address(RVA = "0x1C4EE70", Offset = "0x1C4EE70", Length = "0xDC")]
	[Token(Token = "0x6000935")]
	public void set_title(string value) { }

	[Address(RVA = "0x1C4F554", Offset = "0x1C4F554", Length = "0x26C")]
	[Token(Token = "0x600093D")]
	public override void set_value(float value) { }

	[Address(RVA = "0x1C4F058", Offset = "0x1C4F058", Length = "0x120")]
	[Token(Token = "0x600093F")]
	private void SetProgress(float p) { }

	[Address(RVA = "0x1C4F7C0", Offset = "0x1C4F7C0", Length = "0x28")]
	[Token(Token = "0x600093E")]
	public override void SetValueWithoutNotify(float newValue) { }

}

