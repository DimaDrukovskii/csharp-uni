using System.Drawing;

namespace ColorPaletteAnalyzer;

// Словарь «корень слова → цвет для отрисовки».
// Сравнение OrdinalIgnoreCase: "Red" и "red" — один и тот же цвет.
public static class ColorMap
{
    public static readonly Dictionary<string, Color> Colors =
        new(StringComparer.OrdinalIgnoreCase)
        {
            { "red", Color.Red }, { "crimson", Color.Crimson }, { "scarlet", Color.Red },
            { "ruby", Color.DarkRed }, { "reddish", Color.IndianRed },
            { "green", Color.Green }, { "emerald", Color.MediumSeaGreen }, { "olive", Color.Olive },
            { "lime", Color.LimeGreen }, { "greenish", Color.ForestGreen },
            { "blue", Color.Blue }, { "bluish", Color.CornflowerBlue }, { "azure", Color.Azure },
            { "navy", Color.Navy }, { "indigo", Color.Indigo }, { "turquoise", Color.Turquoise }, { "cyan", Color.Cyan },
            { "yellow", Color.Yellow }, { "gold", Color.Gold }, { "golden", Color.Goldenrod }, { "lemon", Color.LemonChiffon }, { "amber", Color.Orange },
            { "white", Color.White }, { "whitish", Color.WhiteSmoke }, { "ivory", Color.Ivory }, { "cream", Color.Cornsilk },
            { "black", Color.Black }, { "blackish", Color.DarkGray }, { "ebony", Color.Black },
            { "gray", Color.Gray }, { "grey", Color.Gray }, { "grayish", Color.DarkGray },
            { "greyish", Color.DarkGray }, { "silver", Color.Silver }, { "ash", Color.LightGray },
            { "purple", Color.Purple }, { "violet", Color.Violet }, { "lavender", Color.Lavender },
            { "lilac", Color.Lavender }, { "mauve", Color.MediumPurple },
            { "pink", Color.Pink }, { "rose", Color.RosyBrown }, { "rosy", Color.LightPink }, { "magenta", Color.Magenta },
            { "orange", Color.Orange }, { "tangerine", Color.DarkOrange }, { "copper", Color.FromArgb(184, 115, 51) },
            { "brown", Color.Brown }, { "brownish", Color.SaddleBrown }, { "chocolate", Color.Chocolate },
            { "tan", Color.Tan }, { "beige", Color.Beige }, { "bronze", Color.Peru }
        };
}
