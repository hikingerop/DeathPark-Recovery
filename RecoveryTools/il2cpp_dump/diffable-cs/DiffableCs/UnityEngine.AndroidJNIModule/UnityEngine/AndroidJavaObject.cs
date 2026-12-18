namespace UnityEngine;

[Token(Token = "0x200000D")]
public class AndroidJavaObject : IDisposable
{
	[Token(Token = "0x4000019")]
	private static bool enableDebugPrints; //Field offset: 0x0
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400001A")]
	internal GlobalJavaObjectRef m_jobject; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400001B")]
	internal GlobalJavaObjectRef m_jclass; //Field offset: 0x18

	[Address(RVA = "0x19DF308", Offset = "0x19DF308", Length = "0x2B4")]
	[Token(Token = "0x60001DE")]
	private void _AndroidJavaObject(IntPtr constructorID, Object[] args) { }

	[Address(RVA = "0x19DEE70", Offset = "0x19DEE70", Length = "0x108")]
	[Token(Token = "0x60001DD")]
	private void _AndroidJavaObject(string className, Object[] args) { }

	[Address(RVA = "0x19DF5C0", Offset = "0x19DF5C0", Length = "0x40")]
	[Token(Token = "0x60001E2")]
	protected void _Call(string methodName, Object[] args) { }

	[Address(RVA = "0x19DF604", Offset = "0x19DF604", Length = "0x2AC")]
	[Token(Token = "0x60001E3")]
	protected void _Call(IntPtr methodID, Object[] args) { }

	[Address(RVA = "0xEF4258", Offset = "0xEF4258", Length = "0xEC")]
	[Token(Token = "0x60001E4")]
	protected ReturnType _Call(string methodName, Object[] args) { }

	[Address(RVA = "0xEF31E8", Offset = "0xEF31E8", Length = "0x1070")]
	[Token(Token = "0x60001E5")]
	protected ReturnType _Call(IntPtr methodID, Object[] args) { }

	[Address(RVA = "0xEF4344", Offset = "0xEF4344", Length = "0x1070")]
	[Token(Token = "0x60001ED")]
	protected ReturnType _CallStatic(IntPtr methodID, Object[] args) { }

	[Address(RVA = "0xEF53B4", Offset = "0xEF53B4", Length = "0xEC")]
	[Token(Token = "0x60001EC")]
	protected ReturnType _CallStatic(string methodName, Object[] args) { }

	[Address(RVA = "0x19DF8F8", Offset = "0x19DF8F8", Length = "0x2AC")]
	[Token(Token = "0x60001EB")]
	protected void _CallStatic(IntPtr methodID, Object[] args) { }

	[Address(RVA = "0x19DF8B4", Offset = "0x19DF8B4", Length = "0x40")]
	[Token(Token = "0x60001EA")]
	protected void _CallStatic(string methodName, Object[] args) { }

	[Address(RVA = "0xEF54A0", Offset = "0xEF54A0", Length = "0x9B8")]
	[Token(Token = "0x60001E7")]
	protected FieldType _Get(IntPtr fieldID) { }

	[Address(RVA = "0xEF5E58", Offset = "0xEF5E58", Length = "0xE0")]
	[Token(Token = "0x60001E6")]
	protected FieldType _Get(string fieldName) { }

	[Address(RVA = "0x19DFBD4", Offset = "0x19DFBD4", Length = "0x18")]
	[Token(Token = "0x60001F7")]
	protected IntPtr _GetRawClass() { }

	[Address(RVA = "0x19DFBA4", Offset = "0x19DFBA4", Length = "0x18")]
	[Token(Token = "0x60001F6")]
	protected IntPtr _GetRawObject() { }

	[Address(RVA = "0xEF68F0", Offset = "0xEF68F0", Length = "0xE0")]
	[Token(Token = "0x60001EE")]
	protected FieldType _GetStatic(string fieldName) { }

	[Address(RVA = "0xEF5F38", Offset = "0xEF5F38", Length = "0x9B8")]
	[Token(Token = "0x60001EF")]
	protected FieldType _GetStatic(IntPtr fieldID) { }

	[Address(RVA = "0xEF69D0", Offset = "0xEF69D0", Length = "0xD84")]
	[Token(Token = "0x60001E9")]
	protected void _Set(IntPtr fieldID, FieldType val) { }

	[Address(RVA = "0xEF7754", Offset = "0xEF7754", Length = "0x12C")]
	[Token(Token = "0x60001E8")]
	protected void _Set(string fieldName, FieldType val) { }

	[Address(RVA = "0xEF8604", Offset = "0xEF8604", Length = "0x12C")]
	[Token(Token = "0x60001F0")]
	protected void _SetStatic(string fieldName, FieldType val) { }

	[Address(RVA = "0xEF7880", Offset = "0xEF7880", Length = "0xD84")]
	[Token(Token = "0x60001F1")]
	protected void _SetStatic(IntPtr fieldID, FieldType val) { }

