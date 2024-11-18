namespace VDM.Obfuscation
{

    public interface IObfuscationMethod
    {
        public string Obfuscate(string data) { return null; }

        public string Deobfuscate(string data) { return null; }

        public bool Validate(string data) { return true; }
    }
}