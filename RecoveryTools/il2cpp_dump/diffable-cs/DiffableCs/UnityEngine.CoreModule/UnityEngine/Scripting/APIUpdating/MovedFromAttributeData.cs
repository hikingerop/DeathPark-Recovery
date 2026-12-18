namespace UnityEngine.Scripting.APIUpdating;

[Token(Token = "0x20001F0")]
[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule"})]
internal struct MovedFromAttributeData
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40006B7")]
	public string className; //Field offset: 0x0
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x40006B8")]
	public string nameSpace; //Field offset: 0x8
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40006B9")]
	public string assembly; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40006BA")]
	public bool classHasChanged; //Field offset: 0x18
	[FieldOffset(Offset = "0x19")]
	[Token(Token = "0x40006BB")]
	public bool nameSpaceHasChanged; //Field offset: 0x19
	[FieldOffset(Offset = "0x1A")]
	[Token(Token = "0x40006BC")]
	public bool assemblyHasChanged; //Field offset: 0x1A
	[FieldOffset(Offset = "0x1B")]
	[Token(Token = "0x40006BD")]
	public bool autoUdpateAPI; //Field offset: 0x1B

	[Address(RVA = "0x1A44CE0", Offset = "0x1A44CE0", Length = "0x34")]
	[Token(Token = "0x6000D3A")]
	public void Set(bool autoUpdateAPI, string sourceNamespace = null, string sourceAssembly = null, string sourceClassName = null) { }

}

