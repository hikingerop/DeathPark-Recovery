namespace UnityEngine.UIElements;

[MovedFrom(True, "UnityEditor.UIElements", "UnityEditor.UIElementsModule", null)]
[Token(Token = "0x20000FB")]
public class LongField : TextValueField<Int64>
{
	[Token(Token = "0x20000FE")]
	private class LongInput : TextValueInput<Int64>
	{

		[Token(Token = "0x17000140")]
		protected virtual string allowedCharacters
		{
			[Address(RVA = "0x1C3CC98", Offset = "0x1C3CC98", Length = "0x58")]
			[Token(Token = "0x60007CF")]
			 get { } //Length: 88
		}

		[Token(Token = "0x1700013F")]
		private LongField parentLongField
		{
			[Address(RVA = "0x1C3CC18", Offset = "0x1C3CC18", Length = "0x80")]
			[Token(Token = "0x60007CD")]
			private get { } //Length: 128
		}

		[Address(RVA = "0x1C3C99C", Offset = "0x1C3C99C", Length = "0x94")]
		[Token(Token = "0x60007CE")]
		internal LongInput() { }

		[Address(RVA = "0x1C3CCF0", Offset = "0x1C3CCF0", Length = "0x234")]
		[Token(Token = "0x60007D0")]
		public virtual void ApplyInputDeviceDelta(Vector3 delta, DeltaSpeed speed, long startValue) { }

		[Address(RVA = "0x1C3CF24", Offset = "0x1C3CF24", Length = "0xA0")]
		[Token(Token = "0x60007D1")]
		private long ClampMinMaxLongValue(long niceDelta, long value) { }

		[Address(RVA = "0x1C3CC98", Offset = "0x1C3CC98", Length = "0x58")]
		[Token(Token = "0x60007CF")]
		protected virtual string get_allowedCharacters() { }

		[Address(RVA = "0x1C3CC18", Offset = "0x1C3CC18", Length = "0x80")]
		[Token(Token = "0x60007CD")]
		private LongField get_parentLongField() { }

		[Address(RVA = "0x1C3D010", Offset = "0x1C3D010", Length = "0x2C")]
		[Token(Token = "0x60007D3")]
		protected virtual long StringToValue(string str) { }

		[Address(RVA = "0x1C3CFC4", Offset = "0x1C3CFC4", Length = "0x4C")]
		[Token(Token = "0x60007D2")]
		protected virtual string ValueToString(long v) { }

	}

	[Obsolete("UxmlFactory is deprecated and will be removed. Use UxmlElementAttribute instead.", False)]
	[Token(Token = "0x20000FC")]
	internal class UxmlFactory : UxmlFactory<LongField, UxmlTraits>
	{

		[Address(RVA = "0x1C3CB88", Offset = "0x1C3CB88", Length = "0x48")]
		[Token(Token = "0x60007CB")]
		public UxmlFactory() { }

	}

	[Obsolete("UxmlTraits is deprecated and will be removed. Use UxmlElementAttribute instead.", False)]
	[Token(Token = "0x20000FD")]
	internal class UxmlTraits : TextValueFieldTraits<Int64, UxmlLongAttributeDescription>
	{

		[Address(RVA = "0x1C3CBD0", Offset = "0x1C3CBD0", Length = "0x48")]
		[Token(Token = "0x60007CC")]
		public UxmlTraits() { }

	}

	[Token(Token = "0x40004CC")]
	public static readonly string ussClassName; //Field offset: 0x0
	[Token(Token = "0x40004CD")]
	public static readonly string labelUssClassName; //Field offset: 0x8
	[Token(Token = "0x40004CE")]
	public static readonly string inputUssClassName; //Field offset: 0x10

	[Token(Token = "0x1700013E")]
	private LongInput longInput
	{
		[Address(RVA = "0x1C3C558", Offset = "0x1C3C558", Length = "0xAC")]
		[Token(Token = "0x60007C3")]
		private get { } //Length: 172
	}

	[Address(RVA = "0x1C3CAB4", Offset = "0x1C3CAB4", Length = "0xD4")]
	[Token(Token = "0x60007CA")]
	private static LongField() { }

	[Address(RVA = "0x1C3C7F4", Offset = "0x1C3C7F4", Length = "0xC")]
	[Token(Token = "0x60007C6")]
	public LongField() { }

	[Address(RVA = "0x1C3C800", Offset = "0x1C3C800", Length = "0x19C")]
	[Token(Token = "0x60007C7")]
	public LongField(string label, int maxLength = 1000) { }

	[Address(RVA = "0x1C3CA50", Offset = "0x1C3CA50", Length = "0x64")]
	[Token(Token = "0x60007C9")]
	public virtual void ApplyInputDeviceDelta(Vector3 delta, DeltaSpeed speed, long startValue) { }

	[Address(RVA = "0x1C3CA30", Offset = "0x1C3CA30", Length = "0x20")]
	[Token(Token = "0x60007C8")]
	internal virtual bool CanTryParse(string textString) { }

	[Address(RVA = "0x1C3C558", Offset = "0x1C3C558", Length = "0xAC")]
	[Token(Token = "0x60007C3")]
	private LongInput get_longInput() { }

	[Address(RVA = "0x1C3C6BC", Offset = "0x1C3C6BC", Length = "0x138")]
	[Token(Token = "0x60007C5")]
	protected virtual long StringToValue(string str) { }

	[Address(RVA = "0x1C3C604", Offset = "0x1C3C604", Length = "0xB8")]
	[Token(Token = "0x60007C4")]
	protected virtual string ValueToString(long v) { }

}

