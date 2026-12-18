namespace UnityEngine.UIElements;

[Token(Token = "0x20004BA")]
[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
internal struct UxmlNamespaceDefinition : IEquatable<UxmlNamespaceDefinition>
{
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[Token(Token = "0x4000F64")]
	private static readonly UxmlNamespaceDefinition <Empty>k__BackingField; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000F65")]
	public string prefix; //Field offset: 0x0
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x4000F66")]
	public string resolvedNamespace; //Field offset: 0x8

	[Address(RVA = "0x1BB0B20", Offset = "0x1BB0B20", Length = "0x48")]
	[Token(Token = "0x60022C3")]
	private static UxmlNamespaceDefinition() { }

	[Address(RVA = "0x1BB09A4", Offset = "0x1BB09A4", Length = "0x74")]
	[Token(Token = "0x60022C0")]
	public override bool Equals(UxmlNamespaceDefinition other) { }

	[Address(RVA = "0x1BB0A18", Offset = "0x1BB0A18", Length = "0x94")]
	[Token(Token = "0x60022C1")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x1BB0AAC", Offset = "0x1BB0AAC", Length = "0x74")]
	[Token(Token = "0x60022C2")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x1BB0950", Offset = "0x1BB0950", Length = "0x54")]
	[Token(Token = "0x60022BF")]
	public static bool op_Equality(UxmlNamespaceDefinition lhs, UxmlNamespaceDefinition rhs) { }

}

