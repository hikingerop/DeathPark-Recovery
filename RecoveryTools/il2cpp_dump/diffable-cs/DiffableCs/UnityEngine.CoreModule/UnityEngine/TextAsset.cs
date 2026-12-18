namespace UnityEngine;

[NativeHeader("Runtime/Scripting/TextAsset.h")]
[Token(Token = "0x200018E")]
public class TextAsset : object
{
	[Token(Token = "0x200018F")]
	public enum CreateOptions
	{
		None = 0,
		CreateNativeObject = 1,
	}

	[Token(Token = "0x2000190")]
	private static class EncodingUtility
	{
		[Token(Token = "0x40005F5")]
		internal static readonly KeyValuePair<Byte[], Encoding>[] encodingLookup; //Field offset: 0x0
		[Token(Token = "0x40005F6")]
		internal static readonly Encoding targetEncoding; //Field offset: 0x8

		[Address(RVA = "0x1A366E4", Offset = "0x1A366E4", Length = "0x37C")]
		[Token(Token = "0x6000AE5")]
		private static EncodingUtility() { }

	}


	[Token(Token = "0x170001C5")]
	public Byte[] bytes
	{
		[Address(RVA = "0x1A35EA4", Offset = "0x1A35EA4", Length = "0x78")]
		[Token(Token = "0x6000AD7")]
		 get { } //Length: 120
	}

	[Token(Token = "0x170001C6")]
	public string text
	{
		[Address(RVA = "0x1A36274", Offset = "0x1A36274", Length = "0x3C")]
		[Token(Token = "0x6000ADB")]
		 get { } //Length: 60
	}

	[Address(RVA = "0x1A3664C", Offset = "0x1A3664C", Length = "0xC")]
	[Token(Token = "0x6000ADD")]
	public TextAsset() { }

	[Address(RVA = "0x1A36658", Offset = "0x1A36658", Length = "0x8C")]
	[Token(Token = "0x6000ADE")]
	internal TextAsset(CreateOptions options, string text) { }

	[Address(RVA = "0x1A362B0", Offset = "0x1A362B0", Length = "0x398")]
	[Token(Token = "0x6000AE0")]
	internal static string DecodeString(Byte[] bytes) { }

	[Address(RVA = "0x1A35EA4", Offset = "0x1A35EA4", Length = "0x78")]
	[Token(Token = "0x6000AD7")]
	public Byte[] get_bytes() { }

	[Address(RVA = "0x1A35F1C", Offset = "0x1A35F1C", Length = "0x3C")]
	[Token(Token = "0x6000AE1")]
	private static Byte[] get_bytes_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x1A36274", Offset = "0x1A36274", Length = "0x3C")]
	[Token(Token = "0x6000ADB")]
	public string get_text() { }

	[Address(RVA = "0xF56A78", Offset = "0xF56A78", Length = "0x138")]
	[Token(Token = "0x6000ADF")]
	public NativeArray<T> GetData() { }

	[Address(RVA = "0x1A3610C", Offset = "0x1A3610C", Length = "0x78")]
	[Token(Token = "0x6000AD9")]
	private IntPtr GetDataPtr() { }

	[Address(RVA = "0x1A36184", Offset = "0x1A36184", Length = "0x3C")]
	[Token(Token = "0x6000AE3")]
	private static IntPtr GetDataPtr_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x1A361C0", Offset = "0x1A361C0", Length = "0x78")]
	[Token(Token = "0x6000ADA")]
	private long GetDataSize() { }

	[Address(RVA = "0x1A36238", Offset = "0x1A36238", Length = "0x3C")]
	[Token(Token = "0x6000AE4")]
	private static long GetDataSize_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x1A35F58", Offset = "0x1A35F58", Length = "0x170")]
	[Token(Token = "0x6000AD8")]
	private static void Internal_CreateInstance(TextAsset self, string text) { }

	[Address(RVA = "0x1A360C8", Offset = "0x1A360C8", Length = "0x44")]
	[Token(Token = "0x6000AE2")]
	private static void Internal_CreateInstance_Injected(TextAsset self, ref ManagedSpanWrapper text) { }

	[Address(RVA = "0x1A36648", Offset = "0x1A36648", Length = "0x4")]
	[Token(Token = "0x6000ADC")]
	public virtual string ToString() { }

}

