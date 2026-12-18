namespace UnityEngine.UIElements;

[Token(Token = "0x2000018")]
public class BindableElement : VisualElement, IBindable
{
	[Obsolete("UxmlFactory is deprecated and will be removed. Use UxmlElementAttribute instead.", False)]
	[Token(Token = "0x2000019")]
	internal class UxmlFactory : UxmlFactory<BindableElement, UxmlTraits>
	{

		[Address(RVA = "0x1B22500", Offset = "0x1B22500", Length = "0x48")]
		[Token(Token = "0x6000078")]
		public UxmlFactory() { }

	}

	[Obsolete("UxmlTraits is deprecated and will be removed. Use UxmlElementAttribute instead.", False)]
	[Token(Token = "0x200001A")]
	internal class UxmlTraits : UxmlTraits
	{
		[FieldOffset(Offset = "0x88")]
		[Token(Token = "0x4000030")]
		private UxmlStringAttributeDescription m_PropertyPath; //Field offset: 0x88

		[Address(RVA = "0x1B22548", Offset = "0x1B22548", Length = "0x88")]
		[Token(Token = "0x6000079")]
		public UxmlTraits() { }

		[Address(RVA = "0x1B225D0", Offset = "0x1B225D0", Length = "0x14C")]
		[Token(Token = "0x600007A")]
		public virtual void Init(VisualElement ve, IUxmlAttributes bag, CreationContext cc) { }

	}

	[Token(Token = "0x400002D")]
	internal const string k_BindingPathTooltip = "Default method to define a path to a serialized property. Most often used for Editor extensions and inspectors."; //Field offset: 0x0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x4A8")]
	[Token(Token = "0x400002E")]
	private IBinding <binding>k__BackingField; //Field offset: 0x4A8
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x4B0")]
	[Token(Token = "0x400002F")]
	private string <bindingPath>k__BackingField; //Field offset: 0x4B0

	[Token(Token = "0x17000019")]
	public override IBinding binding
	{
		[Address(RVA = "0x1B22498", Offset = "0x1B22498", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000075")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700001A")]
	public override string bindingPath
	{
		[Address(RVA = "0x1B224A0", Offset = "0x1B224A0", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000076")]
		 set { } //Length: 8
	}

	[Address(RVA = "0x1B224A8", Offset = "0x1B224A8", Length = "0x58")]
	[Token(Token = "0x6000077")]
	public BindableElement() { }

	[Address(RVA = "0x1B22498", Offset = "0x1B22498", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000075")]
	public override IBinding get_binding() { }

	[Address(RVA = "0x1B224A0", Offset = "0x1B224A0", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000076")]
	public override void set_bindingPath(string value) { }

}

