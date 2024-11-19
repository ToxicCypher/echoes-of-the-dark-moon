namespace VDM.Obfuscation
{
    /*
     Provided so no checks need to take place when saving if data is not to be obfuscated, we simply just pass through.
     */

    public class None: IObfuscationMethod
    {

        public None()
        {

        }

        public string Obfuscate(string data)
        {
            /* Just return data. */
            return data;
        }

        public string Deobfuscate(string data)
        {
            /* Just return data. */
            return data;
        }

        public bool Validate(string data)
        {
            return true; 
        }
    }
}
