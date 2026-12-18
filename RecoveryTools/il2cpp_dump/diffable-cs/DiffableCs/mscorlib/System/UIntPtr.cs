namespace System;

[CLSCompliant(False)]
[ComVisible(True)]
[IsReadOnly]
[Token(Token = "0x20001AE")]
public struct UIntPtr : ISerializable, IEquatable<UIntPtr>
{
	[Token(Token = "0x4000872")]
	public static readonly UIntPtr Zero; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000873")]
	private readonly Void* _pointer; //Field offset: 0x0

	[Token(Token = "0x1700016E")]
	public static int Size
	{
		[Address(RVA = "0x12EE8B0", Offset = "0x12EE8B0", Length = "0x8")]
		[Token(Token = "0x600100F")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x12EEA1C", Offset = "0x12EEA1C", Length = "0x18")]
	[Token(Token = "0x6001011")]
	private static UIntPtr() { }

	[Address(RVA = "0x12EE8A8", Offset = "0x12EE8A8", Length = "0x8")]
	[Token(Token = "0x6001002")]
	public UIntPtr(ulong value) { }

	[Address(RVA = "0x12EE8B8", Offset = "0x12EE8B8", Length = "0xC")]
	[Token(Token = "0x6001003")]
	public UIntPtr(uint value) { }

	[Address(RVA = "0x12EE8C4", Offset = "0x12EE8C4", Length = "0x8")]
	[CLSCompliant(False)]
	[Token(Token = "0x6001004")]
	public UIntPtr(Void* value) { }

	[Address(RVA = "0x12EE8CC", Offset = "0x12EE8CC", Length = "0x4C")]
	[Token(Token = "0x6001005")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x12EE8B0", Offset = "0x12EE8B0", Length = "0x8")]
	[Token(Token = "0x600100F")]
	public static int get_Size() { }

	[Address(RVA = "0x12EE918", Offset = "0x12EE918", Length = "0x8")]
	[Token(Token = "0x6001006")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x12EE9E4", Offset = "0x12EE9E4", Length = "0xC")]
	[Token(Token = "0x600100A")]
	public static bool op_Equality(UIntPtr value1, UIntPtr value2) { }

	[Address(RVA = "0x12EE9FC", Offset = "0x12EE9FC", Length = "0x4")]
	[Token(Token = "0x600100C")]
	public static UIntPtr op_Explicit(ulong value) { }

	[Address(RVA = "0x12EEA00", Offset = "0x12EEA00", Length = "0x4")]
	[CLSCompliant(False)]
	[Token(Token = "0x600100D")]
	public static Void* op_Explicit(UIntPtr value) { }

	[Address(RVA = "0x12EEA04", Offset = "0x12EEA04", Length = "0x8")]
	[Token(Token = "0x600100E")]
	public static UIntPtr op_Explicit(uint value) { }

	[Address(RVA = "0x12EE9F0", Offset = "0x12EE9F0", Length = "0xC")]
	[Token(Token = "0x600100B")]
	public static bool op_Inequality(UIntPtr value1, UIntPtr value2) { }

	[Address(RVA = "0x12EEA0C", Offset = "0x12EEA0C", Length = "0x10")]
	[Token(Token = "0x6001010")]
	private override bool System.IEquatable<System.UIntPtr>.Equals(UIntPtr other) { }

	[Address(RVA = "0x12EE944", Offset = "0x12EE944", Length = "0xA0")]
	[Token(Token = "0x6001009")]
	private override void System.Runtime.Serialization.ISerializable.GetObjectData(SerializationInfo info, StreamingContext context) { }

	[Address(RVA = "0x12EE920", Offset = "0x12EE920", Length = "0x8")]
	[CLSCompliant(False)]
	[Token(Token = "0x6001007")]
	public Void* ToPointer() { }

	[Address(RVA = "0x12EE928", Offset = "0x12EE928", Length = "0x1C")]
	[Token(Token = "0x6001008")]
	public virtual string ToString() { }

}

