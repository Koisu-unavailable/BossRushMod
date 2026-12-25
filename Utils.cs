using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Humanizer;
using Microsoft.Xna.Framework;
using Terraria;

namespace BossRush
{
    public class Utils
    {
        /// <summary>
        /// Attempts to find a tile surrounded by empty, liquid-free tiles within the search area.
        /// Upon failure, it returns the supplied center clamped to safe world bounds.
        /// </summary>
        /// <param name="searchArea">World-pixel rectangle to search in</param>
        /// <param name="center">Fallback world-pixel position</param>
        /// <param name="safeTilesOnEachSide">Number of surrounding tiles to validate on each side of a candidate</param>
        /// <returns>A world-pixel position to teleport the player to</returns>
        public static Vector2 FindValidTpPos(Rectangle searchArea, Vector2 center, int safeTilesOnEachSide = 1)
        {
            safeTilesOnEachSide = Math.Max(0, safeTilesOnEachSide);
            int minTileX = Math.Max(safeTilesOnEachSide, searchArea.Left / 16);
            int maxTileX = Math.Min(Main.maxTilesX - safeTilesOnEachSide - 1, (searchArea.Right - 1) / 16);
            int minTileY = Math.Max(safeTilesOnEachSide, searchArea.Top / 16);
            int maxTileY = Math.Min(Main.maxTilesY - safeTilesOnEachSide - 1, (searchArea.Bottom - 1) / 16);

            for (int tileX = minTileX; tileX <= maxTileX; tileX++)
            {
                for (int tileY = minTileY; tileY <= maxTileY; tileY++)
                {
                    bool valid = true;
                    for (int offsetX = -safeTilesOnEachSide; offsetX <= safeTilesOnEachSide && valid; offsetX++)
                    {
                        for (int offsetY = -safeTilesOnEachSide; offsetY <= safeTilesOnEachSide; offsetY++)
                        {
                            Tile tile = Main.tile[tileX + offsetX, tileY + offsetY];
                            if (tile.HasTile || tile.LiquidAmount > 0)
                            {
                                valid = false;
                                break;
                            }
                        }
                    }

                    if (valid)
                    {
                        return new Vector2(tileX * 16, tileY * 16);
                    }
                }
            }

            int minWorldX = safeTilesOnEachSide * 16;
            int minWorldY = safeTilesOnEachSide * 16;
            int maxWorldX = Math.Max(minWorldX, (Main.maxTilesX - safeTilesOnEachSide - 1) * 16);
            int maxWorldY = Math.Max(minWorldY, (Main.maxTilesY - safeTilesOnEachSide - 1) * 16);
            return new Vector2(
                MathHelper.Clamp(center.X, minWorldX, maxWorldX),
                MathHelper.Clamp(center.Y, minWorldY, maxWorldY));
        }

        public static bool IsValidTeleportPosition(Vector2 position, Vector2 entitySize)
        {
            return position.X >= 0
                && position.Y >= 0
                && position.X + entitySize.X < Main.maxTilesX * 16
                && position.Y + entitySize.Y < Main.maxTilesY * 16;
        }
        public static string EncodeIntArrayAsStr(int[] arr)
        {
            if (arr.Length == 1)
            {
                return arr[0].ToString();
            }
            StringBuilder s = new();
            foreach (int i in arr)
            {
                s.Append(i);
                s.Append(' ');
            }
            
            return s.ToString().Remove(s.Length - 1); // remove trailing space
        }
        public static List<int> DecodeStrAsIntArr(string arr)
        {
            if (arr == "")
            {

                return [];
            }
            if (arr.Length == 1)
            {
                try
                {
                    return [int.Parse(arr)];
                }
                catch (FormatException e)
                {
                    BossRush.logger.Fatal($"Couldnt parse arr: {arr} with length {arr.Length}");
                    throw;
                }
            }
            return arr.Split(" ").ToList().ConvertAll<int>(s =>
            {
                try
                {
                    return int.Parse(s);
                }
                catch (FormatException e)
                {
                    BossRush.logger.Fatal($"Couldnt parse arr: {arr} with length {arr.Length}");
                    BossRush.logger.Fatal($"Couldnt parse s: {s}");
                    throw;
                }
            });
        }
    }
}
