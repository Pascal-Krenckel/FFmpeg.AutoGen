using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace FFmpeg.AutoGen;

[StructLayout(LayoutKind.Sequential)]
public unsafe struct _AVRational_array2 : IFixedArray<_AVRational>
{
    public static readonly int Size = 2;
    public readonly int Length => 2;
    #pragma warning disable CS9084
    _AVRational _0,_1;
    
    public ref _AVRational this[int i] 
    {
        get { CheckIndex(i); return ref Unsafe.Add(ref _0, i); }
    }
    public ref _AVRational this[uint i] 
    {
        get {  CheckIndex(i); return ref Unsafe.Add(ref _0, i); }
    }
    public _AVRational[] ToArray()
    {
        var a = new _AVRational[2];
        for (int i = 0; i < 2; i++) a[i] = this[i];
        return a;
    }
    public void UpdateFrom(_AVRational[] array)
    {
        int length = Math.Min(array.Length, Length);
        for(int i = 0; i < length; i++) this[i] = array[i];
    }
    [EditorBrowsable(EditorBrowsableState.Never)]
    public ref _AVRational GetPinnableReference() => ref _0;
    #pragma warning restore CS9084
    public Span<_AVRational> AsSpan() { fixed(void* ptr = &_0) return new Span<_AVRational>(ptr, 2); }
    public ReadOnlySpan<_AVRational> AsReadOnlySpan() { fixed(void* ptr = &_0) return new ReadOnlySpan<_AVRational>(ptr, 2); }
    public static implicit operator Span<_AVRational>(in _AVRational_array2 array) => new Span<_AVRational>(Unsafe.AsPointer(ref Unsafe.AsRef(in array)), 2);
    public static implicit operator ReadOnlySpan<_AVRational>(in _AVRational_array2 array) => new ReadOnlySpan<_AVRational>(Unsafe.AsPointer(ref Unsafe.AsRef(in array)), 2);
    private static void CheckIndex(int index)
    {
        if ((uint)index >= 2) throw new ArgumentOutOfRangeException();
    }
    private static void CheckIndex(uint index)
    {
        if (index >= 2) throw new ArgumentOutOfRangeException();
    }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct double_array2 : IFixedArray<double>
{
    public static readonly int Size = 2;
    public readonly int Length => 2;
    fixed double _[2];
    
    public ref double this[int i] => ref _[i];
    public ref double this[uint i] => ref _[(int)i];
    public double[] ToArray()
    {
        var a = new double[2]; for (int i = 0; i < 2; i++) a[i] = _[i]; return a;
    }
    public void UpdateFrom(double[] array)
    {
        int length = Math.Min(array.Length, 2);
        for(int i = 0; i < length; i++) _[i] = array[i];
    }
    [EditorBrowsable(EditorBrowsableState.Never)]
    public ref double GetPinnableReference() => ref _[0];
    public Span<double> AsSpan() { fixed(void* ptr = _) return new Span<double>(ptr, 2); }
    public ReadOnlySpan<double> AsReadOnlySpan() { fixed(void* ptr = _) return new ReadOnlySpan<double>(ptr, 2); }
    public static implicit operator Span<double>(in double_array2 array) => new Span<double>(Unsafe.AsPointer(ref Unsafe.AsRef(in array)), 2);
    public static implicit operator ReadOnlySpan<double>(in double_array2 array) => new ReadOnlySpan<double>(Unsafe.AsPointer(ref Unsafe.AsRef(in array)), 2);
    private static void CheckIndex(int index)
    {
        if ((uint)index >= 2) throw new ArgumentOutOfRangeException();
    }
    private static void CheckIndex(uint index)
    {
        if (index >= 2) throw new ArgumentOutOfRangeException();
    }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct short_array2 : IFixedArray<short>
{
    public static readonly int Size = 2;
    public readonly int Length => 2;
    fixed short _[2];
    
    public ref short this[int i] => ref _[i];
    public ref short this[uint i] => ref _[(int)i];
    public short[] ToArray()
    {
        var a = new short[2]; for (int i = 0; i < 2; i++) a[i] = _[i]; return a;
    }
    public void UpdateFrom(short[] array)
    {
        int length = Math.Min(array.Length, 2);
        for(int i = 0; i < length; i++) _[i] = array[i];
    }
    [EditorBrowsable(EditorBrowsableState.Never)]
    public ref short GetPinnableReference() => ref _[0];
    public Span<short> AsSpan() { fixed(void* ptr = _) return new Span<short>(ptr, 2); }
    public ReadOnlySpan<short> AsReadOnlySpan() { fixed(void* ptr = _) return new ReadOnlySpan<short>(ptr, 2); }
    public static implicit operator Span<short>(in short_array2 array) => new Span<short>(Unsafe.AsPointer(ref Unsafe.AsRef(in array)), 2);
    public static implicit operator ReadOnlySpan<short>(in short_array2 array) => new ReadOnlySpan<short>(Unsafe.AsPointer(ref Unsafe.AsRef(in array)), 2);
    private static void CheckIndex(int index)
    {
        if ((uint)index >= 2) throw new ArgumentOutOfRangeException();
    }
    private static void CheckIndex(uint index)
    {
        if (index >= 2) throw new ArgumentOutOfRangeException();
    }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct void_ptrArray2 : IFixedPtrArray
{
    public static readonly int Size = 2;
    public readonly int Length => 2;
    #pragma warning disable CS9084
    void* _0,_1;
    
    public void* this[int i] 
    {
        readonly get { CheckIndex(i); fixed(void* ptr = &_0) return *((void**)ptr + i); }
        set { CheckIndex(i); fixed(void* ptr = &_0) *((void**)ptr + i) = value; }
    }
    public void* this[uint i] 
    {
        readonly get { CheckIndex(i); fixed(void* ptr = &_0) return *((void**)ptr + i); }
        set { CheckIndex(i); fixed(void* ptr = &_0) *((void**)ptr + i) = value; }
    }
    public readonly void*[] ToArray()
    {
        var a = new void*[2];
        for (int i = 0; i < 2; i++) a[i] = this[i];
        return a;
    }
    public void UpdateFrom(void*[] array)
    {
        int length = Math.Min(array.Length, Length);
        fixed(void* ptr = &_0) for(int i = 0; i < length; i++) *((void**)ptr + i) = array[i];
    }
    [EditorBrowsable(EditorBrowsableState.Never)]
    public ref void* GetPinnableReference() => ref _0;
    public Span<IntPtr> AsSpan() { fixed(void* ptr = &_0) return new Span<IntPtr>(ptr, 2); }
    public ReadOnlySpan<IntPtr> AsReadOnlySpan() { fixed(void* ptr = &_0) return new ReadOnlySpan<IntPtr>(ptr, 2); }
    #pragma warning restore CS9084
    public static implicit operator Span<IntPtr>(in void_ptrArray2 array) => new Span<IntPtr>(Unsafe.AsPointer(ref Unsafe.AsRef(in array)), 2);
    public static implicit operator ReadOnlySpan<IntPtr>(in void_ptrArray2 array) => new ReadOnlySpan<IntPtr>(Unsafe.AsPointer(ref Unsafe.AsRef(in array)), 2);
    private static void CheckIndex(int index)
    {
        if ((uint)index >= 2) throw new ArgumentOutOfRangeException();
    }
    private static void CheckIndex(uint index)
    {
        if (index >= 2) throw new ArgumentOutOfRangeException();
    }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct _AVHDRPlusColorTransformParams_array3 : IFixedArray<_AVHDRPlusColorTransformParams>
{
    public static readonly int Size = 3;
    public readonly int Length => 3;
    #pragma warning disable CS9084
    _AVHDRPlusColorTransformParams _0,_1,_2;
    
    public ref _AVHDRPlusColorTransformParams this[int i] 
    {
        get { CheckIndex(i); return ref Unsafe.Add(ref _0, i); }
    }
    public ref _AVHDRPlusColorTransformParams this[uint i] 
    {
        get {  CheckIndex(i); return ref Unsafe.Add(ref _0, i); }
    }
    public _AVHDRPlusColorTransformParams[] ToArray()
    {
        var a = new _AVHDRPlusColorTransformParams[3];
        for (int i = 0; i < 3; i++) a[i] = this[i];
        return a;
    }
    public void UpdateFrom(_AVHDRPlusColorTransformParams[] array)
    {
        int length = Math.Min(array.Length, Length);
        for(int i = 0; i < length; i++) this[i] = array[i];
    }
    [EditorBrowsable(EditorBrowsableState.Never)]
    public ref _AVHDRPlusColorTransformParams GetPinnableReference() => ref _0;
    #pragma warning restore CS9084
    public Span<_AVHDRPlusColorTransformParams> AsSpan() { fixed(void* ptr = &_0) return new Span<_AVHDRPlusColorTransformParams>(ptr, 3); }
    public ReadOnlySpan<_AVHDRPlusColorTransformParams> AsReadOnlySpan() { fixed(void* ptr = &_0) return new ReadOnlySpan<_AVHDRPlusColorTransformParams>(ptr, 3); }
    public static implicit operator Span<_AVHDRPlusColorTransformParams>(in _AVHDRPlusColorTransformParams_array3 array) => new Span<_AVHDRPlusColorTransformParams>(Unsafe.AsPointer(ref Unsafe.AsRef(in array)), 3);
    public static implicit operator ReadOnlySpan<_AVHDRPlusColorTransformParams>(in _AVHDRPlusColorTransformParams_array3 array) => new ReadOnlySpan<_AVHDRPlusColorTransformParams>(Unsafe.AsPointer(ref Unsafe.AsRef(in array)), 3);
    private static void CheckIndex(int index)
    {
        if ((uint)index >= 3) throw new ArgumentOutOfRangeException();
    }
    private static void CheckIndex(uint index)
    {
        if (index >= 3) throw new ArgumentOutOfRangeException();
    }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct _AVRational_array3 : IFixedArray<_AVRational>
{
    public static readonly int Size = 3;
    public readonly int Length => 3;
    #pragma warning disable CS9084
    _AVRational _0,_1,_2;
    
    public ref _AVRational this[int i] 
    {
        get { CheckIndex(i); return ref Unsafe.Add(ref _0, i); }
    }
    public ref _AVRational this[uint i] 
    {
        get {  CheckIndex(i); return ref Unsafe.Add(ref _0, i); }
    }
    public _AVRational[] ToArray()
    {
        var a = new _AVRational[3];
        for (int i = 0; i < 3; i++) a[i] = this[i];
        return a;
    }
    public void UpdateFrom(_AVRational[] array)
    {
        int length = Math.Min(array.Length, Length);
        for(int i = 0; i < length; i++) this[i] = array[i];
    }
    [EditorBrowsable(EditorBrowsableState.Never)]
    public ref _AVRational GetPinnableReference() => ref _0;
    #pragma warning restore CS9084
    public Span<_AVRational> AsSpan() { fixed(void* ptr = &_0) return new Span<_AVRational>(ptr, 3); }
    public ReadOnlySpan<_AVRational> AsReadOnlySpan() { fixed(void* ptr = &_0) return new ReadOnlySpan<_AVRational>(ptr, 3); }
    public static implicit operator Span<_AVRational>(in _AVRational_array3 array) => new Span<_AVRational>(Unsafe.AsPointer(ref Unsafe.AsRef(in array)), 3);
    public static implicit operator ReadOnlySpan<_AVRational>(in _AVRational_array3 array) => new ReadOnlySpan<_AVRational>(Unsafe.AsPointer(ref Unsafe.AsRef(in array)), 3);
    private static void CheckIndex(int index)
    {
        if ((uint)index >= 3) throw new ArgumentOutOfRangeException();
    }
    private static void CheckIndex(uint index)
    {
        if (index >= 3) throw new ArgumentOutOfRangeException();
    }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct _AVRational_array3x2 : IFixedArray<_AVRational_array2>
{
    public static readonly int Size = 3;
    public readonly int Length => 3;
    #pragma warning disable CS9084
    _AVRational_array2 _0,_1,_2;
    
    public ref _AVRational_array2 this[int i] 
    {
        get { CheckIndex(i); return ref Unsafe.Add(ref _0, i); }
    }
    public ref _AVRational_array2 this[uint i] 
    {
        get {  CheckIndex(i); return ref Unsafe.Add(ref _0, i); }
    }
    public _AVRational_array2[] ToArray()
    {
        var a = new _AVRational_array2[3];
        for (int i = 0; i < 3; i++) a[i] = this[i];
        return a;
    }
    public void UpdateFrom(_AVRational_array2[] array)
    {
        int length = Math.Min(array.Length, Length);
        for(int i = 0; i < length; i++) this[i] = array[i];
    }
    [EditorBrowsable(EditorBrowsableState.Never)]
    public ref _AVRational_array2 GetPinnableReference() => ref _0;
    #pragma warning restore CS9084
    public Span<_AVRational_array2> AsSpan() { fixed(void* ptr = &_0) return new Span<_AVRational_array2>(ptr, 3); }
    public ReadOnlySpan<_AVRational_array2> AsReadOnlySpan() { fixed(void* ptr = &_0) return new ReadOnlySpan<_AVRational_array2>(ptr, 3); }
    public static implicit operator Span<_AVRational_array2>(in _AVRational_array3x2 array) => new Span<_AVRational_array2>(Unsafe.AsPointer(ref Unsafe.AsRef(in array)), 3);
    public static implicit operator ReadOnlySpan<_AVRational_array2>(in _AVRational_array3x2 array) => new ReadOnlySpan<_AVRational_array2>(Unsafe.AsPointer(ref Unsafe.AsRef(in array)), 3);
    private static void CheckIndex(int index)
    {
        if ((uint)index >= 3) throw new ArgumentOutOfRangeException();
    }
    private static void CheckIndex(uint index)
    {
        if (index >= 3) throw new ArgumentOutOfRangeException();
    }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct short_array3x2 : IFixedArray<short_array2>
{
    public static readonly int Size = 3;
    public readonly int Length => 3;
    #pragma warning disable CS9084
    short_array2 _0,_1,_2;
    
    public ref short_array2 this[int i] 
    {
        get { CheckIndex(i); return ref Unsafe.Add(ref _0, i); }
    }
    public ref short_array2 this[uint i] 
    {
        get {  CheckIndex(i); return ref Unsafe.Add(ref _0, i); }
    }
    public short_array2[] ToArray()
    {
        var a = new short_array2[3];
        for (int i = 0; i < 3; i++) a[i] = this[i];
        return a;
    }
    public void UpdateFrom(short_array2[] array)
    {
        int length = Math.Min(array.Length, Length);
        for(int i = 0; i < length; i++) this[i] = array[i];
    }
    [EditorBrowsable(EditorBrowsableState.Never)]
    public ref short_array2 GetPinnableReference() => ref _0;
    #pragma warning restore CS9084
    public Span<short_array2> AsSpan() { fixed(void* ptr = &_0) return new Span<short_array2>(ptr, 3); }
    public ReadOnlySpan<short_array2> AsReadOnlySpan() { fixed(void* ptr = &_0) return new ReadOnlySpan<short_array2>(ptr, 3); }
    public static implicit operator Span<short_array2>(in short_array3x2 array) => new Span<short_array2>(Unsafe.AsPointer(ref Unsafe.AsRef(in array)), 3);
    public static implicit operator ReadOnlySpan<short_array2>(in short_array3x2 array) => new ReadOnlySpan<short_array2>(Unsafe.AsPointer(ref Unsafe.AsRef(in array)), 3);
    private static void CheckIndex(int index)
    {
        if ((uint)index >= 3) throw new ArgumentOutOfRangeException();
    }
    private static void CheckIndex(uint index)
    {
        if (index >= 3) throw new ArgumentOutOfRangeException();
    }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct _AVComponentDescriptor_array4 : IFixedArray<_AVComponentDescriptor>
{
    public static readonly int Size = 4;
    public readonly int Length => 4;
    #pragma warning disable CS9084
    _AVComponentDescriptor _0,_1,_2,_3;
    
    public ref _AVComponentDescriptor this[int i] 
    {
        get { CheckIndex(i); return ref Unsafe.Add(ref _0, i); }
    }
    public ref _AVComponentDescriptor this[uint i] 
    {
        get {  CheckIndex(i); return ref Unsafe.Add(ref _0, i); }
    }
    public _AVComponentDescriptor[] ToArray()
    {
        var a = new _AVComponentDescriptor[4];
        for (int i = 0; i < 4; i++) a[i] = this[i];
        return a;
    }
    public void UpdateFrom(_AVComponentDescriptor[] array)
    {
        int length = Math.Min(array.Length, Length);
        for(int i = 0; i < length; i++) this[i] = array[i];
    }
    [EditorBrowsable(EditorBrowsableState.Never)]
    public ref _AVComponentDescriptor GetPinnableReference() => ref _0;
    #pragma warning restore CS9084
    public Span<_AVComponentDescriptor> AsSpan() { fixed(void* ptr = &_0) return new Span<_AVComponentDescriptor>(ptr, 4); }
    public ReadOnlySpan<_AVComponentDescriptor> AsReadOnlySpan() { fixed(void* ptr = &_0) return new ReadOnlySpan<_AVComponentDescriptor>(ptr, 4); }
    public static implicit operator Span<_AVComponentDescriptor>(in _AVComponentDescriptor_array4 array) => new Span<_AVComponentDescriptor>(Unsafe.AsPointer(ref Unsafe.AsRef(in array)), 4);
    public static implicit operator ReadOnlySpan<_AVComponentDescriptor>(in _AVComponentDescriptor_array4 array) => new ReadOnlySpan<_AVComponentDescriptor>(Unsafe.AsPointer(ref Unsafe.AsRef(in array)), 4);
    private static void CheckIndex(int index)
    {
        if ((uint)index >= 4) throw new ArgumentOutOfRangeException();
    }
    private static void CheckIndex(uint index)
    {
        if (index >= 4) throw new ArgumentOutOfRangeException();
    }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct byte_ptrArray4 : IFixedPtrArray<byte>
{
    public static readonly int Size = 4;
    public readonly int Length => 4;
    #pragma warning disable CS9084
    
     void* IFixedPtrArray.this[int i] 
    {
        readonly get { CheckIndex(i); fixed(void* ptr = &_0) return *((void**)ptr + i); }
        set { CheckIndex(i); fixed(void* ptr = &_0) *((void**)ptr + i) = value; }
    }
     void* IFixedPtrArray.this[uint i] 
    {
        readonly get { CheckIndex(i); fixed(void* ptr = &_0) return *((void**)ptr + i); }
        set { CheckIndex(i); fixed(void* ptr = &_0) *((void**)ptr + i) = value; }
    }
     readonly void*[] IFixedPtrArray.ToArray()
    {
        var a = new void*[4];
        for (int i = 0; i < 4; i++) a[i] = this[i];
        return a;
    }
     void IFixedPtrArray.UpdateFrom(void*[] array)
    {
        int length = Math.Min(array.Length, Length);
        fixed(void* ptr = &_0) for(int i = 0; i < length; i++) *((void**)ptr + i) = array[i];
    }
    [EditorBrowsable(EditorBrowsableState.Never)]
    ref void* IFixedPtrArray.GetPinnableReference() => throw new InvalidOperationException("This method should not be called with boxed type.");
    public Span<IntPtr> AsSpan() { fixed(void* ptr = &_0) return new Span<IntPtr>(ptr, 4); }
    public ReadOnlySpan<IntPtr> AsReadOnlySpan() { fixed(void* ptr = &_0) return new ReadOnlySpan<IntPtr>(ptr, 4); }
    #pragma warning restore CS9084
    #pragma warning disable CS9084
    byte* _0,_1,_2,_3;
    
    public byte* this[int i] 
    {
        readonly get { CheckIndex(i); fixed(byte** ptr = &_0) return *(ptr + i); }
        set { CheckIndex(i); fixed(byte** ptr = &_0) *(ptr + i) = value; }
    }
    public byte* this[uint i] 
    {
        readonly get { CheckIndex(i); fixed(byte** ptr = &_0) return *(ptr + i); }
        set { CheckIndex(i); fixed(byte** ptr = &_0) *(ptr + i) = value; }
    }
    public readonly byte*[] ToArray()
    {
        var a = new byte*[4];
        for (int i = 0; i < 4; i++) a[i] = this[i];
        return a;
    }
    public void UpdateFrom(byte*[] array)
    {
        int length = Math.Min(array.Length, Length);
        for(int i = 0; i < length; i++) this[i] = array[i];
    }
    public ref byte* GetPinnableReference() => ref _0;
    #pragma warning restore CS9084
    public static implicit operator Span<IntPtr>(in byte_ptrArray4 array) => new Span<IntPtr>(Unsafe.AsPointer(ref Unsafe.AsRef(in array)), 4);
    public static implicit operator ReadOnlySpan<IntPtr>(in byte_ptrArray4 array) => new ReadOnlySpan<IntPtr>(Unsafe.AsPointer(ref Unsafe.AsRef(in array)), 4);
    private static void CheckIndex(int index)
    {
        if ((uint)index >= 4) throw new ArgumentOutOfRangeException();
    }
    private static void CheckIndex(uint index)
    {
        if (index >= 4) throw new ArgumentOutOfRangeException();
    }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct byte_array4 : IFixedArray<byte>
{
    public static readonly int Size = 4;
    public readonly int Length => 4;
    fixed byte _[4];
    
    public ref byte this[int i] => ref _[i];
    public ref byte this[uint i] => ref _[(int)i];
    public byte[] ToArray()
    {
        var a = new byte[4]; for (int i = 0; i < 4; i++) a[i] = _[i]; return a;
    }
    public void UpdateFrom(byte[] array)
    {
        int length = Math.Min(array.Length, 4);
        for(int i = 0; i < length; i++) _[i] = array[i];
    }
    [EditorBrowsable(EditorBrowsableState.Never)]
    public ref byte GetPinnableReference() => ref _[0];
    public Span<byte> AsSpan() { fixed(void* ptr = _) return new Span<byte>(ptr, 4); }
    public ReadOnlySpan<byte> AsReadOnlySpan() { fixed(void* ptr = _) return new ReadOnlySpan<byte>(ptr, 4); }
    public static implicit operator Span<byte>(in byte_array4 array) => new Span<byte>(Unsafe.AsPointer(ref Unsafe.AsRef(in array)), 4);
    public static implicit operator ReadOnlySpan<byte>(in byte_array4 array) => new ReadOnlySpan<byte>(Unsafe.AsPointer(ref Unsafe.AsRef(in array)), 4);
    private static void CheckIndex(int index)
    {
        if ((uint)index >= 4) throw new ArgumentOutOfRangeException();
    }
    private static void CheckIndex(uint index)
    {
        if (index >= 4) throw new ArgumentOutOfRangeException();
    }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct byte_array4x6 : IFixedArray<byte_array6>
{
    public static readonly int Size = 4;
    public readonly int Length => 4;
    #pragma warning disable CS9084
    byte_array6 _0,_1,_2,_3;
    
    public ref byte_array6 this[int i] 
    {
        get { CheckIndex(i); return ref Unsafe.Add(ref _0, i); }
    }
    public ref byte_array6 this[uint i] 
    {
        get {  CheckIndex(i); return ref Unsafe.Add(ref _0, i); }
    }
    public byte_array6[] ToArray()
    {
        var a = new byte_array6[4];
        for (int i = 0; i < 4; i++) a[i] = this[i];
        return a;
    }
    public void UpdateFrom(byte_array6[] array)
    {
        int length = Math.Min(array.Length, Length);
        for(int i = 0; i < length; i++) this[i] = array[i];
    }
    [EditorBrowsable(EditorBrowsableState.Never)]
    public ref byte_array6 GetPinnableReference() => ref _0;
    #pragma warning restore CS9084
    public Span<byte_array6> AsSpan() { fixed(void* ptr = &_0) return new Span<byte_array6>(ptr, 4); }
    public ReadOnlySpan<byte_array6> AsReadOnlySpan() { fixed(void* ptr = &_0) return new ReadOnlySpan<byte_array6>(ptr, 4); }
    public static implicit operator Span<byte_array6>(in byte_array4x6 array) => new Span<byte_array6>(Unsafe.AsPointer(ref Unsafe.AsRef(in array)), 4);
    public static implicit operator ReadOnlySpan<byte_array6>(in byte_array4x6 array) => new ReadOnlySpan<byte_array6>(Unsafe.AsPointer(ref Unsafe.AsRef(in array)), 4);
    private static void CheckIndex(int index)
    {
        if ((uint)index >= 4) throw new ArgumentOutOfRangeException();
    }
    private static void CheckIndex(uint index)
    {
        if (index >= 4) throw new ArgumentOutOfRangeException();
    }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct int_array4 : IFixedArray<int>
{
    public static readonly int Size = 4;
    public readonly int Length => 4;
    fixed int _[4];
    
    public ref int this[int i] => ref _[i];
    public ref int this[uint i] => ref _[(int)i];
    public int[] ToArray()
    {
        var a = new int[4]; for (int i = 0; i < 4; i++) a[i] = _[i]; return a;
    }
    public void UpdateFrom(int[] array)
    {
        int length = Math.Min(array.Length, 4);
        for(int i = 0; i < length; i++) _[i] = array[i];
    }
    [EditorBrowsable(EditorBrowsableState.Never)]
    public ref int GetPinnableReference() => ref _[0];
    public Span<int> AsSpan() { fixed(void* ptr = _) return new Span<int>(ptr, 4); }
    public ReadOnlySpan<int> AsReadOnlySpan() { fixed(void* ptr = _) return new ReadOnlySpan<int>(ptr, 4); }
    public static implicit operator Span<int>(in int_array4 array) => new Span<int>(Unsafe.AsPointer(ref Unsafe.AsRef(in array)), 4);
    public static implicit operator ReadOnlySpan<int>(in int_array4 array) => new ReadOnlySpan<int>(Unsafe.AsPointer(ref Unsafe.AsRef(in array)), 4);
    private static void CheckIndex(int index)
    {
        if ((uint)index >= 4) throw new ArgumentOutOfRangeException();
    }
    private static void CheckIndex(uint index)
    {
        if (index >= 4) throw new ArgumentOutOfRangeException();
    }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct long_array4 : IFixedArray<long>
{
    public static readonly int Size = 4;
    public readonly int Length => 4;
    fixed long _[4];
    
    public ref long this[int i] => ref _[i];
    public ref long this[uint i] => ref _[(int)i];
    public long[] ToArray()
    {
        var a = new long[4]; for (int i = 0; i < 4; i++) a[i] = _[i]; return a;
    }
    public void UpdateFrom(long[] array)
    {
        int length = Math.Min(array.Length, 4);
        for(int i = 0; i < length; i++) _[i] = array[i];
    }
    [EditorBrowsable(EditorBrowsableState.Never)]
    public ref long GetPinnableReference() => ref _[0];
    public Span<long> AsSpan() { fixed(void* ptr = _) return new Span<long>(ptr, 4); }
    public ReadOnlySpan<long> AsReadOnlySpan() { fixed(void* ptr = _) return new ReadOnlySpan<long>(ptr, 4); }
    public static implicit operator Span<long>(in long_array4 array) => new Span<long>(Unsafe.AsPointer(ref Unsafe.AsRef(in array)), 4);
    public static implicit operator ReadOnlySpan<long>(in long_array4 array) => new ReadOnlySpan<long>(Unsafe.AsPointer(ref Unsafe.AsRef(in array)), 4);
    private static void CheckIndex(int index)
    {
        if ((uint)index >= 4) throw new ArgumentOutOfRangeException();
    }
    private static void CheckIndex(uint index)
    {
        if (index >= 4) throw new ArgumentOutOfRangeException();
    }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct uint_array4 : IFixedArray<uint>
{
    public static readonly int Size = 4;
    public readonly int Length => 4;
    fixed uint _[4];
    
    public ref uint this[int i] => ref _[i];
    public ref uint this[uint i] => ref _[(int)i];
    public uint[] ToArray()
    {
        var a = new uint[4]; for (int i = 0; i < 4; i++) a[i] = _[i]; return a;
    }
    public void UpdateFrom(uint[] array)
    {
        int length = Math.Min(array.Length, 4);
        for(int i = 0; i < length; i++) _[i] = array[i];
    }
    [EditorBrowsable(EditorBrowsableState.Never)]
    public ref uint GetPinnableReference() => ref _[0];
    public Span<uint> AsSpan() { fixed(void* ptr = _) return new Span<uint>(ptr, 4); }
    public ReadOnlySpan<uint> AsReadOnlySpan() { fixed(void* ptr = _) return new ReadOnlySpan<uint>(ptr, 4); }
    public static implicit operator Span<uint>(in uint_array4 array) => new Span<uint>(Unsafe.AsPointer(ref Unsafe.AsRef(in array)), 4);
    public static implicit operator ReadOnlySpan<uint>(in uint_array4 array) => new ReadOnlySpan<uint>(Unsafe.AsPointer(ref Unsafe.AsRef(in array)), 4);
    private static void CheckIndex(int index)
    {
        if ((uint)index >= 4) throw new ArgumentOutOfRangeException();
    }
    private static void CheckIndex(uint index)
    {
        if (index >= 4) throw new ArgumentOutOfRangeException();
    }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct ulong_array4 : IFixedArray<ulong>
{
    public static readonly int Size = 4;
    public readonly int Length => 4;
    fixed ulong _[4];
    
    public ref ulong this[int i] => ref _[i];
    public ref ulong this[uint i] => ref _[(int)i];
    public ulong[] ToArray()
    {
        var a = new ulong[4]; for (int i = 0; i < 4; i++) a[i] = _[i]; return a;
    }
    public void UpdateFrom(ulong[] array)
    {
        int length = Math.Min(array.Length, 4);
        for(int i = 0; i < length; i++) _[i] = array[i];
    }
    [EditorBrowsable(EditorBrowsableState.Never)]
    public ref ulong GetPinnableReference() => ref _[0];
    public Span<ulong> AsSpan() { fixed(void* ptr = _) return new Span<ulong>(ptr, 4); }
    public ReadOnlySpan<ulong> AsReadOnlySpan() { fixed(void* ptr = _) return new ReadOnlySpan<ulong>(ptr, 4); }
    public static implicit operator Span<ulong>(in ulong_array4 array) => new Span<ulong>(Unsafe.AsPointer(ref Unsafe.AsRef(in array)), 4);
    public static implicit operator ReadOnlySpan<ulong>(in ulong_array4 array) => new ReadOnlySpan<ulong>(Unsafe.AsPointer(ref Unsafe.AsRef(in array)), 4);
    private static void CheckIndex(int index)
    {
        if ((uint)index >= 4) throw new ArgumentOutOfRangeException();
    }
    private static void CheckIndex(uint index)
    {
        if (index >= 4) throw new ArgumentOutOfRangeException();
    }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct ushort_array4 : IFixedArray<ushort>
{
    public static readonly int Size = 4;
    public readonly int Length => 4;
    fixed ushort _[4];
    
    public ref ushort this[int i] => ref _[i];
    public ref ushort this[uint i] => ref _[(int)i];
    public ushort[] ToArray()
    {
        var a = new ushort[4]; for (int i = 0; i < 4; i++) a[i] = _[i]; return a;
    }
    public void UpdateFrom(ushort[] array)
    {
        int length = Math.Min(array.Length, 4);
        for(int i = 0; i < length; i++) _[i] = array[i];
    }
    [EditorBrowsable(EditorBrowsableState.Never)]
    public ref ushort GetPinnableReference() => ref _[0];
    public Span<ushort> AsSpan() { fixed(void* ptr = _) return new Span<ushort>(ptr, 4); }
    public ReadOnlySpan<ushort> AsReadOnlySpan() { fixed(void* ptr = _) return new ReadOnlySpan<ushort>(ptr, 4); }
    public static implicit operator Span<ushort>(in ushort_array4 array) => new Span<ushort>(Unsafe.AsPointer(ref Unsafe.AsRef(in array)), 4);
    public static implicit operator ReadOnlySpan<ushort>(in ushort_array4 array) => new ReadOnlySpan<ushort>(Unsafe.AsPointer(ref Unsafe.AsRef(in array)), 4);
    private static void CheckIndex(int index)
    {
        if ((uint)index >= 4) throw new ArgumentOutOfRangeException();
    }
    private static void CheckIndex(uint index)
    {
        if (index >= 4) throw new ArgumentOutOfRangeException();
    }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct ushort_array4x32 : IFixedArray<ushort_array32>
{
    public static readonly int Size = 4;
    public readonly int Length => 4;
    #pragma warning disable CS9084
    ushort_array32 _0,_1,_2,_3;
    
    public ref ushort_array32 this[int i] 
    {
        get { CheckIndex(i); return ref Unsafe.Add(ref _0, i); }
    }
    public ref ushort_array32 this[uint i] 
    {
        get {  CheckIndex(i); return ref Unsafe.Add(ref _0, i); }
    }
    public ushort_array32[] ToArray()
    {
        var a = new ushort_array32[4];
        for (int i = 0; i < 4; i++) a[i] = this[i];
        return a;
    }
    public void UpdateFrom(ushort_array32[] array)
    {
        int length = Math.Min(array.Length, Length);
        for(int i = 0; i < length; i++) this[i] = array[i];
    }
    [EditorBrowsable(EditorBrowsableState.Never)]
    public ref ushort_array32 GetPinnableReference() => ref _0;
    #pragma warning restore CS9084
    public Span<ushort_array32> AsSpan() { fixed(void* ptr = &_0) return new Span<ushort_array32>(ptr, 4); }
    public ReadOnlySpan<ushort_array32> AsReadOnlySpan() { fixed(void* ptr = &_0) return new ReadOnlySpan<ushort_array32>(ptr, 4); }
    public static implicit operator Span<ushort_array32>(in ushort_array4x32 array) => new Span<ushort_array32>(Unsafe.AsPointer(ref Unsafe.AsRef(in array)), 4);
    public static implicit operator ReadOnlySpan<ushort_array32>(in ushort_array4x32 array) => new ReadOnlySpan<ushort_array32>(Unsafe.AsPointer(ref Unsafe.AsRef(in array)), 4);
    private static void CheckIndex(int index)
    {
        if ((uint)index >= 4) throw new ArgumentOutOfRangeException();
    }
    private static void CheckIndex(uint index)
    {
        if (index >= 4) throw new ArgumentOutOfRangeException();
    }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct ushort_array4x6 : IFixedArray<ushort_array6>
{
    public static readonly int Size = 4;
    public readonly int Length => 4;
    #pragma warning disable CS9084
    ushort_array6 _0,_1,_2,_3;
    
    public ref ushort_array6 this[int i] 
    {
        get { CheckIndex(i); return ref Unsafe.Add(ref _0, i); }
    }
    public ref ushort_array6 this[uint i] 
    {
        get {  CheckIndex(i); return ref Unsafe.Add(ref _0, i); }
    }
    public ushort_array6[] ToArray()
    {
        var a = new ushort_array6[4];
        for (int i = 0; i < 4; i++) a[i] = this[i];
        return a;
    }
    public void UpdateFrom(ushort_array6[] array)
    {
        int length = Math.Min(array.Length, Length);
        for(int i = 0; i < length; i++) this[i] = array[i];
    }
    [EditorBrowsable(EditorBrowsableState.Never)]
    public ref ushort_array6 GetPinnableReference() => ref _0;
    #pragma warning restore CS9084
    public Span<ushort_array6> AsSpan() { fixed(void* ptr = &_0) return new Span<ushort_array6>(ptr, 4); }
    public ReadOnlySpan<ushort_array6> AsReadOnlySpan() { fixed(void* ptr = &_0) return new ReadOnlySpan<ushort_array6>(ptr, 4); }
    public static implicit operator Span<ushort_array6>(in ushort_array4x6 array) => new Span<ushort_array6>(Unsafe.AsPointer(ref Unsafe.AsRef(in array)), 4);
    public static implicit operator ReadOnlySpan<ushort_array6>(in ushort_array4x6 array) => new ReadOnlySpan<ushort_array6>(Unsafe.AsPointer(ref Unsafe.AsRef(in array)), 4);
    private static void CheckIndex(int index)
    {
        if ((uint)index >= 4) throw new ArgumentOutOfRangeException();
    }
    private static void CheckIndex(uint index)
    {
        if (index >= 4) throw new ArgumentOutOfRangeException();
    }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct byte_array6 : IFixedArray<byte>
{
    public static readonly int Size = 6;
    public readonly int Length => 6;
    fixed byte _[6];
    
    public ref byte this[int i] => ref _[i];
    public ref byte this[uint i] => ref _[(int)i];
    public byte[] ToArray()
    {
        var a = new byte[6]; for (int i = 0; i < 6; i++) a[i] = _[i]; return a;
    }
    public void UpdateFrom(byte[] array)
    {
        int length = Math.Min(array.Length, 6);
        for(int i = 0; i < length; i++) _[i] = array[i];
    }
    [EditorBrowsable(EditorBrowsableState.Never)]
    public ref byte GetPinnableReference() => ref _[0];
    public Span<byte> AsSpan() { fixed(void* ptr = _) return new Span<byte>(ptr, 6); }
    public ReadOnlySpan<byte> AsReadOnlySpan() { fixed(void* ptr = _) return new ReadOnlySpan<byte>(ptr, 6); }
    public static implicit operator Span<byte>(in byte_array6 array) => new Span<byte>(Unsafe.AsPointer(ref Unsafe.AsRef(in array)), 6);
    public static implicit operator ReadOnlySpan<byte>(in byte_array6 array) => new ReadOnlySpan<byte>(Unsafe.AsPointer(ref Unsafe.AsRef(in array)), 6);
    private static void CheckIndex(int index)
    {
        if ((uint)index >= 6) throw new ArgumentOutOfRangeException();
    }
    private static void CheckIndex(uint index)
    {
        if (index >= 6) throw new ArgumentOutOfRangeException();
    }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct ushort_array6 : IFixedArray<ushort>
{
    public static readonly int Size = 6;
    public readonly int Length => 6;
    fixed ushort _[6];
    
    public ref ushort this[int i] => ref _[i];
    public ref ushort this[uint i] => ref _[(int)i];
    public ushort[] ToArray()
    {
        var a = new ushort[6]; for (int i = 0; i < 6; i++) a[i] = _[i]; return a;
    }
    public void UpdateFrom(ushort[] array)
    {
        int length = Math.Min(array.Length, 6);
        for(int i = 0; i < length; i++) _[i] = array[i];
    }
    [EditorBrowsable(EditorBrowsableState.Never)]
    public ref ushort GetPinnableReference() => ref _[0];
    public Span<ushort> AsSpan() { fixed(void* ptr = _) return new Span<ushort>(ptr, 6); }
    public ReadOnlySpan<ushort> AsReadOnlySpan() { fixed(void* ptr = _) return new ReadOnlySpan<ushort>(ptr, 6); }
    public static implicit operator Span<ushort>(in ushort_array6 array) => new Span<ushort>(Unsafe.AsPointer(ref Unsafe.AsRef(in array)), 6);
    public static implicit operator ReadOnlySpan<ushort>(in ushort_array6 array) => new ReadOnlySpan<ushort>(Unsafe.AsPointer(ref Unsafe.AsRef(in array)), 6);
    private static void CheckIndex(int index)
    {
        if ((uint)index >= 6) throw new ArgumentOutOfRangeException();
    }
    private static void CheckIndex(uint index)
    {
        if (index >= 6) throw new ArgumentOutOfRangeException();
    }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct _AVCodecID_array7 : IFixedArray<_AVCodecID>
{
    public static readonly int Size = 7;
    public readonly int Length => 7;
    #pragma warning disable CS9084
    _AVCodecID _0,_1,_2,_3,_4,_5,_6;
    
    public ref _AVCodecID this[int i] 
    {
        get { CheckIndex(i); return ref Unsafe.Add(ref _0, i); }
    }
    public ref _AVCodecID this[uint i] 
    {
        get {  CheckIndex(i); return ref Unsafe.Add(ref _0, i); }
    }
    public _AVCodecID[] ToArray()
    {
        var a = new _AVCodecID[7];
        for (int i = 0; i < 7; i++) a[i] = this[i];
        return a;
    }
    public void UpdateFrom(_AVCodecID[] array)
    {
        int length = Math.Min(array.Length, Length);
        for(int i = 0; i < length; i++) this[i] = array[i];
    }
    [EditorBrowsable(EditorBrowsableState.Never)]
    public ref _AVCodecID GetPinnableReference() => ref _0;
    #pragma warning restore CS9084
    public Span<_AVCodecID> AsSpan() { fixed(void* ptr = &_0) return new Span<_AVCodecID>(ptr, 7); }
    public ReadOnlySpan<_AVCodecID> AsReadOnlySpan() { fixed(void* ptr = &_0) return new ReadOnlySpan<_AVCodecID>(ptr, 7); }
    public static implicit operator Span<_AVCodecID>(in _AVCodecID_array7 array) => new Span<_AVCodecID>(Unsafe.AsPointer(ref Unsafe.AsRef(in array)), 7);
    public static implicit operator ReadOnlySpan<_AVCodecID>(in _AVCodecID_array7 array) => new ReadOnlySpan<_AVCodecID>(Unsafe.AsPointer(ref Unsafe.AsRef(in array)), 7);
    private static void CheckIndex(int index)
    {
        if ((uint)index >= 7) throw new ArgumentOutOfRangeException();
    }
    private static void CheckIndex(uint index)
    {
        if (index >= 7) throw new ArgumentOutOfRangeException();
    }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct __cl_mem_ptrArray8 : IFixedPtrArray<__cl_mem>
{
    public static readonly int Size = 8;
    public readonly int Length => 8;
    #pragma warning disable CS9084
    
     void* IFixedPtrArray.this[int i] 
    {
        readonly get { CheckIndex(i); fixed(void* ptr = &_0) return *((void**)ptr + i); }
        set { CheckIndex(i); fixed(void* ptr = &_0) *((void**)ptr + i) = value; }
    }
     void* IFixedPtrArray.this[uint i] 
    {
        readonly get { CheckIndex(i); fixed(void* ptr = &_0) return *((void**)ptr + i); }
        set { CheckIndex(i); fixed(void* ptr = &_0) *((void**)ptr + i) = value; }
    }
     readonly void*[] IFixedPtrArray.ToArray()
    {
        var a = new void*[8];
        for (int i = 0; i < 8; i++) a[i] = this[i];
        return a;
    }
     void IFixedPtrArray.UpdateFrom(void*[] array)
    {
        int length = Math.Min(array.Length, Length);
        fixed(void* ptr = &_0) for(int i = 0; i < length; i++) *((void**)ptr + i) = array[i];
    }
    [EditorBrowsable(EditorBrowsableState.Never)]
    ref void* IFixedPtrArray.GetPinnableReference() => throw new InvalidOperationException("This method should not be called with boxed type.");
    public Span<IntPtr> AsSpan() { fixed(void* ptr = &_0) return new Span<IntPtr>(ptr, 8); }
    public ReadOnlySpan<IntPtr> AsReadOnlySpan() { fixed(void* ptr = &_0) return new ReadOnlySpan<IntPtr>(ptr, 8); }
    #pragma warning restore CS9084
    #pragma warning disable CS9084
    __cl_mem* _0,_1,_2,_3,_4,_5,_6,_7;
    
    public __cl_mem* this[int i] 
    {
        readonly get { CheckIndex(i); fixed(__cl_mem** ptr = &_0) return *(ptr + i); }
        set { CheckIndex(i); fixed(__cl_mem** ptr = &_0) *(ptr + i) = value; }
    }
    public __cl_mem* this[uint i] 
    {
        readonly get { CheckIndex(i); fixed(__cl_mem** ptr = &_0) return *(ptr + i); }
        set { CheckIndex(i); fixed(__cl_mem** ptr = &_0) *(ptr + i) = value; }
    }
    public readonly __cl_mem*[] ToArray()
    {
        var a = new __cl_mem*[8];
        for (int i = 0; i < 8; i++) a[i] = this[i];
        return a;
    }
    public void UpdateFrom(__cl_mem*[] array)
    {
        int length = Math.Min(array.Length, Length);
        for(int i = 0; i < length; i++) this[i] = array[i];
    }
    public ref __cl_mem* GetPinnableReference() => ref _0;
    #pragma warning restore CS9084
    public static implicit operator Span<IntPtr>(in __cl_mem_ptrArray8 array) => new Span<IntPtr>(Unsafe.AsPointer(ref Unsafe.AsRef(in array)), 8);
    public static implicit operator ReadOnlySpan<IntPtr>(in __cl_mem_ptrArray8 array) => new ReadOnlySpan<IntPtr>(Unsafe.AsPointer(ref Unsafe.AsRef(in array)), 8);
    private static void CheckIndex(int index)
    {
        if ((uint)index >= 8) throw new ArgumentOutOfRangeException();
    }
    private static void CheckIndex(uint index)
    {
        if (index >= 8) throw new ArgumentOutOfRangeException();
    }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct _AVBufferRef_ptrArray8 : IFixedPtrArray<_AVBufferRef>
{
    public static readonly int Size = 8;
    public readonly int Length => 8;
    #pragma warning disable CS9084
    
     void* IFixedPtrArray.this[int i] 
    {
        readonly get { CheckIndex(i); fixed(void* ptr = &_0) return *((void**)ptr + i); }
        set { CheckIndex(i); fixed(void* ptr = &_0) *((void**)ptr + i) = value; }
    }
     void* IFixedPtrArray.this[uint i] 
    {
        readonly get { CheckIndex(i); fixed(void* ptr = &_0) return *((void**)ptr + i); }
        set { CheckIndex(i); fixed(void* ptr = &_0) *((void**)ptr + i) = value; }
    }
     readonly void*[] IFixedPtrArray.ToArray()
    {
        var a = new void*[8];
        for (int i = 0; i < 8; i++) a[i] = this[i];
        return a;
    }
     void IFixedPtrArray.UpdateFrom(void*[] array)
    {
        int length = Math.Min(array.Length, Length);
        fixed(void* ptr = &_0) for(int i = 0; i < length; i++) *((void**)ptr + i) = array[i];
    }
    [EditorBrowsable(EditorBrowsableState.Never)]
    ref void* IFixedPtrArray.GetPinnableReference() => throw new InvalidOperationException("This method should not be called with boxed type.");
    public Span<IntPtr> AsSpan() { fixed(void* ptr = &_0) return new Span<IntPtr>(ptr, 8); }
    public ReadOnlySpan<IntPtr> AsReadOnlySpan() { fixed(void* ptr = &_0) return new ReadOnlySpan<IntPtr>(ptr, 8); }
    #pragma warning restore CS9084
    #pragma warning disable CS9084
    _AVBufferRef* _0,_1,_2,_3,_4,_5,_6,_7;
    
    public _AVBufferRef* this[int i] 
    {
        readonly get { CheckIndex(i); fixed(_AVBufferRef** ptr = &_0) return *(ptr + i); }
        set { CheckIndex(i); fixed(_AVBufferRef** ptr = &_0) *(ptr + i) = value; }
    }
    public _AVBufferRef* this[uint i] 
    {
        readonly get { CheckIndex(i); fixed(_AVBufferRef** ptr = &_0) return *(ptr + i); }
        set { CheckIndex(i); fixed(_AVBufferRef** ptr = &_0) *(ptr + i) = value; }
    }
    public readonly _AVBufferRef*[] ToArray()
    {
        var a = new _AVBufferRef*[8];
        for (int i = 0; i < 8; i++) a[i] = this[i];
        return a;
    }
    public void UpdateFrom(_AVBufferRef*[] array)
    {
        int length = Math.Min(array.Length, Length);
        for(int i = 0; i < length; i++) this[i] = array[i];
    }
    public ref _AVBufferRef* GetPinnableReference() => ref _0;
    #pragma warning restore CS9084
    public static implicit operator Span<IntPtr>(in _AVBufferRef_ptrArray8 array) => new Span<IntPtr>(Unsafe.AsPointer(ref Unsafe.AsRef(in array)), 8);
    public static implicit operator ReadOnlySpan<IntPtr>(in _AVBufferRef_ptrArray8 array) => new ReadOnlySpan<IntPtr>(Unsafe.AsPointer(ref Unsafe.AsRef(in array)), 8);
    private static void CheckIndex(int index)
    {
        if ((uint)index >= 8) throw new ArgumentOutOfRangeException();
    }
    private static void CheckIndex(uint index)
    {
        if (index >= 8) throw new ArgumentOutOfRangeException();
    }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct _VkDeviceMemory_T_ptrArray8 : IFixedPtrArray<_VkDeviceMemory_T>
{
    public static readonly int Size = 8;
    public readonly int Length => 8;
    #pragma warning disable CS9084
    
     void* IFixedPtrArray.this[int i] 
    {
        readonly get { CheckIndex(i); fixed(void* ptr = &_0) return *((void**)ptr + i); }
        set { CheckIndex(i); fixed(void* ptr = &_0) *((void**)ptr + i) = value; }
    }
     void* IFixedPtrArray.this[uint i] 
    {
        readonly get { CheckIndex(i); fixed(void* ptr = &_0) return *((void**)ptr + i); }
        set { CheckIndex(i); fixed(void* ptr = &_0) *((void**)ptr + i) = value; }
    }
     readonly void*[] IFixedPtrArray.ToArray()
    {
        var a = new void*[8];
        for (int i = 0; i < 8; i++) a[i] = this[i];
        return a;
    }
     void IFixedPtrArray.UpdateFrom(void*[] array)
    {
        int length = Math.Min(array.Length, Length);
        fixed(void* ptr = &_0) for(int i = 0; i < length; i++) *((void**)ptr + i) = array[i];
    }
    [EditorBrowsable(EditorBrowsableState.Never)]
    ref void* IFixedPtrArray.GetPinnableReference() => throw new InvalidOperationException("This method should not be called with boxed type.");
    public Span<IntPtr> AsSpan() { fixed(void* ptr = &_0) return new Span<IntPtr>(ptr, 8); }
    public ReadOnlySpan<IntPtr> AsReadOnlySpan() { fixed(void* ptr = &_0) return new ReadOnlySpan<IntPtr>(ptr, 8); }
    #pragma warning restore CS9084
    #pragma warning disable CS9084
    _VkDeviceMemory_T* _0,_1,_2,_3,_4,_5,_6,_7;
    
    public _VkDeviceMemory_T* this[int i] 
    {
        readonly get { CheckIndex(i); fixed(_VkDeviceMemory_T** ptr = &_0) return *(ptr + i); }
        set { CheckIndex(i); fixed(_VkDeviceMemory_T** ptr = &_0) *(ptr + i) = value; }
    }
    public _VkDeviceMemory_T* this[uint i] 
    {
        readonly get { CheckIndex(i); fixed(_VkDeviceMemory_T** ptr = &_0) return *(ptr + i); }
        set { CheckIndex(i); fixed(_VkDeviceMemory_T** ptr = &_0) *(ptr + i) = value; }
    }
    public readonly _VkDeviceMemory_T*[] ToArray()
    {
        var a = new _VkDeviceMemory_T*[8];
        for (int i = 0; i < 8; i++) a[i] = this[i];
        return a;
    }
    public void UpdateFrom(_VkDeviceMemory_T*[] array)
    {
        int length = Math.Min(array.Length, Length);
        for(int i = 0; i < length; i++) this[i] = array[i];
    }
    public ref _VkDeviceMemory_T* GetPinnableReference() => ref _0;
    #pragma warning restore CS9084
    public static implicit operator Span<IntPtr>(in _VkDeviceMemory_T_ptrArray8 array) => new Span<IntPtr>(Unsafe.AsPointer(ref Unsafe.AsRef(in array)), 8);
    public static implicit operator ReadOnlySpan<IntPtr>(in _VkDeviceMemory_T_ptrArray8 array) => new ReadOnlySpan<IntPtr>(Unsafe.AsPointer(ref Unsafe.AsRef(in array)), 8);
    private static void CheckIndex(int index)
    {
        if ((uint)index >= 8) throw new ArgumentOutOfRangeException();
    }
    private static void CheckIndex(uint index)
    {
        if (index >= 8) throw new ArgumentOutOfRangeException();
    }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct _VkFormat_array8 : IFixedArray<_VkFormat>
{
    public static readonly int Size = 8;
    public readonly int Length => 8;
    #pragma warning disable CS9084
    _VkFormat _0,_1,_2,_3,_4,_5,_6,_7;
    
    public ref _VkFormat this[int i] 
    {
        get { CheckIndex(i); return ref Unsafe.Add(ref _0, i); }
    }
    public ref _VkFormat this[uint i] 
    {
        get {  CheckIndex(i); return ref Unsafe.Add(ref _0, i); }
    }
    public _VkFormat[] ToArray()
    {
        var a = new _VkFormat[8];
        for (int i = 0; i < 8; i++) a[i] = this[i];
        return a;
    }
    public void UpdateFrom(_VkFormat[] array)
    {
        int length = Math.Min(array.Length, Length);
        for(int i = 0; i < length; i++) this[i] = array[i];
    }
    [EditorBrowsable(EditorBrowsableState.Never)]
    public ref _VkFormat GetPinnableReference() => ref _0;
    #pragma warning restore CS9084
    public Span<_VkFormat> AsSpan() { fixed(void* ptr = &_0) return new Span<_VkFormat>(ptr, 8); }
    public ReadOnlySpan<_VkFormat> AsReadOnlySpan() { fixed(void* ptr = &_0) return new ReadOnlySpan<_VkFormat>(ptr, 8); }
    public static implicit operator Span<_VkFormat>(in _VkFormat_array8 array) => new Span<_VkFormat>(Unsafe.AsPointer(ref Unsafe.AsRef(in array)), 8);
    public static implicit operator ReadOnlySpan<_VkFormat>(in _VkFormat_array8 array) => new ReadOnlySpan<_VkFormat>(Unsafe.AsPointer(ref Unsafe.AsRef(in array)), 8);
    private static void CheckIndex(int index)
    {
        if ((uint)index >= 8) throw new ArgumentOutOfRangeException();
    }
    private static void CheckIndex(uint index)
    {
        if (index >= 8) throw new ArgumentOutOfRangeException();
    }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct _VkImage_T_ptrArray8 : IFixedPtrArray<_VkImage_T>
{
    public static readonly int Size = 8;
    public readonly int Length => 8;
    #pragma warning disable CS9084
    
     void* IFixedPtrArray.this[int i] 
    {
        readonly get { CheckIndex(i); fixed(void* ptr = &_0) return *((void**)ptr + i); }
        set { CheckIndex(i); fixed(void* ptr = &_0) *((void**)ptr + i) = value; }
    }
     void* IFixedPtrArray.this[uint i] 
    {
        readonly get { CheckIndex(i); fixed(void* ptr = &_0) return *((void**)ptr + i); }
        set { CheckIndex(i); fixed(void* ptr = &_0) *((void**)ptr + i) = value; }
    }
     readonly void*[] IFixedPtrArray.ToArray()
    {
        var a = new void*[8];
        for (int i = 0; i < 8; i++) a[i] = this[i];
        return a;
    }
     void IFixedPtrArray.UpdateFrom(void*[] array)
    {
        int length = Math.Min(array.Length, Length);
        fixed(void* ptr = &_0) for(int i = 0; i < length; i++) *((void**)ptr + i) = array[i];
    }
    [EditorBrowsable(EditorBrowsableState.Never)]
    ref void* IFixedPtrArray.GetPinnableReference() => throw new InvalidOperationException("This method should not be called with boxed type.");
    public Span<IntPtr> AsSpan() { fixed(void* ptr = &_0) return new Span<IntPtr>(ptr, 8); }
    public ReadOnlySpan<IntPtr> AsReadOnlySpan() { fixed(void* ptr = &_0) return new ReadOnlySpan<IntPtr>(ptr, 8); }
    #pragma warning restore CS9084
    #pragma warning disable CS9084
    _VkImage_T* _0,_1,_2,_3,_4,_5,_6,_7;
    
    public _VkImage_T* this[int i] 
    {
        readonly get { CheckIndex(i); fixed(_VkImage_T** ptr = &_0) return *(ptr + i); }
        set { CheckIndex(i); fixed(_VkImage_T** ptr = &_0) *(ptr + i) = value; }
    }
    public _VkImage_T* this[uint i] 
    {
        readonly get { CheckIndex(i); fixed(_VkImage_T** ptr = &_0) return *(ptr + i); }
        set { CheckIndex(i); fixed(_VkImage_T** ptr = &_0) *(ptr + i) = value; }
    }
    public readonly _VkImage_T*[] ToArray()
    {
        var a = new _VkImage_T*[8];
        for (int i = 0; i < 8; i++) a[i] = this[i];
        return a;
    }
    public void UpdateFrom(_VkImage_T*[] array)
    {
        int length = Math.Min(array.Length, Length);
        for(int i = 0; i < length; i++) this[i] = array[i];
    }
    public ref _VkImage_T* GetPinnableReference() => ref _0;
    #pragma warning restore CS9084
    public static implicit operator Span<IntPtr>(in _VkImage_T_ptrArray8 array) => new Span<IntPtr>(Unsafe.AsPointer(ref Unsafe.AsRef(in array)), 8);
    public static implicit operator ReadOnlySpan<IntPtr>(in _VkImage_T_ptrArray8 array) => new ReadOnlySpan<IntPtr>(Unsafe.AsPointer(ref Unsafe.AsRef(in array)), 8);
    private static void CheckIndex(int index)
    {
        if ((uint)index >= 8) throw new ArgumentOutOfRangeException();
    }
    private static void CheckIndex(uint index)
    {
        if (index >= 8) throw new ArgumentOutOfRangeException();
    }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct _VkImageLayout_array8 : IFixedArray<_VkImageLayout>
{
    public static readonly int Size = 8;
    public readonly int Length => 8;
    #pragma warning disable CS9084
    _VkImageLayout _0,_1,_2,_3,_4,_5,_6,_7;
    
    public ref _VkImageLayout this[int i] 
    {
        get { CheckIndex(i); return ref Unsafe.Add(ref _0, i); }
    }
    public ref _VkImageLayout this[uint i] 
    {
        get {  CheckIndex(i); return ref Unsafe.Add(ref _0, i); }
    }
    public _VkImageLayout[] ToArray()
    {
        var a = new _VkImageLayout[8];
        for (int i = 0; i < 8; i++) a[i] = this[i];
        return a;
    }
    public void UpdateFrom(_VkImageLayout[] array)
    {
        int length = Math.Min(array.Length, Length);
        for(int i = 0; i < length; i++) this[i] = array[i];
    }
    [EditorBrowsable(EditorBrowsableState.Never)]
    public ref _VkImageLayout GetPinnableReference() => ref _0;
    #pragma warning restore CS9084
    public Span<_VkImageLayout> AsSpan() { fixed(void* ptr = &_0) return new Span<_VkImageLayout>(ptr, 8); }
    public ReadOnlySpan<_VkImageLayout> AsReadOnlySpan() { fixed(void* ptr = &_0) return new ReadOnlySpan<_VkImageLayout>(ptr, 8); }
    public static implicit operator Span<_VkImageLayout>(in _VkImageLayout_array8 array) => new Span<_VkImageLayout>(Unsafe.AsPointer(ref Unsafe.AsRef(in array)), 8);
    public static implicit operator ReadOnlySpan<_VkImageLayout>(in _VkImageLayout_array8 array) => new ReadOnlySpan<_VkImageLayout>(Unsafe.AsPointer(ref Unsafe.AsRef(in array)), 8);
    private static void CheckIndex(int index)
    {
        if ((uint)index >= 8) throw new ArgumentOutOfRangeException();
    }
    private static void CheckIndex(uint index)
    {
        if (index >= 8) throw new ArgumentOutOfRangeException();
    }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct _VkSemaphore_T_ptrArray8 : IFixedPtrArray<_VkSemaphore_T>
{
    public static readonly int Size = 8;
    public readonly int Length => 8;
    #pragma warning disable CS9084
    
     void* IFixedPtrArray.this[int i] 
    {
        readonly get { CheckIndex(i); fixed(void* ptr = &_0) return *((void**)ptr + i); }
        set { CheckIndex(i); fixed(void* ptr = &_0) *((void**)ptr + i) = value; }
    }
     void* IFixedPtrArray.this[uint i] 
    {
        readonly get { CheckIndex(i); fixed(void* ptr = &_0) return *((void**)ptr + i); }
        set { CheckIndex(i); fixed(void* ptr = &_0) *((void**)ptr + i) = value; }
    }
     readonly void*[] IFixedPtrArray.ToArray()
    {
        var a = new void*[8];
        for (int i = 0; i < 8; i++) a[i] = this[i];
        return a;
    }
     void IFixedPtrArray.UpdateFrom(void*[] array)
    {
        int length = Math.Min(array.Length, Length);
        fixed(void* ptr = &_0) for(int i = 0; i < length; i++) *((void**)ptr + i) = array[i];
    }
    [EditorBrowsable(EditorBrowsableState.Never)]
    ref void* IFixedPtrArray.GetPinnableReference() => throw new InvalidOperationException("This method should not be called with boxed type.");
    public Span<IntPtr> AsSpan() { fixed(void* ptr = &_0) return new Span<IntPtr>(ptr, 8); }
    public ReadOnlySpan<IntPtr> AsReadOnlySpan() { fixed(void* ptr = &_0) return new ReadOnlySpan<IntPtr>(ptr, 8); }
    #pragma warning restore CS9084
    #pragma warning disable CS9084
    _VkSemaphore_T* _0,_1,_2,_3,_4,_5,_6,_7;
    
    public _VkSemaphore_T* this[int i] 
    {
        readonly get { CheckIndex(i); fixed(_VkSemaphore_T** ptr = &_0) return *(ptr + i); }
        set { CheckIndex(i); fixed(_VkSemaphore_T** ptr = &_0) *(ptr + i) = value; }
    }
    public _VkSemaphore_T* this[uint i] 
    {
        readonly get { CheckIndex(i); fixed(_VkSemaphore_T** ptr = &_0) return *(ptr + i); }
        set { CheckIndex(i); fixed(_VkSemaphore_T** ptr = &_0) *(ptr + i) = value; }
    }
    public readonly _VkSemaphore_T*[] ToArray()
    {
        var a = new _VkSemaphore_T*[8];
        for (int i = 0; i < 8; i++) a[i] = this[i];
        return a;
    }
    public void UpdateFrom(_VkSemaphore_T*[] array)
    {
        int length = Math.Min(array.Length, Length);
        for(int i = 0; i < length; i++) this[i] = array[i];
    }
    public ref _VkSemaphore_T* GetPinnableReference() => ref _0;
    #pragma warning restore CS9084
    public static implicit operator Span<IntPtr>(in _VkSemaphore_T_ptrArray8 array) => new Span<IntPtr>(Unsafe.AsPointer(ref Unsafe.AsRef(in array)), 8);
    public static implicit operator ReadOnlySpan<IntPtr>(in _VkSemaphore_T_ptrArray8 array) => new ReadOnlySpan<IntPtr>(Unsafe.AsPointer(ref Unsafe.AsRef(in array)), 8);
    private static void CheckIndex(int index)
    {
        if ((uint)index >= 8) throw new ArgumentOutOfRangeException();
    }
    private static void CheckIndex(uint index)
    {
        if (index >= 8) throw new ArgumentOutOfRangeException();
    }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct byte_ptrArray8 : IFixedPtrArray<byte>
{
    public static readonly int Size = 8;
    public readonly int Length => 8;
    #pragma warning disable CS9084
    
     void* IFixedPtrArray.this[int i] 
    {
        readonly get { CheckIndex(i); fixed(void* ptr = &_0) return *((void**)ptr + i); }
        set { CheckIndex(i); fixed(void* ptr = &_0) *((void**)ptr + i) = value; }
    }
     void* IFixedPtrArray.this[uint i] 
    {
        readonly get { CheckIndex(i); fixed(void* ptr = &_0) return *((void**)ptr + i); }
        set { CheckIndex(i); fixed(void* ptr = &_0) *((void**)ptr + i) = value; }
    }
     readonly void*[] IFixedPtrArray.ToArray()
    {
        var a = new void*[8];
        for (int i = 0; i < 8; i++) a[i] = this[i];
        return a;
    }
     void IFixedPtrArray.UpdateFrom(void*[] array)
    {
        int length = Math.Min(array.Length, Length);
        fixed(void* ptr = &_0) for(int i = 0; i < length; i++) *((void**)ptr + i) = array[i];
    }
    [EditorBrowsable(EditorBrowsableState.Never)]
    ref void* IFixedPtrArray.GetPinnableReference() => throw new InvalidOperationException("This method should not be called with boxed type.");
    public Span<IntPtr> AsSpan() { fixed(void* ptr = &_0) return new Span<IntPtr>(ptr, 8); }
    public ReadOnlySpan<IntPtr> AsReadOnlySpan() { fixed(void* ptr = &_0) return new ReadOnlySpan<IntPtr>(ptr, 8); }
    #pragma warning restore CS9084
    #pragma warning disable CS9084
    byte* _0,_1,_2,_3,_4,_5,_6,_7;
    
    public byte* this[int i] 
    {
        readonly get { CheckIndex(i); fixed(byte** ptr = &_0) return *(ptr + i); }
        set { CheckIndex(i); fixed(byte** ptr = &_0) *(ptr + i) = value; }
    }
    public byte* this[uint i] 
    {
        readonly get { CheckIndex(i); fixed(byte** ptr = &_0) return *(ptr + i); }
        set { CheckIndex(i); fixed(byte** ptr = &_0) *(ptr + i) = value; }
    }
    public readonly byte*[] ToArray()
    {
        var a = new byte*[8];
        for (int i = 0; i < 8; i++) a[i] = this[i];
        return a;
    }
    public void UpdateFrom(byte*[] array)
    {
        int length = Math.Min(array.Length, Length);
        for(int i = 0; i < length; i++) this[i] = array[i];
    }
    public ref byte* GetPinnableReference() => ref _0;
    #pragma warning restore CS9084
    public static implicit operator Span<IntPtr>(in byte_ptrArray8 array) => new Span<IntPtr>(Unsafe.AsPointer(ref Unsafe.AsRef(in array)), 8);
    public static implicit operator ReadOnlySpan<IntPtr>(in byte_ptrArray8 array) => new ReadOnlySpan<IntPtr>(Unsafe.AsPointer(ref Unsafe.AsRef(in array)), 8);
    private static void CheckIndex(int index)
    {
        if ((uint)index >= 8) throw new ArgumentOutOfRangeException();
    }
    private static void CheckIndex(uint index)
    {
        if (index >= 8) throw new ArgumentOutOfRangeException();
    }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct byte_array8 : IFixedArray<byte>
{
    public static readonly int Size = 8;
    public readonly int Length => 8;
    fixed byte _[8];
    
    public ref byte this[int i] => ref _[i];
    public ref byte this[uint i] => ref _[(int)i];
    public byte[] ToArray()
    {
        var a = new byte[8]; for (int i = 0; i < 8; i++) a[i] = _[i]; return a;
    }
    public void UpdateFrom(byte[] array)
    {
        int length = Math.Min(array.Length, 8);
        for(int i = 0; i < length; i++) _[i] = array[i];
    }
    [EditorBrowsable(EditorBrowsableState.Never)]
    public ref byte GetPinnableReference() => ref _[0];
    public Span<byte> AsSpan() { fixed(void* ptr = _) return new Span<byte>(ptr, 8); }
    public ReadOnlySpan<byte> AsReadOnlySpan() { fixed(void* ptr = _) return new ReadOnlySpan<byte>(ptr, 8); }
    public static implicit operator Span<byte>(in byte_array8 array) => new Span<byte>(Unsafe.AsPointer(ref Unsafe.AsRef(in array)), 8);
    public static implicit operator ReadOnlySpan<byte>(in byte_array8 array) => new ReadOnlySpan<byte>(Unsafe.AsPointer(ref Unsafe.AsRef(in array)), 8);
    private static void CheckIndex(int index)
    {
        if ((uint)index >= 8) throw new ArgumentOutOfRangeException();
    }
    private static void CheckIndex(uint index)
    {
        if (index >= 8) throw new ArgumentOutOfRangeException();
    }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct int_array8 : IFixedArray<int>
{
    public static readonly int Size = 8;
    public readonly int Length => 8;
    fixed int _[8];
    
    public ref int this[int i] => ref _[i];
    public ref int this[uint i] => ref _[(int)i];
    public int[] ToArray()
    {
        var a = new int[8]; for (int i = 0; i < 8; i++) a[i] = _[i]; return a;
    }
    public void UpdateFrom(int[] array)
    {
        int length = Math.Min(array.Length, 8);
        for(int i = 0; i < length; i++) _[i] = array[i];
    }
    [EditorBrowsable(EditorBrowsableState.Never)]
    public ref int GetPinnableReference() => ref _[0];
    public Span<int> AsSpan() { fixed(void* ptr = _) return new Span<int>(ptr, 8); }
    public ReadOnlySpan<int> AsReadOnlySpan() { fixed(void* ptr = _) return new ReadOnlySpan<int>(ptr, 8); }
    public static implicit operator Span<int>(in int_array8 array) => new Span<int>(Unsafe.AsPointer(ref Unsafe.AsRef(in array)), 8);
    public static implicit operator ReadOnlySpan<int>(in int_array8 array) => new ReadOnlySpan<int>(Unsafe.AsPointer(ref Unsafe.AsRef(in array)), 8);
    private static void CheckIndex(int index)
    {
        if ((uint)index >= 8) throw new ArgumentOutOfRangeException();
    }
    private static void CheckIndex(uint index)
    {
        if (index >= 8) throw new ArgumentOutOfRangeException();
    }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct long_array8 : IFixedArray<long>
{
    public static readonly int Size = 8;
    public readonly int Length => 8;
    fixed long _[8];
    
    public ref long this[int i] => ref _[i];
    public ref long this[uint i] => ref _[(int)i];
    public long[] ToArray()
    {
        var a = new long[8]; for (int i = 0; i < 8; i++) a[i] = _[i]; return a;
    }
    public void UpdateFrom(long[] array)
    {
        int length = Math.Min(array.Length, 8);
        for(int i = 0; i < length; i++) _[i] = array[i];
    }
    [EditorBrowsable(EditorBrowsableState.Never)]
    public ref long GetPinnableReference() => ref _[0];
    public Span<long> AsSpan() { fixed(void* ptr = _) return new Span<long>(ptr, 8); }
    public ReadOnlySpan<long> AsReadOnlySpan() { fixed(void* ptr = _) return new ReadOnlySpan<long>(ptr, 8); }
    public static implicit operator Span<long>(in long_array8 array) => new Span<long>(Unsafe.AsPointer(ref Unsafe.AsRef(in array)), 8);
    public static implicit operator ReadOnlySpan<long>(in long_array8 array) => new ReadOnlySpan<long>(Unsafe.AsPointer(ref Unsafe.AsRef(in array)), 8);
    private static void CheckIndex(int index)
    {
        if ((uint)index >= 8) throw new ArgumentOutOfRangeException();
    }
    private static void CheckIndex(uint index)
    {
        if (index >= 8) throw new ArgumentOutOfRangeException();
    }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct uint_array8 : IFixedArray<uint>
{
    public static readonly int Size = 8;
    public readonly int Length => 8;
    fixed uint _[8];
    
    public ref uint this[int i] => ref _[i];
    public ref uint this[uint i] => ref _[(int)i];
    public uint[] ToArray()
    {
        var a = new uint[8]; for (int i = 0; i < 8; i++) a[i] = _[i]; return a;
    }
    public void UpdateFrom(uint[] array)
    {
        int length = Math.Min(array.Length, 8);
        for(int i = 0; i < length; i++) _[i] = array[i];
    }
    [EditorBrowsable(EditorBrowsableState.Never)]
    public ref uint GetPinnableReference() => ref _[0];
    public Span<uint> AsSpan() { fixed(void* ptr = _) return new Span<uint>(ptr, 8); }
    public ReadOnlySpan<uint> AsReadOnlySpan() { fixed(void* ptr = _) return new ReadOnlySpan<uint>(ptr, 8); }
    public static implicit operator Span<uint>(in uint_array8 array) => new Span<uint>(Unsafe.AsPointer(ref Unsafe.AsRef(in array)), 8);
    public static implicit operator ReadOnlySpan<uint>(in uint_array8 array) => new ReadOnlySpan<uint>(Unsafe.AsPointer(ref Unsafe.AsRef(in array)), 8);
    private static void CheckIndex(int index)
    {
        if ((uint)index >= 8) throw new ArgumentOutOfRangeException();
    }
    private static void CheckIndex(uint index)
    {
        if (index >= 8) throw new ArgumentOutOfRangeException();
    }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct ulong_array8 : IFixedArray<ulong>
{
    public static readonly int Size = 8;
    public readonly int Length => 8;
    fixed ulong _[8];
    
    public ref ulong this[int i] => ref _[i];
    public ref ulong this[uint i] => ref _[(int)i];
    public ulong[] ToArray()
    {
        var a = new ulong[8]; for (int i = 0; i < 8; i++) a[i] = _[i]; return a;
    }
    public void UpdateFrom(ulong[] array)
    {
        int length = Math.Min(array.Length, 8);
        for(int i = 0; i < length; i++) _[i] = array[i];
    }
    [EditorBrowsable(EditorBrowsableState.Never)]
    public ref ulong GetPinnableReference() => ref _[0];
    public Span<ulong> AsSpan() { fixed(void* ptr = _) return new Span<ulong>(ptr, 8); }
    public ReadOnlySpan<ulong> AsReadOnlySpan() { fixed(void* ptr = _) return new ReadOnlySpan<ulong>(ptr, 8); }
    public static implicit operator Span<ulong>(in ulong_array8 array) => new Span<ulong>(Unsafe.AsPointer(ref Unsafe.AsRef(in array)), 8);
    public static implicit operator ReadOnlySpan<ulong>(in ulong_array8 array) => new ReadOnlySpan<ulong>(Unsafe.AsPointer(ref Unsafe.AsRef(in array)), 8);
    private static void CheckIndex(int index)
    {
        if ((uint)index >= 8) throw new ArgumentOutOfRangeException();
    }
    private static void CheckIndex(uint index)
    {
        if (index >= 8) throw new ArgumentOutOfRangeException();
    }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct ushort_array8 : IFixedArray<ushort>
{
    public static readonly int Size = 8;
    public readonly int Length => 8;
    fixed ushort _[8];
    
    public ref ushort this[int i] => ref _[i];
    public ref ushort this[uint i] => ref _[(int)i];
    public ushort[] ToArray()
    {
        var a = new ushort[8]; for (int i = 0; i < 8; i++) a[i] = _[i]; return a;
    }
    public void UpdateFrom(ushort[] array)
    {
        int length = Math.Min(array.Length, 8);
        for(int i = 0; i < length; i++) _[i] = array[i];
    }
    [EditorBrowsable(EditorBrowsableState.Never)]
    public ref ushort GetPinnableReference() => ref _[0];
    public Span<ushort> AsSpan() { fixed(void* ptr = _) return new Span<ushort>(ptr, 8); }
    public ReadOnlySpan<ushort> AsReadOnlySpan() { fixed(void* ptr = _) return new ReadOnlySpan<ushort>(ptr, 8); }
    public static implicit operator Span<ushort>(in ushort_array8 array) => new Span<ushort>(Unsafe.AsPointer(ref Unsafe.AsRef(in array)), 8);
    public static implicit operator ReadOnlySpan<ushort>(in ushort_array8 array) => new ReadOnlySpan<ushort>(Unsafe.AsPointer(ref Unsafe.AsRef(in array)), 8);
    private static void CheckIndex(int index)
    {
        if ((uint)index >= 8) throw new ArgumentOutOfRangeException();
    }
    private static void CheckIndex(uint index)
    {
        if (index >= 8) throw new ArgumentOutOfRangeException();
    }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct void_ptrArray8 : IFixedPtrArray
{
    public static readonly int Size = 8;
    public readonly int Length => 8;
    #pragma warning disable CS9084
    void* _0,_1,_2,_3,_4,_5,_6,_7;
    
    public void* this[int i] 
    {
        readonly get { CheckIndex(i); fixed(void* ptr = &_0) return *((void**)ptr + i); }
        set { CheckIndex(i); fixed(void* ptr = &_0) *((void**)ptr + i) = value; }
    }
    public void* this[uint i] 
    {
        readonly get { CheckIndex(i); fixed(void* ptr = &_0) return *((void**)ptr + i); }
        set { CheckIndex(i); fixed(void* ptr = &_0) *((void**)ptr + i) = value; }
    }
    public readonly void*[] ToArray()
    {
        var a = new void*[8];
        for (int i = 0; i < 8; i++) a[i] = this[i];
        return a;
    }
    public void UpdateFrom(void*[] array)
    {
        int length = Math.Min(array.Length, Length);
        fixed(void* ptr = &_0) for(int i = 0; i < length; i++) *((void**)ptr + i) = array[i];
    }
    [EditorBrowsable(EditorBrowsableState.Never)]
    public ref void* GetPinnableReference() => ref _0;
    public Span<IntPtr> AsSpan() { fixed(void* ptr = &_0) return new Span<IntPtr>(ptr, 8); }
    public ReadOnlySpan<IntPtr> AsReadOnlySpan() { fixed(void* ptr = &_0) return new ReadOnlySpan<IntPtr>(ptr, 8); }
    #pragma warning restore CS9084
    public static implicit operator Span<IntPtr>(in void_ptrArray8 array) => new Span<IntPtr>(Unsafe.AsPointer(ref Unsafe.AsRef(in array)), 8);
    public static implicit operator ReadOnlySpan<IntPtr>(in void_ptrArray8 array) => new ReadOnlySpan<IntPtr>(Unsafe.AsPointer(ref Unsafe.AsRef(in array)), 8);
    private static void CheckIndex(int index)
    {
        if ((uint)index >= 8) throw new ArgumentOutOfRangeException();
    }
    private static void CheckIndex(uint index)
    {
        if (index >= 8) throw new ArgumentOutOfRangeException();
    }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct int_array9 : IFixedArray<int>
{
    public static readonly int Size = 9;
    public readonly int Length => 9;
    fixed int _[9];
    
    public ref int this[int i] => ref _[i];
    public ref int this[uint i] => ref _[(int)i];
    public int[] ToArray()
    {
        var a = new int[9]; for (int i = 0; i < 9; i++) a[i] = _[i]; return a;
    }
    public void UpdateFrom(int[] array)
    {
        int length = Math.Min(array.Length, 9);
        for(int i = 0; i < length; i++) _[i] = array[i];
    }
    [EditorBrowsable(EditorBrowsableState.Never)]
    public ref int GetPinnableReference() => ref _[0];
    public Span<int> AsSpan() { fixed(void* ptr = _) return new Span<int>(ptr, 9); }
    public ReadOnlySpan<int> AsReadOnlySpan() { fixed(void* ptr = _) return new ReadOnlySpan<int>(ptr, 9); }
    public static implicit operator Span<int>(in int_array9 array) => new Span<int>(Unsafe.AsPointer(ref Unsafe.AsRef(in array)), 9);
    public static implicit operator ReadOnlySpan<int>(in int_array9 array) => new ReadOnlySpan<int>(Unsafe.AsPointer(ref Unsafe.AsRef(in array)), 9);
    private static void CheckIndex(int index)
    {
        if ((uint)index >= 9) throw new ArgumentOutOfRangeException();
    }
    private static void CheckIndex(uint index)
    {
        if (index >= 9) throw new ArgumentOutOfRangeException();
    }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct _AVHDRPlusPercentile_array15 : IFixedArray<_AVHDRPlusPercentile>
{
    public static readonly int Size = 15;
    public readonly int Length => 15;
    #pragma warning disable CS9084
    _AVHDRPlusPercentile _0,_1,_2,_3,_4,_5,_6,_7,_8,_9,_10,_11,_12,_13,_14;
    
    public ref _AVHDRPlusPercentile this[int i] 
    {
        get { CheckIndex(i); return ref Unsafe.Add(ref _0, i); }
    }
    public ref _AVHDRPlusPercentile this[uint i] 
    {
        get {  CheckIndex(i); return ref Unsafe.Add(ref _0, i); }
    }
    public _AVHDRPlusPercentile[] ToArray()
    {
        var a = new _AVHDRPlusPercentile[15];
        for (int i = 0; i < 15; i++) a[i] = this[i];
        return a;
    }
    public void UpdateFrom(_AVHDRPlusPercentile[] array)
    {
        int length = Math.Min(array.Length, Length);
        for(int i = 0; i < length; i++) this[i] = array[i];
    }
    [EditorBrowsable(EditorBrowsableState.Never)]
    public ref _AVHDRPlusPercentile GetPinnableReference() => ref _0;
    #pragma warning restore CS9084
    public Span<_AVHDRPlusPercentile> AsSpan() { fixed(void* ptr = &_0) return new Span<_AVHDRPlusPercentile>(ptr, 15); }
    public ReadOnlySpan<_AVHDRPlusPercentile> AsReadOnlySpan() { fixed(void* ptr = &_0) return new ReadOnlySpan<_AVHDRPlusPercentile>(ptr, 15); }
    public static implicit operator Span<_AVHDRPlusPercentile>(in _AVHDRPlusPercentile_array15 array) => new Span<_AVHDRPlusPercentile>(Unsafe.AsPointer(ref Unsafe.AsRef(in array)), 15);
    public static implicit operator ReadOnlySpan<_AVHDRPlusPercentile>(in _AVHDRPlusPercentile_array15 array) => new ReadOnlySpan<_AVHDRPlusPercentile>(Unsafe.AsPointer(ref Unsafe.AsRef(in array)), 15);
    private static void CheckIndex(int index)
    {
        if ((uint)index >= 15) throw new ArgumentOutOfRangeException();
    }
    private static void CheckIndex(uint index)
    {
        if (index >= 15) throw new ArgumentOutOfRangeException();
    }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct _AVRational_array15 : IFixedArray<_AVRational>
{
    public static readonly int Size = 15;
    public readonly int Length => 15;
    #pragma warning disable CS9084
    _AVRational _0,_1,_2,_3,_4,_5,_6,_7,_8,_9,_10,_11,_12,_13,_14;
    
    public ref _AVRational this[int i] 
    {
        get { CheckIndex(i); return ref Unsafe.Add(ref _0, i); }
    }
    public ref _AVRational this[uint i] 
    {
        get {  CheckIndex(i); return ref Unsafe.Add(ref _0, i); }
    }
    public _AVRational[] ToArray()
    {
        var a = new _AVRational[15];
        for (int i = 0; i < 15; i++) a[i] = this[i];
        return a;
    }
    public void UpdateFrom(_AVRational[] array)
    {
        int length = Math.Min(array.Length, Length);
        for(int i = 0; i < length; i++) this[i] = array[i];
    }
    [EditorBrowsable(EditorBrowsableState.Never)]
    public ref _AVRational GetPinnableReference() => ref _0;
    #pragma warning restore CS9084
    public Span<_AVRational> AsSpan() { fixed(void* ptr = &_0) return new Span<_AVRational>(ptr, 15); }
    public ReadOnlySpan<_AVRational> AsReadOnlySpan() { fixed(void* ptr = &_0) return new ReadOnlySpan<_AVRational>(ptr, 15); }
    public static implicit operator Span<_AVRational>(in _AVRational_array15 array) => new Span<_AVRational>(Unsafe.AsPointer(ref Unsafe.AsRef(in array)), 15);
    public static implicit operator ReadOnlySpan<_AVRational>(in _AVRational_array15 array) => new ReadOnlySpan<_AVRational>(Unsafe.AsPointer(ref Unsafe.AsRef(in array)), 15);
    private static void CheckIndex(int index)
    {
        if ((uint)index >= 15) throw new ArgumentOutOfRangeException();
    }
    private static void CheckIndex(uint index)
    {
        if (index >= 15) throw new ArgumentOutOfRangeException();
    }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct byte_array16 : IFixedArray<byte>
{
    public static readonly int Size = 16;
    public readonly int Length => 16;
    fixed byte _[16];
    
    public ref byte this[int i] => ref _[i];
    public ref byte this[uint i] => ref _[(int)i];
    public byte[] ToArray()
    {
        var a = new byte[16]; for (int i = 0; i < 16; i++) a[i] = _[i]; return a;
    }
    public void UpdateFrom(byte[] array)
    {
        int length = Math.Min(array.Length, 16);
        for(int i = 0; i < length; i++) _[i] = array[i];
    }
    [EditorBrowsable(EditorBrowsableState.Never)]
    public ref byte GetPinnableReference() => ref _[0];
    public Span<byte> AsSpan() { fixed(void* ptr = _) return new Span<byte>(ptr, 16); }
    public ReadOnlySpan<byte> AsReadOnlySpan() { fixed(void* ptr = _) return new ReadOnlySpan<byte>(ptr, 16); }
    public static implicit operator Span<byte>(in byte_array16 array) => new Span<byte>(Unsafe.AsPointer(ref Unsafe.AsRef(in array)), 16);
    public static implicit operator ReadOnlySpan<byte>(in byte_array16 array) => new ReadOnlySpan<byte>(Unsafe.AsPointer(ref Unsafe.AsRef(in array)), 16);
    private static void CheckIndex(int index)
    {
        if ((uint)index >= 16) throw new ArgumentOutOfRangeException();
    }
    private static void CheckIndex(uint index)
    {
        if (index >= 16) throw new ArgumentOutOfRangeException();
    }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct _AVRational_array25 : IFixedArray<_AVRational>
{
    public static readonly int Size = 25;
    public readonly int Length => 25;
    #pragma warning disable CS9084
    _AVRational _0,_1,_2,_3,_4,_5,_6,_7,_8,_9,_10,_11,_12,_13,_14,_15,_16,_17,_18,_19,_20,_21,_22,_23,_24;
    
    public ref _AVRational this[int i] 
    {
        get { CheckIndex(i); return ref Unsafe.Add(ref _0, i); }
    }
    public ref _AVRational this[uint i] 
    {
        get {  CheckIndex(i); return ref Unsafe.Add(ref _0, i); }
    }
    public _AVRational[] ToArray()
    {
        var a = new _AVRational[25];
        for (int i = 0; i < 25; i++) a[i] = this[i];
        return a;
    }
    public void UpdateFrom(_AVRational[] array)
    {
        int length = Math.Min(array.Length, Length);
        for(int i = 0; i < length; i++) this[i] = array[i];
    }
    [EditorBrowsable(EditorBrowsableState.Never)]
    public ref _AVRational GetPinnableReference() => ref _0;
    #pragma warning restore CS9084
    public Span<_AVRational> AsSpan() { fixed(void* ptr = &_0) return new Span<_AVRational>(ptr, 25); }
    public ReadOnlySpan<_AVRational> AsReadOnlySpan() { fixed(void* ptr = &_0) return new ReadOnlySpan<_AVRational>(ptr, 25); }
    public static implicit operator Span<_AVRational>(in _AVRational_array25 array) => new Span<_AVRational>(Unsafe.AsPointer(ref Unsafe.AsRef(in array)), 25);
    public static implicit operator ReadOnlySpan<_AVRational>(in _AVRational_array25 array) => new ReadOnlySpan<_AVRational>(Unsafe.AsPointer(ref Unsafe.AsRef(in array)), 25);
    private static void CheckIndex(int index)
    {
        if ((uint)index >= 25) throw new ArgumentOutOfRangeException();
    }
    private static void CheckIndex(uint index)
    {
        if (index >= 25) throw new ArgumentOutOfRangeException();
    }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct _AVRational_array25x25 : IFixedArray<_AVRational_array25>
{
    public static readonly int Size = 25;
    public readonly int Length => 25;
    #pragma warning disable CS9084
    _AVRational_array25 _0,_1,_2,_3,_4,_5,_6,_7,_8,_9,_10,_11,_12,_13,_14,_15,_16,_17,_18,_19,_20,_21,_22,_23,_24;
    
    public ref _AVRational_array25 this[int i] 
    {
        get { CheckIndex(i); return ref Unsafe.Add(ref _0, i); }
    }
    public ref _AVRational_array25 this[uint i] 
    {
        get {  CheckIndex(i); return ref Unsafe.Add(ref _0, i); }
    }
    public _AVRational_array25[] ToArray()
    {
        var a = new _AVRational_array25[25];
        for (int i = 0; i < 25; i++) a[i] = this[i];
        return a;
    }
    public void UpdateFrom(_AVRational_array25[] array)
    {
        int length = Math.Min(array.Length, Length);
        for(int i = 0; i < length; i++) this[i] = array[i];
    }
    [EditorBrowsable(EditorBrowsableState.Never)]
    public ref _AVRational_array25 GetPinnableReference() => ref _0;
    #pragma warning restore CS9084
    public Span<_AVRational_array25> AsSpan() { fixed(void* ptr = &_0) return new Span<_AVRational_array25>(ptr, 25); }
    public ReadOnlySpan<_AVRational_array25> AsReadOnlySpan() { fixed(void* ptr = &_0) return new ReadOnlySpan<_AVRational_array25>(ptr, 25); }
    public static implicit operator Span<_AVRational_array25>(in _AVRational_array25x25 array) => new Span<_AVRational_array25>(Unsafe.AsPointer(ref Unsafe.AsRef(in array)), 25);
    public static implicit operator ReadOnlySpan<_AVRational_array25>(in _AVRational_array25x25 array) => new ReadOnlySpan<_AVRational_array25>(Unsafe.AsPointer(ref Unsafe.AsRef(in array)), 25);
    private static void CheckIndex(int index)
    {
        if ((uint)index >= 25) throw new ArgumentOutOfRangeException();
    }
    private static void CheckIndex(uint index)
    {
        if (index >= 25) throw new ArgumentOutOfRangeException();
    }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct ushort_array32 : IFixedArray<ushort>
{
    public static readonly int Size = 32;
    public readonly int Length => 32;
    fixed ushort _[32];
    
    public ref ushort this[int i] => ref _[i];
    public ref ushort this[uint i] => ref _[(int)i];
    public ushort[] ToArray()
    {
        var a = new ushort[32]; for (int i = 0; i < 32; i++) a[i] = _[i]; return a;
    }
    public void UpdateFrom(ushort[] array)
    {
        int length = Math.Min(array.Length, 32);
        for(int i = 0; i < length; i++) _[i] = array[i];
    }
    [EditorBrowsable(EditorBrowsableState.Never)]
    public ref ushort GetPinnableReference() => ref _[0];
    public Span<ushort> AsSpan() { fixed(void* ptr = _) return new Span<ushort>(ptr, 32); }
    public ReadOnlySpan<ushort> AsReadOnlySpan() { fixed(void* ptr = _) return new ReadOnlySpan<ushort>(ptr, 32); }
    public static implicit operator Span<ushort>(in ushort_array32 array) => new Span<ushort>(Unsafe.AsPointer(ref Unsafe.AsRef(in array)), 32);
    public static implicit operator ReadOnlySpan<ushort>(in ushort_array32 array) => new ReadOnlySpan<ushort>(Unsafe.AsPointer(ref Unsafe.AsRef(in array)), 32);
    private static void CheckIndex(int index)
    {
        if ((uint)index >= 32) throw new ArgumentOutOfRangeException();
    }
    private static void CheckIndex(uint index)
    {
        if (index >= 32) throw new ArgumentOutOfRangeException();
    }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct _AVVulkanDeviceQueueFamily_array64 : IFixedArray<_AVVulkanDeviceQueueFamily>
{
    public static readonly int Size = 64;
    public readonly int Length => 64;
    #pragma warning disable CS9084
    _AVVulkanDeviceQueueFamily _0,_1,_2,_3,_4,_5,_6,_7,_8,_9,_10,_11,_12,_13,_14,_15,_16,_17,_18,_19,_20,_21,_22,_23,_24,_25,_26,_27,_28,_29,_30,_31,_32,_33,_34,_35,_36,_37,_38,_39,_40,_41,_42,_43,_44,_45,_46,_47,_48,_49,_50,_51,_52,_53,_54,_55,_56,_57,_58,_59,_60,_61,_62,_63;
    
    public ref _AVVulkanDeviceQueueFamily this[int i] 
    {
        get { CheckIndex(i); return ref Unsafe.Add(ref _0, i); }
    }
    public ref _AVVulkanDeviceQueueFamily this[uint i] 
    {
        get {  CheckIndex(i); return ref Unsafe.Add(ref _0, i); }
    }
    public _AVVulkanDeviceQueueFamily[] ToArray()
    {
        var a = new _AVVulkanDeviceQueueFamily[64];
        for (int i = 0; i < 64; i++) a[i] = this[i];
        return a;
    }
    public void UpdateFrom(_AVVulkanDeviceQueueFamily[] array)
    {
        int length = Math.Min(array.Length, Length);
        for(int i = 0; i < length; i++) this[i] = array[i];
    }
    [EditorBrowsable(EditorBrowsableState.Never)]
    public ref _AVVulkanDeviceQueueFamily GetPinnableReference() => ref _0;
    #pragma warning restore CS9084
    public Span<_AVVulkanDeviceQueueFamily> AsSpan() { fixed(void* ptr = &_0) return new Span<_AVVulkanDeviceQueueFamily>(ptr, 64); }
    public ReadOnlySpan<_AVVulkanDeviceQueueFamily> AsReadOnlySpan() { fixed(void* ptr = &_0) return new ReadOnlySpan<_AVVulkanDeviceQueueFamily>(ptr, 64); }
    public static implicit operator Span<_AVVulkanDeviceQueueFamily>(in _AVVulkanDeviceQueueFamily_array64 array) => new Span<_AVVulkanDeviceQueueFamily>(Unsafe.AsPointer(ref Unsafe.AsRef(in array)), 64);
    public static implicit operator ReadOnlySpan<_AVVulkanDeviceQueueFamily>(in _AVVulkanDeviceQueueFamily_array64 array) => new ReadOnlySpan<_AVVulkanDeviceQueueFamily>(Unsafe.AsPointer(ref Unsafe.AsRef(in array)), 64);
    private static void CheckIndex(int index)
    {
        if ((uint)index >= 64) throw new ArgumentOutOfRangeException();
    }
    private static void CheckIndex(uint index)
    {
        if (index >= 64) throw new ArgumentOutOfRangeException();
    }
}

