namespace UnityEngine.UIElements;

[IsReadOnly]
[Token(Token = "0x200003C")]
public struct BindingInfo
{
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000137")]
	private readonly VisualElement <targetElement>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x4000138")]
	private readonly BindingId <bindingId>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0xA0")]
	[Token(Token = "0x4000139")]
	private readonly Binding <binding>k__BackingField; //Field offset: 0xA0

	[Token(Token = "0x1700003C")]
	public Binding binding
	{
		[Address(RVA = "0x1B368B4", Offset = "0x1B368B4", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60001EC")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x1B368BC", Offset = "0x1B368BC", Length = "0x30")]
	[Token(Token = "0x60001ED")]
	private BindingInfo(VisualElement targetElement, in BindingId bindingId, Binding binding) { }

	[Address(RVA = "0x1B36998", Offset = "0x1B36998", Length = "0x44")]
	[Token(Token = "0x60001EF")]
	internal static BindingInfo FromBindingData(in BindingData bindingData) { }

	[Address(RVA = "0x1B368EC", Offset = "0x1B368EC", Length = "0xAC")]
	[Token(Token = "0x60001EE")]
	internal static BindingInfo FromRequest(VisualElement target, in PropertyPath targetPath, Binding binding) { }

	[Address(RVA = "0x1B368B4", Offset = "0x1B368B4", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60001EC")]
	public Binding get_binding() { }

}

