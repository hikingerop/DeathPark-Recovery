namespace UnityEngine;

[Token(Token = "0x200008A")]
public struct ApplicationMemoryUsageChange
{
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000141")]
	private ApplicationMemoryUsage <memoryUsage>k__BackingField; //Field offset: 0x0

	[Token(Token = "0x17000050")]
	private ApplicationMemoryUsage memoryUsage
	{
		[Address(RVA = "0x19F55F4", Offset = "0x19F55F4", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60001DE")]
		private set { } //Length: 8
	}

	[Address(RVA = "0x19F459C", Offset = "0x19F459C", Length = "0x8")]
	[Token(Token = "0x60001DF")]
	public ApplicationMemoryUsageChange(ApplicationMemoryUsage usage) { }

	[Address(RVA = "0x19F55F4", Offset = "0x19F55F4", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60001DE")]
	private void set_memoryUsage(ApplicationMemoryUsage value) { }

}

