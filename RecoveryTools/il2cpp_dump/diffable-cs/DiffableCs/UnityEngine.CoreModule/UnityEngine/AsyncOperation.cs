namespace UnityEngine;

[NativeHeader("Runtime/Export/Scripting/AsyncOperation.bindings.h")]
[NativeHeader("Runtime/Misc/AsyncOperation.h")]
[RequiredByNativeCode]
[Token(Token = "0x200014E")]
public class AsyncOperation : YieldInstruction
{
	[Token(Token = "0x200014F")]
	public static class BindingsMarshaller
	{

		[Address(RVA = "0x1A2B7EC", Offset = "0x1A2B7EC", Length = "0x58")]
		[Token(Token = "0x60009A5")]
		public static AsyncOperation ConvertToManaged(IntPtr ptr) { }

		[Address(RVA = "0x1A2BEB8", Offset = "0x1A2BEB8", Length = "0x14")]
		[Token(Token = "0x60009A6")]
		public static IntPtr ConvertToNative(AsyncOperation asyncOperation) { }

	}

	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000585")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.AssetBundleModule"})]
	internal IntPtr m_Ptr; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000586")]
	private Action<AsyncOperation> m_completeCallback; //Field offset: 0x18

	[Token(Token = "0x14000003")]
	public event Action<AsyncOperation> completed
	{
		[Address(RVA = "0x1A2BD4C", Offset = "0x1A2BD4C", Length = "0xD0")]
		[Token(Token = "0x60009A1")]
		 add { } //Length: 208
		[Address(RVA = "0x1A2BE1C", Offset = "0x1A2BE1C", Length = "0x9C")]
		[Token(Token = "0x60009A2")]
		 remove { } //Length: 156
	}

	[Token(Token = "0x1700019F")]
	public bool allowSceneActivation
	{
		[Address(RVA = "0x1A2BBD0", Offset = "0x1A2BBD0", Length = "0x58")]
		[NativeMethod("SetAllowSceneActivation")]
		[Token(Token = "0x600099E")]
		 set { } //Length: 88
	}

	[Token(Token = "0x1700019E")]
	public bool isDone
	{
		[Address(RVA = "0x1A2BB44", Offset = "0x1A2BB44", Length = "0x50")]
		[NativeMethod("IsDone")]
		[Token(Token = "0x600099D")]
		 get { } //Length: 80
	}

	[Address(RVA = "0x1A2BAE4", Offset = "0x1A2BAE4", Length = "0x8")]
	[Token(Token = "0x600099B")]
	public AsyncOperation() { }

	[Address(RVA = "0x1A2BAEC", Offset = "0x1A2BAEC", Length = "0x58")]
	[Token(Token = "0x600099C")]
	protected AsyncOperation(IntPtr ptr) { }

	[Address(RVA = "0x1A2BD4C", Offset = "0x1A2BD4C", Length = "0xD0")]
	[Token(Token = "0x60009A1")]
	public void add_completed(Action<AsyncOperation> value) { }

	[Address(RVA = "0x1A2BC6C", Offset = "0x1A2BC6C", Length = "0xB0")]
	[Token(Token = "0x600099F")]
	protected virtual void Finalize() { }

	[Address(RVA = "0x1A2BB44", Offset = "0x1A2BB44", Length = "0x50")]
	[NativeMethod("IsDone")]
	[Token(Token = "0x600099D")]
	public bool get_isDone() { }

	[Address(RVA = "0x1A2BB94", Offset = "0x1A2BB94", Length = "0x3C")]
	[Token(Token = "0x60009A3")]
	private static bool get_isDone_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x1A2BA64", Offset = "0x1A2BA64", Length = "0x3C")]
	[NativeMethod(IsThreadSafe = True)]
	[StaticAccessor("AsyncOperationBindings", StaticAccessorType::DoubleColon (2))]
	[Token(Token = "0x6000999")]
	private static void InternalDestroy(IntPtr ptr) { }

	[Address(RVA = "0x1A2BAA0", Offset = "0x1A2BAA0", Length = "0x44")]
	[NativeMethod(IsThreadSafe = True)]
	[StaticAccessor("AsyncOperationBindings", StaticAccessorType::DoubleColon (2))]
	[Token(Token = "0x600099A")]
	private static void InternalSetManagedObject(IntPtr ptr, AsyncOperation self) { }

	[Address(RVA = "0x1A2BD1C", Offset = "0x1A2BD1C", Length = "0x30")]
	[RequiredByNativeCode]
	[Token(Token = "0x60009A0")]
	internal void InvokeCompletionEvent() { }

	[Address(RVA = "0x1A2BE1C", Offset = "0x1A2BE1C", Length = "0x9C")]
	[Token(Token = "0x60009A2")]
	public void remove_completed(Action<AsyncOperation> value) { }

	[Address(RVA = "0x1A2BBD0", Offset = "0x1A2BBD0", Length = "0x58")]
	[NativeMethod("SetAllowSceneActivation")]
	[Token(Token = "0x600099E")]
	public void set_allowSceneActivation(bool value) { }

	[Address(RVA = "0x1A2BC28", Offset = "0x1A2BC28", Length = "0x44")]
	[Token(Token = "0x60009A4")]
	private static void set_allowSceneActivation_Injected(IntPtr _unity_self, bool value) { }

}

