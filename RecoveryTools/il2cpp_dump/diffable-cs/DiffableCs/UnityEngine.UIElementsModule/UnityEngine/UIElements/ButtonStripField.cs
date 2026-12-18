namespace UnityEngine.UIElements;

[Token(Token = "0x200009C")]
internal class ButtonStripField : BaseField<Int32>
{
	[Obsolete("UxmlFactory is deprecated and will be removed. Use UxmlElementAttribute instead.", False)]
	[Token(Token = "0x200009D")]
	internal class UxmlFactory : UxmlFactory<ButtonStripField, UxmlTraits>
	{

		[Address(RVA = "0x1C2674C", Offset = "0x1C2674C", Length = "0x48")]
		[Token(Token = "0x60005A8")]
		public UxmlFactory() { }

	}

	[Obsolete("UxmlTraits is deprecated and will be removed. Use UxmlElementAttribute instead.", False)]
	[Token(Token = "0x200009E")]
	internal class UxmlTraits : UxmlTraits<Int32>
	{

		[Address(RVA = "0x1C26794", Offset = "0x1C26794", Length = "0x48")]
		[Token(Token = "0x60005A9")]
		public UxmlTraits() { }

	}

	[FieldOffset(Offset = "0x538")]
	[Token(Token = "0x4000369")]
	private readonly List<Button> m_Buttons; //Field offset: 0x538

	[Address(RVA = "0x1C264F4", Offset = "0x1C264F4", Length = "0xB8")]
	[Token(Token = "0x60005A5")]
	public ButtonStripField() { }

	[Address(RVA = "0x1C26644", Offset = "0x1C26644", Length = "0x108")]
	[Token(Token = "0x60005A7")]
	private void RefreshButtonsState() { }

	[Address(RVA = "0x1C265AC", Offset = "0x1C265AC", Length = "0x98")]
	[Token(Token = "0x60005A6")]
	public virtual void SetValueWithoutNotify(int newValue) { }

}

