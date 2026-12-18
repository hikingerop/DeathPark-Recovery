namespace UnityEngine.UIElements;

[MovedFrom(True, "UnityEditor.UIElements", "UnityEditor.UIElementsModule", null)]
[Token(Token = "0x20000BB")]
public class DoubleField : TextValueField<Double>
{
	[Token(Token = "0x20000BE")]
	private class DoubleInput : TextValueInput<Double>
	{

		[Token(Token = "0x170000E4")]
		protected virtual string allowedCharacters
		{
			[Address(RVA = "0x1C2B924", Offset = "0x1C2B924", Length = "0x58")]
			[Token(Token = "0x6000621")]
			 get { } //Length: 88
		}

		[Token(Token = "0x170000E3")]
		private DoubleField parentDoubleField
		{
			[Address(RVA = "0x1C2B8A4", Offset = "0x1C2B8A4", Length = "0x80")]
			[Token(Token = "0x600061F")]
			private get { } //Length: 128
		}

		[Address(RVA = "0x1C2B630", Offset = "0x1C2B630", Length = "0x94")]
		[Token(Token = "0x6000620")]
		internal DoubleInput() { }

		[Address(RVA = "0x1C2B97C", Offset = "0x1C2B97C", Length = "0x194")]
		[Token(Token = "0x6000622")]
		public virtual void ApplyInputDeviceDelta(Vector3 delta, DeltaSpeed speed, double startValue) { }

		[Address(RVA = "0x1C2B924", Offset = "0x1C2B924", Length = "0x58")]
		[Token(Token = "0x6000621")]
		protected virtual string get_allowedCharacters() { }

		[Address(RVA = "0x1C2B8A4", Offset = "0x1C2B8A4", Length = "0x80")]
		[Token(Token = "0x600061F")]
		private DoubleField get_parentDoubleField() { }

		[Address(RVA = "0x1C2BB5C", Offset = "0x1C2BB5C", Length = "0x2C")]
		[Token(Token = "0x6000624")]
		protected virtual double StringToValue(string str) { }

		[Address(RVA = "0x1C2BB10", Offset = "0x1C2BB10", Length = "0x4C")]
		[Token(Token = "0x6000623")]
		protected virtual string ValueToString(double v) { }

	}

	[Obsolete("UxmlFactory is deprecated and will be removed. Use UxmlElementAttribute instead.", False)]
	[Token(Token = "0x20000BC")]
	internal class UxmlFactory : UxmlFactory<DoubleField, UxmlTraits>
	{

		[Address(RVA = "0x1C2B814", Offset = "0x1C2B814", Length = "0x48")]
		[Token(Token = "0x600061D")]
		public UxmlFactory() { }

	}

	[Obsolete("UxmlTraits is deprecated and will be removed. Use UxmlElementAttribute instead.", False)]
	[Token(Token = "0x20000BD")]
	internal class UxmlTraits : TextValueFieldTraits<Double, UxmlDoubleAttributeDescription>
	{

		[Address(RVA = "0x1C2B85C", Offset = "0x1C2B85C", Length = "0x48")]
		[Token(Token = "0x600061E")]
		public UxmlTraits() { }

	}

	[Token(Token = "0x40003C8")]
	public static readonly string ussClassName; //Field offset: 0x0
	[Token(Token = "0x40003C9")]
	public static readonly string labelUssClassName; //Field offset: 0x8
	[Token(Token = "0x40003CA")]
	public static readonly string inputUssClassName; //Field offset: 0x10

	[Token(Token = "0x170000E2")]
	private DoubleInput doubleInput
	{
		[Address(RVA = "0x1C2B1EC", Offset = "0x1C2B1EC", Length = "0xAC")]
		[Token(Token = "0x6000615")]
		private get { } //Length: 172
	}

	[Address(RVA = "0x1C2B740", Offset = "0x1C2B740", Length = "0xD4")]
	[Token(Token = "0x600061C")]
	private static DoubleField() { }

	[Address(RVA = "0x1C2B488", Offset = "0x1C2B488", Length = "0xC")]
	[Token(Token = "0x6000618")]
	public DoubleField() { }

	[Address(RVA = "0x1C2B494", Offset = "0x1C2B494", Length = "0x19C")]
	[Token(Token = "0x6000619")]
	public DoubleField(string label, int maxLength = 1000) { }

	[Address(RVA = "0x1C2B6E4", Offset = "0x1C2B6E4", Length = "0x5C")]
	[Token(Token = "0x600061B")]
	public virtual void ApplyInputDeviceDelta(Vector3 delta, DeltaSpeed speed, double startValue) { }

	[Address(RVA = "0x1C2B6C4", Offset = "0x1C2B6C4", Length = "0x20")]
	[Token(Token = "0x600061A")]
	internal virtual bool CanTryParse(string textString) { }

	[Address(RVA = "0x1C2B1EC", Offset = "0x1C2B1EC", Length = "0xAC")]
	[Token(Token = "0x6000615")]
	private DoubleInput get_doubleInput() { }

	[Address(RVA = "0x1C2B350", Offset = "0x1C2B350", Length = "0x138")]
	[Token(Token = "0x6000617")]
	protected virtual double StringToValue(string str) { }

	[Address(RVA = "0x1C2B298", Offset = "0x1C2B298", Length = "0xB8")]
	[Token(Token = "0x6000616")]
	protected virtual string ValueToString(double v) { }

}

