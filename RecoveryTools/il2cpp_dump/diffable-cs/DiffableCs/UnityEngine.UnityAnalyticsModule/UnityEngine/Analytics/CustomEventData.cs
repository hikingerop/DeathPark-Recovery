namespace UnityEngine.Analytics;

[NativeHeader("Modules/UnityAnalytics/Public/Events/UserCustomEvent.h")]
[Token(Token = "0x200000C")]
internal class CustomEventData : IDisposable
{
	[Token(Token = "0x200000D")]
	public static class BindingsMarshaller
	{

		[Address(RVA = "0x1D13144", Offset = "0x1D13144", Length = "0x14")]
		[Token(Token = "0x6000023")]
		public static IntPtr ConvertToNative(CustomEventData customEventData) { }

	}

	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000019")]
	internal IntPtr m_Ptr; //Field offset: 0x10

	[Address(RVA = "0x1D111C8", Offset = "0x1D111C8", Length = "0x34")]
	[Token(Token = "0x600000D")]
	public CustomEventData(string name) { }

	[Address(RVA = "0x1D12068", Offset = "0x1D12068", Length = "0x1B0")]
	[Token(Token = "0x6000018")]
	public bool AddBool(string key, bool value) { }

	[Address(RVA = "0x1D12218", Offset = "0x1D12218", Length = "0x54")]
	[Token(Token = "0x6000021")]
	private static bool AddBool_Injected(IntPtr _unity_self, ref ManagedSpanWrapper key, bool value) { }

	[Address(RVA = "0x1D12470", Offset = "0x1D12470", Length = "0xCD4")]
	[Token(Token = "0x600001A")]
	public bool AddDictionary(IDictionary<String, Object> eventData) { }

	[Address(RVA = "0x1D1226C", Offset = "0x1D1226C", Length = "0x1B0")]
	[Token(Token = "0x6000019")]
	public bool AddDouble(string key, double value) { }

	[Address(RVA = "0x1D1241C", Offset = "0x1D1241C", Length = "0x54")]
	[Token(Token = "0x6000022")]
	private static bool AddDouble_Injected(IntPtr _unity_self, ref ManagedSpanWrapper key, double value) { }

	[Address(RVA = "0x1D11858", Offset = "0x1D11858", Length = "0x1B0")]
	[Token(Token = "0x6000014")]
	public bool AddInt32(string key, int value) { }

	[Address(RVA = "0x1D11A08", Offset = "0x1D11A08", Length = "0x54")]
	[Token(Token = "0x600001D")]
	private static bool AddInt32_Injected(IntPtr _unity_self, ref ManagedSpanWrapper key, int value) { }

	[Address(RVA = "0x1D11C60", Offset = "0x1D11C60", Length = "0x1B0")]
	[Token(Token = "0x6000016")]
	public bool AddInt64(string key, long value) { }

	[Address(RVA = "0x1D11E10", Offset = "0x1D11E10", Length = "0x54")]
	[Token(Token = "0x600001F")]
	private static bool AddInt64_Injected(IntPtr _unity_self, ref ManagedSpanWrapper key, long value) { }

	[Address(RVA = "0x1D11594", Offset = "0x1D11594", Length = "0x270")]
	[Token(Token = "0x6000013")]
	public bool AddString(string key, string value) { }

	[Address(RVA = "0x1D11804", Offset = "0x1D11804", Length = "0x54")]
	[Token(Token = "0x600001C")]
	private static bool AddString_Injected(IntPtr _unity_self, ref ManagedSpanWrapper key, ref ManagedSpanWrapper value) { }

	[Address(RVA = "0x1D11A5C", Offset = "0x1D11A5C", Length = "0x1B0")]
	[Token(Token = "0x6000015")]
	public bool AddUInt32(string key, uint value) { }

	[Address(RVA = "0x1D11C0C", Offset = "0x1D11C0C", Length = "0x54")]
	[Token(Token = "0x600001E")]
	private static bool AddUInt32_Injected(IntPtr _unity_self, ref ManagedSpanWrapper key, uint value) { }

	[Address(RVA = "0x1D11E64", Offset = "0x1D11E64", Length = "0x1B0")]
	[Token(Token = "0x6000017")]
	public bool AddUInt64(string key, ulong value) { }

	[Address(RVA = "0x1D12014", Offset = "0x1D12014", Length = "0x54")]
	[Token(Token = "0x6000020")]
	private static bool AddUInt64_Injected(IntPtr _unity_self, ref ManagedSpanWrapper key, ulong value) { }

	[Address(RVA = "0x1D11434", Offset = "0x1D11434", Length = "0x4C")]
	[Token(Token = "0x600000F")]
	private void Destroy() { }

	[Address(RVA = "0x1D114BC", Offset = "0x1D114BC", Length = "0x94")]
	[Token(Token = "0x6000010")]
	public override void Dispose() { }

	[Address(RVA = "0x1D11374", Offset = "0x1D11374", Length = "0xC0")]
	[Token(Token = "0x600000E")]
	protected virtual void Finalize() { }

	[Address(RVA = "0x1D111FC", Offset = "0x1D111FC", Length = "0x178")]
	[Token(Token = "0x6000011")]
	internal static IntPtr Internal_Create(CustomEventData ced, string name) { }

	[Address(RVA = "0x1D11550", Offset = "0x1D11550", Length = "0x44")]
	[Token(Token = "0x600001B")]
	private static IntPtr Internal_Create_Injected(CustomEventData ced, ref ManagedSpanWrapper name) { }

	[Address(RVA = "0x1D11480", Offset = "0x1D11480", Length = "0x3C")]
	[ThreadSafe]
	[Token(Token = "0x6000012")]
	internal static void Internal_Destroy(IntPtr ptr) { }

}

