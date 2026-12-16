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
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Threading;
using Uralstech.UAI.LiteRTLM.Native;

namespace Uralstech.UAI.LiteRTLM;

public static class LiteRTLMExtensions
{
    private static int s_counter;
    private static IntPtr s_handle;

    extension(LiteRTLM)
    {
        /// <summary>Loads the required LiteRT-LM native libraries. Call this before all other LiteRT-LM API.</summary>
        public static void LoadNativeLibraries()
        {
            if (Interlocked.Exchange(ref s_counter, 1) != 0)
                return;

            if (OperatingSystem.IsIOS())
            {
                NativeLibrary.SetDllImportResolver(typeof(Core).Assembly, ResolveIOSDependencies);
            }
        
            if (OperatingSystem.IsWindows())
            {
                NativeLibrary.Load("webgpu_dawn", typeof(Core).Assembly, DllImportSearchPath.AssemblyDirectory);
            }
        }
    }

    private static IntPtr ResolveIOSDependencies(string libraryName, Assembly assembly, DllImportSearchPath? searchPath)
    {
        if (libraryName is not Core.Lib)
            return IntPtr.Zero;

        if (s_handle != IntPtr.Zero)
            return s_handle;

        const string Dylib = $"lib{Core.Lib}.dylib";
        const string Framework = $"{Dylib}.framework";
        
        string libPath = Path.Combine(AppContext.BaseDirectory, "Frameworks", Framework, Dylib);
        return s_handle = NativeLibrary.Load(libPath);
    }
}