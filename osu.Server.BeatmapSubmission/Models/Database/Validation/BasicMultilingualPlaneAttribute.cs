// Copyright (c) ppy Pty Ltd <contact@ppy.sh>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using System.ComponentModel.DataAnnotations;

namespace osu.Server.BeatmapSubmission.Models.Database.Validation
{
    /// <summary>
    /// This validation attribute only passes on <see cref="string"/>s
    /// which consist only of Unicode codepoints belonging to the
    /// <see href="https://www.unicode.org/roadmaps/bmp">Basic Multilingual Plane</see>.
    /// </summary>
    /// <remarks>
    /// The technical rationale for allowing strings only with BMP characters is that
    /// many database tables relevant to this project have columns with the
    /// <see href="https://dev.mysql.com/doc/refman/8.4/en/charset-unicode-utf8mb3.html"><c>utf8mb3</c>
    /// MySQL character set</see>.
    /// This character set only supports UTF-8 multibyte encodings of length at most 3,
    /// which means that attempting to fill columns using this character set
    /// with strings containing Extended Multilingual Plane characters will cause MySQL errors.
    /// </remarks>
    public class BasicMultilingualPlaneAttribute : ValidationAttribute
    {
        public override bool IsValid(object? value)
        {
            if (value is not string s)
                return false;

            foreach (var rune in s.EnumerateRunes())
            {
                if (!rune.IsBmp)
                    return false;
            }

            return true;
        }
    }
}
