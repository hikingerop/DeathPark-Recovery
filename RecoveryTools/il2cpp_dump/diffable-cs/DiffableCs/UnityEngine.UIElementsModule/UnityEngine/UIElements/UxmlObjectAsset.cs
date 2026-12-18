namespace UnityEngine.UIElements;

[Token(Token = "0x20004BC")]
[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
internal class UxmlObjectAsset : UxmlAsset
{
	[FieldOffset(Offset = "0x48")]
	[SerializeField]
	[Token(Token = "0x4000F6F")]
	private bool m_IsField; //Field offset: 0x48

	[Token(Token = "0x17000932")]
	public bool isField
	{
		[Address(RVA = "0x1BB0EAC", Offset = "0x1BB0EAC", Length = "0x8")]
		[Token(Token = "0x60022D0")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x1BB0EB4", Offset = "0x1BB0EB4", Length = "0x44")]
	[Token(Token = "0x60022D1")]
	public UxmlObjectAsset(string fullTypeNameOrFieldName, bool isField, UxmlNamespaceDefinition xmlNamespace = null) { }

	[Address(RVA = "0x1BB0EAC", Offset = "0x1BB0EAC", Length = "0x8")]
	[Token(Token = "0x60022D0")]
	public bool get_isField() { }

	[Address(RVA = "0x1BB0EF8", Offset = "0x1BB0EF8", Length = "0xC4")]
	[Token(Token = "0x60022D2")]
	public virtual string ToString() { }

}

