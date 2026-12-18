namespace UnityEngine.UIElements;

[Token(Token = "0x2000180")]
internal class CursorManager : ICursorManager
{
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400074E")]
	private bool <isCursorOverriden>k__BackingField; //Field offset: 0x10

	[Token(Token = "0x170001FC")]
	public private bool isCursorOverriden
	{
		[Address(RVA = "0x1C6F0C8", Offset = "0x1C6F0C8", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000B5F")]
		 get { } //Length: 8
		[Address(RVA = "0x1C6F0D0", Offset = "0x1C6F0D0", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000B60")]
		private set { } //Length: 8
	}

	[Address(RVA = "0x1C6F230", Offset = "0x1C6F230", Length = "0x8")]
	[Token(Token = "0x6000B63")]
	public CursorManager() { }

	[Address(RVA = "0x1C6F0C8", Offset = "0x1C6F0C8", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000B5F")]
	public bool get_isCursorOverriden() { }

	[Address(RVA = "0x1C6F1C8", Offset = "0x1C6F1C8", Length = "0x68")]
	[Token(Token = "0x6000B62")]
	public override void ResetCursor() { }

	[Address(RVA = "0x1C6F0D0", Offset = "0x1C6F0D0", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000B60")]
	private void set_isCursorOverriden(bool value) { }

	[Address(RVA = "0x1C6F0D8", Offset = "0x1C6F0D8", Length = "0xF0")]
	[Token(Token = "0x6000B61")]
	public override void SetCursor(Cursor cursor) { }

}

