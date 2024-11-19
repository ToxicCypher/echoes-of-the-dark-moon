namespace VDM.Obfuscation
{

    using System;
    using System.Text;
    using System.Text.RegularExpressions;

    public class Binary: IObfuscationMethod
    {

        private StringBuilder builder = new StringBuilder();

        public Binary()
        {

        }

        public string Obfuscate(string data)
        {
            builder.Clear();

            foreach (char character in data)
            {
                string binaryCharacter = Convert.ToString(character, 2).PadLeft(8, '0');
                builder.Append(binaryCharacter);
                builder.Append(" ");
            }

            return builder.ToString().Trim();
        }

        public string Deobfuscate(string data)
        {
            builder.Clear();

            string[] chunks = data.Split(' ');

            foreach (string binaryValue in chunks)
            {
                int number = Convert.ToInt32(binaryValue, 2);
                char character = (char)number;
                builder.Append(character);
            }

            return builder.ToString();
        }

        public bool Validate(string data)
        {
            if (Regex.IsMatch(data, "^[01 ]+$") == true)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
    }
}
