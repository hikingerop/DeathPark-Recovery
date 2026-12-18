namespace UnityEngine.Jobs;

[DefaultMember("Item")]
[NativeType(Header = "Runtime/Transform/ScriptBindings/TransformAccess.bindings.h", CodegenOptions = CodegenOptions::Custom (1))]
[Token(Token = "0x20001C5")]
public struct TransformAccessArray : IDisposable
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000676")]
	private IntPtr m_TransformArray; //Field offset: 0x0

	[Token(Token = "0x17000230")]
	public bool isCreated
	{
		[Address(RVA = "0x1A422C8", Offset = "0x1A422C8", Length = "0x10")]
		[Token(Token = "0x6000CA8")]
		 get { } //Length: 16
	}

	[Token(Token = "0x17000231")]
	public Transform Item
	{
		[Address(RVA = "0x1A4236C", Offset = "0x1A4236C", Length = "0x8")]
		[Token(Token = "0x6000CAA")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000232")]
	public int length
	{
		[Address(RVA = "0x1A423F0", Offset = "0x1A423F0", Length = "0x3C")]
		[Token(Token = "0x6000CAB")]
		 get { } //Length: 60
	}

	[Address(RVA = "0x1A4220C", Offset = "0x1A4220C", Length = "0x14")]
	[Token(Token = "0x6000CA6")]
	public TransformAccessArray(int capacity, int desiredJobCount = -1) { }

	[Address(RVA = "0x1A42468", Offset = "0x1A42468", Length = "0x8")]
	[Token(Token = "0x6000CAC")]
	public void Add(Transform transform) { }

	[Address(RVA = "0x1A42470", Offset = "0x1A42470", Length = "0x8C")]
	[NativeMethod(Name = "TransformAccessArrayBindings::AddTransform", IsFreeFunction = True)]
	[Token(Token = "0x6000CAF")]
	private static void Add(IntPtr transformArrayIntPtr, Transform transform) { }

	[Address(RVA = "0x1A424FC", Offset = "0x1A424FC", Length = "0x44")]
	[Token(Token = "0x6000CB2")]
	private static void Add_Injected(IntPtr transformArrayIntPtr, IntPtr transform) { }

	[Address(RVA = "0x1A42220", Offset = "0x1A42220", Length = "0x64")]
	[Token(Token = "0x6000CA7")]
	public static void Allocate(int capacity, int desiredJobCount, out TransformAccessArray array) { }

	[Address(RVA = "0x1A42284", Offset = "0x1A42284", Length = "0x44")]
	[NativeMethod(Name = "TransformAccessArrayBindings::Create", IsFreeFunction = True)]
	[Token(Token = "0x6000CAD")]
	private static IntPtr Create(int capacity, int desiredJobCount) { }

	[Address(RVA = "0x1A42330", Offset = "0x1A42330", Length = "0x3C")]
	[NativeMethod(Name = "DestroyTransformAccessArray", IsFreeFunction = True)]
	[Token(Token = "0x6000CAE")]
	private static void DestroyTransformAccessArray(IntPtr transformArray) { }

	[Address(RVA = "0x1A422D8", Offset = "0x1A422D8", Length = "0x58")]
	[Token(Token = "0x6000CA9")]
	public override void Dispose() { }

	[Address(RVA = "0x1A422C8", Offset = "0x1A422C8", Length = "0x10")]
	[Token(Token = "0x6000CA8")]
	public bool get_isCreated() { }

	[Address(RVA = "0x1A4236C", Offset = "0x1A4236C", Length = "0x8")]
	[Token(Token = "0x6000CAA")]
	public Transform get_Item(int index) { }

	[Address(RVA = "0x1A423F0", Offset = "0x1A423F0", Length = "0x3C")]
	[Token(Token = "0x6000CAB")]
	public int get_length() { }

	[Address(RVA = "0x1A4242C", Offset = "0x1A4242C", Length = "0x3C")]
	[NativeMethod(Name = "TransformAccessArrayBindings::GetLength", IsFreeFunction = True)]
	[Token(Token = "0x6000CB0")]
	internal static int GetLength(IntPtr transformArrayIntPtr) { }

	[Address(RVA = "0x1A42374", Offset = "0x1A42374", Length = "0x7C")]
	[NativeMethod(Name = "TransformAccessArrayBindings::GetTransform", IsFreeFunction = True, ThrowsException = True)]
	[Token(Token = "0x6000CB1")]
	internal static Transform GetTransform(IntPtr transformArrayIntPtr, int index) { }

	[Address(RVA = "0x1A42540", Offset = "0x1A42540", Length = "0x44")]
	[Token(Token = "0x6000CB3")]
	private static IntPtr GetTransform_Injected(IntPtr transformArrayIntPtr, int index) { }

}

