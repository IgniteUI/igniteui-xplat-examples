//begin imports
//end imports

export class DataGridOfflineImages {
    //begin eventHandler
    public dataGridOfflineImages(sender: any, args: any): void {
        const url = args.resolvedValue;
        if (typeof url !== "string" || !(url.startsWith("http://") || url.startsWith("https://"))) {
            return;
        }
        const createOfflineImage = (url: string): string => {
            // Each address gets its own tint and number, so the picture still tells the rows apart.
            // An uncompressed 24-bit BMP uses the same bytes on every platform.
            let hash = 0;
            for (let i = 0; i < url.length; i++) hash = (hash * 31 + url.charCodeAt(i)) % 1000003;
            const size = 48;
            const image = new Uint8Array(54 + size * size * 3);
            const header = new DataView(image.buffer);
            image[0] = 66; image[1] = 77;
            header.setUint32(2, image.length, true);
            header.setUint32(10, 54, true); header.setUint32(14, 40, true);
            header.setInt32(18, size, true); header.setInt32(22, size, true);
            image[26] = 1; image[28] = 24;
            header.setUint32(34, image.length - 54, true);
            for (let row = 0; row < size; row++) {
                for (let col = 0; col < size; col++) {
                    const offset = 54 + (row * size + col) * 3;
                    const border = row < 2 || col < 2 || row >= size - 2 || col >= size - 2;
                    image[offset] = border ? 48 : 96 + ((hash >> 6) & 7) * 16;
                    image[offset + 1] = border ? 48 : 96 + ((hash >> 3) & 7) * 16;
                    image[offset + 2] = border ? 48 : 96 + (hash & 7) * 16;
                }
            }
            const label = ("00" + (hash % 1000)).slice(-3);
            const font = "111101101101111010110010010111111001111100111111001111001111101101111001001111100111001111111100111101111111001001001001111101111101111111101111001111";
            for (let index = 0; index < label.length; index++) {
                const glyph = label.charCodeAt(index) - 48;
                for (let row = 0; row < 5; row++) {
                    for (let col = 0; col < 3; col++) {
                        if (font[glyph * 15 + row * 3 + col] !== '1') continue;
                        for (let dy = 0; dy < 3; dy++) {
                            for (let dx = 0; dx < 3; dx++) {
                                const px = 7 + index * 12 + col * 3 + dx, py = 16 + row * 3 + dy;
                                const offset = 54 + ((size - 1 - py) * size + px) * 3;
                                image[offset] = 32; image[offset + 1] = 32; image[offset + 2] = 32;
                            }
                        }
                    }
                }
            }
            let binary = "";
            for (let i = 0; i < image.length; i++) binary += String.fromCharCode(image[i]);
            return "data:image/bmp;base64," + btoa(binary);
        };
        args.resolvedValue = createOfflineImage(url);
    }
    //end eventHandler
}