	[Address(RVA = "0x19DEE68", Offset = "0x19DEE68", Length = "0x8")]
	[Token(Token = "0x60001DF")]
	internal AndroidJavaObject() { }

	[Address(RVA = "0x19DEDB4", Offset = "0x19DEDB4", Length = "0xB4")]
	[Token(Token = "0x60001B7")]
	public AndroidJavaObject(string className, String[] args) { }

	[Address(RVA = "0x19DF194", Offset = "0x19DF194", Length = "0xB4")]
	[Token(Token = "0x60001BB")]
	public AndroidJavaObject(string className, AndroidJavaRunnable[] args) { }

	[Address(RVA = "0x19DEF78", Offset = "0x19DEF78", Length = "0xB4")]
	[Token(Token = "0x60001B8")]
	public AndroidJavaObject(string className, AndroidJavaObject[] args) { }

	[Address(RVA = "0x19DF02C", Offset = "0x19DF02C", Length = "0xB4")]
	[Token(Token = "0x60001B9")]
	public AndroidJavaObject(string className, AndroidJavaClass[] args) { }

	[Address(RVA = "0x19DF0E0", Offset = "0x19DF0E0", Length = "0xB4")]
	[Token(Token = "0x60001BA")]
	public AndroidJavaObject(string className, AndroidJavaProxy[] args) { }

	[Address(RVA = "0x19DF27C", Offset = "0x19DF27C", Length = "0x8C")]
	[Token(Token = "0x60001BE")]
	public AndroidJavaObject(IntPtr clazz, IntPtr constructorID, Object[] args) { }

	[Address(RVA = "0x19DDB74", Offset = "0x19DDB74", Length = "0x11C")]
	[Token(Token = "0x60001BD")]
	public AndroidJavaObject(IntPtr jobject) { }

	[Address(RVA = "0x19DF248", Offset = "0x19DF248", Length = "0x34")]
	[Token(Token = "0x60001BC")]
	public AndroidJavaObject(string className, Object[] args) { }

	[Address(RVA = "0x19E01CC", Offset = "0x19E01CC", Length = "0xFC")]
	[Token(Token = "0x60001F3")]
	internal static AndroidJavaClass AndroidJavaClassDeleteLocalRef(IntPtr jclass) { }

	[Address(RVA = "0x19DE8A8", Offset = "0x19DE8A8", Length = "0xFC")]
	[Token(Token = "0x60001F2")]
	internal static AndroidJavaObject AndroidJavaObjectDeleteLocalRef(IntPtr jobject) { }

	[Address(RVA = "0xEF1DEC", Offset = "0xEF1DEC", Length = "0xAC")]
	[Token(Token = "0x60001C1")]
	public void Call(IntPtr methodID, T[] args) { }

	[Address(RVA = "0xEF1E98", Offset = "0xEF1E98", Length = "0xAC")]
	[Token(Token = "0x60001C0")]
	public void Call(string methodName, T[] args) { }

	[Address(RVA = "0xEF1D2C", Offset = "0xEF1D2C", Length = "0xC0")]
	[Token(Token = "0x60001D5")]
	public ReturnType Call(string methodName, Object[] args) { }

	[Address(RVA = "0xEF1C6C", Offset = "0xEF1C6C", Length = "0xC0")]
	[Token(Token = "0x60001D6")]
	public ReturnType Call(IntPtr methodID, Object[] args) { }

	[Address(RVA = "0x19DF5BC", Offset = "0x19DF5BC", Length = "0x4")]
	[Token(Token = "0x60001C2")]
	public void Call(string methodName, Object[] args) { }

	[Address(RVA = "0xEF1F44", Offset = "0xEF1F44", Length = "0x168")]
	[Token(Token = "0x60001D4")]
	public ReturnType Call(IntPtr methodID, T[] args) { }

	[Address(RVA = "0xEF20AC", Offset = "0xEF20AC", Length = "0x168")]
	[Token(Token = "0x60001D3")]
	public ReturnType Call(string methodName, T[] args) { }

	[Address(RVA = "0x19DF600", Offset = "0x19DF600", Length = "0x4")]
	[Token(Token = "0x60001C3")]
	public void Call(IntPtr methodID, Object[] args) { }

	[Address(RVA = "0xEF2440", Offset = "0xEF2440", Length = "0xAC")]
	[Token(Token = "0x60001C4")]
	public void CallStatic(string methodName, T[] args) { }

	[Address(RVA = "0x19DF8F4", Offset = "0x19DF8F4", Length = "0x4")]
	[Token(Token = "0x60001C7")]
	public void CallStatic(IntPtr methodID, Object[] args) { }

	[Address(RVA = "0xEF2394", Offset = "0xEF2394", Length = "0xAC")]
	[Token(Token = "0x60001C5")]
	public void CallStatic(IntPtr methodID, T[] args) { }

