namespace Newtonsoft.Json.Linq;

[DefaultMember("Item")]
[Nullable(0)]
[NullableContext(1)]
[Token(Token = "0x20000ED")]
public abstract class JToken : IEnumerable<JToken>, IEnumerable, IJsonLineInfo, ICloneable, IDynamicMetaObjectProvider
{
	[NullableContext(0)]
	[Token(Token = "0x20000EE")]
	private class LineInfoAnnotation
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000361")]
		internal readonly int LineNumber; //Field offset: 0x10
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000362")]
		internal readonly int LinePosition; //Field offset: 0x14

		[Address(RVA = "0x13828F4", Offset = "0x13828F4", Length = "0x2C")]
		[Token(Token = "0x600076E")]
		public LineInfoAnnotation(int lineNumber, int linePosition) { }

	}

	[Token(Token = "0x4000357")]
	private static readonly JTokenType[] BooleanTypes; //Field offset: 0x0
	[Token(Token = "0x4000358")]
	private static readonly JTokenType[] NumberTypes; //Field offset: 0x8
	[Token(Token = "0x4000359")]
	private static readonly JTokenType[] BigIntegerTypes; //Field offset: 0x10
	[Token(Token = "0x400035A")]
	private static readonly JTokenType[] StringTypes; //Field offset: 0x18
	[Token(Token = "0x400035B")]
	private static readonly JTokenType[] GuidTypes; //Field offset: 0x20
	[Token(Token = "0x400035C")]
	private static readonly JTokenType[] TimeSpanTypes; //Field offset: 0x28
	[Token(Token = "0x400035D")]
	private static readonly JTokenType[] UriTypes; //Field offset: 0x30
	[Token(Token = "0x400035E")]
	private static readonly JTokenType[] CharTypes; //Field offset: 0x38
	[Token(Token = "0x400035F")]
	private static readonly JTokenType[] DateTimeTypes; //Field offset: 0x40
	[Token(Token = "0x4000360")]
	private static readonly JTokenType[] BytesTypes; //Field offset: 0x48
	[FieldOffset(Offset = "0x10")]
	[Nullable(2)]
	[Token(Token = "0x4000353")]
	private JContainer _parent; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Nullable(2)]
	[Token(Token = "0x4000354")]
	private JToken _previous; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Nullable(2)]
	[Token(Token = "0x4000355")]
	private JToken _next; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Nullable(2)]
	[Token(Token = "0x4000356")]
	private object _annotations; //Field offset: 0x28

	[Nullable(2)]
	[Token(Token = "0x17000145")]
	public override JToken First
	{
		[Address(RVA = "0x137BEBC", Offset = "0x137BEBC", Length = "0x90")]
		[NullableContext(2)]
		[Token(Token = "0x6000729")]
		 get { } //Length: 144
	}

	[Token(Token = "0x17000141")]
	public abstract bool HasValues
	{
		[Token(Token = "0x6000722")]
		 get { } //Length: 0
	}

	[Nullable(2)]
	[Token(Token = "0x17000146")]
	public override JToken Last
	{
		[Address(RVA = "0x137BF4C", Offset = "0x137BF4C", Length = "0x90")]
		[NullableContext(2)]
		[Token(Token = "0x600072A")]
		 get { } //Length: 144
	}

	[Token(Token = "0x17000147")]
	private override int Newtonsoft.Json.IJsonLineInfo.LineNumber
	{
		[Address(RVA = "0x1382B88", Offset = "0x1382B88", Length = "0x54")]
		[Token(Token = "0x6000764")]
		private get { } //Length: 84
	}

	[Token(Token = "0x17000148")]
	private override int Newtonsoft.Json.IJsonLineInfo.LinePosition
	{
		[Address(RVA = "0x1382BDC", Offset = "0x1382BDC", Length = "0x54")]
		[Token(Token = "0x6000765")]
		private get { } //Length: 84
	}

	[Nullable(2)]
	[Token(Token = "0x17000142")]
	public internal JToken Next
	{
		[Address(RVA = "0x137BBB0", Offset = "0x137BBB0", Length = "0x8")]
		[NullableContext(2)]
		[Token(Token = "0x6000723")]
		 get { } //Length: 8
		[Address(RVA = "0x137BBB8", Offset = "0x137BBB8", Length = "0x8")]
		[NullableContext(2)]
		[Token(Token = "0x6000724")]
		internal set { } //Length: 8
	}

	[Nullable(2)]
	[Token(Token = "0x1700013E")]
	public internal JContainer Parent
	{
		[Address(RVA = "0x137BBA0", Offset = "0x137BBA0", Length = "0x8")]
		[DebuggerStepThrough]
		[NullableContext(2)]
		[Token(Token = "0x600071D")]
		 get { } //Length: 8
		[Address(RVA = "0x137BBA8", Offset = "0x137BBA8", Length = "0x8")]
		[NullableContext(2)]
		[Token(Token = "0x600071E")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x17000144")]
	public string Path
	{
		[Address(RVA = "0x137BBD0", Offset = "0x137BBD0", Length = "0x2EC")]
		[Token(Token = "0x6000727")]
		 get { } //Length: 748
	}

	[Nullable(2)]
	[Token(Token = "0x17000143")]
	public internal JToken Previous
	{
		[Address(RVA = "0x137BBC0", Offset = "0x137BBC0", Length = "0x8")]
		[NullableContext(2)]
		[Token(Token = "0x6000725")]
		 get { } //Length: 8
		[Address(RVA = "0x137BBC8", Offset = "0x137BBC8", Length = "0x8")]
		[NullableContext(2)]
		[Token(Token = "0x6000726")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x1700013F")]
	public JToken Root
	{
		[Address(RVA = "0x1374F7C", Offset = "0x1374F7C", Length = "0x18")]
		[Token(Token = "0x600071F")]
		 get { } //Length: 24
	}

	[Token(Token = "0x17000140")]
	public abstract JTokenType Type
	{
		[Token(Token = "0x6000721")]
		 get { } //Length: 0
	}

	[Address(RVA = "0x1382D28", Offset = "0x1382D28", Length = "0x2B4")]
	[Token(Token = "0x600076D")]
	private static JToken() { }

	[Address(RVA = "0x13743FC", Offset = "0x13743FC", Length = "0x8")]
	[Token(Token = "0x6000728")]
	internal JToken() { }

	[Address(RVA = "0x1382920", Offset = "0x1382920", Length = "0x214")]
	[Token(Token = "0x600076A")]
	public void AddAnnotation(object annotation) { }

	[Address(RVA = "0xF2B9B4", Offset = "0xF2B9B4", Length = "0x108")]
	[Token(Token = "0x600076B")]
	public T Annotation() { }

	[Address(RVA = "0x137BFDC", Offset = "0x137BFDC", Length = "0x58")]
	[Token(Token = "0x600072B")]
	public override JEnumerable<JToken> Children() { }

	[Token(Token = "0x6000720")]
	internal abstract JToken CloneToken(JsonCloneSettings settings) { }

	[Address(RVA = "0x1374404", Offset = "0x1374404", Length = "0x8C")]
	[Token(Token = "0x600076C")]
	internal void CopyAnnotations(JToken target, JToken source) { }

	[Address(RVA = "0x13815FC", Offset = "0x13815FC", Length = "0x58")]
	[Token(Token = "0x600075C")]
	public JsonReader CreateReader() { }

	[Address(RVA = "0x1382D18", Offset = "0x1382D18", Length = "0x10")]
	[Token(Token = "0x6000769")]
	public JToken DeepClone() { }

	[Address(RVA = "0x137C2EC", Offset = "0x137C2EC", Length = "0x114")]
	[Token(Token = "0x6000731")]
	private static JValue EnsureValue(JToken value) { }

	[Address(RVA = "0x137BEBC", Offset = "0x137BEBC", Length = "0x90")]
	[NullableContext(2)]
	[Token(Token = "0x6000729")]
	public override JToken get_First() { }

	[Token(Token = "0x6000722")]
	public abstract bool get_HasValues() { }

	[Address(RVA = "0x137BF4C", Offset = "0x137BF4C", Length = "0x90")]
	[NullableContext(2)]
	[Token(Token = "0x600072A")]
	public override JToken get_Last() { }

	[Address(RVA = "0x137BBB0", Offset = "0x137BBB0", Length = "0x8")]
	[NullableContext(2)]
	[Token(Token = "0x6000723")]
	public JToken get_Next() { }

	[Address(RVA = "0x137BBA0", Offset = "0x137BBA0", Length = "0x8")]
	[DebuggerStepThrough]
	[NullableContext(2)]
	[Token(Token = "0x600071D")]
	public JContainer get_Parent() { }

	[Address(RVA = "0x137BBD0", Offset = "0x137BBD0", Length = "0x2EC")]
	[Token(Token = "0x6000727")]
	public string get_Path() { }

	[Address(RVA = "0x137BBC0", Offset = "0x137BBC0", Length = "0x8")]
	[NullableContext(2)]
	[Token(Token = "0x6000725")]
	public JToken get_Previous() { }

	[Address(RVA = "0x1374F7C", Offset = "0x1374F7C", Length = "0x18")]
	[Token(Token = "0x600071F")]
	public JToken get_Root() { }

	[Token(Token = "0x6000721")]
	public abstract JTokenType get_Type() { }

	[Address(RVA = "0x1382C30", Offset = "0x1382C30", Length = "0xC8")]
	[Token(Token = "0x6000766")]
	protected override DynamicMetaObject GetMetaObject(Expression parameter) { }

	[Address(RVA = "0x137C400", Offset = "0x137C400", Length = "0xF0")]
	[Token(Token = "0x6000732")]
	private static string GetType(JToken token) { }

	[Address(RVA = "0x1382B88", Offset = "0x1382B88", Length = "0x54")]
	[Token(Token = "0x6000764")]
	private override int Newtonsoft.Json.IJsonLineInfo.get_LineNumber() { }

	[Address(RVA = "0x1382BDC", Offset = "0x1382BDC", Length = "0x54")]
	[Token(Token = "0x6000765")]
	private override int Newtonsoft.Json.IJsonLineInfo.get_LinePosition() { }

	[Address(RVA = "0x1382B34", Offset = "0x1382B34", Length = "0x54")]
	[Token(Token = "0x6000763")]
	private override bool Newtonsoft.Json.IJsonLineInfo.HasLineInfo() { }

	[Address(RVA = "0x137F088", Offset = "0x137F088", Length = "0x1F8")]
	[Token(Token = "0x6000748")]
	public static DateTime op_Explicit(JToken value) { }

	[Address(RVA = "0x137F280", Offset = "0x137F280", Length = "0x228")]
	[NullableContext(2)]
	[Token(Token = "0x6000749")]
	public static Nullable<Int64> op_Explicit(JToken value) { }

	[Address(RVA = "0x137F4A8", Offset = "0x137F4A8", Length = "0x228")]
	[NullableContext(2)]
	[Token(Token = "0x600074A")]
	public static Nullable<Single> op_Explicit(JToken value) { }

	[Address(RVA = "0x137F6D0", Offset = "0x137F6D0", Length = "0x1E4")]
	[Token(Token = "0x600074B")]
	public static decimal op_Explicit(JToken value) { }

	[Address(RVA = "0x137FADC", Offset = "0x137FADC", Length = "0x228")]
	[CLSCompliant(False)]
	[NullableContext(2)]
	[Token(Token = "0x600074D")]
	public static Nullable<UInt64> op_Explicit(JToken value) { }

	[Address(RVA = "0x137FD04", Offset = "0x137FD04", Length = "0x1E4")]
	[Token(Token = "0x600074E")]
	public static double op_Explicit(JToken value) { }

	[Address(RVA = "0x137FEE8", Offset = "0x137FEE8", Length = "0x1E4")]
	[Token(Token = "0x600074F")]
	public static float op_Explicit(JToken value) { }

	[Address(RVA = "0x138071C", Offset = "0x138071C", Length = "0x220")]
	[Token(Token = "0x6000753")]
	public static Guid op_Explicit(JToken value) { }

	[Address(RVA = "0x1380354", Offset = "0x1380354", Length = "0x1E4")]
	[CLSCompliant(False)]
	[Token(Token = "0x6000751")]
	public static uint op_Explicit(JToken value) { }

	[Address(RVA = "0x1380538", Offset = "0x1380538", Length = "0x1E4")]
	[CLSCompliant(False)]
	[Token(Token = "0x6000752")]
	public static ulong op_Explicit(JToken value) { }

	[Address(RVA = "0x137EE48", Offset = "0x137EE48", Length = "0x240")]
	[CLSCompliant(False)]
	[NullableContext(2)]
	[Token(Token = "0x6000747")]
	public static Nullable<SByte> op_Explicit(JToken value) { }

	[Address(RVA = "0x138093C", Offset = "0x138093C", Length = "0x278")]
	[NullableContext(2)]
	[Token(Token = "0x6000754")]
	public static Nullable<Guid> op_Explicit(JToken value) { }

	[Address(RVA = "0x1380BB4", Offset = "0x1380BB4", Length = "0x1FC")]
	[Token(Token = "0x6000755")]
	public static TimeSpan op_Explicit(JToken value) { }

	[Address(RVA = "0x1380DB0", Offset = "0x1380DB0", Length = "0x23C")]
	[NullableContext(2)]
	[Token(Token = "0x6000756")]
	public static Nullable<TimeSpan> op_Explicit(JToken value) { }

	[Address(RVA = "0x1380FEC", Offset = "0x1380FEC", Length = "0x1F4")]
	[NullableContext(2)]
	[Token(Token = "0x6000757")]
	public static Uri op_Explicit(JToken value) { }

	[Address(RVA = "0x13800CC", Offset = "0x13800CC", Length = "0x288")]
	[NullableContext(2)]
	[Token(Token = "0x6000750")]
	public static string op_Explicit(JToken value) { }

	[Address(RVA = "0x137F8B4", Offset = "0x137F8B4", Length = "0x228")]
	[CLSCompliant(False)]
	[NullableContext(2)]
	[Token(Token = "0x600074C")]
	public static Nullable<UInt32> op_Explicit(JToken value) { }

	[Address(RVA = "0x137E9C8", Offset = "0x137E9C8", Length = "0x240")]
	[CLSCompliant(False)]
	[NullableContext(2)]
	[Token(Token = "0x6000745")]
	public static Nullable<UInt16> op_Explicit(JToken value) { }

	[Address(RVA = "0x137E788", Offset = "0x137E788", Length = "0x240")]
	[NullableContext(2)]
	[Token(Token = "0x6000744")]
	public static Nullable<Int16> op_Explicit(JToken value) { }

	[Address(RVA = "0x137C5B4", Offset = "0x137C5B4", Length = "0x208")]
	[Token(Token = "0x6000734")]
	public static bool op_Explicit(JToken value) { }

	[Address(RVA = "0x137C7BC", Offset = "0x137C7BC", Length = "0x240")]
	[Token(Token = "0x6000735")]
	public static DateTimeOffset op_Explicit(JToken value) { }

	[Address(RVA = "0x137C9FC", Offset = "0x137C9FC", Length = "0x278")]
	[NullableContext(2)]
	[Token(Token = "0x6000736")]
	public static Nullable<Boolean> op_Explicit(JToken value) { }

	[Address(RVA = "0x137CC74", Offset = "0x137CC74", Length = "0x1E4")]
	[Token(Token = "0x6000737")]
	public static long op_Explicit(JToken value) { }

	[Address(RVA = "0x137CE58", Offset = "0x137CE58", Length = "0x22C")]
	[NullableContext(2)]
	[Token(Token = "0x6000738")]
	public static Nullable<DateTime> op_Explicit(JToken value) { }

	[Address(RVA = "0x137D084", Offset = "0x137D084", Length = "0x2A4")]
	[NullableContext(2)]
	[Token(Token = "0x6000739")]
	public static Nullable<DateTimeOffset> op_Explicit(JToken value) { }

	[Address(RVA = "0x137D328", Offset = "0x137D328", Length = "0x278")]
	[NullableContext(2)]
	[Token(Token = "0x600073A")]
	public static Nullable<Decimal> op_Explicit(JToken value) { }

	[Address(RVA = "0x137D5A0", Offset = "0x137D5A0", Length = "0x228")]
	[NullableContext(2)]
	[Token(Token = "0x600073B")]
	public static Nullable<Double> op_Explicit(JToken value) { }

	[Address(RVA = "0x137DA08", Offset = "0x137DA08", Length = "0x1E4")]
	[Token(Token = "0x600073D")]
	public static int op_Explicit(JToken value) { }

	[Address(RVA = "0x137DBEC", Offset = "0x137DBEC", Length = "0x1E4")]
	[Token(Token = "0x600073E")]
	public static short op_Explicit(JToken value) { }

	[Address(RVA = "0x137DDD0", Offset = "0x137DDD0", Length = "0x1E4")]
	[CLSCompliant(False)]
	[Token(Token = "0x600073F")]
	public static ushort op_Explicit(JToken value) { }

	[Address(RVA = "0x137DFB4", Offset = "0x137DFB4", Length = "0x1E4")]
	[CLSCompliant(False)]
	[Token(Token = "0x6000740")]
	public static char op_Explicit(JToken value) { }

	[Address(RVA = "0x137E198", Offset = "0x137E198", Length = "0x1E4")]
	[Token(Token = "0x6000741")]
	public static byte op_Explicit(JToken value) { }

	[Address(RVA = "0x137E37C", Offset = "0x137E37C", Length = "0x1E4")]
	[CLSCompliant(False)]
	[Token(Token = "0x6000742")]
	public static sbyte op_Explicit(JToken value) { }

	[Address(RVA = "0x137E560", Offset = "0x137E560", Length = "0x228")]
	[NullableContext(2)]
	[Token(Token = "0x6000743")]
	public static Nullable<Int32> op_Explicit(JToken value) { }

	[Address(RVA = "0x137D7C8", Offset = "0x137D7C8", Length = "0x240")]
	[NullableContext(2)]
	[Token(Token = "0x600073C")]
	public static Nullable<Char> op_Explicit(JToken value) { }

	[Address(RVA = "0x137EC08", Offset = "0x137EC08", Length = "0x240")]
	[NullableContext(2)]
	[Token(Token = "0x6000746")]
	public static Nullable<Byte> op_Explicit(JToken value) { }

	[Address(RVA = "0x1382510", Offset = "0x1382510", Length = "0x58")]
	[Token(Token = "0x600075F")]
	public static JToken ReadFrom(JsonReader reader) { }

	[Address(RVA = "0x1382568", Offset = "0x1382568", Length = "0x31C")]
	[Token(Token = "0x6000760")]
	public static JToken ReadFrom(JsonReader reader, JsonLoadSettings settings) { }

	[Address(RVA = "0x1378958", Offset = "0x1378958", Length = "0x68")]
	[Token(Token = "0x600072C")]
	public void Remove() { }

	[Address(RVA = "0x13774F0", Offset = "0x13774F0", Length = "0x70")]
	[Token(Token = "0x600072D")]
	public void Replace(JToken value) { }

	[Address(RVA = "0x137BBB8", Offset = "0x137BBB8", Length = "0x8")]
	[NullableContext(2)]
	[Token(Token = "0x6000724")]
	internal void set_Next(JToken value) { }

	[Address(RVA = "0x137BBA8", Offset = "0x137BBA8", Length = "0x8")]
	[NullableContext(2)]
	[Token(Token = "0x600071E")]
	internal void set_Parent(JContainer value) { }

	[Address(RVA = "0x137BBC8", Offset = "0x137BBC8", Length = "0x8")]
	[NullableContext(2)]
	[Token(Token = "0x6000726")]
	internal void set_Previous(JToken value) { }

	[Address(RVA = "0x13737FC", Offset = "0x13737FC", Length = "0x1A0")]
	[NullableContext(2)]
	[Token(Token = "0x6000761")]
	internal void SetLineInfo(IJsonLineInfo lineInfo, JsonLoadSettings settings) { }

	[Address(RVA = "0x1382884", Offset = "0x1382884", Length = "0x70")]
	[Token(Token = "0x6000762")]
	internal void SetLineInfo(int lineNumber, int linePosition) { }

	[Address(RVA = "0x1381564", Offset = "0x1381564", Length = "0x98")]
	[Token(Token = "0x600075B")]
	private override IEnumerator<JToken> System.Collections.Generic.IEnumerable<Newtonsoft.Json.Linq.JToken>.GetEnumerator() { }

	[Address(RVA = "0x13814D0", Offset = "0x13814D0", Length = "0x94")]
	[Token(Token = "0x600075A")]
	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	[Address(RVA = "0x1382CF8", Offset = "0x1382CF8", Length = "0x10")]
	[Token(Token = "0x6000767")]
	private override DynamicMetaObject System.Dynamic.IDynamicMetaObjectProvider.GetMetaObject(Expression parameter) { }

	[Address(RVA = "0x1382D08", Offset = "0x1382D08", Length = "0x10")]
	[Token(Token = "0x6000768")]
	private override object System.ICloneable.Clone() { }

	[Address(RVA = "0x13811E0", Offset = "0x13811E0", Length = "0x14C")]
	[Token(Token = "0x6000758")]
	private static BigInteger ToBigInteger(JToken value) { }

	[Address(RVA = "0x138132C", Offset = "0x138132C", Length = "0x1A4")]
	[Token(Token = "0x6000759")]
	private static Nullable<BigInteger> ToBigIntegerNullable(JToken value) { }

	[Address(RVA = "0x13822F0", Offset = "0x13822F0", Length = "0x220")]
	[NullableContext(2)]
	[Token(Token = "0x600075E")]
	public object ToObject(Type objectType, JsonSerializer jsonSerializer) { }

	[Address(RVA = "0x13816C0", Offset = "0x13816C0", Length = "0xC30")]
	[Token(Token = "0x600075D")]
	public object ToObject(Type objectType) { }

	[Address(RVA = "0x137C0D4", Offset = "0x137C0D4", Length = "0x218")]
	[Token(Token = "0x6000730")]
	public string ToString(Formatting formatting, JsonConverter[] converters) { }

	[Address(RVA = "0x137C034", Offset = "0x137C034", Length = "0xA0")]
	[Token(Token = "0x600072F")]
	public virtual string ToString() { }

	[Address(RVA = "0x137C4F0", Offset = "0x137C4F0", Length = "0xC4")]
	[Token(Token = "0x6000733")]
	private static bool ValidateToken(JToken o, JTokenType[] validTypes, bool nullable) { }

	[Token(Token = "0x600072E")]
	public abstract void WriteTo(JsonWriter writer, JsonConverter[] converters) { }

}

