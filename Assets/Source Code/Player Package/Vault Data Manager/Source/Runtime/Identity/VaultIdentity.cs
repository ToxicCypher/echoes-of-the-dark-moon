namespace VDM.Identity
{

    using System;

    [System.Serializable]
    public class VaultIdentity
    {
        public string identity { get; private set; }

        public VaultIdentity(string identity = null)
        {
            if (identity == null)
            {
                this.identity = Guid.NewGuid().ToString();
            }
            else
            {
                this.identity = identity;
            }
        }
    }
}