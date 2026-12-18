namespace System.Runtime.Serialization;

[Token(Token = "0x20003AF")]
public sealed class SerializationInfoEnumerator : IEnumerator
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000E83")]
	private readonly String[] _members; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000E84")]
	private readonly Object[] _data; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000E85")]
	private readonly Type[] _types; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000E86")]
	private readonly int _numItems; //Field offset: 0x28
	[FieldOffset(Offset = "0x2C")]
	[Token(Token = "0x4000E87")]
	private int _currItem; //Field offset: 0x2C
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000E88")]
	private bool _current; //Field offset: 0x30

	[Token(Token = "0x170003A0")]
	public SerializationEntry Current
	{
		[Address(RVA = "0x11B1414", Offset = "0x11B1414", Length = "0xC4")]
		[Token(Token = "0x6001CE4")]
		 get { } //Length: 196
	}

	[Token(Token = "0x170003A1")]
	public string Name
	{
		[Address(RVA = "0x11A9FB0", Offset = "0x11A9FB0", Length = "0x84")]
		[Token(Token = "0x6001CE6")]
		 get { } //Length: 132
	}

	[Token(Token = "0x170003A3")]
	public Type ObjectType
	{
		[Address(RVA = "0x11B7884", Offset = "0x11B7884", Length = "0x84")]
		[Token(Token = "0x6001CE8")]
		 get { } //Length: 132
	}

	[Token(Token = "0x1700039F")]
	private override object System.Collections.IEnumerator.Current
	{
		[Address(RVA = "0x11B7814", Offset = "0x11B7814", Length = "0x60")]
		[Token(Token = "0x6001CE3")]
		private get { } //Length: 96
	}

	[Token(Token = "0x170003A2")]
	public object Value
	{
		[Address(RVA = "0x11AA034", Offset = "0x11AA034", Length = "0x84")]
		[Token(Token = "0x6001CE7")]
		 get { } //Length: 132
	}

	[Address(RVA = "0x11B77C4", Offset = "0x11B77C4", Length = "0x50")]
	[Token(Token = "0x6001CE1")]
	internal SerializationInfoEnumerator(String[] members, Object[] info, Type[] types, int numItems) { }

	[Address(RVA = "0x11B1414", Offset = "0x11B1414", Length = "0xC4")]
	[Token(Token = "0x6001CE4")]
	public SerializationEntry get_Current() { }

	[Address(RVA = "0x11A9FB0", Offset = "0x11A9FB0", Length = "0x84")]
	[Token(Token = "0x6001CE6")]
	public string get_Name() { }

	[Address(RVA = "0x11B7884", Offset = "0x11B7884", Length = "0x84")]
	[Token(Token = "0x6001CE8")]
	public Type get_ObjectType() { }

	[Address(RVA = "0x11AA034", Offset = "0x11AA034", Length = "0x84")]
	[Token(Token = "0x6001CE7")]
	public object get_Value() { }

	[Address(RVA = "0x11AA11C", Offset = "0x11AA11C", Length = "0x34")]
	[Token(Token = "0x6001CE2")]
	public override bool MoveNext() { }

	[Address(RVA = "0x11B7874", Offset = "0x11B7874", Length = "0x10")]
	[Token(Token = "0x6001CE5")]
	public override void Reset() { }

	[Address(RVA = "0x11B7814", Offset = "0x11B7814", Length = "0x60")]
	[Token(Token = "0x6001CE3")]
	private override object System.Collections.IEnumerator.get_Current() { }

}

