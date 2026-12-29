using System;
using System.IO;
using SkEditor.Configuration;

namespace SkEditor.Core.Security;

public class CredentialStoreFactory(IConfigService configs) : ICredentialStoreFactory
{
    public ICredentialStore Create()
    {
        if (OperatingSystem.IsWindows())
        {
            return new WindowsCredentialStore();
        }

        string keyPath = Path.Combine(configs.GetLocalAppDataPath(), "master.key");

        return new UnixCredentialStore(keyPath);
    }
}