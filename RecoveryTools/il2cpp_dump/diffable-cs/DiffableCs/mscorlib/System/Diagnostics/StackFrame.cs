namespace System.Diagnostics;

[ComVisible(True)]
[MonoTODO("Serialized objects are not compatible with MS.NET")]
[Token(Token = "0x2000561")]
public class StackFrame
{
	[Token(Token = "0x40016C4")]
	public const int OFFSET_UNKNOWN = -1; //Field offset: 0x0
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40016C5")]
	private int ilOffset; //Field offset: 0x10
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x40016C6")]
	private int nativeOffset; //Field offset: 0x14
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40016C7")]
	private long methodAddress; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40016C8")]
	private uint methodIndex; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40016C9")]
	private MethodBase methodBase; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x40016CA")]
	private string fileName; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x40016CB")]
	private int lineNumber; //Field offset: 0x38
	[FieldOffset(Offset = "0x3C")]
	[Token(Token = "0x40016CC")]
	private int columnNumber; //Field offset: 0x3C
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x40016CD")]
	private string internalMethodName; //Field offset: 0x40

	[Address(RVA = "0x1242AA0", Offset = "0x1242AA0", Length = "0x4C")]
	[Token(Token = "0x6002816")]
	public StackFrame() { }

	[Address(RVA = "0x1242AEC", Offset = "0x1242AEC", Length = "0x5C")]
	[Token(Token = "0x6002817")]
	public StackFrame(int skipFrames, bool fNeedFileInfo) { }

	[Address(RVA = "0x1242A9C", Offset = "0x1242A9C", Length = "0x4")]
	[Token(Token = "0x6002815")]
	private static bool get_frame_info(int skip, bool needFileInfo, out MethodBase method, out int iloffset, out int native_offset, out string file, out int line, out int column) { }

	[Address(RVA = "0x1242B48", Offset = "0x1242B48", Length = "0x8")]
	[Token(Token = "0x6002818")]
	public override int GetFileLineNumber() { }

	[Address(RVA = "0x1242B50", Offset = "0x1242B50", Length = "0x8")]
	[Token(Token = "0x6002819")]
	public override string GetFileName() { }

	[Address(RVA = "0x1242C2C", Offset = "0x1242C2C", Length = "0x8")]
	[Token(Token = "0x600281B")]
	public override int GetILOffset() { }

	[Address(RVA = "0x1242C54", Offset = "0x1242C54", Length = "0x8")]
	[Token(Token = "0x6002820")]
	internal string GetInternalMethodName() { }

	[Address(RVA = "0x1242C34", Offset = "0x1242C34", Length = "0x8")]
	[Token(Token = "0x600281C")]
	public override MethodBase GetMethod() { }

	[Address(RVA = "0x1242C44", Offset = "0x1242C44", Length = "0x8")]
	[Token(Token = "0x600281E")]
	internal long GetMethodAddress() { }

	[Address(RVA = "0x1242C4C", Offset = "0x1242C4C", Length = "0x8")]
	[Token(Token = "0x600281F")]
	internal uint GetMethodIndex() { }

	[Address(RVA = "0x1242C3C", Offset = "0x1242C3C", Length = "0x8")]
	[Token(Token = "0x600281D")]
	public override int GetNativeOffset() { }

	[Address(RVA = "0x1242B58", Offset = "0x1242B58", Length = "0xD4")]
	[Token(Token = "0x600281A")]
	internal string GetSecureFileName() { }

	[Address(RVA = "0x1242C5C", Offset = "0x1242C5C", Length = "0x234")]
	[Token(Token = "0x6002821")]
	public virtual string ToString() { }

}

