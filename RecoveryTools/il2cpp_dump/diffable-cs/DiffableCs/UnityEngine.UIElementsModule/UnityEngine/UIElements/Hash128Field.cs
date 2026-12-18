namespace UnityEngine.UIElements;

[MovedFrom(True, "UnityEditor.UIElements", "UnityEditor.UIElementsModule", null)]
[Token(Token = "0x20000D5")]
public class Hash128Field : TextInputBaseField<Hash128>
{
	[Token(Token = "0x20000D8")]
	private class Hash128Input : TextInputBase<Hash128>
	{

		[Token(Token = "0x170000F5")]
		protected string allowedCharacters
		{
			[Address(RVA = "0x1C33F38", Offset = "0x1C33F38", Length = "0x40")]
			[Token(Token = "0x60006A8")]
			 get { } //Length: 64
		}

		[Address(RVA = "0x1C33678", Offset = "0x1C33678", Length = "0x150")]
		[Token(Token = "0x60006A7")]
		internal Hash128Input() { }

		[Address(RVA = "0x1C33F78", Offset = "0x1C33F78", Length = "0xB8")]
		[Token(Token = "0x60006A9")]
		internal virtual bool AcceptCharacter(char c) { }

		[Address(RVA = "0x1C33F38", Offset = "0x1C33F38", Length = "0x40")]
		[Token(Token = "0x60006A8")]
		protected string get_allowedCharacters() { }

		[Address(RVA = "0x1C33B80", Offset = "0x1C33B80", Length = "0x70")]
		[Token(Token = "0x60006AB")]
		internal static Hash128 Parse(string str) { }

		[Address(RVA = "0x1C34030", Offset = "0x1C34030", Length = "0x8")]
		[Token(Token = "0x60006AA")]
		protected virtual Hash128 StringToValue(string str) { }

	}

	[Obsolete("UxmlFactory is deprecated and will be removed. Use UxmlElementAttribute instead.", False)]
	[Token(Token = "0x20000D6")]
	internal class UxmlFactory : UxmlFactory<Hash128Field, UxmlTraits>
	{

		[Address(RVA = "0x1C33EA8", Offset = "0x1C33EA8", Length = "0x48")]
		[Token(Token = "0x60006A5")]
		public UxmlFactory() { }

	}

	[Obsolete("UxmlTraits is deprecated and will be removed. Use UxmlElementAttribute instead.", False)]
	[Token(Token = "0x20000D7")]
	internal class UxmlTraits : TextValueFieldTraits<Hash128, UxmlHash128AttributeDescription>
	{

		[Address(RVA = "0x1C33EF0", Offset = "0x1C33EF0", Length = "0x48")]
		[Token(Token = "0x60006A6")]
		public UxmlTraits() { }

	}

	[Token(Token = "0x400041A")]
	public static readonly string ussClassName; //Field offset: 0x0
	[Token(Token = "0x400041B")]
	public static readonly string labelUssClassName; //Field offset: 0x8
	[Token(Token = "0x400041C")]
	public static readonly string inputUssClassName; //Field offset: 0x10

	[Token(Token = "0x170000F4")]
	public virtual Hash128 value
	{
		[Address(RVA = "0x1C337C8", Offset = "0x1C337C8", Length = "0x5C")]
		[Token(Token = "0x600069C")]
		 get { } //Length: 92
		[Address(RVA = "0x1C33824", Offset = "0x1C33824", Length = "0xD4")]
		[Token(Token = "0x600069D")]
		 set { } //Length: 212
	}

	[Address(RVA = "0x1C33DD4", Offset = "0x1C33DD4", Length = "0xD4")]
	[Token(Token = "0x60006A4")]
	private static Hash128Field() { }

	[Address(RVA = "0x1C334D0", Offset = "0x1C334D0", Length = "0xC")]
	[Token(Token = "0x600069A")]
	public Hash128Field() { }

	[Address(RVA = "0x1C334DC", Offset = "0x1C334DC", Length = "0x19C")]
	[Token(Token = "0x600069B")]
	public Hash128Field(string label, int maxLength = -1) { }

	[Address(RVA = "0x1C337C8", Offset = "0x1C337C8", Length = "0x5C")]
	[Token(Token = "0x600069C")]
	public virtual Hash128 get_value() { }

	[Address(RVA = "0x1C33BF0", Offset = "0x1C33BF0", Length = "0x1E4")]
	[EventInterest(new IL2CPP_TYPE_IL2CPP_TYPE_INDEX[] {typeof(FocusOutEvent)})]
	[Token(Token = "0x60006A3")]
	protected virtual void HandleEventBubbleUp(EventBase evt) { }

	[Address(RVA = "0x1C33824", Offset = "0x1C33824", Length = "0xD4")]
	[Token(Token = "0x600069D")]
	public virtual void set_value(Hash128 value) { }

	[Address(RVA = "0x1C33A80", Offset = "0x1C33A80", Length = "0xD4")]
	[Token(Token = "0x60006A0")]
	public virtual void SetValueWithoutNotify(Hash128 newValue) { }

	[Address(RVA = "0x1C33B78", Offset = "0x1C33B78", Length = "0x8")]
	[Token(Token = "0x60006A2")]
	protected virtual Hash128 StringToValue(string str) { }

	[Address(RVA = "0x1C339E4", Offset = "0x1C339E4", Length = "0x9C")]
	[Token(Token = "0x600069F")]
	internal virtual void UpdateTextFromValue() { }

	[Address(RVA = "0x1C338F8", Offset = "0x1C338F8", Length = "0xEC")]
	[Token(Token = "0x600069E")]
	internal virtual void UpdateValueFromText() { }

	[Address(RVA = "0x1C33B54", Offset = "0x1C33B54", Length = "0x24")]
	[Token(Token = "0x60006A1")]
	protected virtual string ValueToString(Hash128 value) { }

}

