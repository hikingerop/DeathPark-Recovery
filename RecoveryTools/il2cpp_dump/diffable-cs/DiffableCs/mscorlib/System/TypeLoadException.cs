namespace System;

[ComVisible(True)]
[Token(Token = "0x200016D")]
public class TypeLoadException : SystemException, ISerializable
{
	[FieldOffset(Offset = "0x90")]
	[Token(Token = "0x40005B3")]
	private string ClassName; //Field offset: 0x90
	[FieldOffset(Offset = "0x98")]
	[Token(Token = "0x40005B4")]
	private string AssemblyName; //Field offset: 0x98
	[FieldOffset(Offset = "0xA0")]
	[Token(Token = "0x40005B5")]
	private string MessageArg; //Field offset: 0xA0
	[FieldOffset(Offset = "0xA8")]
	[Token(Token = "0x40005B6")]
	internal int ResourceId; //Field offset: 0xA8

	[Token(Token = "0x17000140")]
	public virtual string Message
	{
		[Address(RVA = "0x12D9124", Offset = "0x12D9124", Length = "0x18")]
		[Token(Token = "0x6000E64")]
		 get { } //Length: 24
	}

	[Address(RVA = "0x12D909C", Offset = "0x12D909C", Length = "0x60")]
	[Token(Token = "0x6000E62")]
	public TypeLoadException() { }

	[Address(RVA = "0x12D90FC", Offset = "0x12D90FC", Length = "0x28")]
	[Token(Token = "0x6000E63")]
	public TypeLoadException(string message) { }

	[Address(RVA = "0x12D9238", Offset = "0x12D9238", Length = "0xC")]
	[Token(Token = "0x6000E66")]
	private TypeLoadException(string className, string assemblyName) { }

	[Address(RVA = "0x12D9244", Offset = "0x12D9244", Length = "0x60")]
	[Token(Token = "0x6000E67")]
	private TypeLoadException(string className, string assemblyName, string messageArg, int resourceId) { }

	[Address(RVA = "0x12D92A4", Offset = "0x12D92A4", Length = "0x144")]
	[Token(Token = "0x6000E68")]
	protected TypeLoadException(SerializationInfo info, StreamingContext context) { }

	[Address(RVA = "0x12D9124", Offset = "0x12D9124", Length = "0x18")]
	[Token(Token = "0x6000E64")]
	public virtual string get_Message() { }

	[Address(RVA = "0x12D93E8", Offset = "0x12D93E8", Length = "0x1B0")]
	[Token(Token = "0x6000E69")]
	public virtual void GetObjectData(SerializationInfo info, StreamingContext context) { }

	[Address(RVA = "0x12D913C", Offset = "0x12D913C", Length = "0xFC")]
	[Token(Token = "0x6000E65")]
	private void SetMessageField() { }

}

