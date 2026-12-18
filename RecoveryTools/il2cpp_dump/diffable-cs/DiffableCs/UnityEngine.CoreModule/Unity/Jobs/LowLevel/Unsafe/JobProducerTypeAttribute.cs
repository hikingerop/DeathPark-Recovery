namespace Unity.Jobs.LowLevel.Unsafe;

[AttributeUsage(AttributeTargets::Interface (1024))]
[Token(Token = "0x2000012")]
public sealed class JobProducerTypeAttribute : Attribute
{
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400000E")]
	private readonly Type <ProducerType>k__BackingField; //Field offset: 0x10

	[Address(RVA = "0x19ECFD8", Offset = "0x19ECFD8", Length = "0x28")]
	[Token(Token = "0x6000022")]
	public JobProducerTypeAttribute(Type producerType) { }

}

