// Copyright 2026 URAV ADVANCED LEARNING SYSTEMS PRIVATE LIMITED
//
// Licensed under the Apache License, Version 2.0 (the "License");
// you may not use this file except in compliance with the License.
// You may obtain a copy of the License at
//
//     http://www.apache.org/licenses/LICENSE-2.0
//
// Unless required by applicable law or agreed to in writing, software
// distributed under the License is distributed on an "AS IS" BASIS,
// WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
// See the License for the specific language governing permissions and
// limitations under the License.

using System;
using System.Collections.Concurrent;
using System.Runtime.InteropServices;
using System.Threading;
using Uralstech.UAI.LiteRTLM.Omni.Native;

#nullable enable
namespace Uralstech.UAI.LiteRTLM.Omni
{
    /// <summary>Invoked when chunks of generated content is received from an LiteRT-LM model.</summary>
    /// <remarks>The callback is NOT invoked on the main thread!</remarks>
    /// <param name="chunk">A borrowed reference to the generated chunk, you should not dispose it.</param>
    public delegate void StreamCallback(StreamChunk chunk);
    
    internal static partial class StreamCallbackHandler
    {
#if UNITY_6000_5_OR_NEWER
        [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
#endif
        private static int s_idCounter;

#if UNITY_6000_5_OR_NEWER
        [Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
#endif
        private static readonly ConcurrentDictionary<IntPtr, StreamCallback> s_callbacks = new();

#if UNITY_5_3_OR_NEWER
        private static readonly EngineH.StreamCallback s_globalCallbackListenerInst =
            GlobalCallbackListener;
        
        private static readonly IntPtr s_globalCallbackListenerPtr =
            Marshal.GetFunctionPointerForDelegate(s_globalCallbackListenerInst);
#else
        private static readonly unsafe IntPtr s_globalCallbackListenerPtr =
            (IntPtr)(delegate* unmanaged[Cdecl]<IntPtr, IntPtr, void>)(&GlobalCallbackListener);
#endif

        public static IntPtr GetGlobalCallbackListenerPtr() => s_globalCallbackListenerPtr;

        public static IntPtr Register(StreamCallback callback)
        {
            IntPtr key = (IntPtr)Interlocked.Increment(ref s_idCounter);
            s_callbacks[key] = callback;
            return key;
        }

        public static void Deregister(IntPtr key) =>
            s_callbacks.TryRemove(key, out _);

#if UNITY_5_3_OR_NEWER
        [AOT.MonoPInvokeCallback(typeof(EngineH.StreamCallback))]
#else
        [System.Runtime.InteropServices.UnmanagedCallersOnly(CallConvs = new[] { typeof(System.Runtime.CompilerServices.CallConvCdecl) })]
#endif
        private static void GlobalCallbackListener(IntPtr key, IntPtr chunk)
        {
            StreamChunk? managedChunk = null;
            bool isFinal = false;
            
            try
            {
                managedChunk = new StreamChunk(new StreamChunkHandle(chunk));
                isFinal = managedChunk.IsFinal();

                if (s_callbacks.TryGetValue(key, out StreamCallback? callback))
                    callback?.Invoke(managedChunk);
            }
            catch (Exception ex)
            {
                PackageLogger.LogException(ex);
            }
            finally
            {
                if (isFinal)
                    s_callbacks.TryRemove(key, out _);
                
                managedChunk?.Dispose();
            }
        }
    }

    /// <summary>
    /// Callback invoked by ModelSync to fetch a byte range starting at <paramref name="offset"/>
    /// of <paramref name="length"/> bytes (<c>[offset, offset + length)</c>).
    /// </summary>
    /// <remarks>
    /// Implementations must pass received byte chunks via <see cref="ModelSyncRangeWriter.Write(ReadOnlySpan{byte})"/>
    /// (or <see cref="ModelSyncRangeWriter.Write(IntPtr, UIntPtr)"/>) and return <see cref="StatusCode.Ok"/>
    /// on success or a non-OK <see cref="StatusCode"/> on failure (optionally calling
    /// <see cref="ModelSyncRangeWriter.SetError"/> first).
    /// </remarks>
    /// <param name="offset">Byte offset of the start of the range to fetch.</param>
    /// <param name="length">Number of bytes to fetch starting from <paramref name="offset"/>.</param>
    /// <param name="writer">A borrowed reference to the range writer; you should not dispose it.</param>
    /// <returns><see cref="StatusCode.Ok"/> on success or a non-OK <see cref="StatusCode"/>.</returns>
    public delegate StatusCode ModelSyncRangeFetcherCallback(
        ulong offset, ulong length, ModelSyncRangeWriter writer);
    
    internal static partial class ModelSyncRangeFetcherCallbackHandler
    {
#if UNITY_5_3_OR_NEWER
        private static readonly ModelSyncH.ModelSyncRangeFetcherCallback s_globalCallbackListenerInst =
            GlobalCallbackListener;
        
        private static readonly IntPtr s_globalCallbackListenerPtr =
            Marshal.GetFunctionPointerForDelegate(s_globalCallbackListenerInst);
#else
        private static readonly unsafe IntPtr s_globalCallbackListenerPtr =
            (IntPtr)(delegate* unmanaged[Cdecl]<ulong, ulong, IntPtr, IntPtr, StatusCode>)(&GlobalCallbackListener);
#endif

        public static IntPtr GetGlobalCallbackListenerPtr() => s_globalCallbackListenerPtr;

        public static T ExecuteWithCallback<T>(ModelSyncRangeFetcherCallback callback, Func<IntPtr, T> func)
        {
            if (callback is null)
                throw new ArgumentNullException(nameof(callback));

            GCHandle handle = default;
            try
            {
                handle = GCHandle.Alloc(callback);
                return func(GCHandle.ToIntPtr(handle));
            }
            finally
            {
                if (handle.IsAllocated)
                    handle.Free();
            }
        }
        
#if UNITY_5_3_OR_NEWER
        [AOT.MonoPInvokeCallback(typeof(ModelSyncH.ModelSyncRangeFetcherCallback))]
#else
        [System.Runtime.InteropServices.UnmanagedCallersOnly(CallConvs = new[] { typeof(System.Runtime.CompilerServices.CallConvCdecl) })]
#endif
        private static StatusCode GlobalCallbackListener(ulong offset, ulong length, IntPtr writer, IntPtr userData)
        {
            ModelSyncRangeWriter? managedWriter = null;

            try
            {
                if (userData == IntPtr.Zero
                    || GCHandle.FromIntPtr(userData).Target is not ModelSyncRangeFetcherCallback callback)
                    return StatusCode.InvalidArgument;
                
                managedWriter = new ModelSyncRangeWriter(new ModelSyncRangeWriterHandle(writer));
                return callback.Invoke(offset, length, managedWriter);
            }
            catch (Exception ex)
            {
                PackageLogger.LogException(ex);
                return StatusCode.Internal;
            }
            finally
            {
                managedWriter?.Dispose();
            }
        }
    }
}