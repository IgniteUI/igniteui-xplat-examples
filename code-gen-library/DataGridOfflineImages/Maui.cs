//begin imports
using System;
using System.Collections.Generic;
using Infragistics.Maui.Controls.Grids;
//end imports

public class DataGridOfflineImages
{
    //begin eventHandler
    //Maui: Infragistics.Maui.Controls.Grids.DataBindingEventHandler
    public void DataGridOfflineImages(object sender, DataBindingEventArgs args)
    {
        var url = args.ResolvedValue as string;
        if (url == null || !(url.StartsWith("http://") || url.StartsWith("https://")))
        {
            return;
        }
        string image;
        if (!_offlineImages.TryGetValue(url, out image))
        {
            image = CreateOfflineImage(url);
            _offlineImages[url] = image;
        }
        args.ResolvedValue = image;
    }

    private static Dictionary<string, string> _offlineImages = new Dictionary<string, string>();

    private string CreateOfflineImage(string url)
    {
        // Each address gets its own tint and number, so the picture still tells the rows apart.
        // An uncompressed 24-bit BMP uses the same bytes on every platform.
        var hash = 0;
        for (var i = 0; i < url.Length; i++) hash = (hash * 31 + url[i]) % 1000003;
        const int size = 48;
        var image = new byte[54 + size * size * 3];
        image[0] = 66; image[1] = 77;
        WriteImageInt(image, 2, image.Length);
        WriteImageInt(image, 10, 54);
        WriteImageInt(image, 14, 40);
        WriteImageInt(image, 18, size);
        WriteImageInt(image, 22, size);
        image[26] = 1; image[28] = 24;
        WriteImageInt(image, 34, image.Length - 54);
        for (var row = 0; row < size; row++)
        {
            for (var col = 0; col < size; col++)
            {
                var offset = 54 + (row * size + col) * 3;
                var border = row < 2 || col < 2 || row >= size - 2 || col >= size - 2;
                image[offset] = border ? (byte)48 : (byte)(96 + ((hash >> 6) & 7) * 16);
                image[offset + 1] = border ? (byte)48 : (byte)(96 + ((hash >> 3) & 7) * 16);
                image[offset + 2] = border ? (byte)48 : (byte)(96 + (hash & 7) * 16);
            }
        }
        var label = (hash % 1000).ToString();
        while (label.Length < 3) label = "0" + label;
        const string font = "111101101101111010110010010111111001111100111111001111001111101101111001001111100111001111111100111101111111001001001001111101111101111111101111001111";
        for (var index = 0; index < label.Length; index++)
        {
            var glyph = label[index] - '0';
            for (var row = 0; row < 5; row++)
            {
                for (var col = 0; col < 3; col++)
                {
                    if (font[glyph * 15 + row * 3 + col] != '1') continue;
                    for (var dy = 0; dy < 3; dy++)
                    {
                        for (var dx = 0; dx < 3; dx++)
                        {
                            var px = 7 + index * 12 + col * 3 + dx;
                            var py = 16 + row * 3 + dy;
                            var offset = 54 + ((size - 1 - py) * size + px) * 3;
                            image[offset] = 32; image[offset + 1] = 32; image[offset + 2] = 32;
                        }
                    }
                }
            }
        }
        return "data:image/bmp;base64," + Convert.ToBase64String(image);
    }

    private void WriteImageInt(byte[] image, int offset, int value)
    {
        for (var i = 0; i < 4; i++) image[offset + i] = (byte)(value >> (i * 8));
    }
    //end eventHandler
}
