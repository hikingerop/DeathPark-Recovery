namespace System.Runtime.InteropServices;

[Token(Token = "0x200041A")]
public interface ICustomMarshaler
{

	[Token(Token = "0x6001F76")]
	public void CleanUpManagedData(object ManagedObj) { }

	[Token(Token = "0x6001F75")]
	public void CleanUpNativeData(IntPtr pNativeData) { }

	[Token(Token = "0x6001F77")]
	public int GetNativeDataSize() { }

	[Token(Token = "0x6001F74")]
	public IntPtr MarshalManagedToNative(object ManagedObj) { }

	[Token(Token = "0x6001F73")]
	public object MarshalNativeToManaged(IntPtr pNativeData) { }

}

