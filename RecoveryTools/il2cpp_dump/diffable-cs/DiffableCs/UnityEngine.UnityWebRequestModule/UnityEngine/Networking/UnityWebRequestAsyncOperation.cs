namespace UnityEngine.Networking;

[NativeHeader("UnityWebRequestScriptingClasses.h")]
[NativeHeader("Modules/UnityWebRequest/Public/UnityWebRequestAsyncOperation.h")]
[Token(Token = "0x200000A")]
[UsedByNativeCode]
public class UnityWebRequestAsyncOperation : AsyncOperation
{
	[Token(Token = "0x200000B")]
	public static class BindingsMarshaller
	{

		[Address(RVA = "0x1D152AC", Offset = "0x1D152AC", Length = "0x5C")]
		[Token(Token = "0x6000032")]
		public static UnityWebRequestAsyncOperation ConvertToManaged(IntPtr ptr) { }

	}

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000016")]
	private UnityWebRequest <webRequest>k__BackingField; //Field offset: 0x20

	[Token(Token = "0x17000003")]
	public internal UnityWebRequest webRequest
	{
		[Address(RVA = "0x1D1529C", Offset = "0x1D1529C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000030")]
		 get { } //Length: 8
		[Address(RVA = "0x1D152A4", Offset = "0x1D152A4", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000031")]
		internal set { } //Length: 8
	}

	[Address(RVA = "0x1D15294", Offset = "0x1D15294", Length = "0x8")]
	[Token(Token = "0x600002F")]
	private UnityWebRequestAsyncOperation(IntPtr ptr) { }

	[Address(RVA = "0x1D1529C", Offset = "0x1D1529C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000030")]
	public UnityWebRequest get_webRequest() { }

	[Address(RVA = "0x1D152A4", Offset = "0x1D152A4", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000031")]
	internal void set_webRequest(UnityWebRequest value) { }

}

