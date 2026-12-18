namespace UnityEngine;

[AttributeUsage(AttributeTargets::Enum (16))]
[Token(Token = "0x200017A")]
public sealed class InspectorOrderAttribute : PropertyAttribute
{
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x40005D8")]
	private InspectorSort <m_inspectorSort>k__BackingField; //Field offset: 0x14
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40005D9")]
	private InspectorSortDirection <m_sortDirection>k__BackingField; //Field offset: 0x18

	[Token(Token = "0x170001BA")]
	internal InspectorSort m_inspectorSort
	{
		[Address(RVA = "0x1A32EC0", Offset = "0x1A32EC0", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000A77")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x170001BB")]
	internal InspectorSortDirection m_sortDirection
	{
		[Address(RVA = "0x1A32EC8", Offset = "0x1A32EC8", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000A78")]
		internal get { } //Length: 8
	}

	[Address(RVA = "0x1A32EC0", Offset = "0x1A32EC0", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000A77")]
	internal InspectorSort get_m_inspectorSort() { }

	[Address(RVA = "0x1A32EC8", Offset = "0x1A32EC8", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000A78")]
	internal InspectorSortDirection get_m_sortDirection() { }

}

