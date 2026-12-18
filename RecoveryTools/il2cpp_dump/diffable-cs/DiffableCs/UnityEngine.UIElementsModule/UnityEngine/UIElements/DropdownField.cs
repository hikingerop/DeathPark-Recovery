namespace UnityEngine.UIElements;

[Token(Token = "0x20000BF")]
public class DropdownField : PopupField<String>
{
	[Obsolete("UxmlFactory is deprecated and will be removed. Use UxmlElementAttribute instead.", False)]
	[Token(Token = "0x20000C0")]
	internal class UxmlFactory : UxmlFactory<DropdownField, UxmlTraits>
	{

		[Address(RVA = "0x1C2BC0C", Offset = "0x1C2BC0C", Length = "0x48")]
		[Token(Token = "0x6000627")]
		public UxmlFactory() { }

	}

	[Obsolete("UxmlTraits is deprecated and will be removed. Use UxmlElementAttribute instead.", False)]
	[Token(Token = "0x20000C1")]
	internal class UxmlTraits : UxmlTraits<String>
	{
		[FieldOffset(Offset = "0x98")]
		[Token(Token = "0x40003CB")]
		private UxmlIntAttributeDescription m_Index; //Field offset: 0x98
		[FieldOffset(Offset = "0xA0")]
		[Token(Token = "0x40003CC")]
		private UxmlStringAttributeDescription m_Choices; //Field offset: 0xA0

		[Address(RVA = "0x1C2BDF8", Offset = "0x1C2BDF8", Length = "0xE4")]
		[Token(Token = "0x6000629")]
		public UxmlTraits() { }

		[Address(RVA = "0x1C2BC54", Offset = "0x1C2BC54", Length = "0x1A4")]
		[Token(Token = "0x6000628")]
		public virtual void Init(VisualElement ve, IUxmlAttributes bag, CreationContext cc) { }

	}


	[Address(RVA = "0x1C2BB88", Offset = "0x1C2BB88", Length = "0x8")]
	[Token(Token = "0x6000625")]
	public DropdownField() { }

	[Address(RVA = "0x1C2BB90", Offset = "0x1C2BB90", Length = "0x7C")]
	[Token(Token = "0x6000626")]
	public DropdownField(string label) { }

}

