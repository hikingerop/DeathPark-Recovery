namespace UnityEngine.UIElements;

[Token(Token = "0x200015D")]
public class Toggle : BaseBoolField
{
	[Obsolete("UxmlFactory is deprecated and will be removed. Use UxmlElementAttribute instead.", False)]
	[Token(Token = "0x200015E")]
	internal class UxmlFactory : UxmlFactory<Toggle, UxmlTraits>
	{

		[Address(RVA = "0x1C64564", Offset = "0x1C64564", Length = "0x48")]
		[Token(Token = "0x6000AA2")]
		public UxmlFactory() { }

	}

	[Obsolete("UxmlTraits is deprecated and will be removed. Use UxmlElementAttribute instead.", False)]
	[Token(Token = "0x200015F")]
	internal class UxmlTraits : BaseFieldTraits<Boolean, UxmlBoolAttributeDescription>
	{
		[FieldOffset(Offset = "0xA0")]
		[Token(Token = "0x40006EB")]
		private UxmlStringAttributeDescription m_Text; //Field offset: 0xA0

		[Address(RVA = "0x1C646DC", Offset = "0x1C646DC", Length = "0x98")]
		[Token(Token = "0x6000AA4")]
		public UxmlTraits() { }

		[Address(RVA = "0x1C645AC", Offset = "0x1C645AC", Length = "0x130")]
		[Token(Token = "0x6000AA3")]
		public virtual void Init(VisualElement ve, IUxmlAttributes bag, CreationContext cc) { }

	}

	[Token(Token = "0x40006E4")]
	public static readonly string ussClassName; //Field offset: 0x0
	[Token(Token = "0x40006E5")]
	public static readonly string labelUssClassName; //Field offset: 0x8
	[Token(Token = "0x40006E6")]
	public static readonly string inputUssClassName; //Field offset: 0x10
	[Obsolete]
	[Token(Token = "0x40006E7")]
	public static readonly string noTextVariantUssClassName; //Field offset: 0x18
	[Token(Token = "0x40006E8")]
	public static readonly string checkmarkUssClassName; //Field offset: 0x20
	[Token(Token = "0x40006E9")]
	public static readonly string textUssClassName; //Field offset: 0x28
	[Token(Token = "0x40006EA")]
	public static readonly string mixedValuesUssClassName; //Field offset: 0x30

	[Address(RVA = "0x1C643B0", Offset = "0x1C643B0", Length = "0x1B4")]
	[Token(Token = "0x6000AA1")]
	private static Toggle() { }

	[Address(RVA = "0x1C63FEC", Offset = "0x1C63FEC", Length = "0x8")]
	[Token(Token = "0x6000A9D")]
	public Toggle() { }

	[Address(RVA = "0x1C63FF4", Offset = "0x1C63FF4", Length = "0x14C")]
	[Token(Token = "0x6000A9E")]
	public Toggle(string label) { }

	[Address(RVA = "0x1C64140", Offset = "0x1C64140", Length = "0x7C")]
	[Token(Token = "0x6000A9F")]
	protected virtual void InitLabel() { }

	[Address(RVA = "0x1C641BC", Offset = "0x1C641BC", Length = "0x1F4")]
	[Token(Token = "0x6000AA0")]
	protected virtual void UpdateMixedValueContent() { }

}

