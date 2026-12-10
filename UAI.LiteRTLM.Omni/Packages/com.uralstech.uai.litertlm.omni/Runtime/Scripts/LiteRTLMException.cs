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
using System.Runtime.InteropServices;
using Uralstech.UAI.LiteRTLM.Omni.Native;

#nullable enable
namespace Uralstech.UAI.LiteRTLM.Omni
{
    /// <summary>Exception thrown when a LiteRT LM native operation fails.</summary>
    public sealed class LiteRTLMException : Exception
    {
        /// <summary>The native LiteRT LM status code associated with this error.</summary>
        public StatusCode StatusCode { get; }
        
        private LiteRTLMException(StatusCode status, string message) : base(message)
        {
            StatusCode = status;
        }

        internal static void Check(StatusCode status)
        {
            if (status is StatusCode.Ok)
                return;

            IntPtr errorPtr = ErrorReporterH.litert_lm_get_last_error_message();
            if (errorPtr == IntPtr.Zero || Marshal.PtrToStringUTF8(errorPtr) is not string errorStr)
                throw new LiteRTLMException(status, $"LiteRT LM operation failed with status {status}.");
            
            ErrorReporterH.litert_lm_clear_last_error();
            throw new LiteRTLMException(status, errorStr);
        }

        internal static T Check<T>(StatusCode status, T result)
        {
            try
            {
                Check(status);
                return result;
            }
            catch
            {
                if (result is LiteRTHandle handle)
                    handle.Dispose();
                throw;
            }
        }
    }
}