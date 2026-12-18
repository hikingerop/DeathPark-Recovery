namespace UnityEngine.UIElements;

[Token(Token = "0x2000131")]
public class RadioButtonGroup : BaseField<Int32>, IGroupBox
{
	[CompilerGenerated]
	[Token(Token = "0x2000134")]
	private sealed class <get_choices>d__17 : IEnumerable<String>, IEnumerable, IEnumerator<String>, IEnumerator, IDisposable
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40005E7")]
		private int <>1__state; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40005E8")]
		private string <>2__current; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x40005E9")]
		private int <>l__initialThreadId; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x40005EA")]
		public RadioButtonGroup <>4__this; //Field offset: 0x28
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x40005EB")]
		private PooledObject<List`1<RadioButton>> <_>5__1; //Field offset: 0x30
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x40005EC")]
		private List<RadioButton> <radioButtons>5__2; //Field offset: 0x40
		[FieldOffset(Offset = "0x48")]
		[Token(Token = "0x40005ED")]
		private Enumerator<RadioButton> <>s__3; //Field offset: 0x48
		[FieldOffset(Offset = "0x60")]
		[Token(Token = "0x40005EE")]
		private RadioButton <button>5__4; //Field offset: 0x60

		[Token(Token = "0x17000194")]
		private override string System.Collections.Generic.IEnumerator<System.String>.Current
		{
			[Address(RVA = "0x1C52F68", Offset = "0x1C52F68", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x6000971")]
			private get { } //Length: 8
		}

		[Token(Token = "0x17000195")]
		private override object System.Collections.IEnumerator.Current
		{
			[Address(RVA = "0x1C52FA8", Offset = "0x1C52FA8", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x6000973")]
			private get { } //Length: 8
		}

		[Address(RVA = "0x1C50C1C", Offset = "0x1C50C1C", Length = "0x34")]
		[DebuggerHidden]
		[Token(Token = "0x600096C")]
		public <get_choices>d__17(int <>1__state) { }

		[Address(RVA = "0x1C52F18", Offset = "0x1C52F18", Length = "0x50")]
		[Token(Token = "0x600096F")]
		private void <>m__Finally1() { }

		[Address(RVA = "0x1C52EC8", Offset = "0x1C52EC8", Length = "0x50")]
		[Token(Token = "0x6000970")]
		private void <>m__Finally2() { }

		[Address(RVA = "0x1C52C30", Offset = "0x1C52C30", Length = "0x298")]
		[Token(Token = "0x600096E")]
		private override bool MoveNext() { }

		[Address(RVA = "0x1C52FB0", Offset = "0x1C52FB0", Length = "0x9C")]
		[DebuggerHidden]
		[Token(Token = "0x6000974")]
		private override IEnumerator<String> System.Collections.Generic.IEnumerable<System.String>.GetEnumerator() { }

		[Address(RVA = "0x1C52F68", Offset = "0x1C52F68", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x6000971")]
		private override string System.Collections.Generic.IEnumerator<System.String>.get_Current() { }

		[Address(RVA = "0x1C5304C", Offset = "0x1C5304C", Length = "0x4")]
		[DebuggerHidden]
		[Token(Token = "0x6000975")]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[Address(RVA = "0x1C52FA8", Offset = "0x1C52FA8", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x6000973")]
		private override object System.Collections.IEnumerator.get_Current() { }

		[Address(RVA = "0x1C52F70", Offset = "0x1C52F70", Length = "0x38")]
		[DebuggerHidden]
		[Token(Token = "0x6000972")]
		private override void System.Collections.IEnumerator.Reset() { }

		[Address(RVA = "0x1C52B84", Offset = "0x1C52B84", Length = "0xAC")]
		[DebuggerHidden]
		[Token(Token = "0x600096D")]
		private override void System.IDisposable.Dispose() { }

	}

	[Obsolete("UxmlFactory is deprecated and will be removed. Use UxmlElementAttribute instead.", False)]
	[Token(Token = "0x2000132")]
	internal class UxmlFactory : UxmlFactory<RadioButtonGroup, UxmlTraits>
	{

		[Address(RVA = "0x1C52970", Offset = "0x1C52970", Length = "0x48")]
		[Token(Token = "0x6000969")]
		public UxmlFactory() { }

	}

	[Obsolete("UxmlTraits is deprecated and will be removed. Use UxmlElementAttribute instead.", False)]
	[Token(Token = "0x2000133")]
	internal class UxmlTraits : BaseFieldTraits<Int32, UxmlIntAttributeDescription>
	{
		[FieldOffset(Offset = "0xA0")]
		[Token(Token = "0x40005E6")]
		private UxmlStringAttributeDescription m_Choices; //Field offset: 0xA0

		[Address(RVA = "0x1C52AEC", Offset = "0x1C52AEC", Length = "0x98")]
		[Token(Token = "0x600096B")]
		public UxmlTraits() { }

		[Address(RVA = "0x1C529B8", Offset = "0x1C529B8", Length = "0x134")]
		[Token(Token = "0x600096A")]
		public virtual void Init(VisualElement ve, IUxmlAttributes bag, CreationContext cc) { }

	}

	[Token(Token = "0x40005D9")]
	internal static readonly BindingId choicesProperty; //Field offset: 0x0
	[Token(Token = "0x40005DA")]
	public static readonly string ussClassName; //Field offset: 0x98
	[Token(Token = "0x40005DB")]
	public static readonly string containerUssClassName; //Field offset: 0xA0
	[Token(Token = "0x40005DC")]
	internal static readonly string containerName; //Field offset: 0xA8
	[Token(Token = "0x40005DD")]
	internal static readonly string choicesContainerName; //Field offset: 0xB0
	[FieldOffset(Offset = "0x538")]
	[Token(Token = "0x40005DE")]
	private VisualElement m_ChoiceRadioButtonContainer; //Field offset: 0x538
	[FieldOffset(Offset = "0x540")]
	[Token(Token = "0x40005DF")]
	private VisualElement m_ContentContainer; //Field offset: 0x540
	[FieldOffset(Offset = "0x548")]
	[Token(Token = "0x40005E0")]
	private UQueryBuilder<RadioButton> m_GetAllRadioButtonsQuery; //Field offset: 0x548
	[FieldOffset(Offset = "0x578")]
	[Token(Token = "0x40005E1")]
	private readonly List<RadioButton> m_RegisteredRadioButtons; //Field offset: 0x578
	[FieldOffset(Offset = "0x580")]
	[Token(Token = "0x40005E2")]
	private RadioButton m_SelectedRadioButton; //Field offset: 0x580
	[FieldOffset(Offset = "0x588")]
	[Token(Token = "0x40005E3")]
	private EventCallback<ChangeEvent`1<Boolean>> m_RadioButtonValueChangedCallback; //Field offset: 0x588
	[FieldOffset(Offset = "0x590")]
	[Token(Token = "0x40005E4")]
	private bool m_UpdatingButtons; //Field offset: 0x590
	[FieldOffset(Offset = "0x598")]
	[Token(Token = "0x40005E5")]
	private List<String> m_Choices; //Field offset: 0x598

