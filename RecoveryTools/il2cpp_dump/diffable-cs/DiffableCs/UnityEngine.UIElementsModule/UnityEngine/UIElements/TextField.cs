namespace UnityEngine.UIElements;

[Token(Token = "0x20000E9")]
public class TextField : TextInputBaseField<String>
{
	[Token(Token = "0x20000EC")]
	private class TextInput : TextInputBase<String>
	{

		[Token(Token = "0x17000112")]
		public bool multiline
		{
			[Address(RVA = "0x1C37D44", Offset = "0x1C37D44", Length = "0xC0")]
			[Token(Token = "0x600072F")]
			 get { } //Length: 192
			[Address(RVA = "0x1C37EB0", Offset = "0x1C37EB0", Length = "0x2B8")]
			[Token(Token = "0x6000730")]
			 set { } //Length: 696
		}

		[Token(Token = "0x17000111")]
		private TextField parentTextField
		{
			[Address(RVA = "0x1C39114", Offset = "0x1C39114", Length = "0x80")]
			[Token(Token = "0x600072E")]
			private get { } //Length: 128
		}

		[Address(RVA = "0x1C38414", Offset = "0x1C38414", Length = "0x6C")]
		[Token(Token = "0x6000732")]
		public TextInput() { }

		[Address(RVA = "0x1C37D44", Offset = "0x1C37D44", Length = "0xC0")]
		[Token(Token = "0x600072F")]
		public bool get_multiline() { }

		[Address(RVA = "0x1C39114", Offset = "0x1C39114", Length = "0x80")]
		[Token(Token = "0x600072E")]
		private TextField get_parentTextField() { }

		[Address(RVA = "0x1C37EB0", Offset = "0x1C37EB0", Length = "0x2B8")]
		[Token(Token = "0x6000730")]
		public void set_multiline(bool value) { }

		[Address(RVA = "0x1C39194", Offset = "0x1C39194", Length = "0x8")]
		[Token(Token = "0x6000731")]
		protected virtual string StringToValue(string str) { }

	}

	[Obsolete("UxmlFactory is deprecated and will be removed. Use UxmlElementAttribute instead.", False)]
	[Token(Token = "0x20000EA")]
	internal class UxmlFactory : UxmlFactory<TextField, UxmlTraits>
	{

		[Address(RVA = "0x1C38D84", Offset = "0x1C38D84", Length = "0x48")]
		[Token(Token = "0x600072A")]
		public UxmlFactory() { }

	}

	[Obsolete("UxmlTraits is deprecated and will be removed. Use UxmlElementAttribute instead.", False)]
	[Token(Token = "0x20000EB")]
	internal class UxmlTraits : UxmlTraits<String>
	{
		[Token(Token = "0x4000472")]
		private static readonly UxmlStringAttributeDescription k_Value; //Field offset: 0x0
		[FieldOffset(Offset = "0x120")]
		[Token(Token = "0x4000473")]
		private UxmlBoolAttributeDescription m_Multiline; //Field offset: 0x120

		[Address(RVA = "0x1C39024", Offset = "0x1C39024", Length = "0xF0")]
		[Token(Token = "0x600072D")]
		private static UxmlTraits() { }

		[Address(RVA = "0x1C38F8C", Offset = "0x1C38F8C", Length = "0x98")]
		[Token(Token = "0x600072C")]
		public UxmlTraits() { }

		[Address(RVA = "0x1C38DCC", Offset = "0x1C38DCC", Length = "0x1C0")]
		[Token(Token = "0x600072B")]
		public virtual void Init(VisualElement ve, IUxmlAttributes bag, CreationContext cc) { }

	}

	[Token(Token = "0x400046E")]
	internal static readonly BindingId multilineProperty; //Field offset: 0x0
	[Token(Token = "0x400046F")]
	public static readonly string ussClassName; //Field offset: 0x98
	[Token(Token = "0x4000470")]
	public static readonly string labelUssClassName; //Field offset: 0xA0
	[Token(Token = "0x4000471")]
	public static readonly string inputUssClassName; //Field offset: 0xA8

