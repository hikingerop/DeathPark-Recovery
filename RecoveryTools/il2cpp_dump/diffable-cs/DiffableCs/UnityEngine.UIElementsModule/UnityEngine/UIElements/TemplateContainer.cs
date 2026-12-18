namespace UnityEngine.UIElements;

[HideInInspector]
[Token(Token = "0x200044D")]
[UxmlElement("Instance")]
public class TemplateContainer : BindableElement
{
	[Obsolete("UxmlFactory is deprecated and will be removed. Use UxmlElementAttribute instead.", False)]
	[Token(Token = "0x200044E")]
	internal class UxmlFactory : UxmlFactory<TemplateContainer, UxmlTraits>
	{

		[Token(Token = "0x17000895")]
		public virtual string uxmlName
		{
			[Address(RVA = "0x1B8E770", Offset = "0x1B8E770", Length = "0x40")]
			[Token(Token = "0x6001FEA")]
			 get { } //Length: 64
		}

		[Token(Token = "0x17000896")]
		public virtual string uxmlQualifiedName
		{
			[Address(RVA = "0x1B8E7B0", Offset = "0x1B8E7B0", Length = "0x74")]
			[Token(Token = "0x6001FEB")]
			 get { } //Length: 116
		}

		[Address(RVA = "0x1B8E824", Offset = "0x1B8E824", Length = "0x48")]
		[Token(Token = "0x6001FEC")]
		public UxmlFactory() { }

		[Address(RVA = "0x1B8E770", Offset = "0x1B8E770", Length = "0x40")]
		[Token(Token = "0x6001FEA")]
		public virtual string get_uxmlName() { }

		[Address(RVA = "0x1B8E7B0", Offset = "0x1B8E7B0", Length = "0x74")]
		[Token(Token = "0x6001FEB")]
		public virtual string get_uxmlQualifiedName() { }

	}

	[Obsolete("UxmlTraits is deprecated and will be removed. Use UxmlElementAttribute instead.", False)]
	[Token(Token = "0x200044F")]
	internal class UxmlTraits : UxmlTraits
	{
		[FieldOffset(Offset = "0x90")]
		[Token(Token = "0x4000E2A")]
		private UxmlStringAttributeDescription m_Template; //Field offset: 0x90

		[Address(RVA = "0x1B8ECA4", Offset = "0x1B8ECA4", Length = "0x8C")]
		[Token(Token = "0x6001FEE")]
		public UxmlTraits() { }

		[Address(RVA = "0x1B8E86C", Offset = "0x1B8E86C", Length = "0x438")]
		[Token(Token = "0x6001FED")]
		public virtual void Init(VisualElement ve, IUxmlAttributes bag, CreationContext cc) { }

	}

	[Token(Token = "0x4000E25")]
	internal static readonly BindingId templateIdProperty; //Field offset: 0x0
	[Token(Token = "0x4000E26")]
	internal static readonly BindingId templateSourceProperty; //Field offset: 0x98
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x4B8")]
	[Token(Token = "0x4000E27")]
	private string <templateId>k__BackingField; //Field offset: 0x4B8
	[FieldOffset(Offset = "0x4C0")]
	[Token(Token = "0x4000E28")]
	private VisualElement m_ContentContainer; //Field offset: 0x4C0
	[FieldOffset(Offset = "0x4C8")]
	[Token(Token = "0x4000E29")]
	private VisualTreeAsset m_TemplateSource; //Field offset: 0x4C8

	[Token(Token = "0x17000894")]
	public virtual VisualElement contentContainer
	{
		[Address(RVA = "0x1B8E67C", Offset = "0x1B8E67C", Length = "0x8")]
		[Token(Token = "0x6001FE7")]
		 get { } //Length: 8
	}

	[CreateProperty(ReadOnly = True)]
	[Token(Token = "0x17000892")]
	public private string templateId
	{
		[Address(RVA = "0x1B8E5D4", Offset = "0x1B8E5D4", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6001FE0")]
		 get { } //Length: 8
		[Address(RVA = "0x1B8E5DC", Offset = "0x1B8E5DC", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6001FE1")]
		private set { } //Length: 8
	}

	[CreateProperty(ReadOnly = True)]
	[Token(Token = "0x17000893")]
	public internal VisualTreeAsset templateSource
	{
		[Address(RVA = "0x1B8E5E4", Offset = "0x1B8E5E4", Length = "0x8")]
		[Token(Token = "0x6001FE2")]
		 get { } //Length: 8
		[Address(RVA = "0x1B8E5EC", Offset = "0x1B8E5EC", Length = "0x8")]
		[Token(Token = "0x6001FE3")]
		internal set { } //Length: 8
	}

	[Address(RVA = "0x1B8E68C", Offset = "0x1B8E68C", Length = "0xE4")]
	[Token(Token = "0x6001FE9")]
	private static TemplateContainer() { }

	[Address(RVA = "0x1B8E5F4", Offset = "0x1B8E5F4", Length = "0x24")]
	[Token(Token = "0x6001FE4")]
	public TemplateContainer() { }

	[Address(RVA = "0x1B8E618", Offset = "0x1B8E618", Length = "0x30")]
	[Token(Token = "0x6001FE5")]
	public TemplateContainer(string templateId) { }

	[Address(RVA = "0x1B8E648", Offset = "0x1B8E648", Length = "0x34")]
	[Token(Token = "0x6001FE6")]
	internal TemplateContainer(string templateId, VisualTreeAsset templateSource) { }

	[Address(RVA = "0x1B8E67C", Offset = "0x1B8E67C", Length = "0x8")]
	[Token(Token = "0x6001FE7")]
	public virtual VisualElement get_contentContainer() { }

	[Address(RVA = "0x1B8E5D4", Offset = "0x1B8E5D4", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6001FE0")]
	public string get_templateId() { }

	[Address(RVA = "0x1B8E5E4", Offset = "0x1B8E5E4", Length = "0x8")]
	[Token(Token = "0x6001FE2")]
	public VisualTreeAsset get_templateSource() { }

	[Address(RVA = "0x1B8E5DC", Offset = "0x1B8E5DC", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6001FE1")]
	private void set_templateId(string value) { }

	[Address(RVA = "0x1B8E5EC", Offset = "0x1B8E5EC", Length = "0x8")]
	[Token(Token = "0x6001FE3")]
	internal void set_templateSource(VisualTreeAsset value) { }

	[Address(RVA = "0x1B8E684", Offset = "0x1B8E684", Length = "0x8")]
	[Token(Token = "0x6001FE8")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal void SetContentContainer(VisualElement content) { }

}

