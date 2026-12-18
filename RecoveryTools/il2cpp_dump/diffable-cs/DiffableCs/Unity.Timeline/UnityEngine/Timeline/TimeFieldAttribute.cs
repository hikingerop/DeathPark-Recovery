namespace UnityEngine.Timeline;

[Token(Token = "0x2000069")]
internal class TimeFieldAttribute : PropertyAttribute
{
	[Token(Token = "0x200006A")]
	internal enum UseEditMode
	{
		None = 0,
		ApplyEditMode = 1,
	}

	[CompilerGenerated]
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x400016D")]
	private readonly UseEditMode <useEditMode>k__BackingField; //Field offset: 0x14

	[Token(Token = "0x170000D0")]
	public UseEditMode useEditMode
	{
		[Address(RVA = "0x19C3750", Offset = "0x19C3750", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600032C")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x19C3758", Offset = "0x19C3758", Length = "0x28")]
	[Token(Token = "0x600032D")]
	public TimeFieldAttribute(UseEditMode useEditMode = 1) { }

	[Address(RVA = "0x19C3750", Offset = "0x19C3750", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600032C")]
	public UseEditMode get_useEditMode() { }

}

