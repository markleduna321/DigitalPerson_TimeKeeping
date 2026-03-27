using System;
using System.Drawing;
using System.Linq;
using System.Reflection;

namespace BiometricApp.Utils
{
    internal static class FidUtils
    {
        // Try to extract an image bitmap from a capture Fid object via reflection
        public static Bitmap CreateBitmapFromFid(object fid)
        {
            if (fid == null) return null;
            try
            {
                var t = fid.GetType();
                // common: property Views (array)
                object view = null;
                var propViews = t.GetProperty("Views", BindingFlags.Public | BindingFlags.Instance);
                if (propViews != null)
                {
                    var viewsObj = propViews.GetValue(fid) as System.Array;
                    if (viewsObj != null && viewsObj.Length > 0)
                    {
                        view = viewsObj.GetValue(0);
                    }
                }

                // fallback: property Image or View
                if (view == null)
                {
                    var propImage = t.GetProperty("Image", BindingFlags.Public | BindingFlags.Instance);
                    if (propImage != null) view = propImage.GetValue(fid);
                }

                if (view == null) return null;

                var vt = view.GetType();
                // Try to find byte[] in common names
                string[] byteProps = new[] { "ImageData", "Data", "BiometricData", "RawImage", "Bytes" };
                byte[] bytes = null;
                foreach (var name in byteProps)
                {
                    var p = vt.GetProperty(name, BindingFlags.Public | BindingFlags.Instance);
                    if (p != null && p.PropertyType == typeof(byte[]))
                    {
                        bytes = p.GetValue(view) as byte[];
                        if (bytes != null) break;
                    }
                    // also handle short[] (16-bit) raw image
                    if (p != null && p.PropertyType == typeof(short[]))
                    {
                        var sarr = p.GetValue(view) as short[];
                        if (sarr != null)
                        {
                            bytes = sarr.SelectMany(s => BitConverter.GetBytes(s)).ToArray();
                            break;
                        }
                    }
                }

                // get width/height
                int width = 0, height = 0;
                string[] wNames = new[] { "Width", "X", "Cols", "Columns", "ImageWidth", "WidthPixels" };
                string[] hNames = new[] { "Height", "Y", "Rows", "RowsCount", "ImageHeight", "HeightPixels" };
                foreach (var wn in wNames)
                {
                    var p = vt.GetProperty(wn, BindingFlags.Public | BindingFlags.Instance);
                    if (p != null && (p.PropertyType == typeof(int) || p.PropertyType == typeof(short)))
                    {
                        width = Convert.ToInt32(p.GetValue(view)); break;
                    }
                }
                foreach (var hn in hNames)
                {
                    var p = vt.GetProperty(hn, BindingFlags.Public | BindingFlags.Instance);
                    if (p != null && (p.PropertyType == typeof(int) || p.PropertyType == typeof(short)))
                    {
                        height = Convert.ToInt32(p.GetValue(view)); break;
                    }
                }

                // If width/height not found, try Views[0].RawImage properties or parent Fid properties
                if ((width == 0 || height == 0) && fid != null)
                {
                    try
                    {
                        var fidType = fid.GetType();
                        var viewsProp = fidType.GetProperty("Views");
                        if (viewsProp != null)
                        {
                            var arr = viewsProp.GetValue(fid) as System.Array;
                            if (arr != null && arr.Length > 0)
                            {
                                var v0 = arr.GetValue(0);
                                var vt0 = v0.GetType();
                                var pW = vt0.GetProperty("Width") ?? vt0.GetProperty("ImageWidth");
                                var pH = vt0.GetProperty("Height") ?? vt0.GetProperty("ImageHeight");
                                if (pW != null && pH != null)
                                {
                                    width = Convert.ToInt32(pW.GetValue(v0));
                                    height = Convert.ToInt32(pH.GetValue(v0));
                                }
                            }
                        }
                    }
                    catch { }
                }

                // If we have bytes and dimensions, construct bitmap
                if (bytes != null && width > 0 && height > 0)
                {
                    // assume bytes are gray values length width*height
                    try
                    {
                        Bitmap bmp = new Bitmap(width, height, System.Drawing.Imaging.PixelFormat.Format24bppRgb);
                        var data = bmp.LockBits(new Rectangle(0, 0, width, height), System.Drawing.Imaging.ImageLockMode.WriteOnly, bmp.PixelFormat);
                        int stride = data.Stride;
                        int bytesPerPixel = 3;
                        byte[] rgb = new byte[stride * height];
                        for (int y = 0; y < height; y++)
                        {
                            for (int x = 0; x < width; x++)
                            {
                                int src = y * width + x;
                                if (src >= bytes.Length) break;
                                byte v = bytes[src];
                                int dst = y * stride + x * bytesPerPixel;
                                rgb[dst] = v;
                                rgb[dst + 1] = v;
                                rgb[dst + 2] = v;
                            }
                        }
                        System.Runtime.InteropServices.Marshal.Copy(rgb, 0, data.Scan0, rgb.Length);
                        bmp.UnlockBits(data);
                        return bmp;
                    }
                    catch { }
                }

                // No useful image found
            }
            catch { }
            return null;
        }

        // (Removed debug dump) Fid structure probing/logging removed; CreateBitmapFromFid remains as best-effort extractor.
    }
}
