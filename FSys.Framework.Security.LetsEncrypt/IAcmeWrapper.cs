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
using System;
using System.Threading.Tasks;
namespace FSys.Framework.Security.LetsEncrypt;
public enum CertEnum {
    PFX = 1,
    PRIVATE = 2,
    FULL_CHAIN = 3,
    DER = 4
}
public enum WebServerEnum {
    NONE = 0,
    NGINX = 1,
    IIS = 2
}
public interface IAcmeWrapper : IDisposable {
    int MAX_TRY { get; }
    string DomainDir { get; }
    string CertDir { get; }
    IGAppConfig AppConfig { get; }
    IDomainConfig DomainInfo { get; }
    bool IsDisposed { get; }
    void CopyTo( );
    Task<bool> RemoveDnsTextRecord( );
    WebServerEnum ServerType { get; }
    string GetServerName( WebServerEnum webServerEnum = WebServerEnum.NONE );
    string CreateCertAbsPath( string zoneName, CertEnum certTyp, string certDir = null );
    (bool, string) IsValidConfig( bool logging = false );
    Task<IOrderResult> CreateOrRenewCert( int rec = 0, bool forceRenew = false );
    Task<ICertificate> CreateCertificate( );
    ICertificate GetCertificate( );
    bool ExistsCertificate( CertEnum certEnum = CertEnum.PFX );
}