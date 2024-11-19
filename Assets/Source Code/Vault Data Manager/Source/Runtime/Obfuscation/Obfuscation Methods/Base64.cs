namespace VDM.Obfuscation
{
    using System;
    using System.Text;
    using System.Text.RegularExpressions;

    public class Base64: IObfuscationMethod
    {

        public Base64()
        {

        }

        public string Obfuscate(string data)
        {
            return Convert.ToBase64String(Encoding.UTF8.GetBytes(data));
        }

        public string Deobfuscate(string data)
        {
            if (Validate(data))
            {
                return Encoding.UTF8.GetString(Convert.FromBase64String(data));
            }
            else
            {
                return data;
            }
        }

        public bool Validate(string data)
        {
            if (string.IsNullOrWhiteSpace(data))
            {
                return false;
            }

            if (data.Length % 4 != 0)
            {
                return false;
            }

            Regex pattern = new Regex(@"^[a-zA-Z0-9\+/]*={0,2}$", RegexOptions.None);
            if (!pattern.IsMatch(data))
            {
                return false;
            }

            try
            {
                Convert.FromBase64String(data);
                return true;
            }
            catch (FormatException)
            {
                return false;
            }
        }
    }
}
