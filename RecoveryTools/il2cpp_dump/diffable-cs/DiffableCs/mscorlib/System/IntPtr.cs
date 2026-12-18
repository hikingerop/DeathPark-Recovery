namespace System;

[ComVisible(True)]
[IsReadOnly]
[Token(Token = "0x200018B")]
public struct IntPtr : ISerializable, IEquatable<IntPtr>
{
	[Token(Token = "0x400065D")]
	public static readonly IntPtr Zero; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400065C")]
	private readonly Void* m_value; //Field offset: 0x0

	[Token(Token = "0x17000157")]
	public static int Size
	{
		[Address(RVA = "0x12E10F8", Offset = "0x12E10F8", Length = "0x8")]
		[ReliabilityContract(Consistency::WillNotCorruptState (3), Cer::Success (2))]
		[Token(Token = "0x6000F11")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x12E107C", Offset = "0x12E107C", Length = "0xC")]
	[ReliabilityContract(Consistency::MayCorruptInstance (2), Cer::MayFail (1))]
	[Token(Token = "0x6000F0D")]
	public IntPtr(int value) { }

	[Address(RVA = "0x12E1088", Offset = "0x12E1088", Length = "0x8")]
	[ReliabilityContract(Consistency::MayCorruptInstance (2), Cer::MayFail (1))]
	[Token(Token = "0x6000F0E")]
	public IntPtr(long value) { }

	[Address(RVA = "0x12E1090", Offset = "0x12E1090", Length = "0x8")]
	[CLSCompliant(False)]
	[ReliabilityContract(Consistency::MayCorruptInstance (2), Cer::MayFail (1))]
	[Token(Token = "0x6000F0F")]
	public IntPtr(Void* value) { }

	[Address(RVA = "0x12E1098", Offset = "0x12E1098", Length = "0x60")]
	[Token(Token = "0x6000F10")]
	private IntPtr(SerializationInfo info, StreamingContext context) { }

	[Address(RVA = "0x12E1274", Offset = "0x12E1274", Length = "0x8")]
	[ReliabilityContract(Consistency::MayCorruptInstance (2), Cer::MayFail (1))]
	[Token(Token = "0x6000F21")]
	public static IntPtr Add(IntPtr pointer, int offset) { }

	[Address(RVA = "0x12E11A8", Offset = "0x12E11A8", Length = "0x4C")]
	[Token(Token = "0x6000F13")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x12E10F8", Offset = "0x12E10F8", Length = "0x8")]
	[ReliabilityContract(Consistency::WillNotCorruptState (3), Cer::Success (2))]
	[Token(Token = "0x6000F11")]
	public static int get_Size() { }

	[Address(RVA = "0x12DD7CC", Offset = "0x12DD7CC", Length = "0x8")]
	[Token(Token = "0x6000F14")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x12E128C", Offset = "0x12E128C", Length = "0x10")]
	[ReliabilityContract(Consistency::WillNotCorruptState (3), Cer::Success (2))]
	[Token(Token = "0x6000F24")]
	internal bool IsNull() { }

	[Address(RVA = "0x12E127C", Offset = "0x12E127C", Length = "0x8")]
	[ReliabilityContract(Consistency::MayCorruptInstance (2), Cer::MayFail (1))]
	[Token(Token = "0x6000F22")]
	public static IntPtr op_Addition(IntPtr pointer, int offset) { }

	[Address(RVA = "0x12E1240", Offset = "0x12E1240", Length = "0xC")]
	[ReliabilityContract(Consistency::WillNotCorruptState (3), Cer::Success (2))]
	[Token(Token = "0x6000F19")]
	public static bool op_Equality(IntPtr value1, IntPtr value2) { }

	[Address(RVA = "0x12E1258", Offset = "0x12E1258", Length = "0x8")]
	[ReliabilityContract(Consistency::MayCorruptInstance (2), Cer::MayFail (1))]
	[Token(Token = "0x6000F1B")]
	public static IntPtr op_Explicit(int value) { }

	[Address(RVA = "0x12E1260", Offset = "0x12E1260", Length = "0x4")]
	[ReliabilityContract(Consistency::MayCorruptInstance (2), Cer::MayFail (1))]
	[Token(Token = "0x6000F1C")]
	public static IntPtr op_Explicit(long value) { }

	[Address(RVA = "0x12E1264", Offset = "0x12E1264", Length = "0x4")]
	[CLSCompliant(False)]
	[ReliabilityContract(Consistency::MayCorruptInstance (2), Cer::MayFail (1))]
	[Token(Token = "0x6000F1D")]
	public static IntPtr op_Explicit(Void* value) { }

	[Address(RVA = "0x12E1268", Offset = "0x12E1268", Length = "0x4")]
	[Token(Token = "0x6000F1E")]
	public static int op_Explicit(IntPtr value) { }

	[Address(RVA = "0x12E126C", Offset = "0x12E126C", Length = "0x4")]
	[Token(Token = "0x6000F1F")]
	public static long op_Explicit(IntPtr value) { }

	[Address(RVA = "0x12E1270", Offset = "0x12E1270", Length = "0x4")]
	[CLSCompliant(False)]
	[Token(Token = "0x6000F20")]
	public static Void* op_Explicit(IntPtr value) { }

	[Address(RVA = "0x12E124C", Offset = "0x12E124C", Length = "0xC")]
	[ReliabilityContract(Consistency::WillNotCorruptState (3), Cer::Success (2))]
	[Token(Token = "0x6000F1A")]
	public static bool op_Inequality(IntPtr value1, IntPtr value2) { }

	[Address(RVA = "0x12E1284", Offset = "0x12E1284", Length = "0x8")]
	[ReliabilityContract(Consistency::MayCorruptInstance (2), Cer::MayFail (1))]
	[Token(Token = "0x6000F23")]
	public static IntPtr op_Subtraction(IntPtr pointer, int offset) { }

	[Address(RVA = "0x12E129C", Offset = "0x12E129C", Length = "0x10")]
	[Token(Token = "0x6000F25")]
	private override bool System.IEquatable<System.IntPtr>.Equals(IntPtr other) { }

	[Address(RVA = "0x12E1100", Offset = "0x12E1100", Length = "0xA0")]
	[Token(Token = "0x6000F12")]
	private override void System.Runtime.Serialization.ISerializable.GetObjectData(SerializationInfo info, StreamingContext context) { }

	[Address(RVA = "0x12E11A0", Offset = "0x12E11A0", Length = "0x8")]
	[ReliabilityContract(Consistency::WillNotCorruptState (3), Cer::Success (2))]
	[Token(Token = "0x6000F15")]
	public long ToInt64() { }

	[Address(RVA = "0x12E11F4", Offset = "0x12E11F4", Length = "0x8")]
	[CLSCompliant(False)]
	[ReliabilityContract(Consistency::WillNotCorruptState (3), Cer::Success (2))]
	[Token(Token = "0x6000F16")]
	public Void* ToPointer() { }

	[Address(RVA = "0x12E1220", Offset = "0x12E1220", Length = "0x20")]
	[Token(Token = "0x6000F18")]
	public string ToString(string format) { }

	[Address(RVA = "0x12E11FC", Offset = "0x12E11FC", Length = "0x24")]
	[Token(Token = "0x6000F17")]
	public virtual string ToString() { }

}

