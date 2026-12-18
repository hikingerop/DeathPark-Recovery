namespace Mono;

[Token(Token = "0x2000013")]
internal struct RuntimeClassHandle
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400008B")]
	private MonoClass* value; //Field offset: 0x0

	[Token(Token = "0x17000005")]
	internal MonoClass* Value
	{
		[Address(RVA = "0x1127B08", Offset = "0x1127B08", Length = "0x8")]
		[Token(Token = "0x6000038")]
		internal get { } //Length: 8
	}

	[Address(RVA = "0x1127AE0", Offset = "0x1127AE0", Length = "0x8")]
	[Token(Token = "0x6000036")]
	internal RuntimeClassHandle(MonoClass* value) { }

	[Address(RVA = "0x1127AE8", Offset = "0x1127AE8", Length = "0x20")]
	[Token(Token = "0x6000037")]
	internal RuntimeClassHandle(IntPtr ptr) { }

	[Address(RVA = "0x1127B10", Offset = "0x1127B10", Length = "0xF8")]
	[Token(Token = "0x6000039")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x1127B08", Offset = "0x1127B08", Length = "0x8")]
	[Token(Token = "0x6000038")]
	internal MonoClass* get_Value() { }

	[Address(RVA = "0x1127C08", Offset = "0x1127C08", Length = "0x28")]
	[Token(Token = "0x600003A")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x1127C30", Offset = "0x1127C30", Length = "0x4")]
	[Token(Token = "0x600003B")]
	internal static IntPtr GetTypeFromClass(MonoClass* klass) { }

	[Address(RVA = "0x1127C34", Offset = "0x1127C34", Length = "0x8")]
	[Token(Token = "0x600003C")]
	internal RuntimeTypeHandle GetTypeHandle() { }

}

