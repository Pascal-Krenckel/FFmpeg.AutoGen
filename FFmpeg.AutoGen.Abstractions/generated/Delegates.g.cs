using System;
using System.Runtime.InteropServices;

#if NET6_0_OR_GREATER
using CLong = System.Runtime.InteropServices.CLong;
using CULong = System.Runtime.InteropServices.CULong;
#endif

namespace FFmpeg.AutoGen.Abstractions;

[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
public unsafe delegate _AVClass* _AVClass_child_class_iterate (void** @iter);
public unsafe struct _AVClass_child_class_iterate_func
{
    public IntPtr Pointer;
    public static implicit operator _AVClass_child_class_iterate_func(_AVClass_child_class_iterate func) => new _AVClass_child_class_iterate_func { Pointer = func == null ? IntPtr.Zero : Marshal.GetFunctionPointerForDelegate(func) };
#if NET5_0_OR_GREATER
    public static explicit operator _AVClass_child_class_iterate_func(delegate* unmanaged[Cdecl]<void**, _AVClass*> func) => new _AVClass_child_class_iterate_func { Pointer = (IntPtr)func };
#endif
}

[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
public unsafe delegate void* _AVClass_child_next (void* @obj, void* @prev);
public unsafe struct _AVClass_child_next_func
{
    public IntPtr Pointer;
    public static implicit operator _AVClass_child_next_func(_AVClass_child_next func) => new _AVClass_child_next_func { Pointer = func == null ? IntPtr.Zero : Marshal.GetFunctionPointerForDelegate(func) };
#if NET5_0_OR_GREATER
    public static explicit operator _AVClass_child_next_func(delegate* unmanaged[Cdecl]<void*, void*, void*> func) => new _AVClass_child_next_func { Pointer = (IntPtr)func };
#endif
}

[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
public unsafe delegate _AVClassCategory _AVClass_get_category (void* @ctx);
public unsafe struct _AVClass_get_category_func
{
    public IntPtr Pointer;
    public static implicit operator _AVClass_get_category_func(_AVClass_get_category func) => new _AVClass_get_category_func { Pointer = func == null ? IntPtr.Zero : Marshal.GetFunctionPointerForDelegate(func) };
#if NET5_0_OR_GREATER
    public static explicit operator _AVClass_get_category_func(delegate* unmanaged[Cdecl]<void*, _AVClassCategory> func) => new _AVClass_get_category_func { Pointer = (IntPtr)func };
#endif
}

[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
public unsafe delegate byte* _AVClass_item_name (void* @ctx);
public unsafe struct _AVClass_item_name_func
{
    public IntPtr Pointer;
    public static implicit operator _AVClass_item_name_func(_AVClass_item_name func) => new _AVClass_item_name_func { Pointer = func == null ? IntPtr.Zero : Marshal.GetFunctionPointerForDelegate(func) };
#if NET5_0_OR_GREATER
    public static explicit operator _AVClass_item_name_func(delegate* unmanaged[Cdecl]<void*, byte*> func) => new _AVClass_item_name_func { Pointer = (IntPtr)func };
#endif
}

[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
public unsafe delegate int _AVClass_query_ranges (_AVOptionRanges** @p0, void* @obj,     
    #if NETSTANDARD2_1_OR_GREATER || NET
    [MarshalAs(UnmanagedType.LPUTF8Str)]
    #else
    [MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof(UTF8Marshaler))]
    #endif
    string @key, int @flags);
public unsafe struct _AVClass_query_ranges_func
{
    public IntPtr Pointer;
    public static implicit operator _AVClass_query_ranges_func(_AVClass_query_ranges func) => new _AVClass_query_ranges_func { Pointer = func == null ? IntPtr.Zero : Marshal.GetFunctionPointerForDelegate(func) };
#if NET5_0_OR_GREATER
    public static explicit operator _AVClass_query_ranges_func(delegate* unmanaged[Cdecl]<_AVOptionRanges**, void*, byte*, int, int> func) => new _AVClass_query_ranges_func { Pointer = (IntPtr)func };
#endif
}

[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
public unsafe delegate void _AVCodecContext_draw_horiz_band (_AVCodecContext* @s, _AVFrame* @src, ref int8 @offset, int @y, int @type, int @height);
public unsafe struct _AVCodecContext_draw_horiz_band_func
{
    public IntPtr Pointer;
    public static implicit operator _AVCodecContext_draw_horiz_band_func(_AVCodecContext_draw_horiz_band func) => new _AVCodecContext_draw_horiz_band_func { Pointer = func == null ? IntPtr.Zero : Marshal.GetFunctionPointerForDelegate(func) };
}

[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
public unsafe delegate int _AVCodecContext_execute (_AVCodecContext* @c, _AVCodecContext_execute_func_param_func @func, void* @arg2, int* @ret, int @count, int @size);
public unsafe struct _AVCodecContext_execute_func
{
    public IntPtr Pointer;
    public static implicit operator _AVCodecContext_execute_func(_AVCodecContext_execute func) => new _AVCodecContext_execute_func { Pointer = func == null ? IntPtr.Zero : Marshal.GetFunctionPointerForDelegate(func) };
#if NET5_0_OR_GREATER
    public static explicit operator _AVCodecContext_execute_func(delegate* unmanaged[Cdecl]<_AVCodecContext*, _AVCodecContext_execute_func_param_func, void*, int*, int, int, int> func) => new _AVCodecContext_execute_func { Pointer = (IntPtr)func };
#endif
}

[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
public unsafe delegate int _AVCodecContext_execute_func_param (_AVCodecContext* @c2, void* @arg);
public unsafe struct _AVCodecContext_execute_func_param_func
{
    public IntPtr Pointer;
    public static implicit operator _AVCodecContext_execute_func_param_func(_AVCodecContext_execute_func_param func) => new _AVCodecContext_execute_func_param_func { Pointer = func == null ? IntPtr.Zero : Marshal.GetFunctionPointerForDelegate(func) };
#if NET5_0_OR_GREATER
    public static explicit operator _AVCodecContext_execute_func_param_func(delegate* unmanaged[Cdecl]<_AVCodecContext*, void*, int> func) => new _AVCodecContext_execute_func_param_func { Pointer = (IntPtr)func };
#endif
}

[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
public unsafe delegate int _AVCodecContext_execute2 (_AVCodecContext* @c, _AVCodecContext_execute2_func_param_func @func, void* @arg2, int* @ret, int @count);
public unsafe struct _AVCodecContext_execute2_func
{
    public IntPtr Pointer;
    public static implicit operator _AVCodecContext_execute2_func(_AVCodecContext_execute2 func) => new _AVCodecContext_execute2_func { Pointer = func == null ? IntPtr.Zero : Marshal.GetFunctionPointerForDelegate(func) };
#if NET5_0_OR_GREATER
    public static explicit operator _AVCodecContext_execute2_func(delegate* unmanaged[Cdecl]<_AVCodecContext*, _AVCodecContext_execute2_func_param_func, void*, int*, int, int> func) => new _AVCodecContext_execute2_func { Pointer = (IntPtr)func };
#endif
}

[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
public unsafe delegate int _AVCodecContext_execute2_func_param (_AVCodecContext* @c2, void* @arg, int @jobnr, int @threadnr);
public unsafe struct _AVCodecContext_execute2_func_param_func
{
    public IntPtr Pointer;
    public static implicit operator _AVCodecContext_execute2_func_param_func(_AVCodecContext_execute2_func_param func) => new _AVCodecContext_execute2_func_param_func { Pointer = func == null ? IntPtr.Zero : Marshal.GetFunctionPointerForDelegate(func) };
#if NET5_0_OR_GREATER
    public static explicit operator _AVCodecContext_execute2_func_param_func(delegate* unmanaged[Cdecl]<_AVCodecContext*, void*, int, int, int> func) => new _AVCodecContext_execute2_func_param_func { Pointer = (IntPtr)func };
#endif
}

[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
public unsafe delegate int _AVCodecContext_get_buffer2 (_AVCodecContext* @s, _AVFrame* @frame, int @flags);
public unsafe struct _AVCodecContext_get_buffer2_func
{
    public IntPtr Pointer;
    public static implicit operator _AVCodecContext_get_buffer2_func(_AVCodecContext_get_buffer2 func) => new _AVCodecContext_get_buffer2_func { Pointer = func == null ? IntPtr.Zero : Marshal.GetFunctionPointerForDelegate(func) };
#if NET5_0_OR_GREATER
    public static explicit operator _AVCodecContext_get_buffer2_func(delegate* unmanaged[Cdecl]<_AVCodecContext*, _AVFrame*, int, int> func) => new _AVCodecContext_get_buffer2_func { Pointer = (IntPtr)func };
#endif
}

[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
public unsafe delegate int _AVCodecContext_get_encode_buffer (_AVCodecContext* @s, _AVPacket* @pkt, int @flags);
public unsafe struct _AVCodecContext_get_encode_buffer_func
{
    public IntPtr Pointer;
    public static implicit operator _AVCodecContext_get_encode_buffer_func(_AVCodecContext_get_encode_buffer func) => new _AVCodecContext_get_encode_buffer_func { Pointer = func == null ? IntPtr.Zero : Marshal.GetFunctionPointerForDelegate(func) };
#if NET5_0_OR_GREATER
    public static explicit operator _AVCodecContext_get_encode_buffer_func(delegate* unmanaged[Cdecl]<_AVCodecContext*, _AVPacket*, int, int> func) => new _AVCodecContext_get_encode_buffer_func { Pointer = (IntPtr)func };
#endif
}

[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
public unsafe delegate _AVPixelFormat _AVCodecContext_get_format (_AVCodecContext* @s, _AVPixelFormat* @fmt);
public unsafe struct _AVCodecContext_get_format_func
{
    public IntPtr Pointer;
    public static implicit operator _AVCodecContext_get_format_func(_AVCodecContext_get_format func) => new _AVCodecContext_get_format_func { Pointer = func == null ? IntPtr.Zero : Marshal.GetFunctionPointerForDelegate(func) };
#if NET5_0_OR_GREATER
    public static explicit operator _AVCodecContext_get_format_func(delegate* unmanaged[Cdecl]<_AVCodecContext*, _AVPixelFormat*, _AVPixelFormat> func) => new _AVCodecContext_get_format_func { Pointer = (IntPtr)func };
#endif
}

[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
public unsafe delegate void _AVD3D11VADeviceContext_lock (void* @lock_ctx);
public unsafe struct _AVD3D11VADeviceContext_lock_func
{
    public IntPtr Pointer;
    public static implicit operator _AVD3D11VADeviceContext_lock_func(_AVD3D11VADeviceContext_lock func) => new _AVD3D11VADeviceContext_lock_func { Pointer = func == null ? IntPtr.Zero : Marshal.GetFunctionPointerForDelegate(func) };
#if NET5_0_OR_GREATER
    public static explicit operator _AVD3D11VADeviceContext_lock_func(delegate* unmanaged[Cdecl]<void*, void> func) => new _AVD3D11VADeviceContext_lock_func { Pointer = (IntPtr)func };
#endif
}

[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
public unsafe delegate void _AVD3D11VADeviceContext_unlock (void* @lock_ctx);
public unsafe struct _AVD3D11VADeviceContext_unlock_func
{
    public IntPtr Pointer;
    public static implicit operator _AVD3D11VADeviceContext_unlock_func(_AVD3D11VADeviceContext_unlock func) => new _AVD3D11VADeviceContext_unlock_func { Pointer = func == null ? IntPtr.Zero : Marshal.GetFunctionPointerForDelegate(func) };
#if NET5_0_OR_GREATER
    public static explicit operator _AVD3D11VADeviceContext_unlock_func(delegate* unmanaged[Cdecl]<void*, void> func) => new _AVD3D11VADeviceContext_unlock_func { Pointer = (IntPtr)func };
#endif
}

[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
public unsafe delegate void _AVD3D12VADeviceContext_lock (void* @lock_ctx);
public unsafe struct _AVD3D12VADeviceContext_lock_func
{
    public IntPtr Pointer;
    public static implicit operator _AVD3D12VADeviceContext_lock_func(_AVD3D12VADeviceContext_lock func) => new _AVD3D12VADeviceContext_lock_func { Pointer = func == null ? IntPtr.Zero : Marshal.GetFunctionPointerForDelegate(func) };
#if NET5_0_OR_GREATER
    public static explicit operator _AVD3D12VADeviceContext_lock_func(delegate* unmanaged[Cdecl]<void*, void> func) => new _AVD3D12VADeviceContext_lock_func { Pointer = (IntPtr)func };
#endif
}

[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
public unsafe delegate void _AVD3D12VADeviceContext_unlock (void* @lock_ctx);
public unsafe struct _AVD3D12VADeviceContext_unlock_func
{
    public IntPtr Pointer;
    public static implicit operator _AVD3D12VADeviceContext_unlock_func(_AVD3D12VADeviceContext_unlock func) => new _AVD3D12VADeviceContext_unlock_func { Pointer = func == null ? IntPtr.Zero : Marshal.GetFunctionPointerForDelegate(func) };
#if NET5_0_OR_GREATER
    public static explicit operator _AVD3D12VADeviceContext_unlock_func(delegate* unmanaged[Cdecl]<void*, void> func) => new _AVD3D12VADeviceContext_unlock_func { Pointer = (IntPtr)func };
#endif
}

[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
public unsafe delegate int _AVFilterGraph_execute (_AVFilterContext* @ctx, _AVFilterGraph_execute_func_param_func @func, void* @arg, int* @ret, int @nb_jobs);
public unsafe struct _AVFilterGraph_execute_func
{
    public IntPtr Pointer;
    public static implicit operator _AVFilterGraph_execute_func(_AVFilterGraph_execute func) => new _AVFilterGraph_execute_func { Pointer = func == null ? IntPtr.Zero : Marshal.GetFunctionPointerForDelegate(func) };
#if NET5_0_OR_GREATER
    public static explicit operator _AVFilterGraph_execute_func(delegate* unmanaged[Cdecl]<_AVFilterContext*, _AVFilterGraph_execute_func_param_func, void*, int*, int, int> func) => new _AVFilterGraph_execute_func { Pointer = (IntPtr)func };
#endif
}

[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
public unsafe delegate int _AVFilterGraph_execute_func_param (_AVFilterContext* @ctx, void* @arg, int @jobnr, int @nb_jobs);
public unsafe struct _AVFilterGraph_execute_func_param_func
{
    public IntPtr Pointer;
    public static implicit operator _AVFilterGraph_execute_func_param_func(_AVFilterGraph_execute_func_param func) => new _AVFilterGraph_execute_func_param_func { Pointer = func == null ? IntPtr.Zero : Marshal.GetFunctionPointerForDelegate(func) };
#if NET5_0_OR_GREATER
    public static explicit operator _AVFilterGraph_execute_func_param_func(delegate* unmanaged[Cdecl]<_AVFilterContext*, void*, int, int, int> func) => new _AVFilterGraph_execute_func_param_func { Pointer = (IntPtr)func };
#endif
}

[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
public unsafe delegate int _AVFormatContext_control_message_cb (_AVFormatContext* @s, int @type, void* @data, ulong @data_size);
public unsafe struct _AVFormatContext_control_message_cb_func
{
    public IntPtr Pointer;
    public static implicit operator _AVFormatContext_control_message_cb_func(_AVFormatContext_control_message_cb func) => new _AVFormatContext_control_message_cb_func { Pointer = func == null ? IntPtr.Zero : Marshal.GetFunctionPointerForDelegate(func) };
#if NET5_0_OR_GREATER
    public static explicit operator _AVFormatContext_control_message_cb_func(delegate* unmanaged[Cdecl]<_AVFormatContext*, int, void*, ulong, int> func) => new _AVFormatContext_control_message_cb_func { Pointer = (IntPtr)func };
#endif
}

[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
public unsafe delegate int _AVFormatContext_io_close2 (_AVFormatContext* @s, _AVIOContext* @pb);
public unsafe struct _AVFormatContext_io_close2_func
{
    public IntPtr Pointer;
    public static implicit operator _AVFormatContext_io_close2_func(_AVFormatContext_io_close2 func) => new _AVFormatContext_io_close2_func { Pointer = func == null ? IntPtr.Zero : Marshal.GetFunctionPointerForDelegate(func) };
#if NET5_0_OR_GREATER
    public static explicit operator _AVFormatContext_io_close2_func(delegate* unmanaged[Cdecl]<_AVFormatContext*, _AVIOContext*, int> func) => new _AVFormatContext_io_close2_func { Pointer = (IntPtr)func };
#endif
}

[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
public unsafe delegate int _AVFormatContext_io_open (_AVFormatContext* @s, _AVIOContext** @pb,     
    #if NETSTANDARD2_1_OR_GREATER || NET
    [MarshalAs(UnmanagedType.LPUTF8Str)]
    #else
    [MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof(UTF8Marshaler))]
    #endif
    string @url, int @flags, _AVDictionary** @options);
public unsafe struct _AVFormatContext_io_open_func
{
    public IntPtr Pointer;
    public static implicit operator _AVFormatContext_io_open_func(_AVFormatContext_io_open func) => new _AVFormatContext_io_open_func { Pointer = func == null ? IntPtr.Zero : Marshal.GetFunctionPointerForDelegate(func) };
#if NET5_0_OR_GREATER
    public static explicit operator _AVFormatContext_io_open_func(delegate* unmanaged[Cdecl]<_AVFormatContext*, _AVIOContext**, byte*, int, _AVDictionary**, int> func) => new _AVFormatContext_io_open_func { Pointer = (IntPtr)func };
#endif
}

[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
public unsafe delegate void _AVHWDeviceContext_free (_AVHWDeviceContext* @ctx);
public unsafe struct _AVHWDeviceContext_free_func
{
    public IntPtr Pointer;
    public static implicit operator _AVHWDeviceContext_free_func(_AVHWDeviceContext_free func) => new _AVHWDeviceContext_free_func { Pointer = func == null ? IntPtr.Zero : Marshal.GetFunctionPointerForDelegate(func) };
#if NET5_0_OR_GREATER
    public static explicit operator _AVHWDeviceContext_free_func(delegate* unmanaged[Cdecl]<_AVHWDeviceContext*, void> func) => new _AVHWDeviceContext_free_func { Pointer = (IntPtr)func };
#endif
}

[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
public unsafe delegate void _AVHWFramesContext_free (_AVHWFramesContext* @ctx);
public unsafe struct _AVHWFramesContext_free_func
{
    public IntPtr Pointer;
    public static implicit operator _AVHWFramesContext_free_func(_AVHWFramesContext_free func) => new _AVHWFramesContext_free_func { Pointer = func == null ? IntPtr.Zero : Marshal.GetFunctionPointerForDelegate(func) };
#if NET5_0_OR_GREATER
    public static explicit operator _AVHWFramesContext_free_func(delegate* unmanaged[Cdecl]<_AVHWFramesContext*, void> func) => new _AVHWFramesContext_free_func { Pointer = (IntPtr)func };
#endif
}

[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
public unsafe delegate int _AVIOContext_read_packet (void* @opaque, byte* @buf, int @buf_size);
public unsafe struct _AVIOContext_read_packet_func
{
    public IntPtr Pointer;
    public static implicit operator _AVIOContext_read_packet_func(_AVIOContext_read_packet func) => new _AVIOContext_read_packet_func { Pointer = func == null ? IntPtr.Zero : Marshal.GetFunctionPointerForDelegate(func) };
#if NET5_0_OR_GREATER
    public static explicit operator _AVIOContext_read_packet_func(delegate* unmanaged[Cdecl]<void*, byte*, int, int> func) => new _AVIOContext_read_packet_func { Pointer = (IntPtr)func };
#endif
}

[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
public unsafe delegate int _AVIOContext_read_pause (void* @opaque, int @pause);
public unsafe struct _AVIOContext_read_pause_func
{
    public IntPtr Pointer;
    public static implicit operator _AVIOContext_read_pause_func(_AVIOContext_read_pause func) => new _AVIOContext_read_pause_func { Pointer = func == null ? IntPtr.Zero : Marshal.GetFunctionPointerForDelegate(func) };
#if NET5_0_OR_GREATER
    public static explicit operator _AVIOContext_read_pause_func(delegate* unmanaged[Cdecl]<void*, int, int> func) => new _AVIOContext_read_pause_func { Pointer = (IntPtr)func };
#endif
}

[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
public unsafe delegate long _AVIOContext_read_seek (void* @opaque, int @stream_index, long @timestamp, int @flags);
public unsafe struct _AVIOContext_read_seek_func
{
    public IntPtr Pointer;
    public static implicit operator _AVIOContext_read_seek_func(_AVIOContext_read_seek func) => new _AVIOContext_read_seek_func { Pointer = func == null ? IntPtr.Zero : Marshal.GetFunctionPointerForDelegate(func) };
#if NET5_0_OR_GREATER
    public static explicit operator _AVIOContext_read_seek_func(delegate* unmanaged[Cdecl]<void*, int, long, int, long> func) => new _AVIOContext_read_seek_func { Pointer = (IntPtr)func };
#endif
}

[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
public unsafe delegate long _AVIOContext_seek (void* @opaque, long @offset, int @whence);
public unsafe struct _AVIOContext_seek_func
{
    public IntPtr Pointer;
    public static implicit operator _AVIOContext_seek_func(_AVIOContext_seek func) => new _AVIOContext_seek_func { Pointer = func == null ? IntPtr.Zero : Marshal.GetFunctionPointerForDelegate(func) };
#if NET5_0_OR_GREATER
    public static explicit operator _AVIOContext_seek_func(delegate* unmanaged[Cdecl]<void*, long, int, long> func) => new _AVIOContext_seek_func { Pointer = (IntPtr)func };
#endif
}

[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
public unsafe delegate CULong _AVIOContext_update_checksum (CULong @checksum, byte* @buf, uint @size);
public unsafe struct _AVIOContext_update_checksum_func
{
    public IntPtr Pointer;
    public static implicit operator _AVIOContext_update_checksum_func(_AVIOContext_update_checksum func) => new _AVIOContext_update_checksum_func { Pointer = func == null ? IntPtr.Zero : Marshal.GetFunctionPointerForDelegate(func) };
#if NET5_0_OR_GREATER
    public static explicit operator _AVIOContext_update_checksum_func(delegate* unmanaged[Cdecl]<CULong, byte*, uint, CULong> func) => new _AVIOContext_update_checksum_func { Pointer = (IntPtr)func };
#endif
}

[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
public unsafe delegate int _AVIOContext_write_data_type (void* @opaque, byte* @buf, int @buf_size, _AVIODataMarkerType @type, long @time);
public unsafe struct _AVIOContext_write_data_type_func
{
    public IntPtr Pointer;
    public static implicit operator _AVIOContext_write_data_type_func(_AVIOContext_write_data_type func) => new _AVIOContext_write_data_type_func { Pointer = func == null ? IntPtr.Zero : Marshal.GetFunctionPointerForDelegate(func) };
#if NET5_0_OR_GREATER
    public static explicit operator _AVIOContext_write_data_type_func(delegate* unmanaged[Cdecl]<void*, byte*, int, _AVIODataMarkerType, long, int> func) => new _AVIOContext_write_data_type_func { Pointer = (IntPtr)func };
#endif
}

[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
public unsafe delegate int _AVIOContext_write_packet (void* @opaque, byte* @buf, int @buf_size);
public unsafe struct _AVIOContext_write_packet_func
{
    public IntPtr Pointer;
    public static implicit operator _AVIOContext_write_packet_func(_AVIOContext_write_packet func) => new _AVIOContext_write_packet_func { Pointer = func == null ? IntPtr.Zero : Marshal.GetFunctionPointerForDelegate(func) };
#if NET5_0_OR_GREATER
    public static explicit operator _AVIOContext_write_packet_func(delegate* unmanaged[Cdecl]<void*, byte*, int, int> func) => new _AVIOContext_write_packet_func { Pointer = (IntPtr)func };
#endif
}

[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
public unsafe delegate int _AVIOInterruptCB_callback (void* @p0);
public unsafe struct _AVIOInterruptCB_callback_func
{
    public IntPtr Pointer;
    public static implicit operator _AVIOInterruptCB_callback_func(_AVIOInterruptCB_callback func) => new _AVIOInterruptCB_callback_func { Pointer = func == null ? IntPtr.Zero : Marshal.GetFunctionPointerForDelegate(func) };
#if NET5_0_OR_GREATER
    public static explicit operator _AVIOInterruptCB_callback_func(delegate* unmanaged[Cdecl]<void*, int> func) => new _AVIOInterruptCB_callback_func { Pointer = (IntPtr)func };
#endif
}

[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
public unsafe delegate void _AVVulkanDeviceContext_lock_queue (_AVHWDeviceContext* @ctx, uint @queue_family, uint @index);
public unsafe struct _AVVulkanDeviceContext_lock_queue_func
{
    public IntPtr Pointer;
    public static implicit operator _AVVulkanDeviceContext_lock_queue_func(_AVVulkanDeviceContext_lock_queue func) => new _AVVulkanDeviceContext_lock_queue_func { Pointer = func == null ? IntPtr.Zero : Marshal.GetFunctionPointerForDelegate(func) };
#if NET5_0_OR_GREATER
    public static explicit operator _AVVulkanDeviceContext_lock_queue_func(delegate* unmanaged[Cdecl]<_AVHWDeviceContext*, uint, uint, void> func) => new _AVVulkanDeviceContext_lock_queue_func { Pointer = (IntPtr)func };
#endif
}

[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
public unsafe delegate void _AVVulkanDeviceContext_unlock_queue (_AVHWDeviceContext* @ctx, uint @queue_family, uint @index);
public unsafe struct _AVVulkanDeviceContext_unlock_queue_func
{
    public IntPtr Pointer;
    public static implicit operator _AVVulkanDeviceContext_unlock_queue_func(_AVVulkanDeviceContext_unlock_queue func) => new _AVVulkanDeviceContext_unlock_queue_func { Pointer = func == null ? IntPtr.Zero : Marshal.GetFunctionPointerForDelegate(func) };
#if NET5_0_OR_GREATER
    public static explicit operator _AVVulkanDeviceContext_unlock_queue_func(delegate* unmanaged[Cdecl]<_AVHWDeviceContext*, uint, uint, void> func) => new _AVVulkanDeviceContext_unlock_queue_func { Pointer = (IntPtr)func };
#endif
}

[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
public unsafe delegate void _AVVulkanFramesContext_lock_frame (_AVHWFramesContext* @fc, _AVVkFrame* @vkf);
public unsafe struct _AVVulkanFramesContext_lock_frame_func
{
    public IntPtr Pointer;
    public static implicit operator _AVVulkanFramesContext_lock_frame_func(_AVVulkanFramesContext_lock_frame func) => new _AVVulkanFramesContext_lock_frame_func { Pointer = func == null ? IntPtr.Zero : Marshal.GetFunctionPointerForDelegate(func) };
#if NET5_0_OR_GREATER
    public static explicit operator _AVVulkanFramesContext_lock_frame_func(delegate* unmanaged[Cdecl]<_AVHWFramesContext*, _AVVkFrame*, void> func) => new _AVVulkanFramesContext_lock_frame_func { Pointer = (IntPtr)func };
#endif
}

[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
public unsafe delegate void _AVVulkanFramesContext_unlock_frame (_AVHWFramesContext* @fc, _AVVkFrame* @vkf);
public unsafe struct _AVVulkanFramesContext_unlock_frame_func
{
    public IntPtr Pointer;
    public static implicit operator _AVVulkanFramesContext_unlock_frame_func(_AVVulkanFramesContext_unlock_frame func) => new _AVVulkanFramesContext_unlock_frame_func { Pointer = func == null ? IntPtr.Zero : Marshal.GetFunctionPointerForDelegate(func) };
#if NET5_0_OR_GREATER
    public static explicit operator _AVVulkanFramesContext_unlock_frame_func(delegate* unmanaged[Cdecl]<_AVHWFramesContext*, _AVVkFrame*, void> func) => new _AVVulkanFramesContext_unlock_frame_func { Pointer = (IntPtr)func };
#endif
}

[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
public unsafe delegate void av_buffer_create_free (void* @opaque, byte* @data);
public unsafe struct av_buffer_create_free_func
{
    public IntPtr Pointer;
    public static implicit operator av_buffer_create_free_func(av_buffer_create_free func) => new av_buffer_create_free_func { Pointer = func == null ? IntPtr.Zero : Marshal.GetFunctionPointerForDelegate(func) };
#if NET5_0_OR_GREATER
    public static explicit operator av_buffer_create_free_func(delegate* unmanaged[Cdecl]<void*, byte*, void> func) => new av_buffer_create_free_func { Pointer = (IntPtr)func };
#endif
}

[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
public unsafe delegate _AVBufferRef* av_buffer_pool_init_alloc (ulong @size);
public unsafe struct av_buffer_pool_init_alloc_func
{
    public IntPtr Pointer;
    public static implicit operator av_buffer_pool_init_alloc_func(av_buffer_pool_init_alloc func) => new av_buffer_pool_init_alloc_func { Pointer = func == null ? IntPtr.Zero : Marshal.GetFunctionPointerForDelegate(func) };
#if NET5_0_OR_GREATER
    public static explicit operator av_buffer_pool_init_alloc_func(delegate* unmanaged[Cdecl]<ulong, _AVBufferRef*> func) => new av_buffer_pool_init_alloc_func { Pointer = (IntPtr)func };
#endif
}

[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
public unsafe delegate _AVBufferRef* av_buffer_pool_init2_alloc (void* @opaque, ulong @size);
public unsafe struct av_buffer_pool_init2_alloc_func
{
    public IntPtr Pointer;
    public static implicit operator av_buffer_pool_init2_alloc_func(av_buffer_pool_init2_alloc func) => new av_buffer_pool_init2_alloc_func { Pointer = func == null ? IntPtr.Zero : Marshal.GetFunctionPointerForDelegate(func) };
#if NET5_0_OR_GREATER
    public static explicit operator av_buffer_pool_init2_alloc_func(delegate* unmanaged[Cdecl]<void*, ulong, _AVBufferRef*> func) => new av_buffer_pool_init2_alloc_func { Pointer = (IntPtr)func };
#endif
}

[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
public unsafe delegate void av_buffer_pool_init2_pool_free (void* @opaque);
public unsafe struct av_buffer_pool_init2_pool_free_func
{
    public IntPtr Pointer;
    public static implicit operator av_buffer_pool_init2_pool_free_func(av_buffer_pool_init2_pool_free func) => new av_buffer_pool_init2_pool_free_func { Pointer = func == null ? IntPtr.Zero : Marshal.GetFunctionPointerForDelegate(func) };
#if NET5_0_OR_GREATER
    public static explicit operator av_buffer_pool_init2_pool_free_func(delegate* unmanaged[Cdecl]<void*, void> func) => new av_buffer_pool_init2_pool_free_func { Pointer = (IntPtr)func };
#endif
}

[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
public unsafe delegate void av_log_set_callback_callback (void* @p0, int @p1,     
    #if NETSTANDARD2_1_OR_GREATER || NET
    [MarshalAs(UnmanagedType.LPUTF8Str)]
    #else
    [MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof(UTF8Marshaler))]
    #endif
    string @p2, byte* @p3);
[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
public unsafe delegate void av_log_set_callback_callback_str (void* @p0, int @p1, byte* @p2, byte* @p3);
public unsafe struct av_log_set_callback_callback_func
{
    public IntPtr Pointer;
    public static implicit operator av_log_set_callback_callback_func(av_log_set_callback_callback func) => new av_log_set_callback_callback_func { Pointer = func == null ? IntPtr.Zero : Marshal.GetFunctionPointerForDelegate(func) };
    public static explicit operator av_log_set_callback_callback_func(av_log_set_callback_callback_str func) => new av_log_set_callback_callback_func { Pointer = func == null ? IntPtr.Zero : Marshal.GetFunctionPointerForDelegate(func) };
#if NET5_0_OR_GREATER
    public static explicit operator av_log_set_callback_callback_func(delegate* unmanaged[Cdecl]<void*, int, byte*, byte*, void> func) => new av_log_set_callback_callback_func { Pointer = (IntPtr)func };
#endif
}

[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
public unsafe delegate int av_tree_enumerate_cmp (void* @opaque, void* @elem);
public unsafe struct av_tree_enumerate_cmp_func
{
    public IntPtr Pointer;
    public static implicit operator av_tree_enumerate_cmp_func(av_tree_enumerate_cmp func) => new av_tree_enumerate_cmp_func { Pointer = func == null ? IntPtr.Zero : Marshal.GetFunctionPointerForDelegate(func) };
#if NET5_0_OR_GREATER
    public static explicit operator av_tree_enumerate_cmp_func(delegate* unmanaged[Cdecl]<void*, void*, int> func) => new av_tree_enumerate_cmp_func { Pointer = (IntPtr)func };
#endif
}

[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
public unsafe delegate int av_tree_enumerate_enu (void* @opaque, void* @elem);
public unsafe struct av_tree_enumerate_enu_func
{
    public IntPtr Pointer;
    public static implicit operator av_tree_enumerate_enu_func(av_tree_enumerate_enu func) => new av_tree_enumerate_enu_func { Pointer = func == null ? IntPtr.Zero : Marshal.GetFunctionPointerForDelegate(func) };
#if NET5_0_OR_GREATER
    public static explicit operator av_tree_enumerate_enu_func(delegate* unmanaged[Cdecl]<void*, void*, int> func) => new av_tree_enumerate_enu_func { Pointer = (IntPtr)func };
#endif
}

[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
public unsafe delegate int av_tree_find_cmp (void* @key, void* @b);
public unsafe struct av_tree_find_cmp_func
{
    public IntPtr Pointer;
    public static implicit operator av_tree_find_cmp_func(av_tree_find_cmp func) => new av_tree_find_cmp_func { Pointer = func == null ? IntPtr.Zero : Marshal.GetFunctionPointerForDelegate(func) };
#if NET5_0_OR_GREATER
    public static explicit operator av_tree_find_cmp_func(delegate* unmanaged[Cdecl]<void*, void*, int> func) => new av_tree_find_cmp_func { Pointer = (IntPtr)func };
#endif
}

[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
public unsafe delegate int av_tree_insert_cmp (void* @key, void* @b);
public unsafe struct av_tree_insert_cmp_func
{
    public IntPtr Pointer;
    public static implicit operator av_tree_insert_cmp_func(av_tree_insert_cmp func) => new av_tree_insert_cmp_func { Pointer = func == null ? IntPtr.Zero : Marshal.GetFunctionPointerForDelegate(func) };
#if NET5_0_OR_GREATER
    public static explicit operator av_tree_insert_cmp_func(delegate* unmanaged[Cdecl]<void*, void*, int> func) => new av_tree_insert_cmp_func { Pointer = (IntPtr)func };
#endif
}

[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
public unsafe delegate int avcodec_default_execute_func (_AVCodecContext* @c2, void* @arg2);
public unsafe struct avcodec_default_execute_func_func
{
    public IntPtr Pointer;
    public static implicit operator avcodec_default_execute_func_func(avcodec_default_execute_func func) => new avcodec_default_execute_func_func { Pointer = func == null ? IntPtr.Zero : Marshal.GetFunctionPointerForDelegate(func) };
#if NET5_0_OR_GREATER
    public static explicit operator avcodec_default_execute_func_func(delegate* unmanaged[Cdecl]<_AVCodecContext*, void*, int> func) => new avcodec_default_execute_func_func { Pointer = (IntPtr)func };
#endif
}

[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
public unsafe delegate int avcodec_default_execute2_func (_AVCodecContext* @c2, void* @arg2, int @p2, int @p3);
public unsafe struct avcodec_default_execute2_func_func
{
    public IntPtr Pointer;
    public static implicit operator avcodec_default_execute2_func_func(avcodec_default_execute2_func func) => new avcodec_default_execute2_func_func { Pointer = func == null ? IntPtr.Zero : Marshal.GetFunctionPointerForDelegate(func) };
#if NET5_0_OR_GREATER
    public static explicit operator avcodec_default_execute2_func_func(delegate* unmanaged[Cdecl]<_AVCodecContext*, void*, int, int, int> func) => new avcodec_default_execute2_func_func { Pointer = (IntPtr)func };
#endif
}

[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
public unsafe delegate int avio_alloc_context_read_packet (void* @opaque, byte* @buf, int @buf_size);
public unsafe struct avio_alloc_context_read_packet_func
{
    public IntPtr Pointer;
    public static implicit operator avio_alloc_context_read_packet_func(avio_alloc_context_read_packet func) => new avio_alloc_context_read_packet_func { Pointer = func == null ? IntPtr.Zero : Marshal.GetFunctionPointerForDelegate(func) };
#if NET5_0_OR_GREATER
    public static explicit operator avio_alloc_context_read_packet_func(delegate* unmanaged[Cdecl]<void*, byte*, int, int> func) => new avio_alloc_context_read_packet_func { Pointer = (IntPtr)func };
#endif
}

[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
public unsafe delegate long avio_alloc_context_seek (void* @opaque, long @offset, int @whence);
public unsafe struct avio_alloc_context_seek_func
{
    public IntPtr Pointer;
    public static implicit operator avio_alloc_context_seek_func(avio_alloc_context_seek func) => new avio_alloc_context_seek_func { Pointer = func == null ? IntPtr.Zero : Marshal.GetFunctionPointerForDelegate(func) };
#if NET5_0_OR_GREATER
    public static explicit operator avio_alloc_context_seek_func(delegate* unmanaged[Cdecl]<void*, long, int, long> func) => new avio_alloc_context_seek_func { Pointer = (IntPtr)func };
#endif
}

[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
public unsafe delegate int avio_alloc_context_write_packet (void* @opaque, byte* @buf, int @buf_size);
public unsafe struct avio_alloc_context_write_packet_func
{
    public IntPtr Pointer;
    public static implicit operator avio_alloc_context_write_packet_func(avio_alloc_context_write_packet func) => new avio_alloc_context_write_packet_func { Pointer = func == null ? IntPtr.Zero : Marshal.GetFunctionPointerForDelegate(func) };
#if NET5_0_OR_GREATER
    public static explicit operator avio_alloc_context_write_packet_func(delegate* unmanaged[Cdecl]<void*, byte*, int, int> func) => new avio_alloc_context_write_packet_func { Pointer = (IntPtr)func };
#endif
}

