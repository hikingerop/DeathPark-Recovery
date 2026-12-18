namespace UnityEngine.UIElements;

[MovedFrom(True, "UnityEditor.UIElements", "UnityEditor.UIElementsModule", null)]
[Token(Token = "0x20000C7")]
public class FloatField : TextValueField<Single>
{
	[Token(Token = "0x20000CA")]
	private class FloatInput : TextValueInput<Single>
	{

		[Token(Token = "0x170000E9")]
		protected virtual string allowedCharacters
		{
			[Address(RVA = "0x1C2E04C", Offset = "0x1C2E04C", Length = "0x58")]
			[Token(Token = "0x6000653")]
			 get { } //Length: 88
		}

		[Token(Token = "0x170000E8")]
		private FloatField parentFloatField
		{
			[Address(RVA = "0x1C2DFCC", Offset = "0x1C2DFCC", Length = "0x80")]
			[Token(Token = "0x6000651")]
			private get { } //Length: 128
		}

		[Address(RVA = "0x1C2DD54", Offset = "0x1C2DD54", Length = "0x94")]
		[Token(Token = "0x6000652")]
		internal FloatInput() { }

		[Address(RVA = "0x1C2E0A4", Offset = "0x1C2E0A4", Length = "0x1AC")]
		[Token(Token = "0x6000654")]
		public virtual void ApplyInputDeviceDelta(Vector3 delta, DeltaSpeed speed, float startValue) { }

		[Address(RVA = "0x1C2E04C", Offset = "0x1C2E04C", Length = "0x58")]
		[Token(Token = "0x6000653")]
		protected virtual string get_allowedCharacters() { }

		[Address(RVA = "0x1C2DFCC", Offset = "0x1C2DFCC", Length = "0x80")]
		[Token(Token = "0x6000651")]
		private FloatField get_parentFloatField() { }

		[Address(RVA = "0x1C2E29C", Offset = "0x1C2E29C", Length = "0x2C")]
		[Token(Token = "0x6000656")]
		protected virtual float StringToValue(string str) { }

		[Address(RVA = "0x1C2E250", Offset = "0x1C2E250", Length = "0x4C")]
		[Token(Token = "0x6000655")]
		protected virtual string ValueToString(float v) { }

	}

	[Obsolete("UxmlFactory is deprecated and will be removed. Use UxmlElementAttribute instead.", False)]
	[Token(Token = "0x20000C8")]
	internal class UxmlFactory : UxmlFactory<FloatField, UxmlTraits>
	{

		[Address(RVA = "0x1C2DF3C", Offset = "0x1C2DF3C", Length = "0x48")]
		[Token(Token = "0x600064F")]
		public UxmlFactory() { }

	}

	[Obsolete("UxmlTraits is deprecated and will be removed. Use UxmlElementAttribute instead.", False)]
	[Token(Token = "0x20000C9")]
	internal class UxmlTraits : TextValueFieldTraits<Single, UxmlFloatAttributeDescription>
	{

		[Address(RVA = "0x1C2DF84", Offset = "0x1C2DF84", Length = "0x48")]
		[Token(Token = "0x6000650")]
		public UxmlTraits() { }

	}

	[Token(Token = "0x40003E1")]
	public static readonly string ussClassName; //Field offset: 0x0
	[Token(Token = "0x40003E2")]
	public static readonly string labelUssClassName; //Field offset: 0x8
	[Token(Token = "0x40003E3")]
	public static readonly string inputUssClassName; //Field offset: 0x10

	[Token(Token = "0x170000E7")]
	private FloatInput floatInput
	{
		[Address(RVA = "0x1C2D844", Offset = "0x1C2D844", Length = "0xAC")]
		[Token(Token = "0x6000646")]
		private get { } //Length: 172
	}

	[Address(RVA = "0x1C2DE68", Offset = "0x1C2DE68", Length = "0xD4")]
	[Token(Token = "0x600064E")]
	private static FloatField() { }

	[Address(RVA = "0x1C2DBAC", Offset = "0x1C2DBAC", Length = "0xC")]
	[Token(Token = "0x600064A")]
	public FloatField() { }

	[Address(RVA = "0x1C2DBB8", Offset = "0x1C2DBB8", Length = "0x19C")]
	[Token(Token = "0x600064B")]
	public FloatField(string label, int maxLength = 1000) { }

	[Address(RVA = "0x1C2DE0C", Offset = "0x1C2DE0C", Length = "0x5C")]
	[Token(Token = "0x600064D")]
	public virtual void ApplyInputDeviceDelta(Vector3 delta, DeltaSpeed speed, float startValue) { }

	[Address(RVA = "0x1C2DDE8", Offset = "0x1C2DDE8", Length = "0x24")]
	[Token(Token = "0x600064C")]
	internal virtual bool CanTryParse(string textString) { }

	[Address(RVA = "0x1C2D844", Offset = "0x1C2D844", Length = "0xAC")]
	[Token(Token = "0x6000646")]
	private FloatInput get_floatInput() { }

	[Address(RVA = "0x1C2D9A8", Offset = "0x1C2D9A8", Length = "0x13C")]
	[Token(Token = "0x6000648")]
	protected virtual float StringToValue(string str) { }

	[Address(RVA = "0x1C2DAE4", Offset = "0x1C2DAE4", Length = "0xC8")]
	[Token(Token = "0x6000649")]
	internal virtual void UpdateValueFromText() { }

	[Address(RVA = "0x1C2D8F0", Offset = "0x1C2D8F0", Length = "0xB8")]
	[Token(Token = "0x6000647")]
	protected virtual string ValueToString(float v) { }

}

