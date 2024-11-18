namespace VDM.Obfuscation
{

    using System;
    using System.Text;
    using System.Text.RegularExpressions;

    public class Hexidecimal: IObfuscationMethod
    {

        private StringBuilder builder = new StringBuilder();

        public Hexidecimal()
        {

        }

        public string Obfuscate(string data)
        {
            builder.Clear();

            foreach (char character in data)
            {
                string hexCharacter = ((int)character).ToString("X2");
                builder.Append(hexCharacter);
                builder.Append(" ");
            }

            return builder.ToString().Trim();
        }

        public string Deobfuscate(string data)
        {
            builder.Clear();

            string[] chunks = data.Split(' ');

            foreach (string hexValue in chunks)
            {
                int number = Convert.ToInt32(hexValue, 16);
                char character = (char)number;
                builder.Append(character);
            }

            return builder.ToString();
        }

        public bool Validate(string data)
        {
            if (Regex.IsMatch(data, @"\b[0-9a-fA-F]+\b") == true)
            {
                if (data.Contains("}") == true)
                {
                    return false;
                }
                else if (data.Contains("{") == true)
                {
                    return false;
                }
                return true;
            }
            else
            {
                return false;
            }
        }
    }
}
