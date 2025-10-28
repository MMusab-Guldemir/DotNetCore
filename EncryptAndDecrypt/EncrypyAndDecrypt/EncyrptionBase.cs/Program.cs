using System;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;


namespace EncryptionModule
{
    /// <summary>
    /// Use of Rijndaelmanage as a .Net Standart library
    /// </summary>
    
    public abstract class EncrypitonBase
    {
        #region Configuration

        protected virtual Configuration GetConfiguration()
        {
            return Config
        }



        #endregion
    }
}