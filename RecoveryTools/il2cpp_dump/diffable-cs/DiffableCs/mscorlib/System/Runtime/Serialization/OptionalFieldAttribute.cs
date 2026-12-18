namespace System.Runtime.Serialization;

[AttributeUsage(AttributeTargets::Field (256), Inherited = False)]
[ComVisible(True)]
[Token(Token = "0x20003CB")]
public sealed class OptionalFieldAttribute : Attribute
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000ED1")]
	private int versionAdded; //Field offset: 0x10

	[Token(Token = "0x170003C7")]
	public int VersionAdded
	{
		[Address(RVA = "0x11C0970", Offset = "0x11C0970", Length = "0x68")]
		[Token(Token = "0x6001D9F")]
		 set { } //Length: 104
	}

	[Address(RVA = "0x11C0960", Offset = "0x11C0960", Length = "0x10")]
	[Token(Token = "0x6001D9E")]
	public OptionalFieldAttribute() { }

	[Address(RVA = "0x11C0970", Offset = "0x11C0970", Length = "0x68")]
	[Token(Token = "0x6001D9F")]
	public void set_VersionAdded(int value) { }

}

