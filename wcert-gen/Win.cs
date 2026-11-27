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
// 11:26 AM 5/21/2022
// Rajib Chy
using System;
using FSys.Framework;
using System.Threading;
using FSys.Framework.Files;
using FSys.Framework.Security;
using FSys.Framework.Security.LetsEncrypt;
using System.Security.Cryptography.X509Certificates;
namespace FSys.WCartGen;
internal class Win : WCartGenBase {
    public Win( Arguments arguments, bool isService = false, CancellationToken token = default( CancellationToken ) ) : base( arguments, isService, token ) { }
    protected override async void StartWork( object state ) {
        try {
            //6:10 AM 9/14/2018 Rajib
            //IConfig config = AcmeWrapper.GetConfig( "mssclang@outlook.com" );
            //IAcmeWrapper acmeWrapper = new AcmeWrapper( config, "*.tripecosys.com", CancellationToken.None );
            using ( IAcmeWrapper acmeWrapper = new AcmeWrapper( config: _config, web: _arguments.Web, acmeApiServer: _arguments.AcmeApiServer ?? AcmeWrapper.DefaultAcmeApiServer, logger: _logger, token: _tokenSource.Token ) ) {
                X509Certificate2 cert = null;
                IIISWrapper iISWrapper = App.IsWindows == false ? null : new IISWrapper( );
                if ( _arguments.ForceRenew == false ) {
                    _logger.Write( "Check if valid Certificate exists for {0}", acmeWrapper.DomainInfo.ZoneName );
                    if ( acmeWrapper.ExistsCertificate( ) ) {
                        await acmeWrapper.RemoveDnsTextRecord( );
                        ICertificate cer = acmeWrapper.GetCertificate( );
                        if ( !cer.isExpired && cer.status ) {
                            var (status, resp) = acmeWrapper.IsValidConfig( logging: true );
                            if ( !status ) {
                                goto EXIT;
                            }
                            cert = cer.Cert;
                            _logger.Write( "A valid Certificate found for {0}; Cert Serial:: {1}", acmeWrapper.DomainInfo.ZoneName, cert.SerialNumber );
                        }
                    }
                } else {
                    await acmeWrapper.RemoveDnsTextRecord( );
                }
                if ( cert == null ) {
                    IOrderResult orderResult = await acmeWrapper.CreateOrRenewCert( forceRenew: _arguments.ForceRenew, rec: acmeWrapper.MAX_TRY );
                    if ( orderResult.success != true ) {
                        goto EXIT;
                    }
                    if ( orderResult.taskType == TaskType.DOWNLOAD_CERT ) {
                        ICertificate certificate = await acmeWrapper.CreateCertificate( );
                        if ( certificate.status == false ) goto EXIT;
                        cert = certificate.Cert;
                        if ( acmeWrapper.ServerType == WebServerEnum.NGINX ) {
                            acmeWrapper.CopyTo( );
                        } else if ( App.IsWindows && acmeWrapper.ServerType == WebServerEnum.IIS ) {
                            if ( acmeWrapper.DomainInfo.StoreCertificate == true ) {
                                if ( !iISWrapper.InstallCertificate( certificate: cert, zoneName: acmeWrapper.DomainInfo.ZoneName, oldCertificate: orderResult.oldCertificate, storeName: StoreName.My, logger: _logger ) )
                                    goto EXIT;
                            }
                        }

                    } else if ( orderResult.taskType == TaskType.INSTALL_CERT ) {
                        cert = orderResult.oldCertificate;
                        if ( acmeWrapper.ServerType == WebServerEnum.NGINX ) {
                            acmeWrapper.CopyTo( );
                        } else if ( App.IsWindows && acmeWrapper.ServerType == WebServerEnum.IIS ) {
                            if ( !iISWrapper.InstallCertificate( certificate: cert, zoneName: acmeWrapper.DomainInfo.ZoneName, storeName: StoreName.My, logger: _logger ) )
                                goto EXIT;
                        }
                    } else {
                        goto EXIT;
                    }
                    orderResult = null;
                } else {
                    if ( acmeWrapper.ServerType == WebServerEnum.NGINX ) {
                        acmeWrapper.CopyTo( );
                    } else if ( App.IsWindows && acmeWrapper.ServerType == WebServerEnum.IIS ) {
                        if ( acmeWrapper.DomainInfo.StoreCertificate == true ) {
                            if ( !iISWrapper.InstallCertificate( certificate: cert, zoneName: acmeWrapper.DomainInfo.ZoneName, storeName: StoreName.My, logger: _logger ) )
                                goto EXIT;
                        }
                    }
                }
                if ( App.IsWindows ) {
                    if ( acmeWrapper.ServerType == WebServerEnum.IIS ) {
                        if ( acmeWrapper.DomainInfo.StoreCertificate == true ) {
                            _logger.Write( "Bind Certificate for {0}", acmeWrapper.DomainInfo.ZoneName );
                            IIISWrapperResponse iSWrapperResponse = iISWrapper.BindCertificate( AppSettings: new IISWrapperSettings {
                                SiteName = acmeWrapper.DomainInfo.ZoneName,
                                CertificateStoreName = "My",
                                AppPool = acmeWrapper.DomainInfo.AppSettings.AppPool,
                                CertificateHash = cert.GetCertHash( ),
                                Site = acmeWrapper.DomainInfo.AppSettings.Site,
                                ZoneName = acmeWrapper.DomainInfo.ZoneName
                            }, logger: _logger, token: _tokenSource.Token );
                            if ( iSWrapperResponse.Error ) {
                                _logger.Write( iSWrapperResponse.ErrorDescription );
                            }
                        }
                    }
                    _logger.Write( "Certificate process completed for {0}", acmeWrapper.DomainInfo.ZoneName );
                    string batAbsolute = System.IO.Path.Combine( acmeWrapper.DomainDir, "ScheduleRunner.bat" );
                    if ( FileWorker.ExistsFile( batAbsolute ) ) {
                        FileWorker.DeleteFile( batAbsolute );
                    }
                    _logger.Write( "Creating .bat file for Schedule runner for {0}", acmeWrapper.DomainInfo.ZoneName );
                    string bat = string.Format( "rem Auto Generated on {0}\r\n", DateTime.Now.ToString( ) );
                    bat += $"cd {App.Dir} \r\n";
                    bat += $"{App.FileName} -e {_config.CertEmail} -w {acmeWrapper.DomainInfo.DomainName} -fr y -c {acmeWrapper.AppConfig.ConfigKey}";
                    if ( acmeWrapper.DomainInfo.AppSettings.WebServer == WebServerEnum.NGINX ) {
                        bat += "\r\nnet stop nginx";
                        bat += "\r\nnet start nginx";
                    }
                    FileWorker.WriteFile( bat, batAbsolute );
                    _logger.Write( ".bat file creation completed for Schedule runner for {0}", acmeWrapper.DomainInfo.ZoneName );
                    _logger.Write( "Register new Task Schedule for Renew the Certificate for {0}", acmeWrapper.DomainInfo.ZoneName );
                }
            }
            goto EXIT;
        } catch ( Exception e ) {
            _logger.Write( e );
            goto EXIT;
        }
        EXIT:
        Stop( );
    }
}