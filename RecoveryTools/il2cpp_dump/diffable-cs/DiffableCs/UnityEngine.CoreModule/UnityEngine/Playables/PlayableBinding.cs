namespace UnityEngine.Playables;

[Token(Token = "0x20002AF")]
public struct PlayableBinding
{
	[Token(Token = "0x20002B0")]
	[VisibleToOtherModules]
	public sealed class CreateOutputMethod : MulticastDelegate
	{

		[Address(RVA = "0x1A49C44", Offset = "0x1A49C44", Length = "0x8C")]
		[Token(Token = "0x6000E06")]
		public CreateOutputMethod(object object, IntPtr method) { }

		[Address(RVA = "0x1A49CD0", Offset = "0x1A49CD0", Length = "0x14")]
		[Token(Token = "0x6000E07")]
		public override PlayableOutput Invoke(PlayableGraph graph, string name) { }

	}

	[Token(Token = "0x4000724")]
	public static readonly PlayableBinding[] None; //Field offset: 0x0
	[Token(Token = "0x4000725")]
	public static readonly double DefaultDuration; //Field offset: 0x8
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000720")]
	private string m_StreamName; //Field offset: 0x0
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x4000721")]
	private object m_SourceObject; //Field offset: 0x8
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000722")]
	private Type m_SourceBindingType; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000723")]
	private CreateOutputMethod m_CreateOutputMethod; //Field offset: 0x18

	[Token(Token = "0x1700025F")]
	public object sourceObject
	{
		[Address(RVA = "0x1A49AD0", Offset = "0x1A49AD0", Length = "0x8")]
		[Token(Token = "0x6000E02")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x1A49BCC", Offset = "0x1A49BCC", Length = "0x78")]
	[Token(Token = "0x6000E05")]
	private static PlayableBinding() { }

	[Address(RVA = "0x1A49BC0", Offset = "0x1A49BC0", Length = "0xC")]
	[Token(Token = "0x6000E04")]
	[VisibleToOtherModules]
	internal static PlayableBinding CreateInternal(string name, object sourceObject, Type sourceType, CreateOutputMethod createFunction) { }

	[Address(RVA = "0x1A49AD8", Offset = "0x1A49AD8", Length = "0x90")]
	[Token(Token = "0x6000E03")]
	internal PlayableOutput CreateOutput(PlayableGraph graph) { }

	[Address(RVA = "0x1A49AD0", Offset = "0x1A49AD0", Length = "0x8")]
	[Token(Token = "0x6000E02")]
	public object get_sourceObject() { }

}

