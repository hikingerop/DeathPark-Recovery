namespace System.ComponentModel.Design.Serialization;

[Token(Token = "0x200017C")]
public sealed class InstanceDescriptor
{
	[CompilerGenerated]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400059D")]
	private readonly ICollection <Arguments>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400059E")]
	private readonly bool <IsComplete>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400059F")]
	private readonly MemberInfo <MemberInfo>k__BackingField; //Field offset: 0x20

	[Token(Token = "0x170001C9")]
	public ICollection Arguments
	{
		[Address(RVA = "0x1742DA0", Offset = "0x1742DA0", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600092A")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170001CA")]
	public MemberInfo MemberInfo
	{
		[Address(RVA = "0x1742DA8", Offset = "0x1742DA8", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600092B")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x1742880", Offset = "0x1742880", Length = "0x8")]
	[Token(Token = "0x6000928")]
	public InstanceDescriptor(MemberInfo member, ICollection arguments) { }

	[Address(RVA = "0x1742888", Offset = "0x1742888", Length = "0x518")]
	[Token(Token = "0x6000929")]
	public InstanceDescriptor(MemberInfo member, ICollection arguments, bool isComplete) { }

	[Address(RVA = "0x1742DA0", Offset = "0x1742DA0", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600092A")]
	public ICollection get_Arguments() { }

	[Address(RVA = "0x1742DA8", Offset = "0x1742DA8", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600092B")]
	public MemberInfo get_MemberInfo() { }

	[Address(RVA = "0x1735C08", Offset = "0x1735C08", Length = "0x380")]
	[Token(Token = "0x600092C")]
	public object Invoke() { }

}

