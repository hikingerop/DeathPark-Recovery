namespace UnityEngine;

[NativeClass("Rectf", "template<typename T> class RectT; typedef RectT<float> Rectf;")]
[NativeHeader("Runtime/Math/Rect.h")]
[RequiredByNativeCode(Optional = True, GenerateProxy = True)]
[Token(Token = "0x20000B0")]
public struct Rect : IEquatable<Rect>, IFormattable
{
	[FieldOffset(Offset = "0x0")]
	[NativeName("x")]
	[Token(Token = "0x400020E")]
	private float m_XMin; //Field offset: 0x0
	[FieldOffset(Offset = "0x4")]
	[NativeName("y")]
	[Token(Token = "0x400020F")]
	private float m_YMin; //Field offset: 0x4
	[FieldOffset(Offset = "0x8")]
	[NativeName("width")]
	[Token(Token = "0x4000210")]
	private float m_Width; //Field offset: 0x8
	[FieldOffset(Offset = "0xC")]
	[NativeName("height")]
	[Token(Token = "0x4000211")]
	private float m_Height; //Field offset: 0xC

	[Token(Token = "0x1700008A")]
	public Vector2 center
	{
		[Address(RVA = "0x19FECCC", Offset = "0x19FECCC", Length = "0x18")]
		[Token(Token = "0x60002FB")]
		 get { } //Length: 24
		[Address(RVA = "0x19FECE4", Offset = "0x19FECE4", Length = "0x1C")]
		[Token(Token = "0x60002FC")]
		 set { } //Length: 28
	}