	[CreateProperty]
	[Token(Token = "0x17000191")]
	public IEnumerable<String> choices
	{
		[Address(RVA = "0x1C50BA8", Offset = "0x1C50BA8", Length = "0x74")]
		[IteratorStateMachine(typeof(<get_choices>d__17))]
		[Token(Token = "0x6000956")]
		 get { } //Length: 116
		[Address(RVA = "0x1C50C50", Offset = "0x1C50C50", Length = "0x164")]
		[Token(Token = "0x6000957")]
		 set { } //Length: 356
	}

	[Token(Token = "0x17000192")]
	internal List<String> choicesList
	{
		[Address(RVA = "0x1C516C8", Offset = "0x1C516C8", Length = "0x4")]
		[Token(Token = "0x6000959")]
		internal set { } //Length: 4
	}

	[Token(Token = "0x17000193")]
	public virtual VisualElement contentContainer
	{
		[Address(RVA = "0x1C516CC", Offset = "0x1C516CC", Length = "0x10")]
		[Token(Token = "0x600095A")]
		 get { } //Length: 16
	}

	[Address(RVA = "0x1C52834", Offset = "0x1C52834", Length = "0x134")]
	[Token(Token = "0x6000966")]
	private static RadioButtonGroup() { }

	[Address(RVA = "0x1C516E8", Offset = "0x1C516E8", Length = "0x384")]
	[Token(Token = "0x600095C")]
	public RadioButtonGroup(string label, List<String> radioButtonChoices = null) { }