	[Address(RVA = "0x19DF8B0", Offset = "0x19DF8B0", Length = "0x4")]
	[Token(Token = "0x60001C6")]
	public void CallStatic(string methodName, Object[] args) { }

	[Address(RVA = "0xEF2654", Offset = "0xEF2654", Length = "0x168")]
	[Token(Token = "0x60001D7")]
	public ReturnType CallStatic(string methodName, T[] args) { }

	[Address(RVA = "0xEF24EC", Offset = "0xEF24EC", Length = "0x168")]
	[Token(Token = "0x60001D8")]
	public ReturnType CallStatic(IntPtr methodID, T[] args) { }

	[Address(RVA = "0xEF22D4", Offset = "0xEF22D4", Length = "0xC0")]
	[Token(Token = "0x60001D9")]
	public ReturnType CallStatic(string methodName, Object[] args) { }

	[Address(RVA = "0xEF2214", Offset = "0xEF2214", Length = "0xC0")]
	[Token(Token = "0x60001DA")]
	public ReturnType CallStatic(IntPtr methodID, Object[] args) { }

	[Address(RVA = "0x19DFBEC", Offset = "0x19DFBEC", Length = "0x14C")]
	[Token(Token = "0x60001D2")]
	public AndroidJavaObject CloneReference() { }

	[Address(RVA = "0x19DFE74", Offset = "0x19DFE74", Length = "0x298")]
	[Token(Token = "0x60001DC")]
	protected void DebugPrint(string call, string methodName, string signature, Object[] args) { }

	[Address(RVA = "0x19DFDEC", Offset = "0x19DFDEC", Length = "0x88")]
	[Token(Token = "0x60001DB")]
	protected void DebugPrint(string msg) { }

	[Address(RVA = "0x19DE83C", Offset = "0x19DE83C", Length = "0x6C")]
	[Token(Token = "0x60001BF")]
	public override void Dispose() { }

	[Address(RVA = "0x19E019C", Offset = "0x19E019C", Length = "0x30")]
	[Token(Token = "0x60001E1")]
	protected override void Dispose(bool disposing) { }

	[Address(RVA = "0x19E010C", Offset = "0x19E010C", Length = "0x90")]
	[Token(Token = "0x60001E0")]
	protected virtual void Finalize() { }

	[Address(RVA = "0xEF27BC", Offset = "0xEF27BC", Length = "0x16C")]
	[Token(Token = "0x60001F5")]
	internal static ReturnType FromJavaArray(IntPtr jobject) { }

	[Address(RVA = "0xEF2928", Offset = "0xEF2928", Length = "0x200")]
	[Token(Token = "0x60001F4")]
	internal static ReturnType FromJavaArrayDeleteLocalRef(IntPtr jobject) { }

	[Address(RVA = "0xEF2B28", Offset = "0xEF2B28", Length = "0xB0")]
	[Token(Token = "0x60001C9")]
	public FieldType Get(IntPtr fieldID) { }

	[Address(RVA = "0xEF2BD8", Offset = "0xEF2BD8", Length = "0xB0")]
	[Token(Token = "0x60001C8")]
	public FieldType Get(string fieldName) { }

	[Address(RVA = "0x19DFBBC", Offset = "0x19DFBBC", Length = "0x18")]
	[Token(Token = "0x60001D1")]
	public IntPtr GetRawClass() { }

	[Address(RVA = "0x19DE9A4", Offset = "0x19DE9A4", Length = "0x18")]
	[Token(Token = "0x60001D0")]
	public IntPtr GetRawObject() { }

	[Address(RVA = "0xEF2D38", Offset = "0xEF2D38", Length = "0xB0")]
	[Token(Token = "0x60001CC")]
	public FieldType GetStatic(string fieldName) { }

	[Address(RVA = "0xEF2C88", Offset = "0xEF2C88", Length = "0xB0")]
	[Token(Token = "0x60001CD")]
	public FieldType GetStatic(IntPtr fieldID) { }

	[Address(RVA = "0xEF2DE8", Offset = "0xEF2DE8", Length = "0x100")]
	[Token(Token = "0x60001CB")]
	public void Set(IntPtr fieldID, FieldType val) { }

	[Address(RVA = "0xEF2EE8", Offset = "0xEF2EE8", Length = "0x100")]
	[Token(Token = "0x60001CA")]
	public void Set(string fieldName, FieldType val) { }

	[Address(RVA = "0xEF2FE8", Offset = "0xEF2FE8", Length = "0x100")]
	[Token(Token = "0x60001CF")]
	public void SetStatic(IntPtr fieldID, FieldType val) { }

	[Address(RVA = "0xEF30E8", Offset = "0xEF30E8", Length = "0x100")]
	[Token(Token = "0x60001CE")]
	public void SetStatic(string fieldName, FieldType val) { }

}

