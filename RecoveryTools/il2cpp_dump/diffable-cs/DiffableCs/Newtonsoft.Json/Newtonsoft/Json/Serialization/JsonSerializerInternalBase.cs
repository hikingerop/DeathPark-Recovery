namespace Newtonsoft.Json.Serialization;

[Nullable(0)]
[NullableContext(1)]
[Token(Token = "0x20000C5")]
internal abstract class JsonSerializerInternalBase
{
	[NullableContext(0)]
	[Token(Token = "0x20000C6")]
	private class ReferenceEqualsEqualityComparer : IEqualityComparer<Object>
	{

		[Address(RVA = "0x135A1B0", Offset = "0x135A1B0", Length = "0x8")]
		[Token(Token = "0x6000534")]
		public ReferenceEqualsEqualityComparer() { }

		[Address(RVA = "0x135A894", Offset = "0x135A894", Length = "0xC")]
		[NullableContext(2)]
		[Token(Token = "0x6000532")]
		private override bool System.Collections.Generic.IEqualityComparer<System.Object>.Equals(object x, object y) { }

		[Address(RVA = "0x135A8A0", Offset = "0x135A8A0", Length = "0xC")]
		[NullableContext(1)]
		[Token(Token = "0x6000533")]
		private override int System.Collections.Generic.IEqualityComparer<System.Object>.GetHashCode(object obj) { }

	}

	[FieldOffset(Offset = "0x10")]
	[Nullable(2)]
	[Token(Token = "0x40002FF")]
	private ErrorContext _currentErrorContext; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1, 1})]
	[Token(Token = "0x4000300")]
	private BidirectionalDictionary<String, Object> _mappings; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000301")]
	internal readonly JsonSerializer Serializer; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Nullable(2)]
	[Token(Token = "0x4000302")]
	internal readonly ITraceWriter TraceWriter; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Nullable(2)]
	[Token(Token = "0x4000303")]
	protected JsonSerializerProxy InternalSerializer; //Field offset: 0x30

	[Token(Token = "0x170000F1")]
	internal BidirectionalDictionary<String, Object> DefaultReferenceMappings
	{
		[Address(RVA = "0x13533B0", Offset = "0x13533B0", Length = "0x104")]
		[Token(Token = "0x600052D")]
		internal get { } //Length: 260
	}

	[Address(RVA = "0x135A128", Offset = "0x135A128", Length = "0x88")]
	[Token(Token = "0x600052C")]
	protected JsonSerializerInternalBase(JsonSerializer serializer) { }

	[Address(RVA = "0x135A470", Offset = "0x135A470", Length = "0x5C")]
	[Token(Token = "0x6000530")]
	protected void ClearErrorContext() { }

	[Address(RVA = "0x13533B0", Offset = "0x13533B0", Length = "0x104")]
	[Token(Token = "0x600052D")]
	internal BidirectionalDictionary<String, Object> get_DefaultReferenceMappings() { }

	[Address(RVA = "0x135A390", Offset = "0x135A390", Length = "0xE0")]
	[Token(Token = "0x600052F")]
	private ErrorContext GetErrorContext(object currentObject, object member, string path, Exception error) { }

	[Address(RVA = "0x135A4CC", Offset = "0x135A4CC", Length = "0x3C8")]
	[NullableContext(2)]
	[Token(Token = "0x6000531")]
	protected bool IsErrorHandled(object currentObject, JsonContract contract, object keyValue, IJsonLineInfo lineInfo, string path, Exception ex) { }

	[Address(RVA = "0x135A1B8", Offset = "0x135A1B8", Length = "0x1D8")]
	[Token(Token = "0x600052E")]
	protected NullValueHandling ResolvedNullValueHandling(JsonObjectContract containerContract, JsonProperty property) { }

}

