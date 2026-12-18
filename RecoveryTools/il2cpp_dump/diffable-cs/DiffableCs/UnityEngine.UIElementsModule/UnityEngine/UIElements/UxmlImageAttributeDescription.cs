namespace UnityEngine.UIElements;

[Token(Token = "0x20004B9")]
[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
internal class UxmlImageAttributeDescription : UxmlAttributeDescription
{
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000F62")]
	private Type m_AssetType; //Field offset: 0x40
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4000F63")]
	private Background <defaultValue>k__BackingField; //Field offset: 0x48

	[Token(Token = "0x1700092D")]
	public Background defaultValue
	{
		[Address(RVA = "0x1BB03B8", Offset = "0x1BB03B8", Length = "0x10")]
		[CompilerGenerated]
		[Token(Token = "0x60022BD")]
		 set { } //Length: 16
	}

	[Address(RVA = "0x1BB032C", Offset = "0x1BB032C", Length = "0x8C")]
	[Token(Token = "0x60022BC")]
	public UxmlImageAttributeDescription() { }

	[Address(RVA = "0x1BB03C8", Offset = "0x1BB03C8", Length = "0x150")]
	[Token(Token = "0x60022BE")]
	public Background GetValueFromBag(IUxmlAttributes bag, CreationContext cc) { }

	[Address(RVA = "0x1BB03B8", Offset = "0x1BB03B8", Length = "0x10")]
	[CompilerGenerated]
	[Token(Token = "0x60022BD")]
	public void set_defaultValue(Background value) { }

}

