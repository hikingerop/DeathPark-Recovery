namespace UnityEngine.UIElements;

[Token(Token = "0x200016D")]
public class UnsignedIntegerField : TextValueField<UInt32>
{
	[Token(Token = "0x2000170")]
	private class UnsignedIntegerInput : TextValueInput<UInt32>
	{

		[Token(Token = "0x170001EE")]
		protected virtual string allowedCharacters
		{
			[Address(RVA = "0x1C6D7F0", Offset = "0x1C6D7F0", Length = "0x58")]
			[Token(Token = "0x6000B17")]
			 get { } //Length: 88
		}

		[Token(Token = "0x170001ED")]
		private UnsignedIntegerField parentUnsignedIntegerField
		{
			[Address(RVA = "0x1C6D770", Offset = "0x1C6D770", Length = "0x80")]
			[Token(Token = "0x6000B15")]
			private get { } //Length: 128
		}

		[Address(RVA = "0x1C6D4F0", Offset = "0x1C6D4F0", Length = "0x94")]
		[Token(Token = "0x6000B16")]
		internal UnsignedIntegerInput() { }

		[Address(RVA = "0x1C6D848", Offset = "0x1C6D848", Length = "0x24C")]
		[Token(Token = "0x6000B18")]
		public virtual void ApplyInputDeviceDelta(Vector3 delta, DeltaSpeed speed, uint startValue) { }

		[Address(RVA = "0x1C6D7F0", Offset = "0x1C6D7F0", Length = "0x58")]
		[Token(Token = "0x6000B17")]
		protected virtual string get_allowedCharacters() { }

		[Address(RVA = "0x1C6D770", Offset = "0x1C6D770", Length = "0x80")]
		[Token(Token = "0x6000B15")]
		private UnsignedIntegerField get_parentUnsignedIntegerField() { }

		[Address(RVA = "0x1C6DAE0", Offset = "0x1C6DAE0", Length = "0x2C")]
		[Token(Token = "0x6000B1A")]
		protected virtual uint StringToValue(string str) { }

		[Address(RVA = "0x1C6DA94", Offset = "0x1C6DA94", Length = "0x4C")]
		[Token(Token = "0x6000B19")]
		protected virtual string ValueToString(uint v) { }

	}

	[Obsolete("UxmlFactory is deprecated and will be removed. Use UxmlElementAttribute instead.", False)]
	[Token(Token = "0x200016E")]
	internal class UxmlFactory : UxmlFactory<UnsignedIntegerField, UxmlTraits>
	{

		[Address(RVA = "0x1C6D6E0", Offset = "0x1C6D6E0", Length = "0x48")]
		[Token(Token = "0x6000B13")]
		public UxmlFactory() { }

	}

	[Obsolete("UxmlTraits is deprecated and will be removed. Use UxmlElementAttribute instead.", False)]
	[Token(Token = "0x200016F")]
	internal class UxmlTraits : TextValueFieldTraits<UInt32, UxmlUnsignedIntAttributeDescription>
	{

		[Address(RVA = "0x1C6D728", Offset = "0x1C6D728", Length = "0x48")]
		[Token(Token = "0x6000B14")]
		public UxmlTraits() { }

	}

	[Token(Token = "0x4000737")]
	public static readonly string ussClassName; //Field offset: 0x0
	[Token(Token = "0x4000738")]
	public static readonly string labelUssClassName; //Field offset: 0x8
	[Token(Token = "0x4000739")]
	public static readonly string inputUssClassName; //Field offset: 0x10

	[Token(Token = "0x170001EC")]
	private UnsignedIntegerInput integerInput
	{
		[Address(RVA = "0x1C6D0A8", Offset = "0x1C6D0A8", Length = "0xAC")]
		[Token(Token = "0x6000B0B")]
		private get { } //Length: 172
	}

	[Address(RVA = "0x1C6D60C", Offset = "0x1C6D60C", Length = "0xD4")]
	[Token(Token = "0x6000B12")]
	private static UnsignedIntegerField() { }

	[Address(RVA = "0x1C6D348", Offset = "0x1C6D348", Length = "0xC")]
	[Token(Token = "0x6000B0E")]
	public UnsignedIntegerField() { }

	[Address(RVA = "0x1C6D354", Offset = "0x1C6D354", Length = "0x19C")]
	[Token(Token = "0x6000B0F")]
	public UnsignedIntegerField(string label, int maxLength = 1000) { }

	[Address(RVA = "0x1C6D5A8", Offset = "0x1C6D5A8", Length = "0x64")]
	[Token(Token = "0x6000B11")]
	public virtual void ApplyInputDeviceDelta(Vector3 delta, DeltaSpeed speed, uint startValue) { }

	[Address(RVA = "0x1C6D584", Offset = "0x1C6D584", Length = "0x24")]
	[Token(Token = "0x6000B10")]
	internal virtual bool CanTryParse(string textString) { }

	[Address(RVA = "0x1C6D0A8", Offset = "0x1C6D0A8", Length = "0xAC")]
	[Token(Token = "0x6000B0B")]
	private UnsignedIntegerInput get_integerInput() { }

	[Address(RVA = "0x1C6D20C", Offset = "0x1C6D20C", Length = "0x13C")]
	[Token(Token = "0x6000B0D")]
	protected virtual uint StringToValue(string str) { }

	[Address(RVA = "0x1C6D154", Offset = "0x1C6D154", Length = "0xB8")]
	[Token(Token = "0x6000B0C")]
	protected virtual string ValueToString(uint v) { }

}

