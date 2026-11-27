#region Copyright
/*
* MIT License
* 
* Copyright (c) FSys Tech Ltd.
*
* Permission is hereby granted, free of charge, to any person obtaining a copy
* of this software and associated documentation files (the "Software"), to deal
* in the Software without restriction, including without limitation the rights
* to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
* copies of the Software, and to permit persons to whom the Software is
* furnished to do so, subject to the following conditions:
*
* The above copyright notice and this permission notice shall be included in all
* copies or substantial portions of the Software.
*
* THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
* IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
* FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
* AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
* LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
* OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
* SOFTWARE.
*/
#endregion
// 7:50 PM 9/15/2018
// Rajib Chy
using Certes;
using System.Collections.Generic;
namespace FSys.Framework.Security.LetsEncrypt;
public class WebAppSettings {
    public WebServerEnum WebServer { get; set; }
    public string CopyTo { get; set; }
    public string[] ExportType { get; set; }
    public string WebServerName { get; set; }
    public string[] AppPool { get; set; }
    public string[] Site { get; set; }
}
public interface IDomainConfig {
    string CloudflareDNSZone { get; set; }
    string ZoneName { get; set; }
    string DomainName { get; set; }
    bool IsWildcard { get; set; }
    bool IsSelfHost { get; set; }
    bool StoreCertificate { get; set; }
    CsrInfo Csr { get; set; }
    WebAppSettings AppSettings { get; set; }
}
public class DomainConfig : IDomainConfig {
    public string CloudflareDNSZone { get; set; }
    public bool StoreCertificate { get; set; }
    public string ZoneName { get; set; }
    public string DomainName { get; set; }
    public bool IsWildcard { get; set; }
    public bool IsSelfHost { get; set; }
    public CsrInfo Csr { get; set; }
    public WebAppSettings AppSettings { get; set; }
};
public interface IAppConfig {
    string CloudflareAuthKey { get; set; }
    string CloudflareAuthEmail { get; set; }
    string CertEmail { get; set; }
    string Dir { get; set; }
    List<DomainConfig> Domain { get; set; }
}
public class AppConfig : IAppConfig {
    public string CloudflareAuthKey { get; set; }
    public string CloudflareAuthEmail { get; set; }
    public string CertEmail { get; set; }
    public string Dir { get; set; }
    public List<DomainConfig> Domain { get; set; }
}
public interface IWinConfig {
    string WinUser { get; set; }
    string WinPassword { get; set; }
}
public interface IGAppConfig {
    string ConfigKey { get; set; }
    string CloudflareAPI { get; set; }
    string CloudflareUrl { get; set; }
    List<AppConfig> Config { get; set; }
    string CertPassword { get; set; }
    object SmtpSettings { get; set; }
}
public class GAppConfig : IGAppConfig {
    [Newtonsoft.Json.JsonIgnore]
    public string ConfigKey { get; set; }
    public string CloudflareAPI { get; set; }
    public string CloudflareUrl { get; set; }
    public List<AppConfig> Config { get; set; }
    public object SmtpSettings { get; set; }
    public string CertPassword { get; set; }
}