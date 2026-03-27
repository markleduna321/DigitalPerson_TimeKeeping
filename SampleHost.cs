using System;
using UareUSampleCSharp;

namespace BiometricApp
{
    public static class SampleHost
    {
        private static Form_Main? _instance;
        public static Form_Main Instance
        {
            get
            {
                if (_instance == null || _instance.IsDisposed)
                {
                    _instance = new Form_Main();

                    // Try to load persisted templates from DB into the sample host Fmds
                    try
                    {
                        var templates = BiometricApp.Data.Repository.GetAllTemplates();
                        int nextId = _instance.Fmds.Keys.Any() ? _instance.Fmds.Keys.Max() + 1 : 1;
                        foreach (var t in templates)
                        {
                            if (t.Template == null || t.Template.Length == 0) continue;
                                try
                                {
                                    DPUruNet.Fmd fmd = null;
                                    // if stored as XML, decode and use DeserializeXml
                                    try
                                    {
                                        if (!string.IsNullOrEmpty(t.Format) && t.Format.Equals("XML", StringComparison.OrdinalIgnoreCase))
                                        {
                                            try
                                            {
                                                var xml = System.Text.Encoding.UTF8.GetString(t.Template);
                                                var created = DPUruNet.Fmd.DeserializeXml(xml);
                                                if (created != null) fmd = created;
                                            }
                                            catch { }
                                        }
                                    }
                                    catch { }

                                    // otherwise try to construct from raw bytes or probe
                                    if (fmd == null)
                                    {
                                        try
                                        {
                                            // try helper that probes common constructors and static methods
                                            fmd = BiometricApp.Utils.FmdUtils.CreateFmdFromBytes(t.Template);
                                        }
                                        catch { }
                                    }

                                if (fmd != null)
                                {
                                    _instance.Fmds[nextId] = fmd;
                                    var user = BiometricApp.Data.Repository.GetUserById(t.UserId);
                                    _instance.Names[nextId] = user?.FullName ?? user?.EmployeeNumber ?? ("user:" + t.UserId);
                                    _instance.UserIds[nextId] = t.UserId;
                                    nextId++;
                                }
                            }
                            catch { }
                        }
                    }
                    catch { }
                }
                return _instance;
            }
        }
    }
}
