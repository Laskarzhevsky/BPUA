using System;
using System.Text;

namespace BPUA.CodeGeneration
{
    /// <summary>
    /// Converts diagram names, which are constant names such as WAITING_FOR_PASSWORD_CHANGE, into the other forms the code uses
    /// </summary>
    public static class NameConverter
    {
        #region Public Methods
        /// <summary>
        /// Converts a constant name into a Pascal case name, for example WAITING_FOR_PASSWORD_CHANGE into WaitingForPasswordChange
        /// </summary>
        /// <param name="constantName">Constant name</param>
        /// <returns>Pascal case name</returns>
        public static string ToPascalCase(string constantName)
        {
            string[] words = constantName.Split('_', StringSplitOptions.RemoveEmptyEntries);
            StringBuilder stringBuilder = new StringBuilder();
            for (int i = 0; i < words.Length; i++)
            {
                string word = words[i].ToLowerInvariant();
                stringBuilder.Append(char.ToUpperInvariant(word[0]));
                stringBuilder.Append(word.Substring(1));
            }

            return stringBuilder.ToString();
        }

        /// <summary>
        /// Converts a constant name into lower case words, for example WAITING_FOR_PASSWORD_CHANGE into waiting for password change
        /// </summary>
        /// <param name="constantName">Constant name</param>
        /// <returns>Lower case words</returns>
        public static string ToLowerCaseWords(string constantName)
        {
            string[] words = constantName.Split('_', StringSplitOptions.RemoveEmptyEntries);
            return string.Join(" ", words).ToLowerInvariant();
        }

        /// <summary>
        /// Converts a constant name into a sentence, for example CHANGING_PASSWORD into Changing password
        /// </summary>
        /// <param name="constantName">Constant name</param>
        /// <returns>Sentence</returns>
        public static string ToSentence(string constantName)
        {
            string words = ToLowerCaseWords(constantName);
            return char.ToUpperInvariant(words[0]) + words.Substring(1);
        }

        /// <summary>
        /// Converts a Pascal case name into a constant name, for example Account into ACCOUNT or PurchaseOrder into PURCHASE_ORDER
        /// </summary>
        /// <param name="pascalCaseName">Pascal case name</param>
        /// <returns>Constant name</returns>
        public static string ToConstantName(string pascalCaseName)
        {
            StringBuilder stringBuilder = new StringBuilder();
            for (int i = 0; i < pascalCaseName.Length; i++)
            {
                char character = pascalCaseName[i];
                if (i > 0 && char.IsUpper(character))
                {
                    stringBuilder.Append('_');
                }

                stringBuilder.Append(char.ToUpperInvariant(character));
            }

            return stringBuilder.ToString();
        }
        #endregion
    }
}
