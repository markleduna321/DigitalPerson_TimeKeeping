using System;
using System.Linq;
using System.Reflection;
using System.IO;
using DPUruNet;

namespace BiometricApp.Utils
{
    internal static class FmdUtils
    {
        private static string LogPath => Path.Combine(AppContext.BaseDirectory, "template_debug.log");

        private static void Log(string msg)
        {
            try { File.AppendAllText(LogPath, DateTime.UtcNow.ToString("o") + " " + msg + Environment.NewLine); } catch { }
        }

        public static byte[]? ExtractBytes(object? fmdObj)
        {
            if (fmdObj == null) return null;
            try
            {
                var t = fmdObj.GetType();
                Log($"Probing Fmd type: {t.FullName}");

                // Look for common property names returning byte[]
                var propNames = new[] { "Bytes", "Data", "DataBlock", "Buffer", "RawData" };
                foreach (var pn in propNames)
                {
                    var p = t.GetProperty(pn, BindingFlags.Public | BindingFlags.Instance);
                    if (p != null && p.PropertyType == typeof(byte[]))
                    {
                        try
                        {
                            var val = (byte[])p.GetValue(fmdObj);
                            Log($"Found property '{pn}', len={(val==null?0:val.Length)}");
                            return val;
                        }
                        catch (Exception ex) { Log("prop get error: " + ex.Message); }
                    }
                }

                // Look for parameterless methods that return byte[]
                var methodNames = new[] { "GetData", "GetBytes", "ToByteArray", "Serialize", "Export", "GetTemplate" };
                foreach (var mn in methodNames)
                {
                    var m = t.GetMethod(mn, BindingFlags.Public | BindingFlags.Instance, null, Type.EmptyTypes, null);
                    if (m != null && m.ReturnType == typeof(byte[]))
                    {
                        try
                        {
                            var res = m.Invoke(fmdObj, null) as byte[];
                            Log($"Called method '{mn}', len={(res==null?0:res.Length)}");
                            return res;
                        }
                        catch (Exception ex) { Log("method invoke error: " + ex.Message); }
                    }
                }

                // As a last resort, try any parameterless method returning a byte[]
                var anyMethod = t.GetMethods(BindingFlags.Public | BindingFlags.Instance)
                    .FirstOrDefault(mi => mi.ReturnType == typeof(byte[]) && mi.GetParameters().Length == 0);
                if (anyMethod != null)
                {
                    try
                    {
                        var res = anyMethod.Invoke(fmdObj, null) as byte[];
                        Log($"Called fallback method '{anyMethod.Name}', len={(res==null?0:res.Length)}");
                        return res;
                    }
                    catch (Exception ex) { Log("fallback invoke error: " + ex.Message); }
                }
            }
            catch (Exception ex)
            {
                Log("ExtractBytes overall error: " + ex.Message);
            }
            return null;
        }

        public static Fmd? CreateFmdFromBytes(byte[] bytes)
        {
            if (bytes == null || bytes.Length == 0) return null;
            try
            {
                var t = typeof(Fmd);
                // constructor(byte[])
                var ctor = t.GetConstructor(new Type[] { typeof(byte[]) });
                if (ctor != null)
                {
                    try
                    {
                        var inst = ctor.Invoke(new object[] { bytes }) as Fmd;
                        if (inst != null) { Log("Created Fmd via ctor(byte[])"); return inst; }
                    }
                    catch (Exception ex) { Log("ctor invoke error: " + ex.Message); }
                }

                // static methods that take byte[] and return Fmd
                var candidates = new[] { "Deserialize", "Import", "FromBytes", "Create" };
                foreach (var name in candidates)
                {
                    try
                    {
                        var m = t.GetMethod(name, BindingFlags.Public | BindingFlags.Static, null, new Type[] { typeof(byte[]) }, null);
                        if (m != null && m.ReturnType == typeof(Fmd))
                        {
                            var res = m.Invoke(null, new object[] { bytes }) as Fmd;
                            Log($"Called static {name} to create Fmd");
                            if (res != null) return res;
                        }
                    }
                    catch (Exception ex) { Log($"static method {name} invoke error: " + ex.Message); }
                }

                // as a fallback, try any static method with single byte[] param returning Fmd
                var any = t.GetMethods(BindingFlags.Public | BindingFlags.Static)
                    .FirstOrDefault(mi => mi.ReturnType == typeof(Fmd) && mi.GetParameters().Length == 1 && mi.GetParameters()[0].ParameterType == typeof(byte[]));
                if (any != null)
                {
                    try
                    {
                        var res = any.Invoke(null, new object[] { bytes }) as Fmd;
                        Log($"Called fallback static method '{any.Name}' to create Fmd");
                        if (res != null) return res;
                    }
                    catch (Exception ex) { Log("fallback static invoke error: " + ex.Message); }
                }
            }
            catch (Exception ex)
            {
                Log("CreateFmdFromBytes error: " + ex.Message);
            }
            return null;
        }
    }
}
