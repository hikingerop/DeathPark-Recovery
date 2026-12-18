namespace UnityEngine.UIElements;

[Token(Token = "0x2000171")]
public class UnsignedLongField : TextValueField<UInt64>
{
	[Token(Token = "0x2000174")]
	private class UnsignedLongInput : TextValueInput<UInt64>
	{

		[Token(Token = "0x170001F1")]
		protected virtual string allowedCharacters
		{
			[Address(RVA = "0x1C6E24C", Offset = "0x1C6E24C", Length = "0x58")]
			[Token(Token = "0x6000B27")]
			 get { } //Length: 88
		}

		[Token(Token = "0x170001F0")]
		private UnsignedLongField parentUnsignedLongField
		{
			[Address(RVA = "0x1C6E1CC", Offset = "0x1C6E1CC", Length = "0x80")]
			[Token(Token = "0x6000B25")]
			private get { } //Length: 128
		}

		[Address(RVA = "0x1C6DF50", Offset = "0x1C6DF50", Length = "0x94")]
		[Token(Token = "0x6000B26")]
		internal UnsignedLongInput() { }

		[Address(RVA = "0x1C6E2A4", Offset = "0x1C6E2A4", Length = "0x234")]
		[Token(Token = "0x6000B28")]
		public virtual void ApplyInputDeviceDelta(Vector3 delta, DeltaSpeed speed, ulong startValue) { }

		[Address(RVA = "0x1C6E4D8", Offset = "0x1C6E4D8", Length = "0x7C")]
		[Token(Token = "0x6000B29")]
		private ulong ClampToMinMaxULongValue(long niceDelta, ulong value) { }

		[Address(RVA = "0x1C6E24C", Offset = "0x1C6E24C", Length = "0x58")]
		[Token(Token = "0x6000B27")]
		protected virtual string get_allowedCharacters() { }

		[Address(RVA = "0x1C6E1CC", Offset = "0x1C6E1CC", Length = "0x80")]
		[Token(Token = "0x6000B25")]
		private UnsignedLongField get_parentUnsignedLongField() { }

		[Address(RVA = "0x1C6E5A0", Offset = "0x1C6E5A0", Length = "0x2C")]
		[Token(Token = "0x6000B2B")]
		protected virtual ulong StringToValue(string str) { }

		[Address(RVA = "0x1C6E554", Offset = "0x1C6E554", Length = "0x4C")]
		[Token(Token = "0x6000B2A")]
		protected virtual string ValueToString(ulong v) { }

	}

	[Obsolete("UxmlFactory is deprecated and will be removed. Use UxmlElementAttribute instead.", False)]
	[Token(Token = "0x2000172")]
	internal class UxmlFactory : UxmlFactory<UnsignedLongField, UxmlTraits>
	{

		[Address(RVA = "0x1C6E13C", Offset = "0x1C6E13C", Length = "0x48")]
		[Token(Token = "0x6000B23")]
		public UxmlFactory() { }

	}

	[Obsolete("UxmlTraits is deprecated and will be removed. Use UxmlElementAttribute instead.", False)]
	[Token(Token = "0x2000173")]
	internal class UxmlTraits : TextValueFieldTraits<UInt64, UxmlUnsignedLongAttributeDescription>
	{

		[Address(RVA = "0x1C6E184", Offset = "0x1C6E184", Length = "0x48")]
		[Token(Token = "0x6000B24")]
		public UxmlTraits() { }

	}

	[Token(Token = "0x400073A")]
	public static readonly string ussClassName; //Field offset: 0x0
	[Token(Token = "0x400073B")]
	public static readonly string labelUssClassName; //Field offset: 0x8
	[Token(Token = "0x400073C")]
	public static readonly string inputUssClassName; //Field offset: 0x10

	[Token(Token = "0x170001EF")]
	private UnsignedLongInput unsignedLongInput
	{
		[Address(RVA = "0x1C6DB0C", Offset = "0x1C6DB0C", Length = "0xAC")]
		[Token(Token = "0x6000B1B")]
		private get { } //Length: 172
	}

	[Address(RVA = "0x1C6E068", Offset = "0x1C6E068", Length = "0xD4")]
	[Token(Token = "0x6000B22")]
	private static UnsignedLongField() { }

	[Address(RVA = "0x1C6DDA8", Offset = "0x1C6DDA8", Length = "0xC")]
	[Token(Token = "0x6000B1E")]
	public UnsignedLongField() { }

	[Address(RVA = "0x1C6DDB4", Offset = "0x1C6DDB4", Length = "0x19C")]
	[Token(Token = "0x6000B1F")]
	public UnsignedLongField(string label, int maxLength = 1000) { }

	[Address(RVA = "0x1C6E004", Offset = "0x1C6E004", Length = "0x64")]
	[Token(Token = "0x6000B21")]
	public virtual void ApplyInputDeviceDelta(Vector3 delta, DeltaSpeed speed, ulong startValue) { }

	[Address(RVA = "0x1C6DFE4", Offset = "0x1C6DFE4", Length = "0x20")]
	[Token(Token = "0x6000B20")]
	internal virtual bool CanTryParse(string textString) { }

	[Address(RVA = "0x1C6DB0C", Offset = "0x1C6DB0C", Length = "0xAC")]
	[Token(Token = "0x6000B1B")]
	private UnsignedLongInput get_unsignedLongInput() { }

	[Address(RVA = "0x1C6DC70", Offset = "0x1C6DC70", Length = "0x138")]
	[Token(Token = "0x6000B1D")]
	protected virtual ulong StringToValue(string str) { }

	[Address(RVA = "0x1C6DBB8", Offset = "0x1C6DBB8", Length = "0xB8")]
	[Token(Token = "0x6000B1C")]
	protected virtual string ValueToString(ulong v) { }

}

