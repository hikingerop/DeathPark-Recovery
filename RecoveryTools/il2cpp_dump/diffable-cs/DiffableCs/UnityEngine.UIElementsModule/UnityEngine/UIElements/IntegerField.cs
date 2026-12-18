namespace UnityEngine.UIElements;

[MovedFrom(True, "UnityEditor.UIElements", "UnityEditor.UIElementsModule", null)]
[Token(Token = "0x20000F1")]
public class IntegerField : TextValueField<Int32>
{
	[Token(Token = "0x20000F4")]
	private class IntegerInput : TextValueInput<Int32>
	{

		[Token(Token = "0x17000138")]
		protected virtual string allowedCharacters
		{
			[Address(RVA = "0x1C3B818", Offset = "0x1C3B818", Length = "0x58")]
			[Token(Token = "0x60007A8")]
			 get { } //Length: 88
		}

		[Token(Token = "0x17000137")]
		private IntegerField parentIntegerField
		{
			[Address(RVA = "0x1C3B798", Offset = "0x1C3B798", Length = "0x80")]
			[Token(Token = "0x60007A6")]
			private get { } //Length: 128
		}

		[Address(RVA = "0x1C3B518", Offset = "0x1C3B518", Length = "0x94")]
		[Token(Token = "0x60007A7")]
		internal IntegerInput() { }

		[Address(RVA = "0x1C3B870", Offset = "0x1C3B870", Length = "0x24C")]
		[Token(Token = "0x60007A9")]
		public virtual void ApplyInputDeviceDelta(Vector3 delta, DeltaSpeed speed, int startValue) { }

		[Address(RVA = "0x1C3B818", Offset = "0x1C3B818", Length = "0x58")]
		[Token(Token = "0x60007A8")]
		protected virtual string get_allowedCharacters() { }

		[Address(RVA = "0x1C3B798", Offset = "0x1C3B798", Length = "0x80")]
		[Token(Token = "0x60007A6")]
		private IntegerField get_parentIntegerField() { }

		[Address(RVA = "0x1C3BB08", Offset = "0x1C3BB08", Length = "0x2C")]
		[Token(Token = "0x60007AB")]
		protected virtual int StringToValue(string str) { }

		[Address(RVA = "0x1C3BABC", Offset = "0x1C3BABC", Length = "0x4C")]
		[Token(Token = "0x60007AA")]
		protected virtual string ValueToString(int v) { }

	}

	[Obsolete("UxmlFactory is deprecated and will be removed. Use UxmlElementAttribute instead.", False)]
	[Token(Token = "0x20000F2")]
	internal class UxmlFactory : UxmlFactory<IntegerField, UxmlTraits>
	{

		[Address(RVA = "0x1C3B708", Offset = "0x1C3B708", Length = "0x48")]
		[Token(Token = "0x60007A4")]
		public UxmlFactory() { }

	}

	[Obsolete("UxmlTraits is deprecated and will be removed. Use UxmlElementAttribute instead.", False)]
	[Token(Token = "0x20000F3")]
	internal class UxmlTraits : TextValueFieldTraits<Int32, UxmlIntAttributeDescription>
	{

		[Address(RVA = "0x1C3B750", Offset = "0x1C3B750", Length = "0x48")]
		[Token(Token = "0x60007A5")]
		public UxmlTraits() { }

	}

	[Token(Token = "0x40004BC")]
	public static readonly string ussClassName; //Field offset: 0x0
	[Token(Token = "0x40004BD")]
	public static readonly string labelUssClassName; //Field offset: 0x8
	[Token(Token = "0x40004BE")]
	public static readonly string inputUssClassName; //Field offset: 0x10

	[Token(Token = "0x17000136")]
	private IntegerInput integerInput
	{
		[Address(RVA = "0x1C3B0D0", Offset = "0x1C3B0D0", Length = "0xAC")]
		[Token(Token = "0x600079C")]
		private get { } //Length: 172
	}

	[Address(RVA = "0x1C3B634", Offset = "0x1C3B634", Length = "0xD4")]
	[Token(Token = "0x60007A3")]
	private static IntegerField() { }

	[Address(RVA = "0x1C3B370", Offset = "0x1C3B370", Length = "0xC")]
	[Token(Token = "0x600079F")]
	public IntegerField() { }

	[Address(RVA = "0x1C3B37C", Offset = "0x1C3B37C", Length = "0x19C")]
	[Token(Token = "0x60007A0")]
	public IntegerField(string label, int maxLength = 1000) { }

	[Address(RVA = "0x1C3B5D0", Offset = "0x1C3B5D0", Length = "0x64")]
	[Token(Token = "0x60007A2")]
	public virtual void ApplyInputDeviceDelta(Vector3 delta, DeltaSpeed speed, int startValue) { }

	[Address(RVA = "0x1C3B5AC", Offset = "0x1C3B5AC", Length = "0x24")]
	[Token(Token = "0x60007A1")]
	internal virtual bool CanTryParse(string textString) { }

	[Address(RVA = "0x1C3B0D0", Offset = "0x1C3B0D0", Length = "0xAC")]
	[Token(Token = "0x600079C")]
	private IntegerInput get_integerInput() { }

	[Address(RVA = "0x1C3B234", Offset = "0x1C3B234", Length = "0x13C")]
	[Token(Token = "0x600079E")]
	protected virtual int StringToValue(string str) { }

	[Address(RVA = "0x1C3B17C", Offset = "0x1C3B17C", Length = "0xB8")]
	[Token(Token = "0x600079D")]
	protected virtual string ValueToString(int v) { }

}

