namespace UnityEditor.Analytics;

[ExcludeFromDocs]
[RequiredByNativeCode(GenerateProxy = True)]
[Token(Token = "0x200000E")]
public class CollabOperationAnalytic : AnalyticsEventBase
{
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x400002A")]
	public string category; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x400002B")]
	public string operation; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x400002C")]
	public string result; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x400002D")]
	public long start_ts; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x400002E")]
	public long duration; //Field offset: 0x50

	[Address(RVA = "0x1D0FD60", Offset = "0x1D0FD60", Length = "0x74")]
	[Token(Token = "0x6000015")]
	public CollabOperationAnalytic() { }

	[Address(RVA = "0x1D0FDD4", Offset = "0x1D0FDD4", Length = "0x50")]
	[RequiredByNativeCode]
	[Token(Token = "0x6000016")]
	internal static CollabOperationAnalytic CreateCollabOperationAnalytic() { }

}

