namespace UnityEngine.UIElements;

[MovedFrom(True, "UnityEditor.UIElements", "UnityEditor.UIElementsModule", null)]
[Token(Token = "0x200015A")]
public abstract class TextValueField : TextInputBaseField<TValueType>, IValueField<TValueType>
{
	[Token(Token = "0x200015B")]
	internal abstract class TextValueInput : TextInputBase<TValueType>
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40006DF")]
		private string <formatString>k__BackingField; //Field offset: 0x0

		[Token(Token = "0x170001CD")]
		protected abstract string allowedCharacters
		{
			[Token(Token = "0x6000A93")]
			 get { } //Length: 0
		}

		[Token(Token = "0x170001CE")]
		public string formatString
		{
			[Address(RVA = "0x1070C58", Offset = "0x1070C58", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x6000A94")]
			 get { } //Length: 8
			[Address(RVA = "0x1070C60", Offset = "0x1070C60", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x6000A95")]
			 set { } //Length: 8
		}

		[Token(Token = "0x170001CC")]
		private TextValueField<TValueType> textValueFieldParent
		{
			[Address(RVA = "0x1070A3C", Offset = "0x1070A3C", Length = "0x80")]
			[Token(Token = "0x6000A90")]
			private get { } //Length: 128
		}

		[Address(RVA = "0x1070ABC", Offset = "0x1070ABC", Length = "0x134")]
		[Token(Token = "0x6000A91")]
		protected TextValueInput() { }

		[Address(RVA = "0x1070BF0", Offset = "0x1070BF0", Length = "0x68")]
		[Token(Token = "0x6000A92")]
		internal virtual bool AcceptCharacter(char c) { }

		[Token(Token = "0x6000A96")]
		public abstract void ApplyInputDeviceDelta(Vector3 delta, DeltaSpeed speed, TValueType startValue) { }

		[Token(Token = "0x6000A93")]
		protected abstract string get_allowedCharacters() { }

		[Address(RVA = "0x1070C58", Offset = "0x1070C58", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000A94")]
		public string get_formatString() { }

		[Address(RVA = "0x1070A3C", Offset = "0x1070A3C", Length = "0x80")]
		[Token(Token = "0x6000A90")]
		private TextValueField<TValueType> get_textValueFieldParent() { }

		[Address(RVA = "0x1070C60", Offset = "0x1070C60", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000A95")]
		public void set_formatString(string value) { }

		[Address(RVA = "0x1070C68", Offset = "0x1070C68", Length = "0xCC")]
		[Token(Token = "0x6000A97")]
		public void StartDragging() { }

		[Address(RVA = "0x1070D34", Offset = "0x1070D34", Length = "0x114")]
		[Token(Token = "0x6000A98")]
		public void StopDragging() { }

		[Address(RVA = "0x1070E48", Offset = "0x1070E48", Length = "0x1C")]
		[Token(Token = "0x6000A9A")]
		protected virtual TValueType StringToValue(string str) { }

		[Token(Token = "0x6000A99")]
		protected abstract string ValueToString(TValueType value) { }

	}

	[Token(Token = "0x40006DC")]
	internal static readonly BindingId formatStringProperty; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40006DD")]
	private BaseFieldMouseDragger m_Dragger; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40006DE")]
	private bool m_ForceUpdateDisplay; //Field offset: 0x0

	[CreateProperty]
	[Token(Token = "0x170001CB")]
	public string formatString
	{
		[Address(RVA = "0x106F444", Offset = "0x106F444", Length = "0x28")]
		[Token(Token = "0x6000A7E")]
		 get { } //Length: 40
		[Address(RVA = "0x106F46C", Offset = "0x106F46C", Length = "0x224")]
		[Token(Token = "0x6000A7F")]
		 set { } //Length: 548
	}

	[Token(Token = "0x170001CA")]
	private TextValueInput<TValueType> textValueInput
	{
		[Address(RVA = "0x106F3A8", Offset = "0x106F3A8", Length = "0x9C")]
		[Token(Token = "0x6000A7D")]
		private get { } //Length: 156
	}

	[Address(RVA = "0x1070958", Offset = "0x1070958", Length = "0xE4")]
	[Token(Token = "0x6000A8F")]
	private static TextValueField`1() { }

	[Address(RVA = "0x106F690", Offset = "0x106F690", Length = "0x298")]
	[Token(Token = "0x6000A80")]
	protected TextValueField`1(string label, int maxLength, TextValueInput<TValueType> textValueInput) { }

	[Address(RVA = "0xEEF788", Offset = "0xEEF788", Length = "0x10C")]
	[Token(Token = "0x6000A88")]
	protected void AddLabelDragger() { }

	[Token(Token = "0x6000A81")]
	public abstract void ApplyInputDeviceDelta(Vector3 delta, DeltaSpeed speed, TValueType startValue) { }

	[Address(RVA = "0x106FDB0", Offset = "0x106FDB0", Length = "0x8")]
	[Token(Token = "0x6000A87")]
	internal override bool CanTryParse(string textString) { }

	[Address(RVA = "0x106FDB8", Offset = "0x106FDB8", Length = "0x158")]
	[Token(Token = "0x6000A89")]
	private void EnableLabelDragger(bool enable) { }

	[Address(RVA = "0x106F444", Offset = "0x106F444", Length = "0x28")]
	[Token(Token = "0x6000A7E")]
	public string get_formatString() { }

	[Address(RVA = "0x106F3A8", Offset = "0x106F3A8", Length = "0x9C")]
	[Token(Token = "0x6000A7D")]
	private TextValueInput<TValueType> get_textValueInput() { }

	[Address(RVA = "0x1070250", Offset = "0x1070250", Length = "0x3AC")]
	[EventInterest(new IL2CPP_TYPE_IL2CPP_TYPE_INDEX[] {typeof(BlurEvent), typeof(FocusEvent)})]
	[Token(Token = "0x6000A8B")]
	protected virtual void HandleEventBubbleUp(EventBase evt) { }

	[Address(RVA = "0x106FD98", Offset = "0x106FD98", Length = "0x18")]
	[Token(Token = "0x6000A86")]
	private void OnIsReadOnlyChanged(bool newValue) { }

	[Address(RVA = "0x10705FC", Offset = "0x10705FC", Length = "0x6C")]
	[Token(Token = "0x6000A8C")]
	internal virtual void OnViewDataReady() { }

	[Address(RVA = "0x1070668", Offset = "0x1070668", Length = "0x178")]
	[Token(Token = "0x6000A8D")]
	internal virtual void RegisterEditingCallbacks() { }

	[Address(RVA = "0x106F46C", Offset = "0x106F46C", Length = "0x224")]
	[Token(Token = "0x6000A7F")]
	public void set_formatString(string value) { }

	[Address(RVA = "0x106FF10", Offset = "0x106FF10", Length = "0x340")]
	[Token(Token = "0x6000A8A")]
	public virtual void SetValueWithoutNotify(TValueType newValue) { }

	[Address(RVA = "0x106F928", Offset = "0x106F928", Length = "0x11C")]
	[Token(Token = "0x6000A82")]
	public override void StartDragging() { }

	[Address(RVA = "0x106FA44", Offset = "0x106FA44", Length = "0x34")]
	[Token(Token = "0x6000A83")]
	public override void StopDragging() { }

	[Address(RVA = "0x10707E0", Offset = "0x10707E0", Length = "0x178")]
	[Token(Token = "0x6000A8E")]
	internal virtual void UnregisterEditingCallbacks() { }

	[Address(RVA = "0x106FC90", Offset = "0x106FC90", Length = "0x108")]
	[Token(Token = "0x6000A85")]
	internal virtual void UpdateTextFromValue() { }

	[Address(RVA = "0x106FA78", Offset = "0x106FA78", Length = "0x218")]
	[Token(Token = "0x6000A84")]
	internal virtual void UpdateValueFromText() { }

}

