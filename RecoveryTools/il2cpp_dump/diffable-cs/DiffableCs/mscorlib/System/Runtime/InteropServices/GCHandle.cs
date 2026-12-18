namespace System.Runtime.InteropServices;

[ComVisible(True)]
[Token(Token = "0x2000431")]
public struct GCHandle
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4001186")]
	private IntPtr handle; //Field offset: 0x0

	[Token(Token = "0x170003EE")]
	public bool IsAllocated
	{
		[Address(RVA = "0x11D81EC", Offset = "0x11D81EC", Length = "0x10")]
		[Token(Token = "0x6001F9E")]
		 get { } //Length: 16
	}

	[Token(Token = "0x170003EF")]
	public object Target
	{
		[Address(RVA = "0x11D823C", Offset = "0x11D823C", Length = "0x74")]
		[Token(Token = "0x6001FA2")]
		 get { } //Length: 116
		[Address(RVA = "0x11D82B4", Offset = "0x11D82B4", Length = "0x4C")]
		[Token(Token = "0x6001FA3")]
		 set { } //Length: 76
	}

	[Address(RVA = "0x11D8190", Offset = "0x11D8190", Length = "0x8")]
	[Token(Token = "0x6001F9B")]
	private GCHandle(IntPtr h) { }

	[Address(RVA = "0x11D8198", Offset = "0x11D8198", Length = "0x24")]
	[Token(Token = "0x6001F9C")]
	private GCHandle(object obj) { }

	[Address(RVA = "0x11D81BC", Offset = "0x11D81BC", Length = "0x2C")]
	[Token(Token = "0x6001F9D")]
	internal GCHandle(object value, GCHandleType type) { }

	[Address(RVA = "0x11D8300", Offset = "0x11D8300", Length = "0xC0")]
	[Token(Token = "0x6001FA4")]
	public IntPtr AddrOfPinnedObject() { }

	[Address(RVA = "0x11D83D0", Offset = "0x11D83D0", Length = "0x14")]
	[Token(Token = "0x6001FA6")]
	public static GCHandle Alloc(object value, GCHandleType type) { }

	[Address(RVA = "0x11D83C4", Offset = "0x11D83C4", Length = "0xC")]
	[Token(Token = "0x6001FA5")]
	public static GCHandle Alloc(object value) { }

	[Address(RVA = "0x11D8230", Offset = "0x11D8230", Length = "0xC")]
	[Token(Token = "0x6001FA1")]
	internal static bool CanDereferenceHandle(IntPtr handle) { }

	[Address(RVA = "0x11D8500", Offset = "0x11D8500", Length = "0x4")]
	[Token(Token = "0x6001FAA")]
	private static bool CheckCurrentDomain(IntPtr handle) { }

	[Address(RVA = "0x11D8510", Offset = "0x11D8510", Length = "0x78")]
	[Token(Token = "0x6001FB0")]
	public virtual bool Equals(object o) { }

	[Address(RVA = "0x11D83E4", Offset = "0x11D83E4", Length = "0x78")]
	[Token(Token = "0x6001FA7")]
	public void Free() { }

	[Address(RVA = "0x11D845C", Offset = "0x11D845C", Length = "0x4")]
	[Token(Token = "0x6001FAD")]
	private static void FreeHandle(IntPtr handle) { }

	[Address(RVA = "0x11D8590", Offset = "0x11D8590", Length = "0x4")]
	[Token(Token = "0x6001FB2")]
	public static GCHandle FromIntPtr(IntPtr value) { }

	[Address(RVA = "0x11D81EC", Offset = "0x11D81EC", Length = "0x10")]
	[Token(Token = "0x6001F9E")]
	public bool get_IsAllocated() { }

	[Address(RVA = "0x11D823C", Offset = "0x11D823C", Length = "0x74")]
	[Token(Token = "0x6001FA2")]
	public object get_Target() { }

	[Address(RVA = "0x11D83C0", Offset = "0x11D83C0", Length = "0x4")]
	[Token(Token = "0x6001FAE")]
	private static IntPtr GetAddrOfPinnedObject(IntPtr handle) { }

	[Address(RVA = "0x11D8588", Offset = "0x11D8588", Length = "0x8")]
	[Token(Token = "0x6001FB1")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x11D81FC", Offset = "0x11D81FC", Length = "0x18")]
	[Token(Token = "0x6001F9F")]
	internal static object GetRef(IntPtr handle) { }

	[Address(RVA = "0x11D82B0", Offset = "0x11D82B0", Length = "0x4")]
	[Token(Token = "0x6001FAB")]
	private static object GetTarget(IntPtr handle) { }

	[Address(RVA = "0x11D81E8", Offset = "0x11D81E8", Length = "0x4")]
	[Token(Token = "0x6001FAC")]
	private static IntPtr GetTargetHandle(object obj, IntPtr handle, GCHandleType type) { }

	[Address(RVA = "0x11D8504", Offset = "0x11D8504", Length = "0xC")]
	[Token(Token = "0x6001FAF")]
	public static bool op_Equality(GCHandle a, GCHandle b) { }

	[Address(RVA = "0x11D8460", Offset = "0x11D8460", Length = "0x4")]
	[Token(Token = "0x6001FA8")]
	public static IntPtr op_Explicit(GCHandle value) { }

	[Address(RVA = "0x11D8464", Offset = "0x11D8464", Length = "0x9C")]
	[Token(Token = "0x6001FA9")]
	public static GCHandle op_Explicit(IntPtr value) { }

	[Address(RVA = "0x11D82B4", Offset = "0x11D82B4", Length = "0x4C")]
	[Token(Token = "0x6001FA3")]
	public void set_Target(object value) { }

	[Address(RVA = "0x11D8214", Offset = "0x11D8214", Length = "0x1C")]
	[Token(Token = "0x6001FA0")]
	internal static void SetRef(IntPtr handle, object value) { }

	[Address(RVA = "0x11D8594", Offset = "0x11D8594", Length = "0x4")]
	[Token(Token = "0x6001FB3")]
	public static IntPtr ToIntPtr(GCHandle value) { }

}