	[Address(RVA = "0x1C516DC", Offset = "0x1C516DC", Length = "0xC")]
	[Token(Token = "0x600095B")]
	public RadioButtonGroup() { }

	[Address(RVA = "0x1C52968", Offset = "0x1C52968", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000968")]
	private void <ScheduleRadioButtons>b__31_0() { }

	[Address(RVA = "0x1C50DB4", Offset = "0x1C50DB4", Length = "0x4C8")]
	[CompilerGenerated]
	[Token(Token = "0x6000967")]
	internal static bool <set_choices>g__AreListEqual|18_0(List<String> list1, IEnumerable<String> list2) { }

	[Address(RVA = "0x1C50BA8", Offset = "0x1C50BA8", Length = "0x74")]
	[IteratorStateMachine(typeof(<get_choices>d__17))]
	[Token(Token = "0x6000956")]
	public IEnumerable<String> get_choices() { }

	[Address(RVA = "0x1C516CC", Offset = "0x1C516CC", Length = "0x10")]
	[Token(Token = "0x600095A")]
	public virtual VisualElement get_contentContainer() { }

	[Address(RVA = "0x1C51C8C", Offset = "0x1C51C8C", Length = "0xF4")]
	[Token(Token = "0x600095F")]
	private void GetAllRadioButtons(List<RadioButton> radioButtons) { }

	[Address(RVA = "0x1C51A6C", Offset = "0x1C51A6C", Length = "0x220")]
	[Token(Token = "0x600095D")]
	private void RadioButtonValueChangedCallback(ChangeEvent<Boolean> evt) { }

	[Address(RVA = "0x1C5127C", Offset = "0x1C5127C", Length = "0x33C")]
	[Token(Token = "0x6000958")]
	private void RebuildRadioButtonsFromChoices() { }

	[Address(RVA = "0x1C5239C", Offset = "0x1C5239C", Length = "0x21C")]
	[Token(Token = "0x6000962")]
	private void RegisterRadioButton(RadioButton radioButton) { }

	[Address(RVA = "0x1C515B8", Offset = "0x1C515B8", Length = "0x110")]
	[Token(Token = "0x6000961")]
	private void ScheduleRadioButtons() { }

	[Address(RVA = "0x1C50C50", Offset = "0x1C50C50", Length = "0x164")]
	[Token(Token = "0x6000957")]
	public void set_choices(IEnumerable<String> value) { }

	[Address(RVA = "0x1C516C8", Offset = "0x1C516C8", Length = "0x4")]
	[Token(Token = "0x6000959")]
	internal void set_choicesList(List<String> value) { }

	[Address(RVA = "0x1C51D80", Offset = "0x1C51D80", Length = "0x6C")]
	[Token(Token = "0x600095E")]
	public virtual void SetValueWithoutNotify(int newValue) { }

	[Address(RVA = "0x1C52678", Offset = "0x1C52678", Length = "0xC4")]
	[Token(Token = "0x6000964")]
	private override void UnityEngine.UIElements.IGroupBox.OnOptionAdded(IGroupBoxOption option) { }

	[Address(RVA = "0x1C5273C", Offset = "0x1C5273C", Length = "0xF8")]
	[Token(Token = "0x6000965")]
	private override void UnityEngine.UIElements.IGroupBox.OnOptionRemoved(IGroupBoxOption option) { }

	[Address(RVA = "0x1C525B8", Offset = "0x1C525B8", Length = "0xC0")]
	[Token(Token = "0x6000963")]
	private void UnregisterRadioButton(RadioButton radioButton) { }

	[Address(RVA = "0x1C51DEC", Offset = "0x1C51DEC", Length = "0x5B0")]
	[Token(Token = "0x6000960")]
	private void UpdateRadioButtons(bool notify) { }

}

