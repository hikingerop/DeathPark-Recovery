# Convert dLDR-encoded lightmap PNG (as decoded from the APK) to Radiance .hdr holding the decoded value 2*c (gamma space).
import sys, numpy as np
from PIL import Image
def write_hdr(path, rgb):
    h, w, _ = rgb.shape
    m = rgb.max(axis=2)
    e = np.zeros((h, w), np.int32); mant = np.zeros((h, w), np.float64)
    nz = m > 1e-32
    mant[nz], e[nz] = np.frexp(m[nz])
    scale = np.zeros_like(m); scale[nz] = mant[nz] * 256.0 / m[nz]
    out = np.zeros((h, w, 4), np.uint8)
    out[..., :3] = np.clip(rgb * scale[..., None], 0, 255).astype(np.uint8)
    out[..., 3] = np.where(nz, e + 128, 0).astype(np.uint8)
    with open(path, 'wb') as f:
        f.write(b"#?RADIANCE\nFORMAT=32-bit_rle_rgbe\n\n" + f"-Y {h} +X {w}\n".encode())
        f.write(out.tobytes())
src, dst = sys.argv[1], sys.argv[2]
c = np.asarray(Image.open(src).convert('RGB'), dtype=np.float64) / 255.0
write_hdr(dst, 2.0 * c)   # PIL row 0 = top; Radiance -Y = top-to-bottom: orientation preserved
print(dst, c.shape, float((2*c).max()))
