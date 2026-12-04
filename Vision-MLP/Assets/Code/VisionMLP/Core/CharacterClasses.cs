using System;

namespace VisionMLP.Core
{
    /// <summary>
    /// Fixed, documented ordering of the 36 character classes used by the MLP:
    /// indices 0-25 map to 'A'-'Z' and indices 26-35 map to '0'-'9'.
    /// </summary>
    public static class CharacterClasses
    {
        /// <summary>Number of classes the network classifies into.</summary>
        public const int ClassCount = 36;

        /// <summary>Class characters in fixed index order: A-Z first, then 0-9.</summary>
        public const string OrderedCharacters = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";

        /// <summary>Returns the class character for a class index.</summary>
        public static char CharacterForIndex(int index)
        {
            if (index < 0 || index >= ClassCount)
            {
                throw new ArgumentOutOfRangeException(nameof(index), index, $"Class index must be in [0, {ClassCount - 1}].");
            }

            return OrderedCharacters[index];
        }

        /// <summary>Returns the class index for a supported character.</summary>
        public static int IndexForCharacter(char character)
        {
            int index = OrderedCharacters.IndexOf(character);
            if (index < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(character), character, "Character is not one of the 36 supported classes.");
            }

            return index;
        }
    }
}
