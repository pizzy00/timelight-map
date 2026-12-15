// Copyright (C) 2026 TimeLight Map contributors
// SPDX-License-Identifier: GPL-3.0-or-later
using System;

namespace TimeLightMap;

/// <summary>Ordered shape lists for an 8 by 8 grid over the map. A crowded tile falls back to the full
/// list, so even 256 overlapping shapes retain their original order and blending.</summary>
internal sealed class MarkTiles
{
    public const int Side = 8, Capacity = 48, TileCount = Side * Side;
    // First 64 floats are counts. Each following float holds three byte indices as an exact 24-bit integer.
    // With uShape and the palette the whole fragment uniform block stays below 16 KiB.
    public readonly float[] Data = new float[TileCount + TileCount * (Capacity / 3)];

    public void Build(float[] shapes, int count, int width, int height)
    {
        Array.Clear(Data);
        float sx = Side / (float)width, sy = Side / (float)height;
        for (int i = 0; i < count; i++)
        {
            int o = i * 8;
            float x = shapes[o], y = shapes[o + 1], z = shapes[o + 2], w = shapes[o + 3];
            int kind = (int)shapes[o + 4];
            float size = shapes[o + 5], param = shapes[o + 7];
            // Match the conservative early rejects in FullFragment, with an extra pixel for rounding.
            float left = x, top = y, right = x, bottom = y, pad;
            if (kind <= 3) pad = z + w + 4;
            else if (kind <= 5)
            {
                left = MathF.Min(x, z); top = MathF.Min(y, w);
                right = MathF.Max(x, z); bottom = MathF.Max(y, w);
                pad = size * 0.5f + 3.5f;
            }
            else if (kind == 6) pad = size + param + 4;
            else if (kind <= 8)
            {
                left = MathF.Min(MathF.Min(x, z), size); top = MathF.Min(MathF.Min(y, w), param);
                right = MathF.Max(MathF.Max(x, z), size); bottom = MathF.Max(MathF.Max(y, w), param);
                pad = 2.5f;
            }
            else pad = size + 3.5f;

            if (right + pad < 0 || bottom + pad < 0 || left - pad > width || top - pad > height) continue;
            int x0 = (int)Math.Clamp((left - pad) * sx, 0, Side - 1);
            int y0 = (int)Math.Clamp((top - pad) * sy, 0, Side - 1);
            int x1 = (int)Math.Clamp((right + pad) * sx, 0, Side - 1);
            int y1 = (int)Math.Clamp((bottom + pad) * sy, 0, Side - 1);
            for (int row = y0; row <= y1; row++)
            for (int tile = row * Side + x0; tile <= row * Side + x1; tile++)
            {
                int n = (int)Data[tile]++;
                if (n < Capacity)
                    Data[TileCount + tile * (Capacity / 3) + n / 3] += i << (8 * (n % 3));
            }
        }
    }
}