	[CreateProperty]
	[Token(Token = "0x1700010F")]
	public bool multiline
	{
		[Address(RVA = "0x1C37D2C", Offset = "0x1C37D2C", Length = "0x18")]
		[Token(Token = "0x600071C")]
		 get { } //Length: 24
		[Address(RVA = "0x1C37E04", Offset = "0x1C37E04", Length = "0xAC")]
		[Token(Token = "0x600071D")]
		 set { } //Length: 172
	}

	[Token(Token = "0x1700010E")]
	private TextInput textInput
	{
		[Address(RVA = "0x1C37C80", Offset = "0x1C37C80", Length = "0xAC")]
		[Token(Token = "0x600071B")]
		private get { } //Length: 172
	}

	[Token(Token = "0x17000110")]
	public virtual string value
	{
		[Address(RVA = "0x1C38480", Offset = "0x1C38480", Length = "0x5C")]
		[Token(Token = "0x6000721")]
		 get { } //Length: 92
		[Address(RVA = "0x1C384DC", Offset = "0x1C384DC", Length = "0x12C")]
		[Token(Token = "0x6000722")]
		 set { } //Length: 300
	}

	[Address(RVA = "0x1C38C58", Offset = "0x1C38C58", Length = "0x12C")]
	[Token(Token = "0x6000729")]
	private static TextField() { }

	[Address(RVA = "0x1C38168", Offset = "0x1C38168", Length = "0x18")]
	[Token(Token = "0x600071E")]
	public TextField() { }

	[Address(RVA = "0x1C38180", Offset = "0x1C38180", Length = "0x14")]
	[Token(Token = "0x600071F")]
	public TextField(string label) { }

	[Address(RVA = "0x1C38194", Offset = "0x1C38194", Length = "0x280")]
	[Token(Token = "0x6000720")]
	public TextField(string label, int maxLength, bool multiline, bool isPasswordField, char maskChar) { }

	[Address(RVA = "0x1C37D2C", Offset = "0x1C37D2C", Length = "0x18")]
	[Token(Token = "0x600071C")]
	public bool get_multiline() { }

	[Address(RVA = "0x1C37C80", Offset = "0x1C37C80", Length = "0xAC")]
	[Token(Token = "0x600071B")]
	private TextInput get_textInput() { }

	[Address(RVA = "0x1C38480", Offset = "0x1C38480", Length = "0x5C")]
	[Token(Token = "0x6000721")]
	public virtual string get_value() { }

	[Address(RVA = "0x1C38814", Offset = "0x1C38814", Length = "0x370")]
	[EventInterest(new IL2CPP_TYPE_IL2CPP_TYPE_INDEX[] {typeof(FocusOutEvent)})]
	[Token(Token = "0x6000725")]
	protected virtual void HandleEventBubbleUp(EventBase evt) { }

	[Address(RVA = "0x1C38B84", Offset = "0x1C38B84", Length = "0xC4")]
	[Token(Token = "0x6000726")]
	internal virtual void OnViewDataReady() { }

	[Address(RVA = "0x1C37E04", Offset = "0x1C37E04", Length = "0xAC")]
	[Token(Token = "0x600071D")]
	public void set_multiline(bool value) { }

	[Address(RVA = "0x1C384DC", Offset = "0x1C384DC", Length = "0x12C")]
	[Token(Token = "0x6000722")]
	public virtual void set_value(string value) { }

	[Address(RVA = "0x1C38608", Offset = "0x1C38608", Length = "0x19C")]
	[Token(Token = "0x6000723")]
	public virtual void SetValueWithoutNotify(string newValue) { }

	[Address(RVA = "0x1C38C50", Offset = "0x1C38C50", Length = "0x8")]
	[Token(Token = "0x6000728")]
	protected virtual string StringToValue(string str) { }

	[Address(RVA = "0x1C387A4", Offset = "0x1C387A4", Length = "0x70")]
	[Token(Token = "0x6000724")]
	internal virtual void UpdateTextFromValue() { }

	[Address(RVA = "0x1C38C48", Offset = "0x1C38C48", Length = "0x8")]
	[Token(Token = "0x6000727")]
	protected virtual string ValueToString(string value) { }

}