	[Token(Token = "0x1700008E")]
	public float height
	{
		[Address(RVA = "0x19FED58", Offset = "0x19FED58", Length = "0x8")]
		[Token(Token = "0x6000303")]
		 get { } //Length: 8
		[Address(RVA = "0x19FED60", Offset = "0x19FED60", Length = "0x8")]
		[Token(Token = "0x6000304")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700008C")]
	public Vector2 max
	{
		[Address(RVA = "0x19FED24", Offset = "0x19FED24", Length = "0x10")]
		[Token(Token = "0x60002FF")]
		 get { } //Length: 16
		[Address(RVA = "0x19FED34", Offset = "0x19FED34", Length = "0x14")]
		[Token(Token = "0x6000300")]
		 set { } //Length: 20
	}

	[Token(Token = "0x1700008B")]
	public Vector2 min
	{
		[Address(RVA = "0x19FED00", Offset = "0x19FED00", Length = "0x8")]
		[Token(Token = "0x60002FD")]
		 get { } //Length: 8
		[Address(RVA = "0x19FED08", Offset = "0x19FED08", Length = "0x1C")]
		[Token(Token = "0x60002FE")]
		 set { } //Length: 28
	}

	[Token(Token = "0x17000089")]
	public Vector2 position
	{
		[Address(RVA = "0x19FECBC", Offset = "0x19FECBC", Length = "0x8")]
		[Token(Token = "0x60002F9")]
		 get { } //Length: 8
		[Address(RVA = "0x19FECC4", Offset = "0x19FECC4", Length = "0x8")]
		[Token(Token = "0x60002FA")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700008F")]
	public Vector2 size
	{
		[Address(RVA = "0x19FED68", Offset = "0x19FED68", Length = "0x8")]
		[Token(Token = "0x6000305")]
		 get { } //Length: 8
		[Address(RVA = "0x19FED70", Offset = "0x19FED70", Length = "0x8")]
		[Token(Token = "0x6000306")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700008D")]
	public float width
	{
		[Address(RVA = "0x19FED48", Offset = "0x19FED48", Length = "0x8")]
		[Token(Token = "0x6000301")]
		 get { } //Length: 8
		[Address(RVA = "0x19FED50", Offset = "0x19FED50", Length = "0x8")]
		[Token(Token = "0x6000302")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000087")]
	public float x
	{
		[Address(RVA = "0x19FEC9C", Offset = "0x19FEC9C", Length = "0x8")]
		[Token(Token = "0x60002F5")]
		 get { } //Length: 8
		[Address(RVA = "0x19FECA4", Offset = "0x19FECA4", Length = "0x8")]
		[Token(Token = "0x60002F6")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000092")]
	public float xMax
	{
		[Address(RVA = "0x19FEDC0", Offset = "0x19FEDC0", Length = "0x10")]
		[Token(Token = "0x600030B")]
		 get { } //Length: 16
		[Address(RVA = "0x19FEDD0", Offset = "0x19FEDD0", Length = "0x10")]
		[Token(Token = "0x600030C")]
		 set { } //Length: 16
	}

	[Token(Token = "0x17000090")]
	public float xMin
	{
		[Address(RVA = "0x19FED78", Offset = "0x19FED78", Length = "0x8")]
		[Token(Token = "0x6000307")]
		 get { } //Length: 8
		[Address(RVA = "0x19FED80", Offset = "0x19FED80", Length = "0x1C")]
		[Token(Token = "0x6000308")]
		 set { } //Length: 28
	}

	[Token(Token = "0x17000088")]
	public float y
	{
		[Address(RVA = "0x19FECAC", Offset = "0x19FECAC", Length = "0x8")]
		[Token(Token = "0x60002F7")]
		 get { } //Length: 8
		[Address(RVA = "0x19FECB4", Offset = "0x19FECB4", Length = "0x8")]
		[Token(Token = "0x60002F8")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000093")]
	public float yMax
	{
		[Address(RVA = "0x19FEDE0", Offset = "0x19FEDE0", Length = "0x10")]
		[Token(Token = "0x600030D")]
		 get { } //Length: 16
		[Address(RVA = "0x19FEDF0", Offset = "0x19FEDF0", Length = "0x10")]
		[Token(Token = "0x600030E")]
		 set { } //Length: 16
	}

	[Token(Token = "0x17000091")]
	public float yMin
	{
		[Address(RVA = "0x19FED9C", Offset = "0x19FED9C", Length = "0x8")]
		[Token(Token = "0x6000309")]
		 get { } //Length: 8
		[Address(RVA = "0x19FEDA4", Offset = "0x19FEDA4", Length = "0x1C")]
		[Token(Token = "0x600030A")]
		 set { } //Length: 28
	}

	[Token(Token = "0x17000086")]
	public static Rect zero
	{
		[Address(RVA = "0x19FEC70", Offset = "0x19FEC70", Length = "0x14")]
		[Token(Token = "0x60002F2")]
		 get { } //Length: 20
	}

	[Address(RVA = "0x19FEC4C", Offset = "0x19FEC4C", Length = "0xC")]
	[Token(Token = "0x60002EF")]
	public Rect(float x, float y, float width, float height) { }

	[Address(RVA = "0x19FEC58", Offset = "0x19FEC58", Length = "0xC")]
	[Token(Token = "0x60002F0")]
	public Rect(Vector2 position, Vector2 size) { }

	[Address(RVA = "0x19FEC64", Offset = "0x19FEC64", Length = "0xC")]
	[Token(Token = "0x60002F1")]
	public Rect(Rect source) { }

	[Address(RVA = "0x19FEE00", Offset = "0x19FEE00", Length = "0x44")]
	[Token(Token = "0x600030F")]
	public bool Contains(Vector2 point) { }

	[Address(RVA = "0x19FEE44", Offset = "0x19FEE44", Length = "0x44")]
	[Token(Token = "0x6000310")]
	public bool Contains(Vector3 point) { }

	[Address(RVA = "0x19FF154", Offset = "0x19FF154", Length = "0xA0")]
	[Token(Token = "0x6000318")]
	public override bool Equals(Rect other) { }

	[Address(RVA = "0x19FF068", Offset = "0x19FF068", Length = "0xEC")]
	[Token(Token = "0x6000317")]
	public virtual bool Equals(object other) { }

	[Address(RVA = "0x19FECCC", Offset = "0x19FECCC", Length = "0x18")]
	[Token(Token = "0x60002FB")]
	public Vector2 get_center() { }

	[Address(RVA = "0x19FED58", Offset = "0x19FED58", Length = "0x8")]
	[Token(Token = "0x6000303")]
	public float get_height() { }

	[Address(RVA = "0x19FED24", Offset = "0x19FED24", Length = "0x10")]
	[Token(Token = "0x60002FF")]
	public Vector2 get_max() { }

	[Address(RVA = "0x19FED00", Offset = "0x19FED00", Length = "0x8")]
	[Token(Token = "0x60002FD")]
	public Vector2 get_min() { }

	[Address(RVA = "0x19FECBC", Offset = "0x19FECBC", Length = "0x8")]
	[Token(Token = "0x60002F9")]
	public Vector2 get_position() { }

	[Address(RVA = "0x19FED68", Offset = "0x19FED68", Length = "0x8")]
	[Token(Token = "0x6000305")]
	public Vector2 get_size() { }

	[Address(RVA = "0x19FED48", Offset = "0x19FED48", Length = "0x8")]
	[Token(Token = "0x6000301")]
	public float get_width() { }

	[Address(RVA = "0x19FEC9C", Offset = "0x19FEC9C", Length = "0x8")]
	[Token(Token = "0x60002F5")]
	public float get_x() { }

	[Address(RVA = "0x19FEDC0", Offset = "0x19FEDC0", Length = "0x10")]
	[Token(Token = "0x600030B")]
	public float get_xMax() { }

	[Address(RVA = "0x19FED78", Offset = "0x19FED78", Length = "0x8")]
	[Token(Token = "0x6000307")]
	public float get_xMin() { }

	[Address(RVA = "0x19FECAC", Offset = "0x19FECAC", Length = "0x8")]
	[Token(Token = "0x60002F7")]
	public float get_y() { }

	[Address(RVA = "0x19FEDE0", Offset = "0x19FEDE0", Length = "0x10")]
	[Token(Token = "0x600030D")]
	public float get_yMax() { }

	[Address(RVA = "0x19FED9C", Offset = "0x19FED9C", Length = "0x8")]
	[Token(Token = "0x6000309")]
	public float get_yMin() { }

	[Address(RVA = "0x19FEC70", Offset = "0x19FEC70", Length = "0x14")]
	[Token(Token = "0x60002F2")]
	public static Rect get_zero() { }

	[Address(RVA = "0x19FEFE0", Offset = "0x19FEFE0", Length = "0x88")]
	[Token(Token = "0x6000316")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x19FEC84", Offset = "0x19FEC84", Length = "0xC")]
	[Token(Token = "0x60002F3")]
	public static Rect MinMaxRect(float xmin, float ymin, float xmax, float ymax) { }

	[Address(RVA = "0x19FEFB8", Offset = "0x19FEFB8", Length = "0x28")]
	[Token(Token = "0x6000315")]
	public static bool op_Equality(Rect lhs, Rect rhs) { }

	[Address(RVA = "0x19FEF90", Offset = "0x19FEF90", Length = "0x28")]
	[Token(Token = "0x6000314")]
	public static bool op_Inequality(Rect lhs, Rect rhs) { }

	[Address(RVA = "0x19FEE88", Offset = "0x19FEE88", Length = "0x2C")]
	[Token(Token = "0x6000311")]
	private static Rect OrderMinMax(Rect rect) { }

	[Address(RVA = "0x19FEF00", Offset = "0x19FEF00", Length = "0x90")]
	[Token(Token = "0x6000313")]
	public bool Overlaps(Rect other, bool allowInverse) { }

	[Address(RVA = "0x19FEEB4", Offset = "0x19FEEB4", Length = "0x4C")]
	[Token(Token = "0x6000312")]
	public bool Overlaps(Rect other) { }

	[Address(RVA = "0x19FEC90", Offset = "0x19FEC90", Length = "0xC")]
	[Token(Token = "0x60002F4")]
	public void Set(float x, float y, float width, float height) { }

	[Address(RVA = "0x19FECE4", Offset = "0x19FECE4", Length = "0x1C")]
	[Token(Token = "0x60002FC")]
	public void set_center(Vector2 value) { }

	[Address(RVA = "0x19FED60", Offset = "0x19FED60", Length = "0x8")]
	[Token(Token = "0x6000304")]
	public void set_height(float value) { }

	[Address(RVA = "0x19FED34", Offset = "0x19FED34", Length = "0x14")]
	[Token(Token = "0x6000300")]
	public void set_max(Vector2 value) { }

	[Address(RVA = "0x19FED08", Offset = "0x19FED08", Length = "0x1C")]
	[Token(Token = "0x60002FE")]
	public void set_min(Vector2 value) { }

	[Address(RVA = "0x19FECC4", Offset = "0x19FECC4", Length = "0x8")]
	[Token(Token = "0x60002FA")]
	public void set_position(Vector2 value) { }

	[Address(RVA = "0x19FED70", Offset = "0x19FED70", Length = "0x8")]
	[Token(Token = "0x6000306")]
	public void set_size(Vector2 value) { }

	[Address(RVA = "0x19FED50", Offset = "0x19FED50", Length = "0x8")]
	[Token(Token = "0x6000302")]
	public void set_width(float value) { }

	[Address(RVA = "0x19FECA4", Offset = "0x19FECA4", Length = "0x8")]
	[Token(Token = "0x60002F6")]
	public void set_x(float value) { }

	[Address(RVA = "0x19FEDD0", Offset = "0x19FEDD0", Length = "0x10")]
	[Token(Token = "0x600030C")]
	public void set_xMax(float value) { }

	[Address(RVA = "0x19FED80", Offset = "0x19FED80", Length = "0x1C")]
	[Token(Token = "0x6000308")]
	public void set_xMin(float value) { }

	[Address(RVA = "0x19FECB4", Offset = "0x19FECB4", Length = "0x8")]
	[Token(Token = "0x60002F8")]
	public void set_y(float value) { }

	[Address(RVA = "0x19FEDF0", Offset = "0x19FEDF0", Length = "0x10")]
	[Token(Token = "0x600030E")]
	public void set_yMax(float value) { }

	[Address(RVA = "0x19FEDA4", Offset = "0x19FEDA4", Length = "0x1C")]
	[Token(Token = "0x600030A")]
	public void set_yMin(float value) { }

	[Address(RVA = "0x19FF1F4", Offset = "0x19FF1F4", Length = "0xC")]
	[Token(Token = "0x6000319")]
	public virtual string ToString() { }

	[Address(RVA = "0x19FF200", Offset = "0x19FF200", Length = "0x238")]
	[Token(Token = "0x600031A")]
	public override string ToString(string format, IFormatProvider formatProvider) { }

}

